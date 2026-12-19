using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Net;
using System.Linq;
using System.Text;
using System.Diagnostics;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Text.RegularExpressions;
class Locale {
 public string source="";
 public string title="",desc="";
 public Dictionary<string,string> pics=new Dictionary<string,string>();
}
class Game {
 public string id="",name="";
 public Dictionary<string,Locale> langs=new Dictionary<string,Locale>();
}
class Job {
 public string left,right,mode;
 public string[][] pairs;
 public bool confirmed;
}
class Server {
 static JavaScriptSerializer json=new JavaScriptSerializer{MaxJsonLength=160000000};
 static string[] sizes={"231x174","460x430","616x706","707x464"};
 const string prefix="data:image/png;base64,";
 static string PathOf(string id){
 if(!Regex.IsMatch(id,@"\A[a-f0-9]{32}\z"))throw new Exception("Invalid game ID");
 return "data/"+id+".json";
 }
 static Game Read(string id){return json.Deserialize<Game>(File.ReadAllText(PathOf(id)));}
 static Bitmap Decode(string s,string size){
 if(!s.StartsWith(prefix))throw new Exception("Expected PNG");
 using(var stream=new MemoryStream(Convert.FromBase64String(s.Substring(prefix.Length))))
 using(var im=Image.FromStream(stream,true,true)){
 if(im.RawFormat.Guid!=ImageFormat.Png.Guid||!sizes.Contains(size)||im.Width+"x"+im.Height!=size)throw new Exception("Check PNG format and dimensions "+size);
 return new Bitmap(im);}
 }
 static void Save(Game g){
 if(g.name.Trim()=="")throw new Exception("Enter the game name");
 foreach(var l in g.langs){
 if(!String.IsNullOrEmpty(l.Value.source)&&(!g.langs.ContainsKey(l.Value.source)||!String.IsNullOrEmpty(g.langs[l.Value.source].source)))throw new Exception("Missing or circular image link");
 if(!Regex.IsMatch(l.Key,@"\A[A-Z][A-Z0-9-]{1,14}\z"))throw new Exception("Invalid language code");
 foreach(var p in l.Value.pics)Decode(p.Value,p.Key).Dispose();}
 if(g.id=="")g.id=Guid.NewGuid().ToString("N");
 string f=PathOf(g.id);
 File.WriteAllText(f+".tmp",json.Serialize(g));
 if(File.Exists(f))File.Replace(f+".tmp",f,null);else File.Move(f+".tmp",f);
 }
 static string Export(Job j){
 var a=Read(j.left);var b=Read(j.right);
 if(a.id==b.id||j.pairs.Length==0)throw new Exception("Choose two games and a language");
 string dir="exports/"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+" "+Regex.Replace(a.name+" x "+b.name,@"[^\p{L}\p{N} _-]","_").Trim();
 string tmp="exports/.pending-"+Guid.NewGuid();
 Directory.CreateDirectory(tmp);
 try{
 foreach(var pair in j.pairs){
 var l=a.langs[pair[0]];var r=b.langs[pair[1]];
 bool mix=pair[0]!=pair[1];
 if(mix&&!j.confirmed)throw new Exception("Confirm mixed languages");
 string code=mix?"L-"+pair[0]+"_R-"+pair[1]:pair[0];
 if(j.mode!="image"){
 if(new[]{l.title,r.title,l.desc,r.desc}.Any(String.IsNullOrWhiteSpace))throw new Exception("Complete the text fields");
 File.WriteAllText(tmp+"/Title "+code+".txt",l.title+" x "+r.title,Encoding.UTF8);
 File.WriteAllText(tmp+"/Description "+code+".txt",l.title+"\r\n"+l.desc+"\r\n\r\n"+r.title+"\r\n"+r.desc,Encoding.UTF8);}
 if(j.mode!="text")foreach(string size in sizes)
 using(var x=Decode((String.IsNullOrEmpty(l.source)?l:a.langs[l.source]).pics[size],size))
 using(var y=Decode((String.IsNullOrEmpty(r.source)?r:b.langs[r.source]).pics[size],size))
 using(var z=new Bitmap(x.Width*2,x.Height)){
 using(var ctx=Graphics.FromImage(z)){
 ctx.CompositingMode=System.Drawing.Drawing2D.CompositingMode.SourceCopy;
 ctx.DrawImageUnscaled(x,0,0);ctx.DrawImageUnscaled(y,x.Width,0);}
 z.Save(tmp+"/Bundle "+z.Width+"x"+z.Height+" "+code+".png",ImageFormat.Png);}
 }
 Directory.Move(tmp,dir);return Path.GetFileName(dir);
 }catch{Directory.Delete(tmp,true);throw;}
 }
 static object Handle(string action,string body){
 switch(action){
 case "list":return Directory.GetFiles("data","*.json").Select(f=>Read(Path.GetFileNameWithoutExtension(f))).OrderBy(g=>g.name).ToArray();
 case "save":var game=json.Deserialize<Game>(body);Save(game);return game.id;
 case "export":return Export(json.Deserialize<Job>(body));
 case "history":return Directory.GetDirectories("exports").Select(f=>Path.GetFileName(f)).Where(n=>!n.StartsWith(".")).OrderByDescending(n=>n).ToArray();
 case "open":if(body!=""&&!Directory.GetDirectories("exports").Any(f=>Path.GetFileName(f)==body))throw new Exception("Folder not found");
 Process.Start("explorer.exe","\""+Path.GetFullPath("exports/"+body)+"\"");return true;
 default:throw new Exception("Invalid request");}
 }
 static void Main(string[] args){
 Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);
 Directory.CreateDirectory("data");Directory.CreateDirectory("exports");

 var h=new HttpListener();string url="http://127.0.0.1:38742/";h.Prefixes.Add(url);
 try{h.Start();}catch(HttpListenerException e){Console.WriteLine(e.Message);if(args.Length==0)Process.Start(url);return;}
 Console.WriteLine("BundleDeck is running. Close this window to stop. "+url);
 if(args.Length==0)Process.Start(url);
 while(true){
 var c=h.GetContext();var q=c.Request;var r=c.Response;
 try{
 bool home=q.HttpMethod=="GET"&&(q.Url.AbsolutePath=="/"||q.Url.AbsolutePath=="/zh");
 if(!home&&(q.HttpMethod!="POST"||q.Headers["Origin"]!=url.TrimEnd('/')||q.Headers["X-Local"]!="1")){r.StatusCode=403;continue;}
 r.ContentType=(home?"text/html":"application/json")+"; charset=utf-8";
 r.Headers["Cache-Control"]="no-store";
 r.Headers["X-Frame-Options"]="DENY";
 byte[] bytes=home?File.ReadAllBytes(q.Url.AbsolutePath=="/zh"?"zh.html":"index.html"):Encoding.UTF8.GetBytes(json.Serialize(Handle(q.Url.AbsolutePath.Substring(1),new StreamReader(q.InputStream,Encoding.UTF8).ReadToEnd())));
 r.ContentLength64=bytes.Length;r.OutputStream.Write(bytes,0,bytes.Length);
 }catch(Exception e){try{r.StatusCode=400;var err=Encoding.UTF8.GetBytes(e.Message);r.OutputStream.Write(err,0,err.Length);}catch{}}
 finally{r.Close();}
 }
 }
}


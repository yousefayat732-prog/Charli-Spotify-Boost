using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Web.Script.Serialization;
internal static class BoostUpdate {
 const string Repo="yousefayat732-prog/Charli-Spotify-Boost";
 const string Current="1.2.0";
 static Dictionary<string,object> Object(object x){return (Dictionary<string,object>)x;}
 static string Str(Dictionary<string,object> d,string k){object v;return d.TryGetValue(k,out v)?Convert.ToString(v):"";}
 static int Main(string[] args){try{
 bool download=args.Length==1&&args[0]=="--download";
 if(args.Length>0&&!download)return 1;
 ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
 using(var client=new WebClient()){
 client.Headers["User-Agent"]="Charli-Spotify-Boost";
 var json=new JavaScriptSerializer().DeserializeObject(client.DownloadString("https://api.github.com/repos/"+Repo+"/releases/latest"));
 var release=Object(json); string tag=Str(release,"tag_name"); Version v;
 if(!tag.StartsWith("v")||!Version.TryParse(tag.Substring(1),out v)||v.ToString(3)!=tag.Substring(1)||Str(release,"draft")!="False"||Str(release,"prerelease")!="False")throw new InvalidDataException("Invalid release metadata.");
 if(v<=new Version(Current)){Console.WriteLine("Up to date.");return 0;}
 Console.WriteLine("Update "+tag+" available: https://github.com/"+Repo+"/releases/tag/"+tag);
 if(!download)return 0;
 string name="Charli-Spotify-Boost-"+tag+".zip", url="https://github.com/"+Repo+"/releases/download/"+tag+"/"+name;
 var assets=((object[])release["assets"]).Select(Object).Where(a=>Str(a,"name")==name).ToArray();
 if(assets.Length!=1)throw new InvalidDataException("Expected asset missing.");
 var asset=assets[0];string digest=Str(asset,"digest");
 long size=Convert.ToInt64(asset["size"]);
 if(Str(asset,"browser_download_url")!=url||size<=0||size>10485760||!System.Text.RegularExpressions.Regex.IsMatch(digest,@"^sha256:[0-9a-fA-F]{64}$"))throw new InvalidDataException("Invalid asset metadata.");
 string dir=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"updates");Directory.CreateDirectory(dir);
 string temp=Path.Combine(dir,Guid.NewGuid()+".partial"), dest=Path.Combine(dir,name);
 try{
 using(var input=client.OpenRead(url))using(var output=File.Create(temp)){
 byte[] buf=new byte[8192];long total=0;int n;while((n=input.Read(buf,0,buf.Length))>0){total+=n;if(total>size)throw new InvalidDataException("Size exceeded.");output.Write(buf,0,n);}if(total!=size)throw new InvalidDataException("Size mismatch.");}
 using(var sha=SHA256.Create())using(var file=File.OpenRead(temp)){string hash=BitConverter.ToString(sha.ComputeHash(file)).Replace("-","");if(!hash.Equals(digest.Substring(7),StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("SHA256 mismatch.");}
 File.Move(temp,dest);Console.WriteLine("Verified archive: "+dest+". Review and install manually; no automatic execution.");return 0;
 }finally{if(File.Exists(temp))File.Delete(temp);}
 }
 }catch(WebException e){Console.Error.WriteLine("No accessible stable release or network unavailable. Nothing changed: "+e.Status);return 2;}
 catch(Exception e){Console.Error.WriteLine(e.Message);return 3;}}
}
using System;
using System.IO;
using System.Linq;
using System.Globalization;
partial class Love {
 // The album outlives a run. Only the bitset in the current run can open the rooftop film.
 sealed class Bookmark {
  public int stage,lamp,crossings,health,mask,total,money,streak,dodges,pauseId,clue;
  public string taken,cleared,alarms;
  public int missing{get{for(int j=0;j<5;j++)if((mask&(1<<j))==0)return j;return -1;}}
  public string Encode(){
   return string.Join(";",new string[]{"7",stage.ToString(),lamp.ToString(),crossings.ToString(),health.ToString(),
    mask.ToString(),total.ToString(),money.ToString(),streak.ToString(),dodges.ToString(),pauseId.ToString(),clue.ToString(),taken,cleared,alarms});}
  public static Bookmark Parse(string line){
   if(string.IsNullOrEmpty(line)||line.Length>1536)return null;
   var a=line.Split(';');if(a.Length!=15||a[0]!="7")return null;
   int[] num=new int[12];
   for(int j=1;j<12;j++)if(!int.TryParse(a[j],NumberStyles.None,CultureInfo.InvariantCulture,out num[j])||num[j]>999999)return null;
   int n=num[1],l=num[2],c=num[3];
   if(n!=1&&n!=4&&n!=5&&n!=7&&n!=8&&n!=9)return null;
   if(l>(n==4?3:n==5?4:n==9?3:0)||c>(n==9?2:0)||num[4]<1||num[4]>4||num[5]>31||num[10]>2||num[11]>25)return null;
   if(n==9&&(l>0&&c==0||l==3&&c<2||c==2&&l<2))return null;
   if((a[12]+a[13]+a[14]).Any(k=>k!='0'&&k!='1'))return null;
   return new Bookmark{stage=n,lamp=l,crossings=c,health=num[4],mask=num[5],total=num[6],money=num[7],streak=num[8],dodges=num[9],pauseId=num[10],clue=num[11],taken=a[12],cleared=a[13],alarms=a[14]};
  }
 }
 Bookmark savedPoint,pendingPoint,retrace;
 bool storageError=false;
 bool HasSave{get{return savedPoint!=null;}}
 string SaveLabel{
  get{
   if(!HasSave)return "还没有存档";
   var q=savedPoint;
   string title=q.stage==1?"新婚公寓":q.stage==4?"账单街道":q.stage==5?"债务高塔":q.stage==7?"独自承担":q.stage==9?"账单风暴":"同心一击";
   return q.lamp==0?title:title+" · "+q.lamp;
  }
 }
 string LocalFile(string name){return Path.Combine(Path.GetDirectoryName(record),name);}
 void Persist(string file,string data){
  try{
   Directory.CreateDirectory(Path.GetDirectoryName(record));
   string path=LocalFile(file),tmp=path+".new";
   File.WriteAllText(tmp,data);
   if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);
  }catch(IOException){storageError=true;}catch(UnauthorizedAccessException){storageError=true;}
 }
 void WriteAlbum(){Persist("album.txt",albumMask.ToString());}
 void RestoreFiles(){
  try{
   string a=LocalFile("album.txt"),b=LocalFile("bookmark7.txt");
   int set;if(File.Exists(a)&&int.TryParse(File.ReadAllText(a),out set)&&set>=0&&set<=31)albumMask=set;
   if(File.Exists(b)){
    var lines=File.ReadAllLines(b);
    savedPoint=Bookmark.Parse(lines.ElementAtOrDefault(0));
    if(HasSave)retrace=Bookmark.Parse(lines.ElementAtOrDefault(1));
   }
  }catch(IOException){storageError=true;}catch(UnauthorizedAccessException){storageError=true;}
 }
 void WritePoint(){
  if(HasSave)Persist("bookmark7.txt",savedPoint.Encode()+"\r\n"+(retrace==null?"":retrace.Encode()));
 }
 // Retain an earlier lamp to make the first missed memento recoverable even after the credits.
 void CheckMissed(){
  if(!Run||retrace!=null||!HasSave||CompleteBook)return;
  int id=MissingId;
  foreach(var p in prizes)if(!p.taken&&p.kind==10+id&&x>p.x+106){retrace=savedPoint;WritePoint();break;}
 }
 void SavePoint(){
  if(!(scene==1||Run||Fight)||Defeated||pendingPoint!=null)return;
  savedPoint=new Bookmark{stage=scene,lamp=saveIndex,crossings=help,health=hp,mask=runMask,
   total=score,money=coins,streak=topCombo,dodges=perfect,pauseId=interlude,clue=tipIndex,
   taken=Run?new string(prizes.Select(q=>q.taken?'1':'0').ToArray()):"",
   cleared=new string(flock.Select(q=>q.gone?'1':'0').ToArray()),
   alarms=new string(spentAlarm.Select(q=>q?'1':'0').ToArray())};
  WritePoint();
 }
 void ResumeGame(){
  if(!HasSave||Switching)return;
  pendingPoint=savedPoint;paused=false;gallery=false;keys.Clear();pages.Clear();Enter(pendingPoint.stage);
 }
 void GoBackForMemory(){
  if(retrace==null||Switching||CompleteBook)return;
  savedPoint=retrace;retrace=null;WritePoint();ResumeGame();
 }
 void LoadPoint(){
  foundAt=lampAt=-10;
  if(pendingPoint==null){
   if(scene==1)retrace=null;
   if(scene==1||Run||Fight)SavePoint();
   return;
  }
  var q=pendingPoint;pendingPoint=null;
  runMask=q.mask;albumMask|=runMask;
  memories=baseMem=Enumerable.Range(0,5).Count(i=>(runMask&(1<<i))!=0);
  hp=q.health;score=baseScore=q.total;coins=baseCoins=q.money;perfect=basePerfect=q.dodges;topCombo=baseCombo=q.streak;
  if(!Run)return;
  saveIndex=Math.Min(saves.Count,q.lamp);help=q.crossings;interlude=q.pauseId;tipIndex=Math.Min(stops.Count,q.clue);
  if(saveIndex>0)safeX=saves[saveIndex-1];
  if(help>0){float end=bridges[help-1]+310;safeX=Math.Max(safeX,end);limitX=end-33;}
  var floor=floors.Find(f=>f.type=="roof"&&f.Covers(safeX));
  safeY=floor!=null?floor.baseY:420;mid=scene==4&&safeX>=3930;
  for(int i=0;i<prizes.Count;i++){
   var p=prizes[i];p.taken=p.kind>=10?(runMask&(1<<(p.kind-10)))!=0:i<q.taken.Length&&q.taken[i]=='1';}
  for(int i=0;i<flock.Count&&i<q.cleared.Length;i++)flock[i].gone=q.cleared[i]=='1';
  for(int i=0;i<spentAlarm.Length&&i<q.alarms.Length;i++)spentAlarm[i]=q.alarms[i]=='1';
  if(saveIndex>0||help>0||q.taken.Contains("1")){
   talk.Clear();next=null;Respawn();Hint("从存档点继续  ·  "+SaveLabel);
  }
 }
}

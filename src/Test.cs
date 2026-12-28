using System;
using System.Windows.Forms;
using System.Linq;
using System.Threading.Tasks;
using System.Drawing;
class Test {
 static void Check(bool ok,string msg){if(!ok)throw new Exception(msg);}
 [STAThread] static void Main(){
 var a=Data.Example(false);Check(a.Gate()==""&&a.I==-71&&a.D==11,"demo profile");
 foreach(var k in Data.keys){string s=a.S(k);Check(s==Data.Parse(k,Data.Cmd(k)+"\r"+s+"\r>"),k);a.v.Remove(k);Check(a.Gate()!="","missing "+k);a.v[k]=s;}
 Check(Data.Parse("be","\r>")==""&&Data.Example(true).Gate()!="","empty code");
 a.v["8"]="0x0caa";Check(a.Gate()!="","overtemp");
 a=Data.Example(false);a.v["10"]="0x0002";Check(a.Gate()!="","charging");
 a=Data.Example(false);a.v["vr"]="03.01.07";Check(a.Gate()!="","unknown version");
 Console.WriteLine("Parser and recovery gate OK");
 Application.EnableVisualStyles();
 foreach(bool ru in new[]{false,true}){
 I18n.Ru=ru;
 using(var f=new Mini()){
 f.Shown+=async(s,e)=>{try{
 var buttons=f.Controls.OfType<Button>();buttons.First(b=>b.Text==I18n.T("Демо 4801","Demo 4801")).PerformClick();await Task.Delay(650);
 var r=buttons.First(b=>b.Text==I18n.T("Имитировать восстановление","Simulate recovery"));Check(r.Enabled,"sim enabled");Check(f.Controls.OfType<Label>().Any(x=>x.Text==I18n.T("Заряд аккумулятора — ","Battery charge — ")+"87 %"),"battery label");Check(f.Controls.OfType<ProgressBar>().Single().Value==87,"battery gauge");
 Check(!f.Controls.OfType<ComboBox>().Last().Enabled,"language disabled in demo");
 r.PerformClick();await Task.Delay(650);Check(!r.Enabled,"recovery no repeat demo");Console.WriteLine((ru?"RU":"EN")+" GUI demo OK");f.Close();
 }catch(Exception ex){Console.Error.WriteLine(ex);Environment.Exit(1);}};
 Application.Run(f);}
 }
 }
}

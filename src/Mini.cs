using System;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Collections.Generic;

static class I18n {
 public static bool Ru = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName=="ru";
 public static string T(string ru, string en){return Ru?ru:en;}
 static string PathName { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"MiniService","language.txt"); } }
 public static void Load(){try{if(File.Exists(PathName))Ru=File.ReadAllText(PathName).Trim()=="ru";}catch{}}
 public static void Save(){try{Directory.CreateDirectory(Path.GetDirectoryName(PathName));File.WriteAllText(PathName,Ru?"ru":"en");}catch{}}
}
class Data {
 public Dictionary<string,string> v=new Dictionary<string,string>();
 public string S(string k){return v.ContainsKey(k)?v[k]:"—";}
 public int N(string k){return Convert.ToInt32(S(k).Substring(2),16);}
 public int I {get{return unchecked((short)N("10"));}}
 public int D {get{return Math.Abs(N("63")-N("62"));}}
 public bool Known {get{return Regex.IsMatch(S("vr"),@"^0?3\.01\.06$")&&Regex.IsMatch(S("vp"),@"^0?3\.01\.05$");}}
 public static string[] keys="vr vp be Ma Po Ba No BT BU 9 63 62 8 10 13 22 54".Split();
 public static string Cmd(string k){return char.IsDigit(k[0])?"ba="+k:char.IsUpper(k[0])?"os "+k+" 4 0 0":k;}
 public static string Parse(string k,string raw){
 string[] t=raw.Split('>','\r','\n').Select(x=>x.Trim()).Where(x=>x!=""&&x!=Cmd(k)).ToArray();
 if(raw.IndexOfAny(new[]{'>','\r','\n'})<0)throw new Exception(I18n.T("Нет полного ответа на ","No complete response to ")+Cmd(k));
 if(t.Length==0&&k=="be"&&raw.IndexOfAny(new[]{'\r','\n'})>=0)return "";
 if(t.Length!=1)throw new Exception(I18n.T("Неоднозначный ответ на ","Ambiguous response to ")+Cmd(k));
 string s=t[0];
 if(k=="be")return Regex.IsMatch(s,"^(0[xX])?4801$")?"4801":s;
 string pattern=char.IsDigit(k[0])?"^0[xX][0-9a-fA-F]{1,4}$":char.IsUpper(k[0])?"^[0-9]{1,2}$":@"^\d+\.\d+\.\d+$";
 if(!Regex.IsMatch(s,pattern))throw new Exception(I18n.T("Не распознан ответ на ","Unrecognized response to ")+Cmd(k));
 return s;
 }
 public string Gate(){
 if(!Known)return I18n.T("Неизвестная версия прошивки","Unsupported firmware version.");
 if(S("be")=="")return I18n.T("Код не получен. Это не подтверждает отсутствие записи.","No error code received. This alone does not verify that the stored record is absent.");
 if(S("be")!="4801"||S("Ba")!="7")return I18n.T("Нет сочетания 4801 и BatteryError 7","The combination of error 4801 and BatteryError state 7 was not found.");
 if(keys.Any(k=>!v.ContainsKey(k)))return I18n.T("Опрос неполный","Incomplete diagnostic data.");
 if(S("Ma")!="4"||S("Po")!="2"||S("No")!="1"||S("BT")!="5"||S("BU")!="1")return I18n.T("Состояние отличается от профиля ожидания без зарядки","State differs from the tested standby profile with charger disconnected.");
 if(N("22")!=192||N("54")!=0||I>=0||I< -500||N("13")<20||N("13")>100||N("8")<2882||N("8")>3081||D>70||Math.Abs(N("9")-N("63")-N("62"))>60||new[]{"63","62"}.Any(k=>N(k)<3500||N(k)>4150))return I18n.T("Показания вне тестового диапазона. Проверьте батарею.","Telemetry outside the test range. Check the battery.");
 return "";
 }
 public static Data Example(bool restored){
 Data a=new Data(); string[] vals=("03.01.06 03.01.05 4801 4 2 7 1 5 1 0x1f41 0x0fa6 0x0f9b 0x0bc1 0xffb9 0x0057 0x00c0 0x0000").Split();
 for(int i=0;i<keys.Length;i++)a.v[keys[i]]=vals[i];
 if(restored){a.v["be"]="";a.v["Ba"]="1";a.v["Ma"]="2";a.v["Po"]="1";a.v["BT"]="3";a.v["BU"]="3";}
 return a;
 }
}
class Mini:Form {
 SerialPort port;
 bool demo,restored,busy,saved; static bool attempt;
 public bool ChangeLanguage {get;private set;}
 ComboBox language=new ComboBox();
 Data a;
 ComboBox ports=new ComboBox();
 Button open,refresh,scan,save,reset,model;
 CheckBox auto=new CheckBox();
 Timer timer=new Timer{Interval=15000};
 Label status,reason,title;
 Label charge;
 void SetCharge(int n){
 bool valid=n>=0&&n<=100;
 charge.Text=I18n.T("Заряд аккумулятора — ","Battery charge — ")+(valid?n+" %":I18n.T("нет данных","no data"));
 level.Value=valid?n:0;level.Visible=valid;
 }
 ProgressBar level=new ProgressBar();
 TextBox log=new TextBox();
 ListView table=new ListView();
 Color navy=Color.FromArgb(20,48,65),teal=Color.FromArgb(0,110,103);
 T Put<T>(Control parent,T c,int x,int y,int w,int h) where T:Control{c.SetBounds(x,y,w,h);parent.Controls.Add(c);return c;}
 Label L(string s,int x,int y,int w,int h,float size,Color col){return Put(this,new Label{Text=s,ForeColor=col,Font=new Font("Segoe UI",size,FontStyle.Bold),TextAlign=ContentAlignment.MiddleLeft},x,y,w,h);}
 Button B(string s,int x,int y,int w,EventHandler fn){var b=Put(this,new Button{Text=s,BackColor=teal,ForeColor=Color.White,FlatStyle=FlatStyle.Flat},x,y,w,36);b.FlatAppearance.BorderSize=0;b.Click+=fn;return b;}
 public Mini(){
 Text="MiniService 1.3 Beta   •   SoundLink Mini I";Font=new Font("Segoe UI",10);BackColor=Color.FromArgb(241,246,248);ForeColor=navy;ClientSize=new Size(856,655);FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
 title=L("MiniService    /    SoundLink Mini I",20,8,525,40,17,navy);
 L(I18n.T("TAP    •    2400 бод    /    8N1","TAP    •    2400 baud    /    8N1"),557,10,207,36,10,teal);
 language.DropDownStyle=ComboBoxStyle.DropDownList;language.Items.AddRange(new object[]{"EN","RU"});language.SelectedIndex=I18n.Ru?1:0;Put(this,language,774,13,62,30);
 language.SelectedIndexChanged+=(sender,e)=>{if(busy||demo||port!=null)return;I18n.Ru=language.SelectedIndex==1;I18n.Save();ChangeLanguage=true;Close();};
 ports.DropDownStyle=ComboBoxStyle.DropDownList;Put(this,ports,20,62,109,32);
 refresh=B(I18n.T("Обновить","Refresh"),136,56,102,(s,e)=>ListPorts());
 open=B(I18n.T("Подключить","Connect"),246,56,133,(s,e)=>Connect(false));
 scan=B(I18n.T("Диагностика","Diagnostics"),387,56,135,async(s,e)=>await Run(false));
 model=B(I18n.T("Демо 4801","Demo 4801"),530,56,126,(s,e)=>Connect(true));
 auto.Text=I18n.T("Автоопрос","Auto scan");auto.AutoSize=false;Put(this,auto,674,56,160,36);
 auto.CheckedChanged+=(s,e)=>{timer.Stop();if(auto.Checked&&!busy)timer.Start();State();};
 timer.Tick+=async(s,e)=>{if(!busy&&auto.Checked)await Run(false);};
 status=L(I18n.T("Выберите сервисный порт или откройте демо","Select the service port or start the demo"),20,94,816,26,10,navy);
 charge=L("",20,120,816,26,10,teal);
 level.Style=ProgressBarStyle.Continuous;Put(this,level,20,148,816,12);SetCharge(-1);
 var tabs=Put(this,new TabControl(),20,167,816,364);
 var page=new TabPage(I18n.T("  Обзор  ","  Overview  "));tabs.TabPages.Add(page);
 table.View=View.Details;table.FullRowSelect=true;table.GridLines=false;table.HeaderStyle=ColumnHeaderStyle.Nonclickable;table.Dock=DockStyle.Fill;table.Font=new Font("Segoe UI",10);table.ForeColor=navy;
 foreach(string t in new[]{I18n.T("Аккумулятор","Battery"),I18n.T("Значение","Reading"),I18n.T("Колонка","Speaker"),I18n.T("Состояние","State")})table.Columns.Add(t,191);
 page.Controls.Add(table);
 foreach(var box in new[]{log,new TextBox()}){
 var tab=new TabPage(box==log?I18n.T("  Журнал UART  ","  UART log  "):I18n.T("  Подключение и помощь  ","  Connection and help  "));tabs.TabPages.Add(tab);box.Multiline=true;box.ReadOnly=true;box.ScrollBars=ScrollBars.Vertical;box.Dock=DockStyle.Fill;box.BackColor=Color.White;box.Font=new Font("Consolas",10);tab.Controls.Add(box);
 if(box!=log)box.Text=I18n.T(HelpText,HelpEn).Replace("\n",Environment.NewLine);
 }
 reason=L("",20,536,816,55,10,Color.SaddleBrown);
 save=B(I18n.T("Сохранить отчёт","Save report"),20,598,184,(s,e)=>SaveReport());
 reset=B(I18n.T("Очистить запись 4801…","Clear stored error 4801…"),473,598,363,async(s,e)=>{if(Confirm())await Run(true);});reset.BackColor=Color.FromArgb(149,65,30);
 B(I18n.T("Помощь","Help"),214,598,110,(s,e)=>tabs.SelectedIndex=2).BackColor=navy;
 B(I18n.T("Поддержать","Support"),334,598,129,(s,e)=>Support()).BackColor=navy;
 FormClosing+=(s,e)=>{if(busy)e.Cancel=true;else Drop();};
 ListPorts();State();
 }
 void ListPorts(){ports.Items.Clear();ports.Items.AddRange(SerialPort.GetPortNames());if(ports.Items.Count>0)ports.SelectedIndex=Math.Max(0,ports.Items.IndexOf("COM11"));}
 void Drop(){timer.Stop();if(port!=null){try{port.Dispose();}catch{}port=null;}demo=false;}
 void Connect(bool sim){
 if(port!=null||demo){auto.Checked=false;Drop();a=null;table.Items.Clear();SetCharge(-1);status.Text=I18n.T("Отключено. Журнал доступен до нового подключения.","Disconnected. Log remains available until the next connection.");State();return;}
 if(!sim&&ports.SelectedIndex<0){status.Text=I18n.T("Нет выбранного COM-порта","No COM port selected.");return;}
 try{
 if(!sim){port=new SerialPort(ports.Text,2400,Parity.None,8,StopBits.One){WriteTimeout=1500,ReadTimeout=1500};port.Open();port.DiscardInBuffer();}
 demo=sim;restored=false;saved=false;log.Clear();Note(sim?I18n.T("ДЕМО • порт отключён","DEMO • COM port closed"):ports.Text+" • 2400 8N1");status.Text=I18n.T("Подключено. Запустите диагностику.","Connected. Start diagnostics.");State();if(sim)scan.PerformClick();
 }catch(Exception ex){Drop();status.Text=ex.Message;State();}
 }
 void Note(string s){log.AppendText(DateTime.Now.ToString("HH:mm:ss.fff")+"  "+s+Environment.NewLine);}
 void State(){
 bool on=demo||port!=null;
 title.Text=demo?I18n.T("ДЕМО    /    Без подключения к колонке","DEMO    /    No hardware connection"):"MiniService    /    SoundLink Mini I";
 language.Enabled=!busy&&!on;ports.Enabled=refresh.Enabled=model.Enabled=!busy&&!on;open.Enabled=!busy;open.Text=on?I18n.T("Отключить","Disconnect"):I18n.T("Подключить","Connect");scan.Enabled=!busy&&on;auto.Enabled=port!=null&&!busy;save.Enabled=!busy&&log.TextLength>0;
 string r=busy?I18n.T("Идёт обмен…","Communicating…"):!on?I18n.T("Подключите только сервисный UART. Закройте другие программы, занявшие порт.","Connect the TAP service UART. Close other apps using the port."):auto.Checked?I18n.T("Следующий опрос через 15 с после завершения. Для восстановления выключите автоопрос.","Next scan 15 seconds after completion. Disable auto scan before recovery."):!demo&&attempt?I18n.T("Команда уже отправлена. Не повторяйте её. Проверьте колонку после перезапуска.","Command already sent. Do not repeat it. Check the speaker after restarting."):a==null?I18n.T("Нужна диагностика","Run diagnostics first."):a.Gate();
 if(r==""&&!saved&&!demo)r=I18n.T("Сначала сохраните отчёт. Требуется независимая проверка батареи.","Save a report first. Independently verify the battery is safe.");
 reset.Enabled=r=="";reset.Text=demo?I18n.T("Имитировать восстановление","Simulate recovery"):I18n.T("Очистить запись 4801…","Clear stored error 4801…");
 reason.Text=r!=""?r:demo?I18n.T("Учебная блокировка. Команды на устройство не отправляются.","Simulated lockout. No commands are sent to hardware."):I18n.T("Профиль совпал. Это не подтверждает исправность аккумулятора.","Profile matches. This does not establish battery health or safety.");
 }
 async Task<string> Ask(string k){
 if(demo||port==null)throw new Exception(I18n.T("Нет порта","No port open."));
 string cmd=Data.Cmd(k);if(port.BytesToRead!=0)throw new Exception(I18n.T("Запоздалый ответ. Переподключите порт.","Late response. Reconnect the port."));
 Note("TX  "+cmd);port.Write(cmd+"\r");await Task.Delay(k=="be 0"?2100:850);
 string raw=port.ReadExisting();Note("RX  "+raw.Replace("\r","<CR>").Replace("\n","<LF>"));
 if(k=="be 0"){if(raw.Trim('>',' ','\r','\n')!="")throw new Exception(I18n.T("Неожиданный ответ после команды","Unexpected response after command."));return "";}
 return Data.Parse(k,raw);
 }
 async Task<Data> ReadAll(bool extra){
 if(demo){await Task.Delay(300);return Data.Example(restored);}
 var d=new Data();
 foreach(string k in Data.keys){
 status.Text=I18n.T("Опрос    ","Reading    ")+(d.v.Count+1)+I18n.T(" из "," of ")+(extra?19:17)+"    •    "+Data.Cmd(k);d.v[k]=await Ask(k);
 if(k=="vp"&&!d.Known)throw new Exception(I18n.T("Другие версии CSR / PIC. См. журнал.","Unsupported CSR / PIC versions. See log."));
 }
 if(extra)foreach(string k in new[]{"16","23"}){
 status.Text=I18n.T("Опрос    ","Reading    ")+(d.v.Count+1)+I18n.T(" из 19    •    "," of 19    •    ")+Data.Cmd(k);try{d.v[k]=await Ask(k);}catch(Exception ex){Note(ex.Message);break;}
 }
 return d;
 }
 async Task Run(bool clear){
 if(busy||(!demo&&port==null)||clear&&!reset.Enabled)return;
 busy=true;timer.Stop();State();if(level.Visible)charge.Text=I18n.T("Заряд аккумулятора — ","Battery charge — ")+level.Value+I18n.T(" %   (предыдущий опрос)"," %   (previous scan)");a=null;saved=false;
 try{
 Note(clear?I18n.T("Повторная проверка","Rechecking"):I18n.T("Опрос","Scan"));Data d=await ReadAll(!clear);
 if(clear){
 if(d.Gate()!="")throw new Exception(I18n.T("Проверка не пройдена. ","Recheck failed. ")+d.Gate());
 if(demo){restored=true;d=Data.Example(true);Note(I18n.T("ИМИТАЦИЯ • запись не выполнялась","SIMULATION • no hardware write performed"));}
 else{
 if(attempt||await Ask("be")!="4801"||await Ask("Ba")!="7")throw new Exception(I18n.T("Состояние изменилось. Запрос отменён.","State changed. Request cancelled."));
 status.Text=I18n.T("Однократный запрос. Сохраните питание.","One-time request. Keep power connected.");attempt=true;await Ask("be 0");
 d=await ReadAll(false);
 }
 }
 a=d;Render();
 status.Text=demo?(restored?I18n.T("Демо завершено. Для повтора отключите демо и откройте заново.","Demo complete. Disconnect and reopen the demo to repeat."):I18n.T("Демо • сохранён код 4801","Demo • stored error 4801")):clear?I18n.T("Запрос отправлен. Сохраните отчёт и проверьте запуск после перезапуска.","Request sent. Save a report and verify startup after restarting."):I18n.T("Опрос завершён   •   ","Scan complete   •   ")+DateTime.Now.ToLongTimeString();
 Note(status.Text);
 }catch(Exception ex){auto.Checked=false;a=null;table.Items.Clear();SetCharge(-1);status.Text=ex.Message;Note(ex.Message);if(attempt&&!demo)Note(I18n.T("Результат неизвестен. Не повторяйте запрос.","Outcome unknown. Do not repeat the request."));}
 finally{busy=false;State();if(auto.Checked)timer.Start();}
 }
 void Render(){
 int soc=a.N("13");table.Items.Clear();SetCharge(soc);
 string bt=a.S("BT"),ma=a.S("Ma"),ba=a.S("Ba"),po=a.S("Po");
 string[] left={I18n.T("Заряд","Charge"),I18n.T("Напряжение","Voltage"),I18n.T("Группа 1","Cell group 1"),I18n.T("Группа 2","Cell group 2"),I18n.T("Разница групп","Group difference"),I18n.T("Температура","Temperature"),I18n.T("Ток","Current"),I18n.T("Статус батареи","Battery status"),I18n.T("Регистр 0x36","Register 0x36"),I18n.T("Ёмкость (SBS)","Capacity (SBS)"),I18n.T("Циклы (SBS)","Cycle count (SBS)")};
 string[] val={soc<=100?soc+" %":"—",Volt("9"),Volt("63"),Volt("62"),a.D+I18n.T(" мВ"," mV"),(a.N("8")/10.0-273.15).ToString("F1")+" °C",a.I.ToString("+0;-0;0")+I18n.T(" мА"," mA"),a.S("22"),a.S("54"),Opt("16"),Opt("23")};
 string[] right={I18n.T("Прошивка CSR","CSR firmware"),I18n.T("Прошивка PIC","PIC firmware"),I18n.T("Ошибка CSR","CSR error"),I18n.T("Основной режим","Main state"),I18n.T("Питание","Power state"),"BatteryError",I18n.T("Связь NoComms","NoComms state"),"Bluetooth",I18n.T("Индикация BT","BT indication"),I18n.T("Направление тока","Current direction"),I18n.T("Режим программы","App mode")};
 string[] rv={a.S("vr"),a.S("vp"),a.S("be")==""?I18n.T("Код не получен","No code received"):a.S("be"),ma+(ma=="2"?I18n.T(" • включена"," • on"):ma=="4"?I18n.T(" • ожидание"," • standby"):""),po+(po=="3"||po=="4"?I18n.T(" • внешнее*"," • external*"):po=="1"||po=="2"?I18n.T(" • батарея*"," • battery*"):""),ba+(ba=="7"?I18n.T(" • блокировка"," • lockout"):ba=="1"?I18n.T(" • допуск"," • allowed"):""),a.S("No"),bt+(bt=="3"?I18n.T(" • подключено"," • connected"):bt=="2"?I18n.T(" • соединение"," • connecting"):bt=="5"?I18n.T(" • ожидание"," • standby"):""),a.S("BU"),a.I>0?I18n.T("Заряд","Charge"):a.I<0?I18n.T("Разряд","Discharge"):I18n.T("Нет тока","Zero current"),demo?I18n.T("ДЕМО","DEMO"):port.PortName};
 for(int i=0;i<left.Length;i++){
 var row=new ListViewItem(new[]{left[i],val[i],right[i],rv[i]});row.UseItemStyleForSubItems=false;
 row.SubItems[1].ForeColor=i==4&&a.D>70?Color.Firebrick:teal;row.SubItems[3].ForeColor=i==2&&rv[i]=="4801"?Color.Firebrick:navy;table.Items.Add(row);}
 }
 string Volt(string k){return (a.N(k)/1000.0).ToString("F3")+I18n.T(" В"," V");}
 string Opt(string k){return !a.v.ContainsKey(k)||a.N(k)==65535?"—":a.N(k).ToString();}
 void SaveReport(){
 using(var f=new SaveFileDialog{Filter=I18n.T("Текст|*.txt","Text|*.txt"),FileName=(demo?"DEMO_":"")+"MiniService_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+".txt"}){
 timer.Stop();try{if(f.ShowDialog()!=DialogResult.OK)return;
 var b=new StringBuilder("MiniService 1.3 Beta   "+DateTime.Now+Environment.NewLine);
 foreach(ListViewItem r in table.Items)b.AppendLine(string.Join("    ",r.SubItems.Cast<ListViewItem.ListViewSubItem>().Select(t=>t.Text)));
 b.AppendLine(reason.Text).AppendLine(log.Text);File.WriteAllText(f.FileName,b.ToString(),Encoding.UTF8);saved=true;State();
 }catch(Exception ex){MessageBox.Show(ex.Message);}finally{if(auto.Checked)timer.Start();}}
 }
 bool Confirm(){
 if(demo)return true;
 using(var f=new Form{Text=I18n.T("Однократный запрос be 0","One-time request be 0"),ClientSize=new Size(535,236),Font=Font,StartPosition=FormStartPosition.CenterParent,MaximizeBox=false,MinimizeBox=false,FormBorderStyle=FormBorderStyle.FixedDialog}){
 Put(f,new Label{Text=I18n.T("Команда изменяет память CSR. Причина отказа устранена? При нагреве, повреждении или повторной ошибке остановитесь. Для подтверждения введите 4801.","This command changes CSR memory. Has the cause been resolved? Stop if the battery is hot, damaged or a fault recurs. Enter 4801 to confirm.")},16,15,500,78);
 var ok=Put(f,new CheckBox{Text=I18n.T("Батарея проверена и исправна, зарядное устройство отключено","Battery independently verified to be safe, charger disconnected")},16,92,505,45);
 var code=Put(f,new TextBox(),16,158,104,32);
 var yes=Put(f,new Button{Text=I18n.T("Очистить 4801","Clear 4801"),Enabled=false,DialogResult=DialogResult.OK},143,155,190,38);
 var no=Put(f,new Button{Text=I18n.T("Отмена","Cancel"),DialogResult=DialogResult.Cancel},350,155,157,38);
 EventHandler changed=(s,e)=>yes.Enabled=ok.Checked&&code.Text=="4801";ok.CheckedChanged+=changed;code.TextChanged+=changed;f.CancelButton=no;
 return f.ShowDialog(this)==DialogResult.OK&&yes.Enabled;}
 }
 void Support(){
  string message=I18n.T("MiniService бесплатна. Помочь проекту можно отзывом, журналом диагностики или добровольным пожертвованием, если опубликована ссылка. Открыть страницу поддержки на GitHub?", "MiniService is free. Support the project with feedback, diagnostic logs or an optional donation if a payment link is published. Open the support page on GitHub?");
  if(MessageBox.Show(this,message,I18n.T("Поддержать проект","Support the project"),MessageBoxButtons.YesNo,MessageBoxIcon.Information)==DialogResult.Yes)
  try{System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://github.com/0976559136/Bose-SoundLink-Mini-Recovery/blob/main/SUPPORT.md"){UseShellExecute=true});}
  catch(Exception ex){MessageBox.Show(ex.Message);}
 }
 const string HelpEn=@"Independent tool • SoundLink Mini I with Mute button
Supported firmware: CSR 03.01.06 / PIC 03.01.05.

1. Close any terminal using the port. Connect a compatible UART adapter to verified TAP contacts with matching logic levels. TX to RX, RX to TX, common ground. Do not connect adapter VCC or use direct RS-232. Micro-USB is not used.
2. Select COM, then Connect and Diagnostics. A scan takes about 16 seconds. Auto scan repeats 15 seconds after completion. The UART log records commands and raw responses.
3. Positive current indicates charging. Capacity is reported in the SBS units without conversion. Cycle count and capacity depend on the BMS. Asterisks indicate inferred states. Group difference color uses a 70 mV display threshold and does not establish battery safety.
4. Do not reset a working speaker. Demo is available with the port closed. After correcting the original fault and independently verifying battery health, disconnect charging power, disable auto scan, run diagnostics and save a report. Clearing 4801 is enabled only for the narrow test profile. If communication fails, outcome is unknown. Do not repeat the command.
5. Save a new report. After a normal restart check diagnostics, Power, Bluetooth and audio. If the fault recurs, investigate the hardware. The tool does not modify firmware or BMS settings.
6. Language can be changed when disconnected. Save the log before switching. Support opens the public project page only with confirmation.";
 const string HelpText=@"Независимая утилита • SoundLink Mini I с кнопкой Mute
Поддерживаемый профиль CSR 03.01.06 / PIC 03.01.05.

1. Закройте терминалы, занявшие порт. Подключите совместимый адаптер UART к проверенным контактам TAP с согласованными уровнями. TX к RX, RX к TX, общая земля. Не подавайте VCC от адаптера. Не применяйте прямой RS-232. Разъём micro-USB здесь не используется.
2. Выберите COM, нажмите «Подключить» и «Диагностика». Цикл около 16 с. Автоопрос повторяется через 15 с после окончания. Вкладка журнала показывает переданные команды и ответы без ручной записи.
3. Ток со знаком плюс означает заряд. Ёмкость показана в единицах SBS без пересчёта. Циклы и ёмкость зависят от BMS. Звёздочка отмечает предположение по наблюдениям. Цвет разницы групп отражает порог 70 мВ в программе, исправность он не гарантирует.
4. Работающую колонку не сбрасывайте. Демо доступно при закрытом порте. После устранения причины отказа и независимой проверки батареи отключите зарядку, выключите автоопрос, выполните опрос и сохраните отчёт. Только при совпадении узкого профиля доступна очистка 4801. Если связь оборвалась, результат неизвестен. Не повторяйте команду.
5. Сохраните новый отчёт. После штатного перезапуска проверьте показания, короткое нажатие Power, Bluetooth и звук. Если ошибка вернулась, нужна диагностика неисправности. Утилита не меняет прошивку и настройки BMS.
6. Язык можно менять после отключения. Сохраните журнал перед переключением. Кнопка поддержки открывает страницу проекта после подтверждения.";
 [STAThread] static void Main(){I18n.Load();Application.EnableVisualStyles();bool again;do {using(var f=new Mini()){Application.Run(f);again=f.ChangeLanguage;}}while(again);}
}

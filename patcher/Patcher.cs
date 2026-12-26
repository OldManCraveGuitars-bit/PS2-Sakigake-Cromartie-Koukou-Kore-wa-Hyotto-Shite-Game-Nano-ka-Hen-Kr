using System;
using System.IO;
using System.Reflection;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Text;
using System.Security.Cryptography;
using System.Threading.Tasks;
[assembly: AssemblyTitle("돌격!! 크로마티 고교 한글 패처")]
[assembly: AssemblyCompany("기타 깎는 노인")]
[assembly: AssemblyProduct("Cromartie Kr Patcher")]
[assembly: AssemblyFileVersion("1.1.0.0")]
[assembly: AssemblyVersion("1.1.0.0")]

static class Patch {
    const string Original="1cb502aa62faa0572cd77d4626544fdce1a1fffeafe0b144ee3c4a3d1aae812e";
    const string IsoHash="b38b81845da843b667099fd79d2754fc282f8dbda9f67739f3e1d73b8cb912ec";
    const string BinHash="d87fa99a35b8681bfad7d0aa4c03c9e02b5596977edf28b56d79735efbb85abe";
    const string IsoDelta="ef6b9f4a52edebcf880465e6c833ea90023226fd26d085f803dcc2af9b08d481";
    const string BinDelta="ff456fd66eab24616bcc29b5aeddff3ab21bd6e7c30f95d64d1c1d8b18c76eb5";
    const string Decoder="2081fb24a7b8a89d068b58e7d9353647d5fc1512a68bb6a37f71fc60ca84d943";
    const string Cue="62ca0f25d72bab876b5158371b5663755c3736605077466130d8b655098f605e";
    public const string IsoName="SLPM_624.17.Cromartie_KR.iso", BinName="Cromartie-KR.bin", CueName="Cromartie-KR.cue";
    public static Stream Resource(string key) {
        var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream(key);
        if(stream==null) throw new InvalidDataException("패처에 필요한 자료가 없습니다. 다시 다운로드해 주세요.");
        return stream;
    }
    static string Hash(Stream source) {
        using(var sha=SHA256.Create())
            return BitConverter.ToString(sha.ComputeHash(source)).Replace("-","").ToLowerInvariant();
    }
    static void Check(string file,string digest) {
        using(var stream=File.OpenRead(file))
            if(Hash(stream)!=digest) throw new InvalidDataException("SHA-256 검사 실패 · "+Path.GetFileName(file));
    }
    static void Extract(string key,string file,string digest) {
        using(var stream=Resource(key))
        using(var output=new FileStream(file,FileMode.CreateNew,FileAccess.Write)) stream.CopyTo(output);
        Check(file,digest);
    }
    public static string Apply(string input,string folder,bool bin,Action<int,string> notify) {
        if(String.IsNullOrWhiteSpace(input)||!File.Exists(input)) throw new IOException("일본판 원본 BIN 파일을 선택하세요.");
        if(!Directory.Exists(folder)) throw new IOException("저장할 폴더를 선택하세요.");
        folder=Path.GetFullPath(folder);
        var output=Path.Combine(folder,bin?BinName:IsoName);
        var cue=Path.Combine(folder,CueName);
        if(File.Exists(output)||(bin&&File.Exists(cue)))
            throw new IOException("같은 이름의 파일이 있습니다. 다른 저장 폴더를 선택하세요.");
        var temp=Path.Combine(folder,".cromartie-"+Guid.NewGuid().ToString("N"));
        string src=Path.Combine(temp,"source.bin"), exe=Path.Combine(temp,"xdelta3.exe"),
               delta=Path.Combine(temp,"patch.vcdiff"), result=Path.Combine(temp,"output.dat"),
               index=Path.Combine(temp,"index.cue");
        Directory.CreateDirectory(temp);
        try {
            notify(10,"일본판 원본의 SHA-256을 확인하고 있습니다.");
            using(var original=File.OpenRead(input)) {
                if(original.Length!=175191072) throw new InvalidDataException("원본 크기가 다릅니다. 일본판 SLPM-62417의 BIN 파일(175,191,072바이트)을 선택하세요.");
                string digest=Hash(original);
                if(digest!=Original) throw new InvalidDataException("원본 SHA-256이 다릅니다. 수정하지 않은 일본판 BIN을 사용하세요.\r\n확인된 값\r\n"+digest);
                original.Position=0;
                notify(27,"원본을 유지하고 작업용 사본을 만들고 있습니다.");
                using(var copy=new FileStream(src,FileMode.CreateNew,FileAccess.Write)) original.CopyTo(copy);
            }
            Extract("xdelta3",exe,Decoder);
            Extract(bin?"bin.patch":"iso.patch",delta,bin?BinDelta:IsoDelta);
            if(bin) Extract("cue",index,Cue);
            notify(48,"한글 패치를 적용하고 있습니다.");
            var info=new ProcessStartInfo(exe,"-d -D -R -s source.bin patch.vcdiff output.dat");
            info.UseShellExecute=false;
            info.CreateNoWindow=true;
            info.WorkingDirectory=temp;
            info.EnvironmentVariables.Remove("XDELTA");
            using(var proc=Process.Start(info)) {
                proc.WaitForExit();
                if(proc.ExitCode!=0) throw new IOException("패치 적용에 실패했습니다. 저장 공간과 폴더 쓰기 권한을 확인하세요.");
            }
            notify(85,"완성된 파일의 SHA-256을 확인하고 있습니다.");
            Check(result,bin?BinHash:IsoHash);
            if(bin) File.Move(index,cue);
            try { File.Move(result,output); }
            catch {
                if(bin && File.Exists(cue)) { Check(cue,Cue); File.Delete(cue); }
                throw;
            }
            notify(100,"완료  ·  SHA-256 일치");
            return output;
        } finally {
            foreach(string p in new[]{src,exe,delta,result,index})
                try { File.Delete(p); } catch(IOException) {} catch(UnauthorizedAccessException) {}
            try { Directory.Delete(temp); } catch(IOException) {} catch(UnauthorizedAccessException) {}
        }
    }
}

class Window : Form {
    TextBox input=new TextBox(), folder=new TextBox();
    RadioButton iso=new RadioButton(), bin=new RadioButton();
    Button apply=new Button();
    Label status=new Label();
    ProgressBar bar=new ProgressBar();
    Panel fields=new Panel();
    bool working;
    static Color Navy=Color.FromArgb(20,29,50);
    static Color Red=Color.FromArgb(186,32,40);
    static Font Face(float size,bool bold=false) {return new Font("Malgun Gothic",size,bold?FontStyle.Bold:FontStyle.Regular);}
    static T Add<T>(Control parent,T c,string label,int x,int y,int w,int h) where T:Control {
        c.Text=label; c.SetBounds(x,y,w,h);parent.Controls.Add(c);return c;
    }
    static void Style(Button b,Color color) {
        b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;
        b.BackColor=color;b.ForeColor=Color.White;b.Cursor=Cursors.Hand;
    }
    void Choose(string name) {
        input.Text=name;
        if(folder.Text.Length==0) folder.Text=Path.GetDirectoryName(name);
    }
    void UpdateHint() {
        bar.Value=0;
        status.Text=bin.Checked ? "Cromartie-KR.bin  +  Cromartie-KR.cue" : Patch.IsoName;
    }
    public Window() {
        Font=Face(10); Text="돌격!! 크로마티 고교  |  한글 패처 v1.1";
        ClientSize=new Size(700,480); BackColor=Color.White;ForeColor=Navy;
        FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
        var top=Add(this,new Panel(),"",0,0,700,126);top.BackColor=Navy;
        var picture=Add(top,new PictureBox(),"",0,0,168,126);
        picture.SizeMode=PictureBoxSizeMode.Zoom;
        using(var stream=Patch.Resource("title")) using(var im=Image.FromStream(stream)) picture.Image=new Bitmap(im);
        var caption=Add(top,new Label(),"PlayStation 2    /    SLPM-62417    /    JAPAN",194,17,405,24);
        caption.ForeColor=Color.FromArgb(179,199,232);caption.Font=Face(9,true);
        var title=Add(top,new Label(),"돌격!! 크로마티 고교",191,39,475,44);
        title.Font=Face(21,true);title.ForeColor=Color.White;
        var by=Add(top,new Label(),"한국어 패치  v1.1     ·     기타 깎는 노인",194,89,488,25);
        by.ForeColor=Color.White;
        Add(this,fields,"",0,126,700,235);
        Add(fields,new Label(),"일본판 원본 BIN",25,17,245,23).Font=Face(10,true);
        Add(fields,input,"",27,44,537,31);
        var pick=Add(fields,new Button(),"파일 선택",574,42,99,31);Style(pick,Navy);
        pick.Click+=delegate {
            using(var file=new OpenFileDialog { Filter="PlayStation 2 원본 (*.bin)|*.bin",Title="일본판 원본 BIN" })
                if(file.ShowDialog(this)==DialogResult.OK) Choose(file.FileName);
        };
        Add(fields,new Label(),"저장 폴더",25,84,220,23).Font=Face(10,true);
        Add(fields,folder,"",27,111,537,31);
        var browse=Add(fields,new Button(),"폴더 선택",574,109,99,31);Style(browse,Navy);
        browse.Click+=delegate {
            using(var dir=new FolderBrowserDialog { Description="결과 파일을 저장할 폴더",SelectedPath=folder.Text })
                if(dir.ShowDialog(this)==DialogResult.OK) folder.Text=dir.SelectedPath;
        };
        Add(fields,iso,"ISO   ·   OPL / PCSX2",27,151,230,27);
        Add(fields,bin,"BIN + CUE   ·   원본 CD 형식",265,151,300,27);
        var desc=Add(fields,new Label(),"원본과 기존 파일은 유지됩니다.  저장 폴더에 400 MB 이상의 여유 공간이 필요합니다.",25,189,655,28);
        desc.ForeColor=Color.DimGray;desc.Font=Face(9);
        Add(this,status,"",25,357,650,25);status.Font=Face(10,true);
        Add(this,bar,"",27,387,646,8);
        var lic=Add(this,new LinkLabel(),"도구 및 글꼴 라이선스",25,425,222,27);
        lic.LinkColor=Navy;lic.LinkClicked+=delegate {
            using(var form=new Form {Text="라이선스",StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(640,430)})
            using(var reader=new StreamReader(Patch.Resource("licenses"))) {
                form.Controls.Add(new TextBox {Multiline=true,ReadOnly=true,Dock=DockStyle.Fill,ScrollBars=ScrollBars.Vertical,Font=Face(10),Text=reader.ReadToEnd().Replace("\r","").Replace("\n","\r\n")});
                form.ShowDialog(this);
            }
        };
        Add(this,apply,"한글 패치 적용",444,412,229,46);Style(apply,Red);apply.Font=Face(12,true);
        apply.Click+=Run;iso.CheckedChanged+=delegate{UpdateHint();};bin.CheckedChanged+=delegate{UpdateHint();};
        iso.Checked=true;
        input.TextChanged+=delegate{UpdateHint();};folder.TextChanged+=delegate{UpdateHint();};
        FormClosing+=delegate(object s,FormClosingEventArgs e){if(working&&e.CloseReason==CloseReason.UserClosing)e.Cancel=true;};
        AllowDrop=true;
        DragEnter+=delegate(object s,DragEventArgs e){if(!working && e.Data.GetDataPresent(DataFormats.FileDrop))e.Effect=DragDropEffects.Copy;};
        DragDrop+=delegate(object s,DragEventArgs e){if(!working)Choose(((string[])e.Data.GetData(DataFormats.FileDrop))[0]);};
        AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;
    }
    async void Run(object sender,EventArgs e) {
        if(working)return;
        working=true;fields.Enabled=apply.Enabled=false;
        string name=input.Text.Trim().Trim('"'),dir=folder.Text.Trim().Trim('"');bool raw=bin.Checked;
        try {
            string path=await Task.Run(()=>Patch.Apply(name,dir,raw,(step,msg)=>{
                Invoke((Action)(()=>{bar.Value=step;status.Text=msg;}));
            }));
            MessageBox.Show(this,path+(raw?"\r\n"+Path.Combine(dir,Patch.CueName):"")+"\r\n\r\n새로 부팅해 주세요. 이전 저장 상태는 사용하지 마세요.","한글 패치 완료",MessageBoxButtons.OK,MessageBoxIcon.Information);
        } catch(Exception ex) {
            bar.Value=0;status.Text="패치를 완료하지 못했습니다.";
            MessageBox.Show(this,ex.Message,"패치 확인",MessageBoxButtons.OK,MessageBoxIcon.Warning);
        } finally {working=false;fields.Enabled=apply.Enabled=true;}
    }
    [STAThread] static int Main(string[] args) {
        Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
        if(args.Length==0) {Application.Run(new Window());return 0;}
        if(args.Length==2 && args[0]=="--preview") {
            using(var form=new Window()) {
                form.StartPosition=FormStartPosition.Manual;form.Location=new Point(-12000,-12000);
                form.ShowInTaskbar=false;form.Show();form.PerformLayout();Application.DoEvents();
                using(var bmp=new Bitmap(form.Width,form.Height)) {
                    form.DrawToBitmap(bmp,new Rectangle(Point.Empty,form.Size));
                    using(var file=new FileStream(args[1],FileMode.CreateNew)) bmp.Save(file,System.Drawing.Imaging.ImageFormat.Png);
                }
            }
            return 0;
        }
        if(args.Length!=3 || (args[0]!="--iso" && args[0]!="--bin")) return 2;
        try {Patch.Apply(args[1],args[2],args[0]=="--bin",delegate{});return 0;}
        catch(Exception){return 1;}
    }
}


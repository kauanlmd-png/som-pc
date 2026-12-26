// SomPC: dois botoes de som para usar junto com o RustDesk.
// Notebook: um botao cala os programas dele, o outro cala o som que vem do PC (RustDesk). PC: cala so as caixas, o som segue pelo RustDesk.
// Compilar: C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /out:SomPC.exe SomPC.cs
using System; using System.Collections.Generic; using System.Diagnostics; using System.Drawing; using System.IO;
using System.Runtime.InteropServices; using System.Threading; using System.Windows.Forms;

[Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IDispositivo { [PreserveSig] int Activate(ref Guid id, int ctx, IntPtr p, [MarshalAs(UnmanagedType.IUnknown)] out object o); }
[Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IEnumerador { int a(); [PreserveSig] int GetDefault(int fluxo, int papel, out IDispositivo d); }
[ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")] class Enumerador {}
[Guid("5CDF2C82-841E-4546-9722-0CF74078229A"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IVolumeGeral { int a(); int b(); int c(); int d(); int e(); int f(); int g(); int h(); int i(); int j(); int k();
  [PreserveSig] int SetMute([MarshalAs(UnmanagedType.Bool)] bool m, IntPtr g); [PreserveSig] int GetMute([MarshalAs(UnmanagedType.Bool)] out bool m); }
[Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IGerente { int a(); int b(); [PreserveSig] int GetEnum(out ISessoes e); }
[Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface ISessoes { [PreserveSig] int Count(out int n); [PreserveSig] int Get(int i, [MarshalAs(UnmanagedType.IUnknown)] out object s); }
[Guid("bfb7ff88-7239-4fc9-8fa2-07c950be9c6d"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface ISessao { int a(); int b(); int c(); int d(); int e(); int f(); int g(); int h(); int i();
  [PreserveSig] int GetId([MarshalAs(UnmanagedType.LPWStr)] out string s); int k(); [PreserveSig] int GetPid(out int p); }
[Guid("87CE5498-68D6-44E5-9215-6DA47EF883D8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IVolumeSessao { int a(); int b(); [PreserveSig] int SetMute([MarshalAs(UnmanagedType.Bool)] bool m, IntPtr g); [PreserveSig] int GetMute([MarshalAs(UnmanagedType.Bool)] out bool m); }
[Guid("1CB9AD4C-DBFA-4c32-B178-C2F568A703B2"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface ICliente { [PreserveSig] int Init(int modo, int flags, long dur, long per, IntPtr fmt, IntPtr g); int b(); int c(); int d(); int e();
  [PreserveSig] int Mix(out IntPtr f); int g(); [PreserveSig] int Start(); [PreserveSig] int Stop(); int j(); int k(); [PreserveSig] int Service(ref Guid id, [MarshalAs(UnmanagedType.IUnknown)] out object o); }
[Guid("C8ADBD64-E71E-48a0-A4DE-185C395CD317"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface ICaptura { [PreserveSig] int Get(out IntPtr d, out uint n, out uint fl, out ulong a, out ulong b); [PreserveSig] int Release(uint n); [PreserveSig] int Next(out uint n); }

public static class Som {
  static object Ativar(Type t) {
    IDispositivo d; Marshal.ThrowExceptionForHR(((IEnumerador)(new Enumerador())).GetDefault(0, 1, out d));
    Guid g = t.GUID; object o; Marshal.ThrowExceptionForHR(d.Activate(ref g, 23, IntPtr.Zero, out o)); return o;
  }
  public static bool GeralMudo() { bool m; ((IVolumeGeral)Ativar(typeof(IVolumeGeral))).GetMute(out m); return m; }
  public static void MudarGeral(bool m) { Marshal.ThrowExceptionForHR(((IVolumeGeral)Ativar(typeof(IVolumeGeral))).SetMute(m, IntPtr.Zero)); }

  // calar=true: cala so o RustDesk (rust=true) ou todo o resto (rust=false) e anota em 'calados'. calar=false: devolve o som so do que foi calado aqui.
  public static bool Programas(bool rust, bool calar, HashSet<string> calados) {
    bool mudou = false; ISessoes e; int n;
    Marshal.ThrowExceptionForHR(((IGerente)Ativar(typeof(IGerente))).GetEnum(out e)); e.Count(out n);
    var devolvidos = new List<string>();
    for (int i = 0; i < n; i++) {
      object s; if (e.Get(i, out s) != 0) continue;
      string id; int pid; bool mudo; ((ISessao)s).GetId(out id); ((ISessao)s).GetPid(out pid);
      var v = (IVolumeSessao)s; v.GetMute(out mudo);
      if (calar) {
        string nome = ""; try { nome = Process.GetProcessById(pid).ProcessName; } catch {}
        if (nome.StartsWith("rustdesk", StringComparison.OrdinalIgnoreCase) != rust || mudo) continue;
        if (v.SetMute(true, IntPtr.Zero) == 0 && calados.Add(id)) mudou = true;
      } else if (calados.Contains(id)) { v.SetMute(false, IntPtr.Zero); devolvidos.Add(id); }
    }
    foreach (var id in devolvidos) if (calados.Remove(id)) mudou = true;
    return mudou;
  }

  // Teste: situacao do som de cada programa
  public static string Listar() {
    ISessoes e; int n; string r = "";
    Marshal.ThrowExceptionForHR(((IGerente)Ativar(typeof(IGerente))).GetEnum(out e)); e.Count(out n);
    for (int i = 0; i < n; i++) { object s; if (e.Get(i, out s) != 0) continue; int pid; bool m; ((ISessao)s).GetPid(out pid); ((IVolumeSessao)s).GetMute(out m);
      string nome = "?"; try { nome = Process.GetProcessById(pid).ProcessName; } catch {} r += nome + "=" + (m ? "mudo" : "som") + " "; }
    return r;
  }

  // Teste: maior volume captado na saida, do mesmo jeito que programas de acesso remoto captam
  public static string Pico(string wav, int ms) {
    var c = (ICliente)Ativar(typeof(ICliente)); IntPtr f; c.Mix(out f); int ch = Marshal.ReadInt16(f, 2), bits = Marshal.ReadInt16(f, 14);
    Marshal.ThrowExceptionForHR(c.Init(0, 0x20000, 10000000, 0, f, IntPtr.Zero));
    Guid g = typeof(ICaptura).GUID; object o; Marshal.ThrowExceptionForHR(c.Service(ref g, out o)); var cap = (ICaptura)o; c.Start();
    if (!string.IsNullOrEmpty(wav)) new System.Media.SoundPlayer(wav).Play();
    float pk = 0; var t = DateTime.Now;
    while ((DateTime.Now - t).TotalMilliseconds < ms) {
      uint n; cap.Next(out n);
      while (n > 0) { IntPtr d; uint k, fl; ulong a, b; cap.Get(out d, out k, out fl, out a, out b);
        if ((fl & 2) == 0 && bits == 32) { var x = new float[k * ch]; Marshal.Copy(d, x, 0, x.Length); foreach (var y in x) pk = Math.Max(pk, Math.Abs(y)); }
        cap.Release(k); cap.Next(out n); }
      Thread.Sleep(10);
    }
    c.Stop(); return pk.ToString("0.0000") + " (" + bits + " bits)";
  }
}

public class Janela : Form {
  const string NomeDoPC = "DESKTOP-QF0KJAI";
  readonly CheckBox note = new CheckBox(), pc = new CheckBox();
  readonly HashSet<string> calados = new HashSet<string>(), caladosRust = new HashSet<string>();
  readonly System.Windows.Forms.Timer relogio = new System.Windows.Forms.Timer();
  readonly string pasta = AppDomain.CurrentDomain.BaseDirectory;
  readonly bool noPC;
  bool eu;
  public Janela(bool notebook) {
    noPC = !notebook && Environment.MachineName == NomeDoPC;
    Text = noPC ? "Som - PC" : "Som - Notebook"; ClientSize = new Size(330, 172); FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false;
    BackColor = Color.FromArgb(31, 31, 35); Font = new Font("Segoe UI", 10.5f); StartPosition = FormStartPosition.CenterScreen;
    Botao(note, 14); Botao(pc, 92); note.Enabled = !noPC;
    Ler("calados.txt", calados); Ler("calados-rustdesk.txt", caladosRust);
    note.CheckedChanged += delegate { Passo(); Textos(); };
    pc.CheckedChanged += delegate { if (noPC) Tentar(Caixas); else Passo(); Textos(); };
    relogio.Interval = 1000; relogio.Tick += delegate { Passo(); }; relogio.Start(); Textos();
    FormClosing += delegate { relogio.Stop(); note.Checked = false; pc.Checked = false; };
  }
  void Botao(CheckBox b, int y) { b.Appearance = Appearance.Button; b.FlatStyle = FlatStyle.Flat; b.TextAlign = ContentAlignment.MiddleCenter; b.SetBounds(14, y, 302, 66); b.ForeColor = Color.White; Controls.Add(b); }
  void Textos() {
    note.Text = noPC ? "Silenciar Notebook\n(use a janela do notebook)" : note.Checked ? "Notebook SILENCIADO\n(clique para voltar o som)" : "Silenciar Notebook\n(o som do PC continua)";
    pc.Text = pc.Checked ? "PC SILENCIADO\n(clique para voltar o som)" : noPC ? "Silenciar PC\n(só as caixas daqui)" : "Silenciar PC\n(só o som dele aqui no notebook)";
    foreach (var b in new[] { note, pc }) { b.BackColor = b.Checked ? Color.FromArgb(160, 45, 45) : Color.FromArgb(55, 55, 62); b.FlatAppearance.CheckedBackColor = b.BackColor; }
  }
  void Caixas() { if (pc.Checked) { eu = !Som.GeralMudo(); Som.MudarGeral(true); } else if (eu) { Som.MudarGeral(false); eu = false; } }
  void Passo() { Aplicar(false, note.Checked, calados, "calados.txt"); Aplicar(true, !noPC && pc.Checked, caladosRust, "calados-rustdesk.txt"); }
  void Aplicar(bool rust, bool calar, HashSet<string> lista, string nome) { if (calar || lista.Count > 0) Tentar(delegate { if (Som.Programas(rust, calar, lista)) File.WriteAllLines(Path.Combine(pasta, nome), lista); }); }
  void Ler(string nome, HashSet<string> lista) { Tentar(delegate { string f = Path.Combine(pasta, nome); if (File.Exists(f)) lista.UnionWith(File.ReadAllLines(f)); }); }
  void Tentar(Action a) { try { a(); } catch {} }
  [STAThread] static void Main(string[] args) { Application.EnableVisualStyles(); Application.Run(new Janela(Array.IndexOf(args, "--notebook") >= 0)); }
}

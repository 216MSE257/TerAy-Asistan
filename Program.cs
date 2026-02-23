using System;
using System.Drawing;
using System.Windows.Forms;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using System.Diagnostics;
using Microsoft.Win32;
using System.Threading.Tasks;

class Program
{
    static NotifyIcon trayIcon = new NotifyIcon();
    static SpeechSynthesizer teray = new SpeechSynthesizer();
    static bool sessizMod = false;
    static string asistanAdi = "TerAy";
    static Random rnd = new Random();

    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        BaslangicaEkle();

        // --- SES AYARLARI ---
        teray.Volume = 100;
        teray.Rate = 1; // 1: Hafif enerjik, 0: Normal, -1: Ağırbaşlı

        // --- TRAY (TEPSİ) MENÜSÜ ---
        ContextMenuStrip menu = new ContextMenuStrip();
        menu.Items.Add("Sessiz Modu Değiştir", null, (s, e) => { sessizMod = !sessizMod; });
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Sistemi Kapat", null, (s, e) => {
            trayIcon.Visible = false;
            Application.Exit();
        });

        // --- İKON AYARI ---
        try {
            trayIcon.Icon = new Icon("teray_icon.ico");
        } catch {
            trayIcon.Icon = SystemIcons.Shield; 
        }

        trayIcon.ContextMenuStrip = menu;
        trayIcon.Text = "TerAy Asistan Dinliyor...";
        trayIcon.Visible = true;

        BaslatTerAy();

        CevapVer("Sistem yüklendi. TerAy emirlerinizi bekliyor.");
        Application.Run();
    }

    // Hem sesli hem görsel yanıt veren akıllı metod
    static void CevapVer(string mesaj)
    {
        if (sessizMod)
        {
            trayIcon.ShowBalloonTip(3000, asistanAdi, mesaj, ToolTipIcon.Info);
        }
        else
        {
            teray.SpeakAsync(mesaj);
            trayIcon.ShowBalloonTip(2000, asistanAdi, mesaj, ToolTipIcon.None);
        }
    }

    // Rastgele seçim yapan yardımcı fonksiyon
    static string RastgeleSec(string[] secenekler)
    {
        return secenekler[rnd.Next(secenekler.Length)];
    }

    static void BaslatTerAy()
    {
        try
        {
            SpeechRecognitionEngine recognizer = new SpeechRecognitionEngine();
            
            Choices commands = new Choices();
            commands.Add(new string[] { 
                "teray", "selam", "nasılsın", "saat kaç", 
                "sessiz ol", "konuşabilirsin", "not defterini aç", 
                "ekranı kilitle", "masaüstünü göster", "görev yöneticisi", 
                "ayarları aç", "ekran görüntüsü", "denetim masası", "çıkış" 
            });

            GrammarBuilder gb = new GrammarBuilder();
            gb.Append(commands);
            Grammar grammar = new Grammar(gb);

            recognizer.LoadGrammar(grammar);
            recognizer.SetInputToDefaultAudioDevice();
            
            recognizer.SpeechRecognized += (s, e) =>
            {
                string komut = e.Result.Text.ToLower();

                switch (komut)
                {
                    case "teray":
                    case "selam":
                        CevapVer(RastgeleSec(new[] { "Efendim?", "Sizi duyuyorum.", "Buyurun, buradayım.", "Merhaba!" }));
                        break;
                    case "nasılsın":
                        CevapVer(RastgeleSec(new[] { "Sistemlerim harika çalışıyor.", "Sizinle olduğum için iyiyim.", "Göreve hazırım." }));
                        break;
                    case "sessiz ol":
                        sessizMod = true;
                        CevapVer("Anlaşıldı, gizli moda geçiyorum.");
                        break;
                    case "konuşabilirsin":
                        sessizMod = false;
                        CevapVer("Sesli iletişim tekrar aktif.");
                        break;
                    case "saat kaç":
                        CevapVer("Şu an saat tam " + DateTime.Now.ToString("HH:mm"));
                        break;
                    case "not defterini aç":
                        Process.Start("notepad.exe");
                        CevapVer("Not defteri açılıyor.");
                        break;
                    case "ekranı kilitle":
                        CevapVer("Bilgisayarı güvene alıyorum.");
                        Process.Start("rundll32.exe", "user32.dll,LockWorkStation");
                        break;
                    case "masaüstünü göster":
                        dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("Shell.Application")!);
                        shell.MinimizeAll();
                        break;
                    case "görev yöneticisi":
                        Process.Start("taskmgr.exe");
                        break;
                    case "ayarları aç":
                        Process.Start(new ProcessStartInfo("ms-settings:home") { UseShellExecute = true });
                        break;
                    case "ekran görüntüsü":
                        Process.Start(new ProcessStartInfo("ms-screenclip:") { UseShellExecute = true });
                        break;
                    case "çıkış":
                        CevapVer(RastgeleSec(new[] { "Görüşürüz.", "Kapatılıyorum.", "İyi günler dilerim." }));
                        Task.Delay(1500).ContinueWith(t => Application.Exit());
                        break;
                }
            };

            recognizer.RecognizeAsync(RecognizeMode.Multiple);
        }
        catch (Exception ex)
        {
            MessageBox.Show("TerAy Hatası: " + ex.Message);
        }
    }

    static void BaslangicaEkle()
    {
        try
        {
            string programYolu = Process.GetCurrentProcess().MainModule!.FileName;
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true)!)
            {
                key.SetValue("TerAyAsistan", "\"" + programYolu + "\"");
            }
        }
        catch { }
    }
}
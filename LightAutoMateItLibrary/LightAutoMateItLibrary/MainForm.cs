using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;

namespace LightAutoMateItLibrary
{
   public partial class MainForm : Form
   {
      private static MainForm _mainForm = null;
      public static MainForm GetMainForm
      {
         get
         {
            if (_mainForm == null)
               _mainForm = new MainForm();

            return _mainForm;
         }
      }

      public AutomationStatus Status { get; private set; }
      public string Log { get; private set; }
      public string AutomateName = "";
      public string NotificationMail = "";
      public int ActionDelay = 300;
      public int Timeout = 0;
      public IAutamate Autamation = null;

      private Timer _timer;
      private int _step;
      private bool _wait = false;
      private PixelColorWaitEvent _waitEvent = null;
      private DateTime _lastTime;

      public MainForm()
      {
         InitializeComponent();

         HotKeyManager.RegisterHotKey(Keys.S, KeyModifiers.Control | KeyModifiers.Alt);
         HotKeyManager.HotKeyPressed += _hotKeyManager_HotKeyPressed;

         Status = AutomationStatus.Ready;

         _timer = new Timer();
         _timer.Interval = 100;
         _timer.Tick += _timer_Tick;

         this.FormClosing += _mainForm_FormClosing;
      }

      private void _mainForm_FormClosing(object sender, FormClosingEventArgs e)
      {
         if (Status != AutomationStatus.Ready)
            Autamation.End();
      }

      public void WaitForUser()
      {
         _stopTimer();
      }

      public void Reset()
      {
         if (Status != AutomationStatus.Ready)
            Autamation.End();
         _stopTimer();
         _step = 0;
         _wait = false;
         _waitEvent = null;
         AddLog("Automation reset");
         Status = AutomationStatus.Ready;
      }

      public void Stop()
      {
         _stopTimer();
      }

      private void _stopTimer()
      {
         startStopToolStripMenuItem.Text = "Start";
         _timer.Stop();
         AddLog("Automation stop");
         Status = AutomationStatus.Stoped;
      }

      public void Start()
      {
         _startTimer();
      }

      private void _startTimer()
      {
         if (Status == AutomationStatus.Ready)
         {
            this.Text = "Light AutoMateIt 2.0 - {AUTOMATE_NAME} Log".Replace("{AUTOMATE_NAME}", AutomateName);
            if (!Autamation.Begin())
            {
               Reset();
               return;
            }
         }

         startStopToolStripMenuItem.Text = "Stop";
         _timer.Start();
         AddLog("Automation start");
         Status = AutomationStatus.Started;
      }

      private void _timer_Tick(object sender, EventArgs e)
      {
         if (!_wait)
         {
            AddLog("Automation step " + _step, false);
            _waitEvent = Autamation.Automate(_step);

            if (_waitEvent != null)
            {
               _wait = true;
               if (_waitEvent.Event != WaitEvent.NoWait)
               {
                  _lastTime = DateTime.Now;
                  AddLog("Automation sleep", false);
               }
            }
            else
            {
               _step = 0;
               _stopTimer();
               Status = AutomationStatus.Ready;
               Autamation.End();
            }
         }
         else
         {
            bool _wait = LAMI.Misc.PixelColorIs(_waitEvent.PixelColor);

            switch (_waitEvent.Event)
            {
               case WaitEvent.NoWait:
                  _wait = true;
                  break;
               case WaitEvent.WaitWhile:
                  _wait = !_wait;
                  break;
            }

            if (_wait)
            {
               this._wait = false;
               _step = _waitEvent.NextStep;// % StepsCount;
               AddLog("Automation wake up", false);
            }
            else if (Timeout > 0 && (DateTime.Now - _lastTime).TotalSeconds >= Timeout)
            {
               _stopTimer();
               if (!String.IsNullOrEmpty(NotificationMail))
                  SendMail("Blocked", "Automation Timeout exceeded (" + Timeout + " seconds) ", "Automation Timeout " + AutomateName);
               //SendMail("Automation Timeout exceeded (" + Timeout + " seconds) " + AutomateName, "Automation Timeout " + AutomateName);
               AddLog("Automation Timeout exceded (" + Timeout + " seconds)");
            }
         }
      }

      public void AddLog(string log, bool isImportant = true)
      {
         Log = DateTime.Now.ToString("hh\\:mm\\:ss") + "\t" + log + (isImportant ? " #" : "") + "\r\n" + Log;
         tbLog.Text = Log.Replace(" #\r\n", "\r\n");

         TextWriter textWriter = new StreamWriter(File.Open("LAMI_LOG.txt", FileMode.Create), new UTF8Encoding(true));
         textWriter.Write(Log);
         textWriter.Close();
      }

      public void SendMail(string status, string message, string mailTitle)
      {
         SendMail(status, message, mailTitle, "");
      }

      public void SendMail(string status, string message, string mailTitle, string sendTo)
      {
         if (mailTitle == "")
            mailTitle = "Light AutoMateIt V2 Notification : {{AUTOMATE_TITLE}}";
         if (sendTo == "")
            sendTo = NotificationMail;
         if (sendTo == "")
         {
            AddLog("The Notification Mail Address is empty");
            return;
         }
         string htmlMail = "";
         if (File.Exists("mail_template.html"))
         {
            htmlMail = File.ReadAllText("mail_template.html");
            htmlMail = htmlMail.Replace("{{AUTOMATE_TITLE}}", AutomateName);
            htmlMail = htmlMail.Replace("{{AUTOMATE_STATUS}}", status);
            htmlMail = htmlMail.Replace("{{AUTOMATE_MESSAGE}}", message);

            List<string> logs = new List<string>(Log.Replace("\r", "").Split('\n'));
            while (logs.Contains(""))
               logs.Remove("");

            string begin = logs.Last().Substring(0, logs.Last().IndexOf("\t"));
            string end = logs.First().Substring(0, logs.First().IndexOf("\t"));

            htmlMail = htmlMail.Replace("{{BEGIN_TIME}}", begin);
            htmlMail = htmlMail.Replace("{{END_TIME}}", end);

            string importantLog = "";
            string allLog = "";

            foreach (string log in logs)
            {
               if (log.EndsWith(" #"))
               {
                  importantLog += log.Substring(0, log.Length - 2) + "<br/>\r\n";
                  allLog += log.Substring(0, log.Length - 2) + "<br/>\r\n";
               }
               else
                  allLog += log + "<br/>\r\n";
            }

            htmlMail = htmlMail.Replace("{{IMPORTANT_LOG_POINT}}", importantLog);
            htmlMail = htmlMail.Replace("{{FULL_LOG_POINT}}", allLog);
         }
         else
            htmlMail = "Status : " + status + "<br/>Message : " + message + "<br/><br/>" + Log.Replace("\r\n", "<br/>");

         SendMailRaw(htmlMail, mailTitle, sendTo);
      }

      public void SendMailRaw(string mailBody, string mailTitle, string sendTo)
      {
         if (NotificationMail == null)
         {
            AddLog("Fail to send Mail : Notification Mail is empty");
            return;
         }

         SmtpClient client = new SmtpClient();
         client.Port = 587;
         client.Host = "smtp.gmail.com";
         client.EnableSsl = true;
         client.Timeout = 10000;
         client.DeliveryMethod = SmtpDeliveryMethod.Network;
         client.UseDefaultCredentials = false;
         client.Credentials = new NetworkCredential("lightautomateitv2@gmail.com", "LamiLibrary_V2");

         MailMessage mm = new MailMessage("donotreply@domain.com", sendTo, mailTitle.Replace("{{AUTOMATE_TITLE}}", AutomateName) + " - DO NOT REPLY", mailBody);
         mm.BodyEncoding = UTF8Encoding.UTF8;
         mm.DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure;
         mm.IsBodyHtml = true;

         client.Send(mm);
      }

      private void _hotKeyManager_HotKeyPressed(object sender, HotKeyEventArgs e)
      {
         if (Status == AutomationStatus.Started)
            _stopTimer();
         else
            _startTimer();
      }

      private void _startStopToolStripMenuItem_Click(object sender, EventArgs e)
      {
         if (Status == AutomationStatus.Started)
            _stopTimer();
         else
            _startTimer();
      }

      private void _resetToolStripMenuItem_Click(object sender, EventArgs e)
      {
         Reset();
      }

      private void _mouseToolToolStripMenuItem_Click(object sender, EventArgs e)
      {
         if (!File.Exists("MouseTool.exe"))
         {
            MessageBox.Show("MouseTool.exe is missing !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
         }

         try
         {
            Process.Start("MouseTool.exe");
         }
         catch (Exception ex)
         {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
         }
      }
   }
}

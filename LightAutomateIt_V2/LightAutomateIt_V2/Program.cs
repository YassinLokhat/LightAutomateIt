using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LightAutomateIt_V2
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            LightAutoMateItLibrary.MainForm.GetMainForm.Autamation = new Automation();
            Application.Run(LightAutoMateItLibrary.MainForm.GetMainForm);
        }
    }
}

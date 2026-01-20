using System;
using System.Windows.Forms;
using Project.V12.Forms;

namespace Project.V12
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm_KhrapkoDD());
        }
    }
}
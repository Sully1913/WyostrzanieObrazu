using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JaProj
{
    internal static class Program
    {

        [DllImport(@"C:\Users\konrad\source\repos\JaProj\x64\Debug\JAAsm.dll")]
        static extern int MyProc1(int a, int b);

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
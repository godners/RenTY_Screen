using System;
using System.Windows.Forms;
using static System.Windows.Forms.Application;

namespace RTYS
{
    internal static class Program
    {
        internal static Form FormScreen;
        [STAThread]
        internal static void Main()
        { FormScreen = new WinScreen(); Run(FormScreen); }
    }
}

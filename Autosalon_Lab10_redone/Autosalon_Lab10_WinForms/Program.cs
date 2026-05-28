using System;
using System.Windows.Forms;

namespace Autosalon_Lab10_WinForms;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

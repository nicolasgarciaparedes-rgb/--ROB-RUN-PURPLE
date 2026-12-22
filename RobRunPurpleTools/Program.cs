using System;
using System.Windows.Forms;

namespace RobRunPurpleTools;
internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

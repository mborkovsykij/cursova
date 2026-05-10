using System;
using System.Windows.Forms;
using CliqueApp.UI;

namespace CliqueApp
{
    /// <summary>
    /// UML: Точка входу в програму.
    /// </summary>
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new MainForm());
        }
    }
}
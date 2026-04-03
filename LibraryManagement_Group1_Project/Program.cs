using LibraryManagement_Group1_Project.GUI;
using System;
using System.Windows.Forms;

namespace LibraryManagement_Group1_Project
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new GUI.LoginGUI());
        }
    }
}
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Windows;
using MedicalRecord.Presentation;

namespace MedicalRecord
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            this.InitializeComponent();
        }
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            try
            {
                var Main = new Login();
                Main.ShowDialog();
            }
            catch (Exception ex)
            {
                if (Application.Current != null)
                {
                    Application.Current.Shutdown();
                }
            }
        }
    }
}

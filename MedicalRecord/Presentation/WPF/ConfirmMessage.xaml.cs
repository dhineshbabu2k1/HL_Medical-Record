using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace MedicalRecord.Presentation.WPF
{
    /// <summary>
    /// Interaction logic for ConfirmMessage.xaml
    /// </summary>
    public partial class ConfirmMessage : Window
    {
        public ConfirmMessage()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LblMsg.Text = Utilities.ErrMessage;

        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            Utilities.CMessage = "Yes";
            this.Close();
        }

        private void BtnNo_Click(object sender, RoutedEventArgs e)
        {
            Utilities.CMessage = "No";
            this.Close();
        }
    }
}

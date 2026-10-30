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
using System.Collections;
using System.Data.Sql;
using System.Data;
using System.Data.SqlClient;

namespace MedicalRecord
{
    /// <summary>
    /// Interaction logic for ServerConfiguration.xaml
    /// </summary>
    public partial class ServerConfiguration : Window
    {
        public ServerConfiguration()
        {
            InitializeComponent();
        }
        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ComboServers.Text == string.Empty)
                {
                    //ClsProgram.Message("Please select a server");
                    ComboServers.Focus();
                    return;
                }
                if (TxtUserId.Text.Trim() == "")
                {
                   // ClsProgram.Message("Please enter userId");
                    TxtUserId.Focus();
                    return;
                }
                if (TxtPwd.Password.Trim() == "")
                {
                   // ClsProgram.Message("Please enter password");
                    TxtPwd.Focus();
                    return;
                }
                if (TxtDb.Text.Trim() == "")
                {
                   // ClsProgram.Message("Please enter database name");
                    TxtDb.Focus();
                    return;
                }

                Properties.Settings.Default.MConnectionString = @"Data Source=" + ComboServers.Text.ToString() + ";Initial Catalog=" + TxtDb.Text.Trim().ToString() + ";User ID=" + TxtUserId.Text.Trim().ToString() + ";Password=" + TxtPwd.Password.Trim().ToString() + ";MultipleActiveResultSets=True";

                if (Connection() == true)
                {
                    Properties.Settings.Default.Save();  
                    MessageBox.Show("Server configuration success");
                    MedicalRecord.Presentation.Login obLogin = new Presentation.Login();
                    this.Close();
                    obLogin.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Unable to connect with server");
                    return;
                }

            }
            catch (Exception ex)
            {
                //ClsProgram.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void BtnCncl_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
            //Application.Current.Shutdown(); 
        }
        public ArrayList LoadServers()
        {
            ArrayList Servers = new ArrayList();
            try
            {
                SqlDataSourceEnumerator GetServers = SqlDataSourceEnumerator.Instance;
                System.Data.DataTable Dt = GetServers.GetDataSources();
                foreach (DataRow Dr in Dt.Rows)
                {
                    Servers.Add(Dr["ServerName"] + "\\" + Dr["InstanceName"].ToString());
                }


                

            }
            catch (Exception ex)
            {
                //ClsProgram.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
            return Servers;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ComboServers.Items.Clear();
                TxtUserId.Clear();
                TxtPwd.Clear();
                //TxtDb.Clear();
                LoadServers();
                foreach (string S in LoadServers())
                {
                    ComboServers.Items.Add(S);
                }
                string Connstring = MedicalRecord.Properties.Settings.Default.MConnectionString;
                if (Connstring != "")
                {
                    char[] chr = { ';' };
                    string[] str = Connstring.Split(chr);
                    for (int i = 0; i < str.Length; i++)
                    {
                        if (i == 0)
                        {
                            ComboServers.Text = str[i].Substring(str[i].IndexOf("=") + 1);
                        }
                        else if (i == 1)
                        {
                            TxtDb.Text = str[i].Substring(str[i].IndexOf("=") + 1);
                        }
                        else if (i == 2)
                        {
                            TxtUserId.Text = str[i].Substring(str[i].IndexOf("=") + 1);
                        }
                        else if (i == 3)
                        {
                            TxtPwd.Password = str[i].Substring(str[i].IndexOf("=") + 1);
                        }
                    }
                }
                ComboServers.Focus();


                using (var conn = new SqlConnection("server="+ ComboServers.Text  + ";User Id=sa;" + "pwd=admin123"))
                {
                    conn.Open();
                   // var command = new System.Data.SqlClient.SqlCommand();
                   // command.Connection = connection;
                    //command.CommandType = CommandType.Text;

                    SqlCommand cd = new SqlCommand("SELECT name FROM sys.databases  order by name", conn);

                    //command.CommandText = "SELECT name FROM sys.databases  order by name";

                    //var adapter = new System.Data.SqlClient.SqlDataAdapter(command);
                    //var dataset = new DataSet();
                    //adapter.Fill(dataset);
                    //DataTable dtDatabases = dataset.Tables[0];

                    //TxtDb.Items.Add(dtDatabases);



                    using (IDataReader dr = cd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            TxtDb.Items.Add(dr[0].ToString());
                        }
                    }

                }

            }
            catch (Exception ex)
            {
               // ClsProgram.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }
        public bool Connection()
        {
            bool Result;
            try
            {
                SqlConnection Conn = new SqlConnection(Properties.Settings.Default.MConnectionString);
                Conn.Open();
                if (Conn.State == ConnectionState.Open)
                {
                    Result = true;
                }
                else
                {
                    Result = false;
                }
            }
            catch (Exception ex)
            {
                //ClsProgram.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
                Result = false;
            }
            return Result;
        }

    }
}

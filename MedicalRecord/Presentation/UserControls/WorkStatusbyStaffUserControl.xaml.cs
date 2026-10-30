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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Timers;

namespace MedicalRecord.Presentation.UserControls
{

    /// <summary>
    /// Interaction logic for WorkStatusbyStaffUserControl.xaml
    /// </summary>
    public partial class WorkStatusbyStaffUserControl : UserControl
    {
        public WorkStatusbyStaffUserControl()
        {
            InitializeComponent();
            GetCompRecords();
            DtFrmTo();
            //lblMonYear.Content = Convert.ToDateTime(DateTime.Now).ToString("-MMM-yyyy");

            lblMonYear.Content = "-" + DateTime.Now.Month + "-" + DateTime.Now.Year;
            
            txtDt.Text = DateTime.Now.Day.ToString();
            txtDt.Focus();
            
            
        }
        SqlConnection Conn = Utilities.GetConnection();
        SqlCommand cmd = new SqlCommand();
        SqlDataAdapter Da = new SqlDataAdapter();


        private void _Calendar_DisplayModeChanged(object sender, CalendarModeChangedEventArgs e)
        {
            try
            {
                GetSelMonData();
                if (_Calendar.DisplayMode == CalendarMode.Month)
                {
                    _Calendar.DisplayMode = CalendarMode.Year;
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }


        private void DtFrmTo()
        {
            try
            {
                //label2.Content=_Calendar.DisplayDate.Month ;
                
                txtDt.Items.Clear();
                
                //txtDt.Items.Add(_Calendar.DisplayDate.AddMonths(1).AddDays(-1).Day);

                for (int i = 1; i < 1 + _Calendar.DisplayDate.AddMonths(1).AddDays(-1).Day; i++)
                {
                    txtDt.Items.Add(i);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            
        }

 private void GetCompRecords()
{
    try
    {

        if (Conn.State == ConnectionState.Closed)
        {
            Conn.Open();
        }

        SqlCommand cd = new SqlCommand("select COUNT (Emp_ID)  from tbl_PersonalDetails ", Conn);
        cd.ExecuteNonQuery();
        SqlDataReader dr = cd.ExecuteReader();
        dr.Read();
        lblAllTotalRecords.Content = dr[0].ToString();
        dr.Close();


        SqlCommand cd1 = new SqlCommand("select COUNT (Emp_ID)  from tbl_PersonalDetails where DATEPART(YYYY , DiagonizeDate)='" + DateTime.Now.Year + "' and DATEPART(mm , DiagonizeDate)='" + DateTime.Now.Month + "' and DATEPART(DD  , DiagonizeDate)='" + DateTime.Now.Day + "'", Conn);
        cd1.ExecuteNonQuery();
        SqlDataReader dr1 = cd1.ExecuteReader();
        dr1.Read();
        lblTotalRecords.Content = dr1[0].ToString();
        //lblTotalRecords.Content = dpdate.DisplayDate.Day;
        dr1.Close();

        
        ////DataTable orders = ds.Tables["SalesOrderDetail"];

        //cmd.CommandType = CommandType.Text;
        //cmd.CommandText = "select count(a.staffid) as Comp,b.FName as Staff from tbl_PersonalDetails a,tbl_StaffDetails b where a.staffid=b.id  group by b.FName";
        //cmd.Connection = Conn;
        //cmd.Parameters.Clear();
        //DataSet Ds = new DataSet();
        //Da.SelectCommand = cmd;
        //Da.Fill(Ds);

       



        //LvStaffWorkStatus.ItemsSource = Ds.Tables[0].AsDataView();




        //if (Conn.State == ConnectionState.Closed)
        //{
        //    Conn.Open();
        //}
        SqlCommand cd2 = new SqlCommand("select count(a.staffid) as Comp,b.FName as Staff from tbl_PersonalDetails a,tbl_StaffDetails b where a.staffid=b.id and DATEPART(YYYY , a.DiagonizeDate)='" + DateTime.Now.Year + "' and DATEPART(mm , a.DiagonizeDate)='" + DateTime.Now.Month + "' and DATEPART(DD  , a.DiagonizeDate)='" + DateTime.Now.Day + "' group by b.FName", Conn);
        //SqlCommand cd2 = new SqlCommand("select staffid as Comp,id as Staff from tbl_PersonalDetails order by id", Conn);
        SqlDataAdapter dr2 = new SqlDataAdapter(cd2);
        DataTable dt = new DataTable("tbl_PersonalDetails");

        dr2.Fill(dt);

        LvStaffWorkStatus.ItemsSource = dt.DefaultView;


    }
    catch (Exception ex)
    {
        MessageBox.Show(ex.Message);
    }
    finally
    {
        Conn.Close();

    }
    
}

 private void GetSelMonData()
 {
     try
     {

         if (Conn.State == ConnectionState.Closed)
         {
             Conn.Open();
         }


         SqlCommand cd1 = new SqlCommand("select COUNT (Emp_ID)  from tbl_PersonalDetails where DATEPART(YYYY , DiagonizeDate)='" + _Calendar.DisplayDate.Year + "' and DATEPART(mm , DiagonizeDate)='" + _Calendar.DisplayDate.Month + "'", Conn);
         cd1.ExecuteNonQuery();
         SqlDataReader dr1 = cd1.ExecuteReader();
         dr1.Read();
         lblTotalRecords.Content = dr1[0].ToString();
         dr1.Close();


         SqlCommand cd2 = new SqlCommand("select count(a.staffid) as Comp,b.FName as Staff from tbl_PersonalDetails a,tbl_StaffDetails b where a.staffid=b.id and DATEPART(YYYY , a.DiagonizeDate)='" + _Calendar.DisplayDate.Year + "' and DATEPART(mm , a.DiagonizeDate)='" + _Calendar.DisplayDate.Month + "' group by b.FName", Conn);
         SqlDataAdapter dr2 = new SqlDataAdapter(cd2);
         DataTable dt = new DataTable("tbl_PersonalDetails");

         dr2.Fill(dt);

         LvStaffWorkStatus.ItemsSource = dt.DefaultView;
         
         //txtDt.Text  = "";
     }
     catch (Exception ex)
     {
         MessageBox.Show(ex.Message);
     }
     finally
     {
         Conn.Close();

     }

 }
 private void GetSelDatData()
 {
     try
     {
         if (txtDt.Text == "")
         { return; }
         if (Conn.State == ConnectionState.Closed)
         {
             Conn.Open();
         }


         SqlCommand cd1 = new SqlCommand("select COUNT (Emp_ID)  from tbl_PersonalDetails where DATEPART(YYYY , DiagonizeDate)='" + _Calendar.DisplayDate.Year + "' and DATEPART(mm , DiagonizeDate)='" + _Calendar.DisplayDate.Month + "' and DATEPART(DD  , DiagonizeDate)='" + txtDt.Text  + "'", Conn);
         cd1.ExecuteNonQuery();
         SqlDataReader dr1 = cd1.ExecuteReader();
         dr1.Read();
         lblTotalRecords.Content = dr1[0].ToString();
         dr1.Close();


         SqlCommand cd2 = new SqlCommand("select count(a.staffid) as Comp,b.FName as Staff from tbl_PersonalDetails a,tbl_StaffDetails b where a.staffid=b.id and DATEPART(YYYY , a.DiagonizeDate)='" + _Calendar.DisplayDate.Year + "' and DATEPART(mm , a.DiagonizeDate)='" + _Calendar.DisplayDate.Month + "'  and DATEPART(DD  , DiagonizeDate)='" + txtDt.Text + "' group by b.FName", Conn);
         SqlDataAdapter dr2 = new SqlDataAdapter(cd2);
         DataTable dt = new DataTable("tbl_PersonalDetails");

         dr2.Fill(dt);

         LvStaffWorkStatus.ItemsSource = dt.DefaultView;
         //DtFrmTo();
         //txtDt.Text  = "";
     }
     catch (Exception ex)
     {
         MessageBox.Show(ex.Message);
     }
     finally
     {
         Conn.Close();

     }

 }
 private void _Calendar_GotFocus(object sender, RoutedEventArgs e)
 {
     GetSelMonData();
     DtFrmTo();
     //lblMonYear.Content = Convert.ToDateTime(_Calendar.DisplayDate.Date).ToString("-MMM-yyyy");
     lblMonYear.Content = "-" + _Calendar.DisplayDate.Month + "-" + _Calendar.DisplayDate.Year;

 }

 

 private void txtDt_KeyUp(object sender, KeyEventArgs e)
 {
     GetSelDatData();
     
 }

 private void txtDt_DropDownClosed(object sender, EventArgs e)
 {
     GetSelDatData();
     
 }

 private void txtDt_GotFocus(object sender, RoutedEventArgs e)
 {
     
     GetSelMonData();
     lblMonYear.Content = "-" + _Calendar.DisplayDate.Month + "-" + _Calendar.DisplayDate.Year;
 }

 



    
    }
    

    }





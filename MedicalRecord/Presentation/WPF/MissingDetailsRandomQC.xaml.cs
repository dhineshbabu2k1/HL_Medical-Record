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
using MedicalRecord.Bussiness_Logic;
using System.Data;
using System.ComponentModel;

namespace MedicalRecord.Presentation.WPF
{
    /// <summary>
    /// Interaction logic for MissingDetailsRandomQC.xaml
    /// </summary>
    public partial class MissingDetailsRandomQC : Window
    {
        QCManageBO ObjQcManage = new QCManageBO();
        OrganizationDetailBO ObjOrgBO = new OrganizationDetailBO();

        DataTable dt = new DataTable();

        public MissingDetailsRandomQC()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnMissingRec_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cmbCompanycode.Text == "")
                {
                    Utilities.Message("Please Select CompanyCode");
                    cmbCompanycode.Focus();
                    return;
                }


                string FileName = "MissingDetails" + DateTime.Now.ToBinary().ToString();

                Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();

                // creating new WorkBook within Excel application
                Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);

                // creating new Excelsheet in workbook
                Microsoft.Office.Interop.Excel._Worksheet worksheet = null;

                // see the excel sheet behind the program
                app.Visible = true;

                // get the reference of first sheet. By default its name is Sheet1.
                // store its reference to worksheet
                worksheet = workbook.Sheets["Sheet1"];
                worksheet = workbook.ActiveSheet;


                // changing the name of active sheet
                worksheet.Name = "sheet1";

                ObjQcManage = new QCManageBO();

                DataTable dt = new DataTable();
                dt = ObjQcManage.GetMissingRandomQCBO(cmbCompanycode.Text,"MissingRecords");


                // storing header part in Excel
                for (int i = 1; i < dt.Columns.Count + 1; i++)
                {
                    worksheet.Cells[1, i] = dt.Columns[i - 1].ColumnName;
                }

                // storing Each row and column value to excel sheet
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        worksheet.Cells[i + 2, j + 1] = dt.Rows[i][j].ToString();
                    }
                }

                // save the application
                workbook.SaveAs("D:\\New Missing and Qc Results\\" + FileName + ".xls", Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

                // Exit from the application
                app.Quit();
                Utilities.Message("File export to this location 'D:\\New Missing and Qc Results\\" + FileName + ".xls'");
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void btnRQC_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cmbCompanycode.Text == "")
                {
                    Utilities.Message("Please Select CompanyCode");
                    cmbCompanycode.Focus();
                    return;
                }

                string FileName = "RandomQCDetails" + DateTime.Now.ToBinary().ToString();

                Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();

                // creating new WorkBook within Excel application
                Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);

                // creating new Excelsheet in workbook
                Microsoft.Office.Interop.Excel._Worksheet worksheet = null;

                // see the excel sheet behind the program
                app.Visible = true;

                // get the reference of first sheet. By default its name is Sheet1.
                // store its reference to worksheet
                worksheet = workbook.Sheets["Sheet1"];
                worksheet = workbook.ActiveSheet;


                // changing the name of active sheet
                worksheet.Name = "sheet1";

                DataTable dt = new DataTable();
                dt = ObjQcManage.GetMissingRandomQCBO(cmbCompanycode.Text, "RandomQCRecords");

                // storing header part in Excel
                for (int i = 1; i < dt.Columns.Count + 1; i++)
                {
                    worksheet.Cells[1, i] = dt.Columns[i - 1].ColumnName;
                }

                // storing Each row and column value to excel sheet
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        worksheet.Cells[i + 2, j + 1] = dt.Rows[i][j].ToString();
                    }
                }

                // save the application
                workbook.SaveAs("D:\\New Missing and Qc Results\\" + FileName + ".xls", Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

                // Exit from the application
                app.Quit();
                Utilities.Message("File export to this location 'D:\\New Missing and Qc Results\\" + FileName + ".xls'");
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                bindcombo();
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }

        private void bindcombo()
        {
            try
            {
                dt = new DataTable();
                dt = ObjOrgBO.getcombobindDetails("Getcombobinddet");
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.NewRow();
                    //dr[0] = 0;
                    //dr[1] = "--- Select ---";
                    //dt.Rows.InsertAt(dr, 0);
                    cmbCompanycode.ItemsSource = ((IListSource)dt).GetList();
                    cmbCompanycode.DisplayMemberPath = "OrgCode";
                    cmbCompanycode.SelectedValuePath = "id";
                    // cmborgname.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog(DateTime.Now + " : " + ex.StackTrace + "\r\n" + ex.Message);
            }
        }
    }
}

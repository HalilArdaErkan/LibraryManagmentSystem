using DevExpress.Utils.MVVM.Internal;
using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KUTUPHANEAPP
{
    public partial class INDEXFORM : DevExpress.XtraBars.FluentDesignSystem.FluentDesignForm
    {
        public INDEXFORM()
        {
            InitializeComponent();
        }
        static string connectionString = "Data Source=DESKTOP-2M5MTVC;Initial Catalog=KUTUPHANE;Integrated Security=True;";
        SqlConnection connection = new SqlConnection(connectionString);
        private void accordionControlElement2_Click(object sender, EventArgs e)
        {
            MEMBERRECORDFORM frm1 = new MEMBERRECORDFORM();
            frm1.ShowDialog();    

        }
        private void accordionControlElement3_Click(object sender, EventArgs e)
        {
            BOOKSRECORDFORM frm2 = new BOOKSRECORDFORM();
            frm2.ShowDialog();
        }

        private void INDEXFORM_Load(object sender, EventArgs e)
        {
            try
            {
                if(connection.State != ConnectionState.Open) 
                    connection.Open();
                string Query = "SELECT COUNT(*) FROM BIRLESIK_KITAPLAR";
                using (SqlCommand command1 = new SqlCommand(Query, connection))
                {
                    int kitapsayısı = (int)command1.ExecuteScalar(); // İlgili tek değerlerde bu işlem yapılır.
                    lbl_kitap.Text = kitapsayısı.ToString();
                }
                string Query2 = "SELECT COUNT(*) FROM UYELER";
                using (SqlCommand command2 = new SqlCommand(Query2, connection))
                {
                    int üyesayısı = (int)command2.ExecuteScalar();
                    lbl_üye.Text = üyesayısı.ToString();
                }
                string Query3 = "SELECT COUNT(*) FROM ODUNC WHERE DURUM = 0";
                using (SqlCommand command3 = new SqlCommand(Query3, connection))
                {
                    int oduncKitap = (int)command3.ExecuteScalar();
                    lbl_odunckitap.Text = oduncKitap.ToString();
                }
                string Query4 = "SELECT K.BASLIK as KitapAdı , U.TAMISIM as UyeAdı , O.ODUNCTARIHI as OduncTarihi , O.IADETARIHI AS IadeTarihi, " +
                    "O.DURUM as Durum, " +
                    "CASE " +
                    "WHEN O.IADETARIHI  > DATEADD(DAY,15,O.ODUNCTARIHI) " +
                    "THEN DATEDIFF(DAY,DATEADD(DAY,15,O.ODUNCTARIHI),O.IADETARIHI) " +
                    "ELSE 0 " +
                    "END AS GecikmeGünü " +
                    "FROM ODUNC O " +
                    "INNER JOIN KITAPLAR K ON K.ID = O.BOOKID " +
                    "INNER JOIN UYELER U ON U.ID = O.UYEID " +
                    "INNER JOIN PERSONEL P ON P.ID = O.PERSONELID ";
                DataTable dt = new DataTable();
                using(SqlDataAdapter da = new SqlDataAdapter(Query4,connection))
                {
                    da.Fill(dt);
                    gridControlİndex.DataSource = dt;
                }
            }
            catch (Exception ex1)
            {
                XtraMessageBox.Show($"Hata Mesajı : {ex1.Message}");
            }
            finally
            {
                connection.Close();
            }
        }

        private void lbl_kitap_Click(object sender, EventArgs e)
        {

        }

        private void accordionControlElement4_Click(object sender, EventArgs e)
        {
            LOANFORM frm3 = new LOANFORM(); 
            frm3.ShowDialog();
        }

        private void accordionControlElement6_Click(object sender, EventArgs e)
        {
            FINESFORM frm4 = new FINESFORM();
            frm4.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e) // ilgili toplam üye sayısı kitap sayısı ve daha iade edilmemiş kitap sayısını yenileyen.
        {
            try
            {
                if (connection.State != ConnectionState.Open)
                    connection.Open();
                string Query = "SELECT COUNT(*) FROM BIRLESIK_KITAPLAR";
                using (SqlCommand command1 = new SqlCommand(Query, connection))
                {
                    int kitapsayısı = (int)command1.ExecuteScalar(); // İlgili tek değerlerde bu işlem yapılır.
                    lbl_kitap.Text = kitapsayısı.ToString();
                }
                string Query2 = "SELECT COUNT(*) FROM UYELER";
                using (SqlCommand command2 = new SqlCommand(Query2, connection))
                {
                    int üyesayısı = (int)command2.ExecuteScalar();
                    lbl_üye.Text = üyesayısı.ToString();
                }
                string Query3 = "SELECT COUNT(*) FROM ODUNC WHERE DURUM = 0";
                using (SqlCommand command3 = new SqlCommand(Query3, connection))
                {
                    int oduncKitap = (int)command3.ExecuteScalar();
                    lbl_odunckitap.Text = oduncKitap.ToString();
                }
                string Query4 = "SELECT K.BASLIK as KitapAdı , U.TAMISIM as UyeAdı , O.ODUNCTARIHI as OduncTarihi , O.IADETARIHI AS IadeTarihi, " +
                   "O.DURUM as Durum, " +
                   "CASE " +
                   "WHEN O.IADETARIHI  > DATEADD(DAY,15,O.ODUNCTARIHI) " +
                   "THEN DATEDIFF(DAY,DATEADD(DAY,15,O.ODUNCTARIHI),O.IADETARIHI) " +
                   "ELSE 0 " +
                   "END AS GecikmeGünü " +
                   "FROM ODUNC O " +
                   "INNER JOIN KITAPLAR K ON K.ID = O.BOOKID " +
                   "INNER JOIN UYELER U ON U.ID = O.UYEID " +
                   "INNER JOIN PERSONEL P ON P.ID = O.PERSONELID ";
                DataTable dt = new DataTable();
                using(SqlDataAdapter da = new SqlDataAdapter(Query4,connection))
                {
                    da.Fill(dt);
                    gridControlİndex.DataSource = dt;
                }
            }
            catch (Exception ex1)
            {
                XtraMessageBox.Show($"Hata Mesajı : {ex1.Message}");
            }
            finally
            {
                connection.Close();
            }
        }

        private void gridControl1_Click(object sender, EventArgs e)
        {

        }
    }
}

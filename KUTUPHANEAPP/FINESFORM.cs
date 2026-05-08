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
using System.Data.SqlClient;
using DevExpress.XtraEditors;

namespace KUTUPHANEAPP
{
    public partial class FINESFORM : DevExpress.XtraEditors.XtraForm
    {
        public FINESFORM()
        {
            InitializeComponent();
        }
        static string connectionString = "Data Source=DESKTOP-2M5MTVC;Initial Catalog=KUTUPHANE;Integrated Security=True;";
        SqlConnection connection = new SqlConnection(connectionString);
        private void FINESFORM_Load(object sender, EventArgs e)
        {
            // İlgili tabloyu gridcontrolle eşle
            try
            {
                string Query = "SELECT O.ID AS ODUNCID,U.TAMISIM AS UYEADI,K.BASLIK AS KITAPADI,DATEDIFF(DAY,DATEADD(DAY,15,O.ODUNCTARIHI),O.IADETARIHI) " +
                    "AS GECIKMEGUN,DATEDIFF(DAY,DATEADD(DAY,15,O.ODUNCTARIHI),O.IADETARIHI) * 5 AS CEZATUTARI " +
                    "FROM ODUNC O " +
                    "INNER JOIN KITAPLAR K ON K.ID = O.BOOKID " +
                    "INNER JOIN UYELER U ON U.ID = O.UYEID " +
                    "INNER JOIN PERSONEL P ON P.ID = O.PERSONELID " +
                    "WHERE DATEDIFF(DAY,DATEADD(DAY,15,O.ODUNCTARIHI),O.IADETARIHI) > 0 ";
                DataTable dt = new DataTable();
                using (SqlDataAdapter da = new SqlDataAdapter(Query,connection))
                {
                    da.Fill(dt);
                    gridControlFines.DataSource = dt;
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

        private void lookUpEdit5_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void groupControl1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

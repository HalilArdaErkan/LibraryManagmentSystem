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
    public partial class LOGINFORM : DevExpress.XtraEditors.XtraForm
    {
        public LOGINFORM()
        {
            InitializeComponent();
        }

        static string connectionString = "Data Source=DESKTOP-2M5MTVC;Initial Catalog=KUTUPHANE;Integrated Security=True;";
        SqlConnection connection = new SqlConnection(connectionString);
        private void btn_login_Click(object sender, EventArgs e)
        {
            string username = txt_username.Text;
            string password = txt_password.Text;
            string Query = "SELECT COUNT(*) FROM KULLANICILAR WHERE KULLANICIADI = @kullanıcıadı AND SIFRE = @sıfre";
            using (SqlCommand command = new SqlCommand(Query, connection))
            {
                if (connection.State != ConnectionState.Open)
                    connection.Open();
                command.Parameters.AddWithValue("@kullanıcıadı", username);
                command.Parameters.AddWithValue("@sıfre", password);
                int result = (int)command.ExecuteScalar();
                if (result > 0)
                {
                    XtraMessageBox.Show("Login Successful !");
                    INDEXFORM frm1 = new INDEXFORM();
                    frm1.ShowDialog();
                    this.Hide();
                }
                else
                    XtraMessageBox.Show("Giriş Başarısız Tekrar Deneyiniz !");

            }
        }
        private void LOGINFORM_Load(object sender, EventArgs e)
        {
            txt_password.Properties.UseSystemPasswordChar = true;
        }
        private void checkEdit1_CheckedChanged(object sender, EventArgs e)
        {
            if(chk.Checked == true)
                txt_password.Properties.UseSystemPasswordChar = false;
            else
                txt_password.Properties.UseSystemPasswordChar = true;
        }
    }
}

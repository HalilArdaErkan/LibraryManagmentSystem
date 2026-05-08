using DevExpress.Data.Svg;
using DevExpress.Utils.MVVM.Internal;
using DevExpress.XtraEditors;
using DevExpress.XtraExport.Helpers;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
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
    public partial class MEMBERRECORDFORM : DevExpress.XtraEditors.XtraForm
    {
        public MEMBERRECORDFORM()
        {
            InitializeComponent();
        }

        static string connectionString = "Data Source=DESKTOP-2M5MTVC;Initial Catalog=KUTUPHANE;Integrated Security=True;";
        SqlConnection connection = new SqlConnection(connectionString); // sql ile bağlantı kuruldu

        private void KutularıTemizle() // verigirişi yaptığım textboxları temizleyecek olan metod.
        {
            txt_fullname.Clear();
            txt_email.Clear();
            txt_address.Clear();
            txt_tcnumber.Clear();
            txt_phonenumber.Clear();
        }

        private void verileriGöster() // verileri ekledikten sildikten sonra tabloya yansıtmak için kullanacağım metod.
        {
            try
            {
                // sql bağlantısı açık mı diye kontrol ettim değilse açtım
                // sorgumu yazacağım
                string query = "SELECT * FROM UYELER"; 
                using(SqlDataAdapter da = new SqlDataAdapter(query, connection))
                {
                    if (connection.State == ConnectionState.Closed)
                        connection.Open();
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    veriTablosu.DataSource = dt;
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
        private void MEMBERRECORDFORM_Load(object sender, EventArgs e)
        {
            // TODO: Bu kod satırı 'kUTUPHANEDataSet1.UYELER' tablosuna veri yükler. Bunu gerektiği şekilde taşıyabilir, veya kaldırabilirsiniz.
            this.uYELERTableAdapter.Fill(this.kUTUPHANEDataSet1.UYELER);
            gridViewveriTablosu.Columns[0].Caption = "Id";
            gridViewveriTablosu.Columns[1].Caption = "Name Surname";
            gridViewveriTablosu.Columns[2].Caption = "Tc Number";
            gridViewveriTablosu.Columns[3].Caption = "Email";
            gridViewveriTablosu.Columns[4].Caption = "Address";
            gridViewveriTablosu.Columns[5].Caption = "Phone";
            gridViewveriTablosu.Columns[6].Caption = "Register Date";
        }
        private void gridView2_RowClick(object sender, RowClickEventArgs e)
        {
            DataRow row = gridViewveriTablosu.GetDataRow(gridViewveriTablosu.FocusedRowHandle);
            if (row != null) // eğer row yani satırda kayıt varsa kayıtları çekeceğiz.
            {
                // row parantezlerinin içine sırayla ilgili column adını veya indexini yazacağız.
                txt_ıd.Enabled = true;
                txt_ıd.Text = row[0].ToString();
                txt_fullname.Text = row[1].ToString();
                txt_tcnumber.Text = row[2].ToString();
                txt_email.Text = row[3].ToString();
                txt_address.Text = row[4].ToString();
                txt_phonenumber.Text = row[5].ToString();
                txt_registerdate.Text = row[6].ToString();
            }
            else
                XtraMessageBox.Show("İlgili Satırda Çekilecek Veri Yok !");
        }
        private void btn_deletemember_Click_1(object sender, EventArgs e)
        {
            if (connection.State != ConnectionState.Open) // bağlantı kapalı ise açtık
                connection.Open();
            try
            {
                int silinecekİd = Int32.Parse(txt_ıd.Text);
                string Query = "DELETE FROM UYELER WHERE ID = @silinecekİd";
                using (SqlCommand command = new SqlCommand(Query,connection))
                {
                    command.Parameters.AddWithValue("@silinecekid",silinecekİd);
                    int result = command.ExecuteNonQuery();
                    if(result != 0)
                    {
                        XtraMessageBox.Show("İlgili Kayıt Başarılı Şekilde silindi !");
                        verileriGöster();
                        KutularıTemizle();
                    }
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
            txt_ıd.Enabled = false;
            txt_ıd.Clear();
        }

        private void btn_createmember_Click(object sender, EventArgs e)
        {
            try
            {
                // şimdi textboxlardan alacağım verileri kolonlardaki verilerle eşleyip üye kaydı oluşturacağım
                // verilerimi tek tek textboxlardan aldım şimdi sorguyu yazacağım 
                string fullName = txt_fullname.Text;
                string tcNumber = txt_tcnumber.Text;
                string email = txt_email.Text;
                string adres = txt_address.Text;
                string phoneNum = txt_phonenumber.Text;
                DateTime registerDate = txt_registerdate.Value;
                // sorgu : 
                string query = "INSERT INTO UYELER(TAMISIM,TCNO,EMAIL,ADRES,TELEFON,KAYITTARIHI) " +
                    "VALUES(@fullname,@tcNumber,@email,@adres,@phoneNum,@kayıttarihi) ";
                // sorguda parametrelerde @ kullandım bunu sql ınjectıon saldırılarından korumak ve daha anlaşılır olması için yaptım
                using (SqlCommand command = new SqlCommand(query, connection))  // ilgili sorguyu işleyecek olan komut
                {

                    if (connection.State == ConnectionState.Closed) // eğer bağlantı kapalıysa bağlantıyı açalım ve her işlemden sonra bağlantıyı kapatalım.
                        connection.Open();
                    command.Parameters.AddWithValue("@fullname", fullName); // values deki value değerlerini değişkenlerimle eşledim.
                    command.Parameters.AddWithValue("@tcNumber", tcNumber);
                    command.Parameters.AddWithValue("@email", email);
                    command.Parameters.AddWithValue("@adres", adres);
                    command.Parameters.AddWithValue("@phoneNum", phoneNum);
                    command.Parameters.Add("@kayıttarihi",SqlDbType.DateTime).Value = registerDate;
                    int result = command.ExecuteNonQuery(); // komutu işle
                    if (result != 0)
                    {
                        XtraMessageBox.Show("Kayıt Başarılı Şekilde Eklendi !");
                        verileriGöster(); // kaydı ekledikten sonra verileri tabloda gösterdim !
                        KutularıTemizle(); // bir sonraki kaydı girmek için kutuları temizledim.
                    }
                    else
                        XtraMessageBox.Show("Kayıt Eklenemedi !");
                }
            }
            catch (FormatException ex1)
            {
                XtraMessageBox.Show($"Hata Mesajı : {ex1.Message}");
            }
            finally
            {
                connection.Close();
            }
        }

        private void btn_updatemember_Click_1(object sender, EventArgs e)
        {
            try
            {
                string id = txt_ıd.Text;
                string fullName = txt_fullname.Text;
                string tcNo = txt_tcnumber.Text;
                string email = txt_email.Text;
                string address = txt_address.Text;
                string phoneNumber = txt_phonenumber.Text;
                DateTime registerDate = txt_registerdate.Value;
                string query = "UPDATE UYELER SET TAMISIM = @fullName,TCNO = @tcNo,EMAIL = @email,ADRES = @address,TELEFON = @phoneNumber,KAYITTARIHI = @registerDate " +
                    "WHERE ID = @id ";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if(connection.State != ConnectionState.Open)
                        connection.Open();
                    command.Parameters.AddWithValue("@id", id);
                    command.Parameters.AddWithValue("@fullName", fullName); // ilgili değerleri değişkenlerimle eşledim.
                    command.Parameters.AddWithValue("@tcNo", tcNo);
                    command.Parameters.AddWithValue("@email", email);
                    command.Parameters.AddWithValue("@address", address);
                    command.Parameters.AddWithValue("@phoneNumber", phoneNumber);
                    command.Parameters.Add("@registerDate", SqlDbType.DateTime).Value = registerDate;
                    int result = command.ExecuteNonQuery();
                    if (result != 0)
                    {
                        XtraMessageBox.Show("İlgili Üyenin Kayıt Bilgileri Güncellendi !");
                        verileriGöster(); // işlem bitince verileri tabloya işleyecek.
                        txt_ıd.Enabled = false;
                        KutularıTemizle();
                    }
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

        private void btn_readmembers_Click_1(object sender, EventArgs e)
        {
            // Verileri okuyacak olan button yani tablomda gösterecek.
            verileriGöster();
            XtraMessageBox.Show("Veriler Başarılı Bir Şekilde Gösterildi !");
        }

        private void btn_deleteallmembers_Click_1(object sender, EventArgs e)
        {
            try
            {
                string query = "TRUNCATE TABLE UYELER";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // bağlantı açık mı diye kontrol edelim açık değilse açalım
                    if (connection.State == ConnectionState.Closed)
                        connection.Open();
                    // şimdi çalıştırılacak ve tabloya etki edecek olan sorguyu yazalım
                    int result = command.ExecuteNonQuery(); // bu fonksiyon işlem başarılı şekilde gerçekleştiyse 1 gerçekleşmediyse 0 dönecek !
                    if (result != 0)
                    {
                        XtraMessageBox.Show("Temizleme İşlemi Gerçekleşti !");
                        verileriGöster();
                    }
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

        private void txt_yayintarihi_ValueChanged(object sender, EventArgs e)
        {

        }

        private void veriTablosu_Click(object sender, EventArgs e)
        {

        }
    }
}

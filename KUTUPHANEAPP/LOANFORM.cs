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
    public partial class LOANFORM : DevExpress.XtraEditors.XtraForm
    {
        public LOANFORM()
        {
            InitializeComponent();
        }

        static string connectionString = "Data Source=DESKTOP-2M5MTVC;Initial Catalog=KUTUPHANE;Integrated Security=True;";
        SqlConnection connection = new SqlConnection(connectionString); // VeriTabanı ile bağlantı kuruldu !

        private void LOANFORM_Load(object sender, EventArgs e)
        {
            // TODO: Bu kod satırı 'kUTUPHANEDataSet3.VW_KITAPLAR_UYELER_STAFF' tablosuna veri yükler. Bunu gerektiği şekilde taşıyabilir, veya kaldırabilirsiniz.
            this.vW_KITAPLAR_UYELER_STAFFTableAdapter.Fill(this.kUTUPHANEDataSet3.VW_KITAPLAR_UYELER_STAFF);
            // TODO: Bu kod satırı 'kUTUPHANEDataSet.CEZALAR' tablosuna veri yükler. Bunu gerektiği şekilde taşıyabilir, veya kaldırabilirsiniz.
            this.cEZALARTableAdapter.Fill(this.kUTUPHANEDataSet.CEZALAR);

            // İÇERİDE BİRDEN FAZLA INSERT UPDATE DELETE YAPACAĞIM İÇİN SqlTransaction kullanacağım.
            if (connection.State != ConnectionState.Open)
                connection.Open();
            try
            {
                string Query1 = "SELECT ID AS UyeId ,TAMISIM AS IsımSoyısım FROM UYELER";
                DataTable dt = new DataTable();
                using (SqlDataAdapter da = new SqlDataAdapter(Query1, connection))
                {
                    da.Fill(dt);
                    lue_üye.Properties.DataSource = dt;
                    lue_üye.Properties.DisplayMember = "IsımSoyısım";
                    lue_üye.Properties.ValueMember = "UyeId";
                }
                string Query2 = "SELECT ID AS KıtapId , BASLIK AS KıtapAdı FROM KITAPLAR WHERE STOK > 0 ";
                DataTable dt2 = new DataTable();
                using (SqlDataAdapter da2 = new SqlDataAdapter(Query2, connection))
                {
                    da2.Fill(dt2);
                    lue_kitap.Properties.DataSource = dt2;
                    lue_kitap.Properties.DisplayMember = "KıtapAdı"; // kullanıcıya görünen değer (name)
                    lue_kitap.Properties.ValueMember = "KıtapId"; // arkada tutulan değer (ıd) -- > işlem yapılacak olan.
                }
                string Query3 = "SELECT ID AS PersonelId , TAMISIM AS IsımSoyısım FROM PERSONEL";
                DataTable dt3 = new DataTable();
                using (SqlDataAdapter da3 = new SqlDataAdapter(Query3, connection))
                {
                    da3.Fill(dt3);
                    lue_personel.Properties.DataSource = dt3;
                    lue_personel.Properties.DisplayMember = "IsımSoyısım";
                    lue_personel.Properties.ValueMember = "PersonelId";
                }
                string Query4 = "SELECT O.ID AS ODUNCID,U.TAMISIM AS UyeIsmı , K.BASLIK as KıtapIsmı , P.TAMISIM AS PersonelAdı , O.ODUNCTARIHI as OduncTarihi , O.IADETARIHI as IadeTarihi , O.DURUM AS Durum  " +
                    "FROM ODUNC O   " +
                    "INNER JOIN KITAPLAR K ON K.ID = O.BOOKID   " +
                    "INNER JOIN UYELER U ON U.ID = O.UYEID  " +
                    "INNER JOIN PERSONEL P ON P.ID = O.PERSONELID";
                DataTable dt4 = new DataTable();
                using (SqlDataAdapter da4 = new SqlDataAdapter(Query4, connection))
                {
                    da4.Fill(dt4);
                    gridControlOdunc.DataSource = dt4;
                }
                cmb_teslimdurumu.Items.Add(new KeyValuePair<int, string>(0, "teslim edilmedi"));
                cmb_teslimdurumu.Items.Add(new KeyValuePair<int, string>(1, "teslim edildi"));
                cmb_teslimdurumu.DisplayMember = "value";
                cmb_teslimdurumu.ValueMember = "key";
                cmb_teslimdurumu.SelectedIndex = 0;
            }
            catch (Exception ex1)
            {
                XtraMessageBox.Show($"Hata Mesajı : " + ex1.Message);
            }
            finally
            {
                connection.Close();
            }

        }
        // İÇERİDE BİRDEN FAZLA INSERT,UPDATE,DELETE İŞLEMİ YAPILIYORSA KULLANILIR
        // EĞER HER ADIM SORUNSUZ ÇALIŞMIŞSA COMMİT() YAPILIR VE TÜM DEĞİŞİKLİKLER KALICI OLUR
        // EĞER TEK BİR ADIM BİLE HATA VERİRSE ROLLBACK YAPILIR VE SANKİ İŞLEM HİÇ YAPILMAMIŞ GİBİ OLUR.

        private void KutularıTemizle()
        {
            txt_oduncıd.Clear();
            lue_kitap.Clear();
            lue_personel.Clear();
            lue_üye.Clear();
        }

        private void yenileOduncgrid()
        {
            try
            {
                string Query = "SELECT O.ID AS ODUNCID,U.TAMISIM AS UyeIsmı , K.BASLIK as KıtapIsmı , P.TAMISIM AS PersonelAdı , O.ODUNCTARIHI as OduncTarihi , O.IADETARIHI as IadeTarihi , O.DURUM as Durum " +
                    "FROM ODUNC O " +
                    "INNER JOIN KITAPLAR K ON K.ID = O.BOOKID " +
                    "INNER JOIN UYELER U ON U.ID = O.UYEID " +
                    "INNER JOIN PERSONEL P ON P.ID = O.PERSONELID ";
                DataTable dt = new DataTable();
                using (SqlDataAdapter da = new SqlDataAdapter(Query, connection))
                {
                    if (connection.State != ConnectionState.Open)
                        connection.Open();
                    da.Fill(dt);
                    gridControlOdunc.DataSource = dt;
                }
            }
            catch (Exception ex1)
            {
                XtraMessageBox.Show(ex1.Message);
            }
        }

        private void gridViewPanel_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            txt_oduncıd.Text = gridViewPanel.GetFocusedRowCellValue("ODUNCID").ToString();
            lue_kitap.Text = gridViewPanel.GetFocusedRowCellValue("KıtapIsmı").ToString();
            lue_üye.Text = gridViewPanel.GetFocusedRowCellValue("UyeIsmı").ToString();
            lue_personel.Text = gridViewPanel.GetFocusedRowCellValue("PersonelAdı").ToString();
            odunc1.Text = gridViewPanel.GetFocusedRowCellValue("OduncTarihi").ToString();
            odunc2.Text = gridViewPanel.GetFocusedRowCellValue("IadeTarihi").ToString();
            cmb_teslimdurumu.Text = gridViewPanel.GetFocusedRowCellValue("Durum").ToString();
        }



        private void btn_kaydet_Click_1(object sender, EventArgs e)
        {
            // look up editteki id değerlerini odunc tablosuna yazacağız.
            if (lue_üye.EditValue == null || lue_kitap.EditValue == null || lue_personel.EditValue == null)
            {
                XtraMessageBox.Show("Lütfen üye kitap ve personel seçiniz !");
                return;
            }
            int uyeId = Convert.ToInt32(lue_üye.EditValue);
            int kitapId = Convert.ToInt32(lue_kitap.EditValue);
            int personelId = Convert.ToInt32(lue_personel.EditValue);
            DateTime oduncTarihi = odunc1.Value;
            int durum = cmb_teslimdurumu.SelectedIndex;
            // editvalue seçilen ifadenin id değeridir.
            if (connection.State != ConnectionState.Open)
                connection.Open();
            using (SqlTransaction tr = connection.BeginTransaction()) // eğer bir alanda birden fazla UPDATE DELETE INSERT yapacaksak sqltransaction kullanılır.
            {
                try
                {
                    // lue den aldığım verileri odunc tablosuna ekleyeceğim
                    string Query = "INSERT INTO ODUNC(BOOKID,UYEID,PERSONELID,ODUNCTARIHI,DURUM) " +
                                    "VALUES(@kitapId,@uyeId,@personelId,@oduncTarihi,@durum)";
                    using (SqlCommand command = new SqlCommand(Query, connection, tr))
                    {
                        command.Parameters.AddWithValue("@kitapId", kitapId);
                        command.Parameters.AddWithValue("@uyeId", uyeId);
                        command.Parameters.AddWithValue("@personelId", personelId);
                        command.Parameters.AddWithValue("@oduncTarihi", oduncTarihi);
                        command.Parameters.AddWithValue("@durum", durum);
                        command.ExecuteNonQuery();
                    }
                    string Query2 = "UPDATE KITAPLAR " +
                                    "SET STOK = STOK - 1 " +
                                    "WHERE ID = @kitapId";
                    // odunc verildiği için stok değerini update edelim.
                    using (SqlCommand command2 = new SqlCommand(Query2, connection, tr))
                    {
                        command2.Parameters.AddWithValue("@kitapId", kitapId);
                        int result = command2.ExecuteNonQuery();
                        if (result == 0)
                            XtraMessageBox.Show("İlgili Kitap Stokta Yok !");
                    }
                    tr.Commit(); // Eğer tüm işlemler eksiksiz yapılmışsa commit edilir.
                    XtraMessageBox.Show("Ödünç İşlemi Kaydedildi !");
                    // odunc kaydımızı gridcontrole ekledik gösterelim.
                    yenileOduncgrid();
                }
                catch (Exception ex1)
                {
                    tr.Rollback();
                    XtraMessageBox.Show($"Hata Mesajı : {ex1.Message}$");
                }
                finally
                {
                    connection.Close();
                }
            }
        }
        private void btn_güncelle_Click_2(object sender, EventArgs e)
        {
            if (connection.State != ConnectionState.Open)
                connection.Open();
            try
            {
                int id = Convert.ToInt32(txt_oduncıd.Text);
                DateTime iadeTarihi = odunc2.Value;
                int durum;
                if (cmb_teslimdurumu.SelectedValue == "teslim edilmedi")
                    durum = 0;
                else
                    durum = 1;
                    string Query = "UPDATE ODUNC SET IADETARIHI = @iadeTarihi, DURUM = @durum WHERE ID = @id";
                using (SqlCommand command = new SqlCommand(Query, connection))
                {

                    command.Parameters.AddWithValue("@iadeTarihi", iadeTarihi);
                    command.Parameters.AddWithValue("@durum", durum);
                    command.Parameters.AddWithValue("@id", id);

                    int result = command.ExecuteNonQuery();

                    if (result > 0)
                    {
                        XtraMessageBox.Show("Güncelleme Yapıldı!");
                        yenileOduncgrid();
                    }
                    else
                        XtraMessageBox.Show("Güncelleme Yapılamadı!");
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                if (connection.State != ConnectionState.Open)
                    connection.Open();
            }
        }

        private void btn_sil_Click(object sender, EventArgs e)
        {
            if (connection.State != ConnectionState.Open)
                connection.Open();
            try
            {
                int id = Convert.ToInt32(txt_oduncıd.Text);
                string Query = "DELETE ODUNC WHERE ID = @id";
                using(SqlCommand command = new SqlCommand(Query,connection))
                {
                    command.Parameters.AddWithValue("@id",id);
                    int result = command.ExecuteNonQuery();
                    if (result != 0)
                    {
                        XtraMessageBox.Show("İlgili Kayıt Silindi !");
                        yenileOduncgrid();
                    }
                    else
                        XtraMessageBox.Show("İlgili Kayıt Silinemedi Tekrar Deneyiniz !");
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
        private void btn_clean_Click(object sender, EventArgs e)
        {
            KutularıTemizle();
        }

        private void checkEdit1_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_overdue.Checked == true)
            {
                if (connection.State != ConnectionState.Open)
                    connection.Open();
                try
                {
                    string Query = "SELECT O.ID AS ODUNCID,U.TAMISIM AS UyeIsmı , K.BASLIK as KıtapIsmı , " +
                        "P.TAMISIM AS PersonelAdı , O.ODUNCTARIHI as OduncTarihi , O.IADETARIHI as IadeTarihi , O.DURUM as Durum " +
                        "FROM ODUNC O " +
                        "INNER JOIN KITAPLAR K ON K.ID = O.BOOKID " +
                        "INNER JOIN UYELER U ON U.ID = O.UYEID " +
                        "INNER JOIN PERSONEL P ON P.ID = O.PERSONELID " +
                        "WHERE DURUM = 0 ";
                    DataTable dt = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(Query, connection))
                    {
                        da.Fill(dt);
                        gridControlOdunc.DataSource = dt;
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
            else
                yenileOduncgrid();

        }

        private void gridControlOdunc_Click(object sender, EventArgs e)
        {

        }
    }

}

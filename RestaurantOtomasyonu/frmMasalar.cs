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

namespace RestaurantOtomasyonu
{
    public partial class frmMasalar : Form
    {
        public frmMasalar()
        {
            InitializeComponent();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Çıkış Yapılsın Mı?", "Uyarı!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                Application.Exit();
            }
        } 
        private void btnGeri_Click_1(object sender, EventArgs e)
        {
            frmMenu frm = new frmMenu();
            this.Close();
            frm.Show();
        }

        private void btnM1_Click_1(object sender, EventArgs e)
        {
            MasaTiklamaIslemi(sender);
        }
        private void btnM2_Click(object sender, EventArgs e)
        {
            MasaTiklamaIslemi(sender);
        }

        private void btnM3_Click(object sender, EventArgs e)
        {
            MasaTiklamaIslemi(sender);
        }

        private void btnM4_Click(object sender, EventArgs e)
        {
            MasaTiklamaIslemi(sender);
        }

        private void btnM5_Click(object sender, EventArgs e)
        {
            MasaTiklamaIslemi(sender);
        }
        private void btnM6_Click_1(object sender, EventArgs e)
        {
            MasaTiklamaIslemi(sender);
        }

        private void btnM7_Click(object sender, EventArgs e)
        {
            MasaTiklamaIslemi(sender);
        }

        private void btnM8_Click(object sender, EventArgs e)
        {
            MasaTiklamaIslemi(sender);
        }

        private void btnM9_Click(object sender, EventArgs e)
        {
            MasaTiklamaIslemi(sender);
        }

        private void btnM10_Click(object sender, EventArgs e)
        {
            MasaTiklamaIslemi(sender);
        }

        private void MasaTiklamaIslemi(object sender)
        {
            Button btn = (Button)sender;
            cGenel._ButtonName = btn.Name;
            cGenel._ButtonValue = btn.Name.Replace("btnM", "");

            frmSiparis frm = new frmSiparis();
            this.Close();
            frm.Show();
        }

        cGenel gnl = new cGenel();
        private void frmMasalar_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(gnl.conString);
            // ID'ye göre sıralı çekmek her zaman daha güvenlidir
            SqlCommand cmd = new SqlCommand("Select DURUM, ID from Masalar Order By ID Asc", con);
            SqlDataReader dr = null;

            try
            {
                if (con.State == ConnectionState.Closed) con.Open();
                dr = cmd.ExecuteReader();

                cMasalar ms = new cMasalar(); // Süre metoduna erişmek için

                while (dr.Read())
                {
                    foreach (Control item in this.Controls)
                    {
                        // Buton kontrolü ve isim eşleşmesi (btnM + ID)
                        if (item is Button && item.Name == "btnM" + dr["ID"].ToString())
                        {
                            string durum = dr["DURUM"].ToString();
                            int masaId = Convert.ToInt32(dr["ID"]);

                            if (durum == "1") // BOŞ MASA
                            {
                                item.BackgroundImage = Properties.Resources.bos; // Mavi/Yeşil (Senin boş resmin)
                            }
                            else if (durum == "2") // DOLU MASA
                            {
                                item.BackgroundImage = Properties.Resources.dolu; // Kırmızı
                            }
                            else if (durum == "3") // REZERVE MASA (Beklemede)
                            {
                                item.BackgroundImage = Properties.Resources.rezerve; // Turuncu
                            }
                            else if (durum == "4") // REZERVE AÇILDI (Müşteri geldi, sipariş var)
                            {
                                // İSTEDİĞİN ÖZEL RESİM:
                                item.BackgroundImage = Properties.Resources.rezerveac;
                            }
                            else if (durum == "2") // DOLU MASA
                            {
                                item.BackgroundImage = Properties.Resources.dolu;

                                // SÜRE HESAPLAMA:
                                string gelenTarih = ms.SessionSum(2, masaId);
                                if (!string.IsNullOrEmpty(gelenTarih))
                                {
                                    DateTime baslangic = Convert.ToDateTime(gelenTarih);
                                    TimeSpan fark = DateTime.Now - baslangic;

                                    string sure = string.Format("{0}{1}{2}",
                                        fark.Days > 0 ? fark.Days + "g " : "",
                                        fark.Hours > 0 ? fark.Hours + "sa " : "",
                                        fark.Minutes + "dk");

                                    item.Text = sure + "\n\nMasa " + masaId;
                                }
                            }
                            else if (durum == "3") // REZERVE MASA
                            {
                                item.BackgroundImage = Properties.Resources.rezerve;
                                item.Text = "\n\nMasa " + masaId;
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                if (dr != null) dr.Close();
                con.Close();
            }
        }

       
    }
}
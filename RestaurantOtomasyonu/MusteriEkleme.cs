using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantOtomasyonu
{
    public partial class MusteriEkleme : Form
    {
        public MusteriEkleme()
        {
            InitializeComponent();
        }

        

        private void btnMusteriSec_Click(object sender, EventArgs e)
        {
            if (cGenel._musteriEkleme == 0)
            {
                frmRezarvasyon frm = new frmRezarvasyon();
                cGenel._musteriEkleme = 1;
                this.Close();
                frm.Show();
            }
            else if (cGenel._musteriEkleme == 1)
            {
                frmPaketSiparis frm = new frmPaketSiparis();
                cGenel._musteriEkleme = 0;
                this.Close();
                frm.Show();
            }
        }
        private void btnYeniMusteri1_Click(object sender, EventArgs e)
        {
            // Telefon numarasının geçerli bir uzunlukta olup olmadığını kontrol et
            if (txtTelefon.Text.Length > 6)
            {
                // Ad ve Soyad alanlarının boş bırakılmamasını sağla
                if (txtMusteriAdı.Text == "" || txtMusteriSoyadi.Text == "")
                {
                    MessageBox.Show("Lütfen Müşterinin Ad ve Soyad Alanlarını doldurunuz.");
                }
                else
                {
                    cMusteriler c = new cMusteriler();

                    // Müşteri daha önce bu telefonla kaydedilmiş mi kontrol et
                    bool sonuc = c.MusteriVarmi(txtTelefon.Text);

                    if (!sonuc) // Eğer kayıtlı değilse (!sonuc "false ise" demektir)
                    {
                        c.Musteriad = txtMusteriAdı.Text;
                        c.Musterisoyad = txtMusteriSoyadi.Text;
                        c.Telefon = txtTelefon.Text;
                        c.Email = txtEmail.Text;
                        c.Adres = txtAdres.Text;

                        // Müşteriyi ekle ve dönen yeni ID'yi TextBox'a yaz
                        txtMusteriNo.Text = c.musteriEkle(c).ToString();

                        if (txtMusteriNo.Text != "")
                        {
                            MessageBox.Show("Müşteri Eklendi.");
                        }
                        else
                        {
                            MessageBox.Show("Müşteri Eklenirken Bir Hata Oluştu.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Bu isimde kayıtlı bir müşteri zaten var!");
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen En az 7 Haneli bir telefon numarası giriniz.");
            }
        
    }
         private void btnMusteriGuncelle1_Click(object sender, EventArgs e)
        {
            if (txtTelefon.Text.Length > 6)
            {
                if (txtMusteriAdı.Text == "" || txtMusteriSoyadi.Text == "")
                {
                    MessageBox.Show("Lütfen Müşterinin Ad ve Soyad Alanlarını doldurunuz.");
                }
                else
                {
                    cMusteriler c = new cMusteriler();

                    c.Musteriad = txtMusteriAdı.Text;
                    c.Musterisoyad = txtMusteriSoyadi.Text;
                    c.Telefon = txtTelefon.Text;
                    c.Adres = txtAdres.Text;
                    c.Email = txtEmail.Text;


                    // Sınıfındaki property adının 'Id' olduğunu bildiğimiz için onu kullanıyoruz
                    c.Id = Convert.ToInt32(txtMusteriNo.Text);

                    // Güncelleme metodunu çağırıyoruz
                    bool sonuc = c.musteriBilgileriGuncelle(c);

                    if (sonuc) // Güncelleme başarılıysa
                    {
                        if (txtMusteriNo.Text != "")
                        {
                            MessageBox.Show("Müşteri güncellendi");
                        }
                        else
                        {
                            MessageBox.Show("Müşteri güncellenmedi!!!!!!!.");
                        }
                    }
                    else // Güncelleme başarısızsa (Metottan false döndüyse)
                    {
                        MessageBox.Show("Bu isimde kayıt bulunmakta!!!!!!!.");
                    }

                }
            }
            else
            {
                MessageBox.Show("Lütfen geçerli bir telefon numarası giriniz (En az 7 hane).");
            }

        
    }

        private void MusteriEkleme_Load(object sender, EventArgs e)
        {
            if (cGenel._musteriId > 0)
            {
                cMusteriler c = new cMusteriler();
                txtMusteriNo.Text = cGenel._musteriId.ToString();
                c.musterilerigetirID(Convert.ToInt32(txtMusteriNo.Text), txtMusteriAdı, txtMusteriSoyadi, txtTelefon, txtAdres, txtEmail);
            }
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            frmMusteriAra frm = new frmMusteriAra();
            this.Close();
            frm.Show();
        }

       
    }
    
    
}

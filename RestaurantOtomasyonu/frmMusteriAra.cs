using RestaurantOtomasyonu.restaurant_otomasyonu;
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
    public partial class frmMusteriAra : Form
    {
        public frmMusteriAra()
        {
            InitializeComponent();
        } 
        private void frmMusteriAra_Load(object sender, EventArgs e)
        {
            cMusteriler c = new cMusteriler();
            c.musterileriGetir(lvMusteriler);
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            frmMenu frm = new frmMenu();
            this.Close();
            frm.Show();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Çıkış Yapılsın Mı?", "Uyarı!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnYeniMusteri_Click(object sender, EventArgs e)
        {
            MusteriEkleme m = new MusteriEkleme();
            cGenel._musteriEkleme = 1;
            m.Show();
        }

        private void btnMusteriSec_Click(object sender, EventArgs e)
        {

        }

        private void btnMusteriGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (lvMusteriler.SelectedItems.Count > 0)
                {
                    MusteriEkleme m = new MusteriEkleme();
                    cGenel._musteriEkleme = 1;
                    cGenel._musteriId = Convert.ToInt32(lvMusteriler.SelectedItems[0].SubItems[0].Text);

                    this.Hide(); // Close yerine Hide deneyelim
                    m.Show();
                }
                else
                {
                    MessageBox.Show("Lütfen listeden bir müşteri seçiniz!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
        }

        private void txtMAd_TextChanged(object sender, EventArgs e)
        {
            cMusteriler c = new cMusteriler();
            c.musterigetirAd(lvMusteriler, txtMAd.Text);
        }

        private void btnAdisyonBul_Click(object sender, EventArgs e)
        {
            if (txtMAdisyonId.Text != "")
            {
                cGenel._AdisyonId = txtMAdisyonId.Text;
                cPaketler c = new cPaketler();

                bool sonuc = c.getCheckOpenAdditonID(Convert.ToInt32(txtMAdisyonId.Text));

                if (sonuc)
                {
                    frmBill frm = new frmBill();
                    cGenel._ServisTurNo = 2;
                    frm.Show();
                }
                else
                {
                    MessageBox.Show(txtMAdisyonId.Text + " Nolu Adisyon bulunamadı");
                }
            }
            else
            {
                MessageBox.Show("Aramak İstediğiniz Adisyonu Yazınız");
            }
        }

        private void btnSiparis_Click(object sender, EventArgs e)
        {
            frmSiparisKontrol frm = new frmSiparisKontrol();
            frm.Show();
        }
    }
}

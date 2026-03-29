using DevExpress.LookAndFeel;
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
    public partial class frmBill : Form
    {
        public frmBill()
        {
            InitializeComponent();
        }

        cSiparis cs = new cSiparis();
        int odemeTurId = 0; // Globalde tanımlı kalsın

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

        private void frmBill_Load(object sender, EventArgs e)
        {
            cPaketler ck = new cPaketler();

            // Form sıfırlama
            gbIndirim.Visible = false;
            chkIndirim.Checked = false;
            rbNakit.Checked = false;
            rbKrediKarti.Checked = false;
            rbTicket.Checked = false;

            if (cGenel._ServisTurNo == 1) // Masadan Gelen
            {
                lblAdisyonId.Text = cGenel._AdisyonId;
                cs.getByOrder(lvUrunler, Convert.ToInt32(lblAdisyonId.Text));
            }
            else if (cGenel._ServisTurNo == 2) // Paket Servis
            {
                lblAdisyonId.Text = cGenel._AdisyonId;
                int paytypeid = ck.OdemeTurIdGetir(Convert.ToInt32(lblAdisyonId.Text));

                if (paytypeid == 1) rbNakit.Checked = true;
                else if (paytypeid == 2) rbKrediKarti.Checked = true;
                else if (paytypeid == 3) rbTicket.Checked = true;

                cs.getByOrder(lvUrunler, Convert.ToInt32(lblAdisyonId.Text));
            }

            // --- HESAPLAMA ---
            if (lvUrunler.Items.Count > 0)
            {
                decimal toplam = 0;
                for (int i = 0; i < lvUrunler.Items.Count; i++)
                {
                    toplam += Convert.ToDecimal(lvUrunler.Items[i].SubItems[3].Text);
                }

                lblToplamTutar.Text = string.Format("{0:0.000}", toplam);
                lblOdenecek.Text = string.Format("{0:0.000}", toplam);

                // KDV başlangıçta toplam üzerinden (İndirim yokken)
                decimal kdv = toplam * 18 / 100;
                lblKdv.Text = string.Format("{0:0.000}", kdv);
            }
            txtIndirimTutari.Text = "0"; // Boş kalmasın hata verir
        }

        private void txtIndirimTutari_TextChanged(object sender, EventArgs e)
        {
            try
            {
                // Textbox boşsa 0 kabul et
                decimal indirimTutarı = string.IsNullOrEmpty(txtIndirimTutari.Text) ? 0 : Convert.ToDecimal(txtIndirimTutari.Text);
                decimal toplamTutar = Convert.ToDecimal(lblToplamTutar.Text);

                if (indirimTutarı <= toplamTutar)
                {
                    lblIndirim.Text = string.Format("{0:0.000}", indirimTutarı);

                    // Ödenecek Tutar = Toplam - İndirim
                    decimal odenecek = toplamTutar - indirimTutarı;
                    lblOdenecek.Text = string.Format("{0:0.000}", odenecek);

                    // KDV HESABI (Görseldeki gibi: Ödenecek üzerinden %18)
                    decimal kdv = odenecek * 18 / 100;
                    lblKdv.Text = string.Format("{0:0.000}", kdv);
                }
                else
                {
                    MessageBox.Show("İndirim tutarı toplam tutardan fazla olamaz!");
                    txtIndirimTutari.Text = "0";
                }
            }
            catch
            {
                lblIndirim.Text = "0.000";
            }
        }

        private void chkIndirim_CheckedChanged(object sender, EventArgs e)
        {
            if (chkIndirim.Checked)
            {
                gbIndirim.Visible = true;
                txtIndirimTutari.Clear();
            }
            else
            {
                gbIndirim.Visible = false;
                txtIndirimTutari.Text = "0"; // İndirim iptal edilirse tekrar 0 olsun
                                             // İndirim kalkınca tutarları eski haline getirmek için metodu tetikle
                txtIndirimTutari_TextChanged(sender, e);
            }
        }

        cMasalar masalar = new cMasalar();
        cRezervasyon rezerve = new cRezervasyon();
        private void btnHesapKapat_Click(object sender, EventArgs e)
        {
            if (cGenel._ServisTurNo == 1) // Masa servisi ise
            {
                cMasalar masalar = new cMasalar();
                cRezervasyon rezerve = new cRezervasyon();

                // Tıklanan masanın ID'sini alıyoruz
                int masaId = masalar.TableGetbyNumber(cGenel._ButtonName);
                int musteriId = 0;

                // Masa Rezerve (Durum 4) ise müşteri ID'sini rezervasyondan çek
                if (masalar.TableGetbyState(masaId, 4) == true)
                {
                    musteriId = rezerve.getByClientIdFromRezervasyon(masaId);
                }
                else // Rezerve değilse genel müşteri (ID: 1)
                {
                    musteriId = 1;
                }


                if (rbNakit.Checked)
                {
                    odemeTurId = 1; // Görselde == yazıyor, sen tek = yap!
                }

                if (rbKrediKarti.Checked)
                {
                    odemeTurId = 2; // Görselde == yazıyor, sen tek = yap!
                }

                if (rbTicket.Checked)
                {
                    odemeTurId = 3;
                }
               
                cOdeme odeme = new cOdeme();
                odeme.AdisyonID = Convert.ToInt32(lblAdisyonId.Text);
                odeme.OdemeTurID = odemeTurId;
                odeme.MusteriID = musteriId;
                odeme.AraToplam = Convert.ToDecimal(lblOdenecek.Text);
                odeme.KdvTutari = Convert.ToDecimal(lblKdv.Text);
                odeme.GenelToplam = Convert.ToDecimal(lblToplamTutar.Text);
                odeme.Indirim = Convert.ToDecimal(lblIndirim.Text);

                bool result = odeme.billClose(odeme);

                if (result)
                {
                    MessageBox.Show("Hesap Kapatılmıştır.");

                    // Masanın durumunu 1 (Boş) olarak değiştiriyoruz
                    masalar.setChangeTableState(Convert.ToString(masaId), 1);

                    // Rezervasyonu kapatıyoruz
                    cRezervasyon c = new cRezervasyon();
                    c.reservationClose(Convert.ToInt32(lblAdisyonId.Text));

                    // Adisyonu kapatıyoruz (Durum: 0 veya 1 - videodaki tercihe göre)
                    cAdisyon a = new cAdisyon();
                    a.adisyonKapat(Convert.ToInt32(lblAdisyonId.Text), 0);

                    // Ödeme formu kapanır ve Masalar formuna geri döner
                    this.Close();
                    frmMasalar frm = new frmMasalar();
                    frm.Show();
                }
                else
                {
                    MessageBox.Show("Hesap Kapatırken Bir Hata Oluştu.");
                }
            }
            else if (cGenel._ServisTurNo == 2) // Paket Servis ise
            {
                cOdeme odeme = new cOdeme();

                // Veritabanına gidecek olan ödeme bilgilerini formdaki kontrollerden alıyoruz
                odeme.AdisyonID = Convert.ToInt32(lblAdisyonId.Text);
                odeme.OdemeTurID = odemeTurId;
                odeme.MusteriID = 1; // Paket siparişlerde varsayılan veya seçilen müşteri ID
                odeme.AraToplam = Convert.ToDecimal(lblOdenecek.Text);
                odeme.KdvTutari = Convert.ToDecimal(lblKdv.Text);
                odeme.GenelToplam = Convert.ToDecimal(lblToplamTutar.Text);
                odeme.Indirim = Convert.ToDecimal(lblIndirim.Text);

                // Ödemeyi kaydediyoruz
                bool result = odeme.billClose(odeme);

                if (result)
                {
                    MessageBox.Show("Hesap Kapatılmıştır.");

                    // Adisyonun durumunu kapatıyoruz (0: Kapalı)
                    cAdisyon a = new cAdisyon();
                    a.adisyonKapat(Convert.ToInt32(lblAdisyonId.Text), 0);

                    // Paket siparişi kapatıyoruz (cPaketler sınıfından)
                    cPaketler p = new cPaketler();
                    p.OrderSeriveceClose(Convert.ToInt32(lblAdisyonId.Text));

                    // Formu kapatıp ana ekrana veya masalar ekranına dönüyoruz
                    this.Close();
                    frmMasalar frm = new frmMasalar(); // Veya paket servis ana formu
                    frm.Show();
                }
                else
                {
                    MessageBox.Show("Hesap Kapatırken Bir Hata Oluştu.");
                }
            }
        }

        private void btnHesapOzeti_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.ShowDialog();
        }
        Font Baslik = new Font("Verdana", 15, FontStyle.Bold);
        Font altBaslik = new Font("Verdana", 12, FontStyle.Regular);
        Font icerik = new Font("Verdana", 10);
        SolidBrush sb = new SolidBrush(Color.Black);
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            StringFormat st = new StringFormat();

            // 1. BAŞLIK KISMI (ORTALI)
            st.Alignment = StringAlignment.Center;
            // Kağıt genişliğini 800 varsayarsak 400 tam ortadır
            e.Graphics.DrawString("ŞEF AYNUR RESTAURANT", Baslik, sb, 400, 100, st);
            e.Graphics.DrawString("----------------------------", altBaslik, sb, 400, 120, st);

            // 2. İÇERİK KISMI (SOLA YASLI VE ALT ALTA)
            st.Alignment = StringAlignment.Near;
            int solHiza = 200; // Tüm listenin başlayacağı sol sınır

            // Sütun Başlıkları
            e.Graphics.DrawString("Ürün Adı              Adet              Fiyat", altBaslik, sb, solHiza, 250, st);
            e.Graphics.DrawString("--------------------------------------------------", altBaslik, sb, solHiza, 280, st);

            // Ürün Listesi
            for (int i = 0; i < lvUrunler.Items.Count; i++)
            {
                // Ürün ismi (En başta)
                e.Graphics.DrawString(lvUrunler.Items[i].SubItems[0].Text, icerik, sb, solHiza, 300 + i * 30, st);
                // Adet (Biraz sağda)
                e.Graphics.DrawString(lvUrunler.Items[i].SubItems[1].Text, icerik, sb, solHiza + 180, 300 + i * 30, st);
                // Fiyat (Daha sağda)
                e.Graphics.DrawString(lvUrunler.Items[i].SubItems[3].Text, icerik, sb, solHiza + 280, 300 + i * 30, st);
            }

            // Alt Çizgi
            int altCizgiY = 300 + 30 * lvUrunler.Items.Count;
            e.Graphics.DrawString("--------------------------------------------------", altBaslik, sb, solHiza, altCizgiY, st);

            // 3. TOPLAMLAR (TAMAMEN ALT ALTA VE AYNI HİZADA)
            int toplamlarY = altCizgiY + 30;

            e.Graphics.DrawString("İndirim Tutarı   : ---------- " + lblIndirim.Text + " TL", altBaslik, sb, solHiza, toplamlarY, st);
            e.Graphics.DrawString("KDV Tutarı       : ---------- " + lblKdv.Text + " TL", altBaslik, sb, solHiza, toplamlarY + 30, st);
            e.Graphics.DrawString("Toplam Tutar     : ---------- " + lblToplamTutar.Text + " TL", altBaslik, sb, solHiza, toplamlarY + 60, st);
            e.Graphics.DrawString("Ödediğiniz Tutar : ---------- " + lblOdenecek.Text + " TL", altBaslik, sb, solHiza, toplamlarY + 90, st);
        }
    }
}

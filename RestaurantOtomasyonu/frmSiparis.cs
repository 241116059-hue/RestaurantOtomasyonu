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
    public partial class frmSiparis : Form
    {
        public frmSiparis()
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

        private void btnGeri_Click(object sender, EventArgs e)
        {

            frmMenu frm = new frmMenu();
            this.Close();
            frm.Show();
        }
        void islem(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            switch (btn.Name)
            {
                case "btn1":
                    txtAdet.Text += (1).ToString();
                    break;
                case "btn2":
                    txtAdet.Text += (2).ToString();
                    break;
                case "btn3":
                    txtAdet.Text += (3).ToString();
                    break;
                case "btn4":
                    txtAdet.Text += (4).ToString();
                    break;
                case "btn5":
                    txtAdet.Text += (5).ToString();
                    break;
                case "btn6":
                    txtAdet.Text += (6).ToString();
                    break;
                case "btn7":
                    txtAdet.Text += (7).ToString();
                    break;
                case "btn8":
                    txtAdet.Text += (8).ToString();
                    break;
                case "btn9":
                    txtAdet.Text += (9).ToString();
                    break;
                case "btn0":
                    txtAdet.Text += (0).ToString();
                    break;
                default:
                    MessageBox.Show("Sayı Gir");
                    break;

            }
        }
        int tableId; int AdditionId;
        private void frmSiparis_Load(object sender, EventArgs e)
        {
            lblMasaNo.Text = cGenel._ButtonValue;

            cMasalar ms = new cMasalar();
            tableId = ms.TableGetbyNumber(cGenel._ButtonName);
            if(ms.TableGetbyState(tableId, 2) == true)
            {
                cAdisyon Ad = new cAdisyon();
                AdditionId = Ad.getByAddition(tableId);
                cSiparis orders = new cSiparis();
                orders.getByOrder(lvSiparisler, AdditionId);
            }
            btn1.Click += new EventHandler(islem);
            btn2.Click += new EventHandler(islem);
            btn3.Click += new EventHandler(islem);
            btn4.Click += new EventHandler(islem);
            btn5.Click += new EventHandler(islem);
            //btn5.Click += new EventHandler(islem);
            btn6.Click += new EventHandler(islem);
            btn7.Click += new EventHandler(islem);
            btn8.Click += new EventHandler(islem);
            btn9.Click += new EventHandler(islem);
            btn0.Click += new EventHandler(islem);
        }
        cUrunCesitleri Uc = new cUrunCesitleri();
        private void btnAnaYemek3_Click(object sender, EventArgs e)
        {
            Uc.getByProductTypes(lvMenu, btnAnaYemek3);
        }

        private void btnIcecek8_Click(object sender, EventArgs e)
        {
            Uc.getByProductTypes(lvMenu, btnIcecek8);
        }

        private void btnTatlilar7_Click(object sender, EventArgs e)
        {
            Uc.getByProductTypes(lvMenu, btnTatlilar7);
        }

        private void btnSalatalar6_Click(object sender, EventArgs e)
        {
            Uc.getByProductTypes(lvMenu, btnSalatalar6);
        }

        private void btnFasfod5_Click(object sender, EventArgs e)
        {
            Uc.getByProductTypes(lvMenu, btnFasfod5);
        }

        private void btnCorba1_Click(object sender, EventArgs e)
        {
            Uc.getByProductTypes(lvMenu, btnCorba1);
        }

        private void btnMakarna4_Click(object sender, EventArgs e)
        {
            Uc.getByProductTypes(lvMenu, btnMakarna4);
        }

        private void btnAraSicak2_Click(object sender, EventArgs e)
        {
            Uc.getByProductTypes(lvMenu, btnAraSicak2);
        }
        int sayac = 0; int sayac2 = 0;
        private void lvMenu_DoubleClick(object sender, EventArgs e)
        {
            if (txtAdet.Text == "")
            {
                txtAdet.Text = "1";
            }

            if (lvMenu.SelectedItems.Count > 0)
            {
                int sayac = lvSiparisler.Items.Count;
                lvSiparisler.Items.Add(lvMenu.SelectedItems[0].Text);
                lvSiparisler.Items[sayac].SubItems.Add(txtAdet.Text);
                lvSiparisler.Items[sayac].SubItems.Add(lvMenu.SelectedItems[0].SubItems[2].Text);
                lvSiparisler.Items[sayac].SubItems.Add((Convert.ToDecimal(lvMenu.SelectedItems[0].SubItems[1].Text) * Convert.ToDecimal(txtAdet.Text)).ToString());
                lvSiparisler.Items[sayac].SubItems.Add("0");
                sayac2 = lvYeniEklenenler.Items.Count;
                lvSiparisler.Items[sayac].SubItems.Add(sayac.ToString());

                lvYeniEklenenler.Items.Add(AdditionId.ToString());
                lvYeniEklenenler.Items[sayac2].SubItems.Add(lvMenu.SelectedItems[0].SubItems[2].Text);
                lvYeniEklenenler.Items[sayac2].SubItems.Add(txtAdet.Text);
                lvYeniEklenenler.Items[sayac2].SubItems.Add(tableId.ToString());
                lvYeniEklenenler.Items[sayac2].SubItems.Add(sayac2.ToString());
            }
        }

        List<string> silinler = new List<string>();
        private void btnSiparis_Click(object sender, EventArgs e)
        {
            cMasalar masa = new cMasalar();
            cAdisyon newAddition = new cAdisyon();
            cSiparis saveOrder = new cSiparis();
            frmMasalar ms = new frmMasalar();

            int guncelAdisyonId = 0;

            // 1. Masa ID kontrolü
            if (tableId == 0) tableId = masa.TableGetbyNumber(cGenel._ButtonName);

            // 2. MASA DURUMUNA GÖRE ADİSYON İŞLEMLERİ
            if (masa.TableGetbyState(tableId, 1) || masa.TableGetbyState(tableId, 3))
            {
                // Masa boş veya rezerveyse YENİ adisyon aç
                newAddition.ServisTurNo = 1;
                newAddition.MasaId = tableId;
                newAddition.PersonelId = (cGenel._personelId == 0) ? 1 : cGenel._personelId;
                newAddition.Tarih = DateTime.Now;
                newAddition.Durum = 0;

                guncelAdisyonId = newAddition.setByAdditionNew(newAddition);

                if (guncelAdisyonId > 0)
                {
                    int yeniDurum = masa.TableGetbyState(tableId, 1) ? 2 : 4;
                    masa.setChangeTableState(cGenel._ButtonName, yeniDurum);
                }
            }
            else
            {
                // Masa doluysa MEVCUT adisyonu getir
                guncelAdisyonId = newAddition.getByAddition(tableId);
            }

            // 3. SİPARİŞ KAYDETME (ID 0'DAN BÜYÜKSE ÇALIŞMALI)
            if (guncelAdisyonId > 0)
            {
                this.AdditionId = guncelAdisyonId;
                cGenel._AdisyonId = guncelAdisyonId.ToString();

                if (lvSiparisler.Items.Count > 0)
                {
                    for (int i = 0; i < lvSiparisler.Items.Count; i++)
                    {
                        // Sadece yeni eklenenleri (SubItems[4] == "0") kaydet
                        if (lvSiparisler.Items[i].SubItems[4].Text == "0")
                        {
                            saveOrder.AdisyonId = guncelAdisyonId;
                            saveOrder.UrunId = Convert.ToInt32(lvSiparisler.Items[i].SubItems[2].Text);
                            saveOrder.Adet = Convert.ToInt32(lvSiparisler.Items[i].SubItems[1].Text);
                            saveOrder.MasaId = tableId;
                            saveOrder.setSaveOrder(saveOrder);
                        }
                    }
                }

                // İşlem başarılı, masalara dön
                this.Close();
                ms.Show();
            }
            else
            {
                // Eğer guncelAdisyonId hala 0 ise buraya düşer
                MessageBox.Show("Adisyon ID alınamadı! Lütfen veritabanını veya personel girişini kontrol edin.");
            }
        }

        private void lvSiparisler_DoubleClick(object sender, EventArgs e)
        {
            if (lvSiparisler.SelectedItems.Count > 0)
            {
                if (lvSiparisler.SelectedItems[0].SubItems[4].Text != "0")
                {
                    cSiparis saveOrder = new cSiparis();
                    int satisId = Convert.ToInt32(lvSiparisler.SelectedItems[0].SubItems[4].Text);

                    saveOrder.setDeleteOrder(satisId);
                }
                else
                {
                    
                    for (int i = lvYeniEklenenler.Items.Count - 1; i >= 0; i--)
                    {
                      
                        if (lvYeniEklenenler.Items[i].SubItems[4].Text == lvSiparisler.SelectedItems[0].SubItems[5].Text)
                        {
                            lvYeniEklenenler.Items.RemoveAt(i);
                        }
                    }
                }

                lvSiparisler.Items.RemoveAt(lvSiparisler.SelectedItems[0].Index);

                MessageBox.Show("Ürün başarıyla çıkarıldı.");
            }
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            if (txtAra.Text == "")
            {
                txtAra.Text = "";
            }
            else 
            { 
            cUrunCesitleri cu = new cUrunCesitleri();
            cu.getByProductSearch(lvMenu, Convert.ToInt32(txtAra.Text));
            }
        }

        private void btnOdeme_Click(object sender, EventArgs e)
        {
            cGenel._ServisTurNo = 1;
            cGenel._AdisyonId =AdditionId.ToString();
            frmBill frm = new frmBill();
            this.Close();
            frm.Show();
        }
    }

}
        
    


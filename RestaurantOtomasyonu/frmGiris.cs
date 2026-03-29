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
    public partial class frmGiris : Form
    {
        public frmGiris()
        {
            InitializeComponent();
        }
        
        private void frmGiris_Load(object sender, EventArgs e)
        {

            cPersoneller p = new cPersoneller();
            p.personelGetbyInformation(comYetkili);
        }
        private void btnGiris_Click(object sender, EventArgs e)
        {
            cGenel gnl = new cGenel();
            cPersoneller p = new cPersoneller();
            bool result = p.personelEntryControl(txtSifre.Text, cGenel._personelId);
            if (result)
            {
                cPersonelHareketleri ch = new cPersonelHareketleri();
                ch.PersonelId = cGenel._personelId;
                ch.Islem = "Giriş Yapıldı";
                ch.Tarih = DateTime.Now;
                ch.PersonelActionSave(ch);


                this.Hide();
                frmMenu menu = new frmMenu();
                menu.Show();
            }
            else
            {
                MessageBox.Show("Yetkili Veya Şifre Yanlış", "Uyarı!", MessageBoxButtons.OK, MessageBoxIcon.Stop);

            }
        }

        private void comYetkili_SelectedIndexChanged(object sender, EventArgs e)
        {
            cPersoneller p = (cPersoneller)comYetkili.SelectedItem;
            cGenel._personelId = p.PersonelId;
            cGenel._gorevId= p.PersonelGorevId;
        }
        private void btnCikis_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Çıkış Yapılsın Mı?", "Uyarı!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}

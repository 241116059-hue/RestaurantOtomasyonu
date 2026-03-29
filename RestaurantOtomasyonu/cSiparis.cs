using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantOtomasyonu
{
        internal class cSiparis
        {
            cGenel gnl = new cGenel();

            #region Fields
            private int _id;
            private int _adisyonId;
            private int _urunId;
            private int _adet;
            private int _masaId;
            #endregion

            #region Properties
            public int Id { get => _id; set => _id = value; }
            public int AdisyonId { get => _adisyonId; set => _adisyonId = value; }
            public int UrunId { get => _urunId; set => _urunId = value; }
            public int Adet { get => _adet; set => _adet = value; }
            public int MasaId { get => _masaId; set => _masaId = value; }
        #endregion

        // 20. Videodaki Sipariş Kayıt Metodu
        public bool setSaveOrder(cSiparis Bilgiler)
        {
            bool sonuc = false;
            SqlConnection con = new SqlConnection(gnl.conString);
            // Satislar tablosundaki DURUM kolonuna da 0 (hazırlanıyor/yeni) gönderelim
            SqlCommand cmd = new SqlCommand("INSERT INTO Satislar (ADISYONID, URUNID, ADET, MASAID, DURUM) VALUES (@AdisyonNo, @UrunId, @Adet, @MasaId, 0)", con);

            try
            {
                if (con.State == ConnectionState.Closed) con.Open();
                cmd.Parameters.Add("@AdisyonNo", SqlDbType.Int).Value = Bilgiler.AdisyonId;
                cmd.Parameters.Add("@UrunId", SqlDbType.Int).Value = Bilgiler.UrunId;
                cmd.Parameters.Add("@Adet", SqlDbType.Int).Value = Bilgiler.Adet;
                cmd.Parameters.Add("@MasaId", SqlDbType.Int).Value = Bilgiler.MasaId;

                sonuc = cmd.ExecuteNonQuery() > 0;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Satislar Yazma Hatası: " + ex.Message);
            }
            finally { con.Close(); }
            return sonuc;
        }

        // Siparişleri Listeleme Metodu
        public void getByOrder(ListView lv, int AdisyonId)
            {
                SqlConnection con = new SqlConnection(gnl.conString);
                // DİYAGRAM UYUMU: Satislar ve urunler tabloları join edildi
                SqlCommand cmd = new SqlCommand("Select URUNAD, FIYAT, Satislar.ID, Satislar.URUNID, Satislar.ADET From Satislar Inner Join urunler on Satislar.URUNID=urunler.ID Where ADISYONID=@AdisyonId", con);
                SqlDataReader dr = null;
                cmd.Parameters.Add("@AdisyonId", SqlDbType.Int).Value = AdisyonId;

                try
                {
                    if (con.State == ConnectionState.Closed) con.Open();
                    dr = cmd.ExecuteReader();
                    int sayac = 0;
                    while (dr.Read())
                    {
                        lv.Items.Add(dr["URUNAD"].ToString());
                        lv.Items[sayac].SubItems.Add(dr["ADET"].ToString());
                        lv.Items[sayac].SubItems.Add(dr["URUNID"].ToString());
                        lv.Items[sayac].SubItems.Add((Convert.ToDecimal(dr["FIYAT"]) * Convert.ToDecimal(dr["ADET"])).ToString());
                        lv.Items[sayac].SubItems.Add(dr["ID"].ToString());
                        sayac++;
                    }
                }
                catch (SqlException ex) { MessageBox.Show("Sipariş Listeleme Hatası: " + ex.Message); }
                finally { if (dr != null) dr.Close(); con.Close(); }
            }

        public void setDeleteOrder(int satisId)
        {
            SqlConnection con = new SqlConnection(gnl.conString);
            // Diyagramındaki Satislar tablosu ve ID kolonuyla tam uyumlu
            SqlCommand cmd = new SqlCommand("DELETE FROM Satislar WHERE ID = @SatisID", con);

            try
            {
                cmd.Parameters.Add("@SatisID", SqlDbType.Int).Value = satisId;

                if (con.State == ConnectionState.Closed) con.Open();

                int sonuc = cmd.ExecuteNonQuery();

                // Opsiyonel: Silinip silinmediğini kontrol etmek istersen
                if (sonuc > 0)
                {
                    // Başarıyla silindi
                }
            }
            catch (SqlException ex)
            {
                System.Windows.Forms.MessageBox.Show("Silme işlemi sırasında hata oluştu: " + ex.Message);
            }
            finally
            {
                // Önce kapat sonra hafızadan temizle (En güvenli yol)
                if (con.State == ConnectionState.Open) con.Close();
                con.Dispose();
            }
        }
        public decimal GenelToplamBul(int musteriId)
        {
            decimal geneltoplam = 0;
            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand cmd = new SqlCommand("SELECT SUM(dbo.Satislar.ADET * dbo.Urunler.FIYAT) AS fiyat FROM dbo.Musteriler INNER JOIN dbo.paketSiparis ON dbo.Musteriler.ID = dbo.paketSiparis.MUSTERIID INNER JOIN dbo.Adisyonlar ON dbo.Adisyonlar.ID = dbo.paketSiparis.AdisyonId INNER JOIN dbo.Satislar ON dbo.Adisyonlar.ID = dbo.Satislar.ADISYONID INNER JOIN dbo.urunler ON dbo.Satislar.URUNID = dbo.Urunler.ID Where(dbo.paketSiparis.MUSTERIID = @musteriId) AND(dbo.paketSiparis.DURUM = 1)" ,con);
            cmd.Parameters.Add("musteriId",SqlDbType.Int).Value=musteriId;
            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                geneltoplam = Convert.ToDecimal(cmd.ExecuteScalar());
            }
            catch (SqlException ex)
            {
                string hata = ex.Message;
            }
            finally
            {
                con.Dispose();
                con.Close();
            }
            return geneltoplam;
        }
    }
    
}

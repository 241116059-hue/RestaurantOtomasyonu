using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantOtomasyonu
{
    class cAdisyon
    {
        cGenel gnl = new cGenel();

        #region Fields
        private int _ID;
        private int _ServisTurNo;
        private decimal _Tutar;
        private DateTime _Tarih;
        private int _MasaId;
        private int _PersonelId;
        private int _Durum;
        #endregion

        #region Properties
        public int ID { get => _ID; set => _ID = value; }
        public int ServisTurNo { get => _ServisTurNo; set => _ServisTurNo = value; }
        public decimal Tutar { get => _Tutar; set => _Tutar = value; }
        public DateTime Tarih { get => _Tarih; set => _Tarih = value; }
        public int MasaId { get => _MasaId; set => _MasaId = value; }
        public int PersonelId { get => _PersonelId; set => _PersonelId = value; }
        public int Durum { get => _Durum; set => _Durum = value; }
        #endregion

        // Aktif olan (ödenmemiş) adisyon numarasını getirir
        public int getByAddition(int MasaId)
        {
            int adisyonId = 0;
            SqlConnection con = new SqlConnection(gnl.conString);
            // Diyagrama göre: MASAID ve Durum=0 (Açık)
            // MASAID ve Durum=0 (Açık olanı getir)
            SqlCommand cmd = new SqlCommand("Select ID From Adisyonlar Where MASAID=@MasaId AND Durum=0 Order by ID desc", con);
            cmd.Parameters.Add("@MasaId", SqlDbType.Int).Value = MasaId;

            try
            {
                if (con.State == ConnectionState.Closed) con.Open();
                object result = cmd.ExecuteScalar();
                if (result != null) adisyonId = Convert.ToInt32(result);
            }
            catch (SqlException ex) { MessageBox.Show("Adisyon ID Çekme Hatası: " + ex.Message); }
            finally { con.Close(); }

            return adisyonId;
        }

        // Yeni adisyon açma
        public int setByAdditionNew(cAdisyon Bilgiler)
        {
            int yeniID = 0;
            SqlConnection con = new SqlConnection(gnl.conString);
            // Sorgunun sonuna eklenen SELECT SCOPE_IDENTITY() hayati önem taşır!
            SqlCommand cmd = new SqlCommand("INSERT INTO Adisyonlar (SERVISTURNO, TARIH, MASAID, PERSONELID, Durum) VALUES (@ServisTurNo, @Tarih, @MasaId, @PersonelId, 0); SELECT SCOPE_IDENTITY()", con);

            try
            {
                if (con.State == ConnectionState.Closed) con.Open();

                cmd.Parameters.Add("@ServisTurNo", SqlDbType.Int).Value = Bilgiler.ServisTurNo;
                cmd.Parameters.Add("@Tarih", SqlDbType.DateTime).Value = Bilgiler.Tarih;
                cmd.Parameters.Add("@MasaId", SqlDbType.Int).Value = Bilgiler.MasaId;
                cmd.Parameters.Add("@PersonelId", SqlDbType.Int).Value = Bilgiler.PersonelId;

                // ExecuteScalar ile yeni oluşan ID'yi çekiyoruz
                object donenDeger = cmd.ExecuteScalar();
                if (donenDeger != null)
                {
                    yeniID = Convert.ToInt32(donenDeger);
                }
            }
            catch (SqlException ex)
            {
                // "ID alınamadı" uyarısından önce asıl hatayı burada göreceğiz
                MessageBox.Show("SQL SİSTEM HATASI: " + ex.Message + "\nHata Kodu: " + ex.Number);
            }
            finally { con.Close(); }

            return yeniID; // Artık 0 değil, gerçek ID dönecek
        }
        public void adisyonKapat(int adisyonID, int durum)
        {
            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand cmd = new SqlCommand("Update adisyonlar set durum = @durum where ID=@adisyonId", con);

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                cmd.Parameters.Add("adisyonId", SqlDbType.Int).Value = adisyonID;
                cmd.Parameters.Add("durum", SqlDbType.Int).Value = durum;
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                string hata = ex.Message;
                throw;
            }
            finally
            {
                con.Dispose();
                con.Close();
            }
        }

        public int paketAdisyonIdbulAdedi()
        {
            int miktar = 0;

            SqlConnection con = new SqlConnection(gnl.conString);
            // Durumu 0 (Açık) ve Servis Türü 2 (Paket Servis) olan adisyonları sayar
            SqlCommand cmd = new SqlCommand("Select count(*) as Sayi from Adisyonlar where (Durum=0) and (SERVISTURNO=2)", con);

            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }

            try
            {
                // ExecuteScalar tek bir değer (count sonucu) döndüğü için kullanılır
                miktar = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (SqlException ex)
            {
                string hata = ex.Message;
                throw; // Hatayı yukarı fırlatır
            }
            finally
            {
                con.Close(); // Bağlantıyı her durumda kapatır
            }

            return miktar;
        }
        public void acikPaketAdisyonlar(ListView lv)
        {
            lv.Items.Clear();

            SqlConnection con = new SqlConnection(gnl.conString);
            // Üç tabloyu birleştirerek Müşteri ID, Ad-Soyad ve Adisyon ID bilgilerini getirir
            SqlCommand cmd = new SqlCommand("Select paketSiparis.MUSTERIID, Musteriler.Ad + ' ' + Musteriler.Soyad as Musteri, Adisyonlar.ID " +
                "from paketSiparis Inner Join Musteriler on Musteriler.ID = paketSiparis.MUSTERIID " +
                "Inner join Adisyonlar on Adisyonlar.ID = paketSiparis.ADISYONID " +
                "where Adisyonlar.Durum=0", con);

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                SqlDataReader dr = cmd.ExecuteReader();
                int sayac = 0;

                while (dr.Read())
                {
                    // ListView'e Müşteri ID ekle
                    lv.Items.Add(dr["MUSTERIID"].ToString());
                    // Alt öğe olarak Müşteri Ad Soyad ekle
                    lv.Items[sayac].SubItems.Add(dr["Musteri"].ToString());
                    // Alt öğe olarak Adisyon ID ekle
                    lv.Items[sayac].SubItems.Add(dr["ID"].ToString());

                    sayac++;
                }
                dr.Close();
            }
            catch (SqlException ex)
            {
                string hata = ex.Message;
                MessageBox.Show("Hata oluştu: " + hata);
            }
            finally
            {
                con.Close();
            }
        }
        public int musterininsonadisyonId(int musteriId)
        {
            int sonuc = 0;
            SqlConnection con = new SqlConnection(gnl.conString);
            // Hata düzeltildi: pakerSiparis -> paketSiparis | ExecuteNonQuery -> ExecuteScalar
            SqlCommand cmd = new SqlCommand("Select Adisyonlar.ID from Adisyonlar Inner join paketSiparis on paketSiparis.ADISYONID=Adisyonlar.ID where paketSiparis.durum=0 and Adisyonlar.durum=0 and paketSiparis.MUSTERIID=@musteriId", con);

            try
            {
                if (con.State == ConnectionState.Closed) con.Open();
                cmd.Parameters.Add("@musteriId", SqlDbType.Int).Value = musteriId;

                object obj = cmd.ExecuteScalar();
                if (obj != null)
                {
                    sonuc = Convert.ToInt32(obj);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Son Adisyon ID Hatası: " + ex.Message);
            }
            finally { con.Close(); }

            return sonuc;
        }
        public void musteriDetaylar(ListView lv, int musteriId)
        {
            lv.Items.Clear();
            SqlConnection con = new SqlConnection(gnl.conString);

            // Sorgunun içine DECLARE yazmana gerek yok, @musteriId kalmalı.
            SqlCommand cmd = new SqlCommand("Select paketSiparis.MUSTERIID, paketSiparis.ADISYONID, Musteriler.AD, Musteriler.SOYAD, CONVERT(varchar(10), Adisyonlar.TARIH, 104) as tarih from Adisyonlar Inner join paketSiparis on Adisyonlar.ID = paketSiparis.ADISYONID Inner join Musteriler on Musteriler.ID = paketSiparis.MUSTERIID where Adisyonlar.SERVISTURNO = 2 and Adisyonlar.Durum = 1 and paketSiparis.MUSTERIID = @musteriId", con);

            // HATA ALMAMAK İÇİN EN ÖNEMLİ SATIR BURASI:
            cmd.Parameters.Add("@musteriId", SqlDbType.Int).Value = musteriId;

            try
            {
                if (con.State == ConnectionState.Closed) con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                int sayac = 0;

                while (dr.Read())
                {
                    lv.Items.Add(dr["MUSTERIID"].ToString());
                    lv.Items[sayac].SubItems.Add(dr["AD"].ToString());
                    lv.Items[sayac].SubItems.Add(dr["SOYAD"].ToString());
                    lv.Items[sayac].SubItems.Add(dr["tarih"].ToString());
                    lv.Items[sayac].SubItems.Add(dr["ADISYONID"].ToString());
                    sayac++;
                }
                dr.Close();
            }
            catch (SqlException ex)
            {
                // Kod hata verirse burası çalışır ve sana nedenini söyler
                MessageBox.Show("Veritabanı Hatası: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
    }

}

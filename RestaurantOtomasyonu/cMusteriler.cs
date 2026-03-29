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
    class cMusteriler
        {
            cGenel gnl = new cGenel();
        // Field (Alanlar)
        #region Fields
        private int _id;
        private string _musteriad;
        private string _musterisoyad;
        private string _telefon;
        private string _adres;
        private string _email;
        #endregion

        // Properties (Özellikler)
        #region Properties
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Musteriad
        {
            get { return _musteriad; }
            set { _musteriad = value; }
        }

        public string Musterisoyad
        {
            get { return _musterisoyad; }
            set { _musterisoyad = value; }
        }

        public string Telefon
        {
            get { return _telefon; }
            set { _telefon = value; }
        }

        public string Adres
        {
            get { return _adres; }
            set { _adres = value; }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }
        #endregion
        public bool MusteriVarmi(string tlf)
        {
            bool sonuc = false;

            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "MusteriVarmi"; // SQL'deki Stored Procedure adı
            cmd.CommandType = CommandType.StoredProcedure; // Dikkat: Sorgu değil Procedure

            // Parametreler
            cmd.Parameters.Add("@telefon", SqlDbType.VarChar).Value = tlf;
            cmd.Parameters.Add("@sonuc", SqlDbType.Int);
            cmd.Parameters["@sonuc"].Direction = ParameterDirection.Output; // Dışarı değer döndüren parametre

            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }

            try
            {
                cmd.ExecuteNonQuery();
                // SQL'den gelen 1 veya 0 değerini True/False'a çeviriyoruz
                sonuc = Convert.ToBoolean(cmd.Parameters["@sonuc"].Value);
            }
            catch (SqlException ex)
            {
                string hata = ex.Message;
            }
            finally
            {
                con.Close();
            }

            return sonuc;
        }
        public int musteriEkle(cMusteriler m)
        {
            int sonuc = 0;
            SqlConnection con = new SqlConnection(gnl.conString);

            // Sorgu: Müşteriyi ekle ve hemen ardından oluşan yeni ID'yi (Identity) geri döndür
            SqlCommand cmd = new SqlCommand("Insert Into Musteriler(AD, SOYAD, TELEFON, ADRES, EMAIL) values(@ad, @soyad, @telefon, @adres, @email); select SCOPE_IDENTITY()", con);

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                // Parametreler (VarChar olarak düzeltildi, çünkü isim ve telefon metindir)
                cmd.Parameters.Add("@ad", SqlDbType.VarChar).Value = m.Musteriad;
                cmd.Parameters.Add("@soyad", SqlDbType.VarChar).Value = m.Musterisoyad;
                cmd.Parameters.Add("@telefon", SqlDbType.VarChar).Value = m.Telefon;
                cmd.Parameters.Add("@adres", SqlDbType.VarChar).Value = m.Adres;
                cmd.Parameters.Add("@email", SqlDbType.VarChar).Value = m.Email;

                // ExecuteScalar kullanarak dönen ID'yi alıyoruz
                sonuc = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (SqlException ex)
            {
                string hata = ex.Message;
            }
            finally
            {
                con.Close();
            }

            return sonuc;
        }
        public bool musteriBilgileriGuncelle(cMusteriler m)
        {
            bool sonuc = false;

            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand cmd = new SqlCommand("Update Musteriler set AD=@ad, SOYAD=@soyad, TELEFON=@telefon, ADRES=@adres, EMAIL=@email where ID=@musteriId", con);

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                cmd.Parameters.Add("@ad", SqlDbType.VarChar).Value = m._musteriad;
                cmd.Parameters.Add("@soyad", SqlDbType.VarChar).Value = m._musterisoyad;
                cmd.Parameters.Add("@telefon", SqlDbType.VarChar).Value = m._telefon;
                cmd.Parameters.Add("@adres", SqlDbType.VarChar).Value = m._adres;
                cmd.Parameters.Add("@email", SqlDbType.VarChar).Value = m._email;
                cmd.Parameters.Add("@musteriId", SqlDbType.Int).Value = m._id;

                sonuc = Convert.ToBoolean(cmd.ExecuteNonQuery());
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

            return sonuc;
        }
        public void musterileriGetir(ListView lv)
        {
            lv.Items.Clear();

            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand cmd = new SqlCommand("select * from Musteriler", con);

            SqlDataReader dr = null;

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                dr = cmd.ExecuteReader();

                int sayac = 0;
                while (dr.Read())
                {
                    lv.Items.Add(dr["ID"].ToString());
                    lv.Items[sayac].SubItems.Add(dr["AD"].ToString());
                    lv.Items[sayac].SubItems.Add(dr["SOYAD"].ToString())
                        ; lv.Items[sayac].SubItems.Add(dr["TELEFON"].ToString());
                    lv.Items[sayac].SubItems.Add(dr["ADRES"].ToString());
                    lv.Items[sayac].SubItems.Add(dr["EMAIL"].ToString());

                    sayac++; // Bir sonraki satıra geçebilmek için sayacı artırıyoruz
                }
            }
            catch (SqlException ex)
            {
                string hata = ex.Message;
            }
            finally
            {
                dr.Close();
                con.Dispose();
                con.Close();
            }
        }
        //müşterileri id ya göre getir
        public void musterilerigetirID(int musteriId, TextBox ad, TextBox soyad, TextBox tlf, TextBox adres, TextBox email)
        {
            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand cmd = new SqlCommand("select * from Musteriler where ID=@musteriID", con);

            SqlDataReader dr = null;
            cmd.Parameters.Add("musteriID", SqlDbType.Int).Value = musteriId;

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    ad.Text = dr["AD"].ToString();
                    soyad.Text = dr["SOYAD"].ToString();
                    tlf.Text = dr["TELEFON"].ToString();
                    adres.Text = dr["ADRES"].ToString();
                    email.Text = dr["EMAIL"].ToString();
                }
            }
            catch (Exception ex)
            {
                string hata = ex.Message;// Hata yönetimi için buraya bir MessageBox ekleyebilirsin
                // MessageBox.Show(ex.Message);
            }
            finally
            {
                dr.Close();
                con.Dispose();
                con.Close();
            }
        }
        public void musterigetirAd(ListView lv, string musteriAd)
        {
            // Önce listeyi temizle ki üst üste binmesin
            lv.Items.Clear();

            SqlConnection con = new SqlConnection(gnl.conString);
            // LIKE sorgusu ile aranan kelimeyle başlayanları getirir
            SqlCommand cmd = new SqlCommand("select * from Musteriler where AD like @musteriAd + '%' ", con);

            SqlDataReader dr = null;
            cmd.Parameters.Add("musteriAd", SqlDbType.VarChar).Value = musteriAd;

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                dr = cmd.ExecuteReader();
                int sayac = 0;

                while (dr.Read())
                {
                    // İlk sütuna ID'yi ekle
                    lv.Items.Add(dr["ID"].ToString());
                    // Alt öğelere (SubItems) diğer bilgileri ekle
                    lv.Items[sayac].SubItems.Add(dr["AD"].ToString());
                    lv.Items[sayac].SubItems.Add(dr["SOYAD"].ToString());
                    lv.Items[sayac].SubItems.Add(dr["TELEFON"].ToString());
                    lv.Items[sayac].SubItems.Add(dr["ADRES"].ToString());
                    lv.Items[sayac].SubItems.Add(dr["EMAIL"].ToString());

                    sayac++;
                }
            }
            catch (Exception ex)
            {
                // Hata durumunda mesaj gösterilebilir
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                dr.Close();
                con.Dispose();
                con.Close();
            }
        }
       
    }
}

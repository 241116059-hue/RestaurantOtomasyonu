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
    internal class cMasalar
    {
        cGenel gnl = new cGenel();

        // Masanın süresini (kaç dakikadır açık olduğunu) hesaplamak için tarih getirir
        public string SessionSum(int state, int masaId) // masaId'yi int yaptık
        {
            string dt = "";
            SqlConnection con = new SqlConnection(gnl.conString);

            // Sorguyu sadeleştirdik ve senin kolon isimlerine (MASAID, TARIH) uyarladık
            // Durum=0 demek "Açık Adisyon" demektir.
            string sql = "SELECT adisyonlar.TARIH FROM adisyonlar " +
                         "INNER JOIN Masalar ON adisyonlar.MASAID = Masalar.ID " +
                         "WHERE Masalar.DURUM = @durum AND adisyonlar.Durum = 0 AND Masalar.ID = @masaId";

            SqlCommand cmd = new SqlCommand(sql, con);

            try
            {
                if (con.State == ConnectionState.Closed) con.Open();

                cmd.Parameters.Add("@durum", SqlDbType.Int).Value = state; // Genelde 2 (Dolu) gönderilir
                cmd.Parameters.Add("@masaId", SqlDbType.Int).Value = masaId;

                object result = cmd.ExecuteScalar();
                if (result != DBNull.Value && result != null)
                {
                    dt = result.ToString();
                }
            }
            catch (SqlException ex)
            {
                System.Windows.Forms.MessageBox.Show("Süre çekme hatası: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
            return dt;
        }
        public bool setChangeTableState(string ButonName, int state)
        {
            bool sonuc = false;
            SqlConnection con = new SqlConnection(gnl.conString);
            // btnM1 içinden sadece '1'i alır
            string masaID = ButonName.Replace("btnM", "");

            SqlCommand cmd = new SqlCommand("Update Masalar Set DURUM=@Durum where ID=@MasaID", con);

            try
            {
                if (con.State == ConnectionState.Closed) con.Open();
                cmd.Parameters.Add("@Durum", SqlDbType.Int).Value = state;

                cmd.Parameters.Add("@MasaID", SqlDbType.Int).Value = masaID;
                sonuc = cmd.ExecuteNonQuery() > 0;
            }
            catch (SqlException ex) { MessageBox.Show("Masa Güncelleme Hatası: " + ex.Message); }
            finally { con.Close(); }

            return sonuc;
        }

        public int TableGetbyNumber(string TableValue)
        {
            if (string.IsNullOrEmpty(TableValue)) return 0;
            return Convert.ToInt32(TableValue.Replace("btnM", ""));
        }

        public bool TableGetbyState(int TableId, int state)
        {
            bool result = false;
            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand cmd = new SqlCommand("Select DURUM From Masalar Where ID=@TableId", con);
            cmd.Parameters.Add("@TableId", SqlDbType.Int).Value = TableId;

            try
            {
                if (con.State == ConnectionState.Closed) con.Open();
                object res = cmd.ExecuteScalar();
                if (res != null && Convert.ToInt32(res) == state) result = true;
            }
            catch (SqlException ex) { MessageBox.Show("Masa Durum Kontrol Hatası: " + ex.Message); }
            finally { con.Close(); }

            return result;
        }
    }
}

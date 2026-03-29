using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DevExpress.Utils.Drawing.Helpers.NativeMethods;

namespace RestaurantOtomasyonu
{
        class cOdeme
        {
        internal decimal KdvTutari;
        cGenel gnl = new cGenel();

            #region Fields
            private int _ID;
            private int _AdisyonID;
            private int _OdemeTurID;
            private decimal _AraToplam;
            private decimal _Indirim;
            private decimal _Kdv;
            private decimal _GenelToplam;
            private DateTime _Tarih;
            private int _MusteriID;
            #endregion

            #region Properties
            public int ID { get => _ID; set => _ID = value; }
            public int AdisyonID { get => _AdisyonID; set => _AdisyonID = value; }
            public int OdemeTurID { get => _OdemeTurID; set => _OdemeTurID = value; }
            public decimal AraToplam { get => _AraToplam; set => _AraToplam = value; }
            public decimal Indirim { get => _Indirim; set => _Indirim = value; }
            public decimal Kdv { get => _Kdv; set => _Kdv = value; }
            public decimal GenelToplam { get => _GenelToplam; set => _GenelToplam = value; }
            public DateTime Tarih { get => _Tarih; set => _Tarih = value; }
            public int MusteriID { get => _MusteriID; set => _MusteriID = value; }
        #endregion

        public bool billClose(cOdeme bill)
        {
            bool result = false;
            SqlConnection con = new SqlConnection(gnl.conString);

            // Sorguyu ve parametreleri daha düzenli hale getirdik
            SqlCommand cmd = new SqlCommand("Insert Into hesapOdemeleri(ADISYONID, ODEMETURID, MUSTERIID, ARATOPLAM, KDVTUTARI, INDIRIM, TOPLAMTUTAR) values(@ADISYONID, @ODEMETURID, @MUSTERIID, @ARATOPLAM, @KDVTUTARI, @INDIRIM, @TOPLAMTUTAR)", con);

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                // Parametreleri SQL sorgusundaki sırayla eklemek her zaman en güvenlisidir:
                cmd.Parameters.Add("@ADISYONID", SqlDbType.Int).Value = bill.AdisyonID;
                cmd.Parameters.Add("@ODEMETURID", SqlDbType.Int).Value = bill.OdemeTurID;
                cmd.Parameters.Add("@MUSTERIID", SqlDbType.Int).Value = bill.MusteriID;
                cmd.Parameters.Add("@ARATOPLAM", SqlDbType.Decimal).Value = bill.AraToplam;

                // BURAYA DİKKAT: bill.KdvTutari mı yoksa bill._Kdv mi? 
                // Formdan hangisini dolduruyorsan onu yazmalısın.
                cmd.Parameters.Add("@KDVTUTARI", SqlDbType.Decimal).Value = bill.KdvTutari;

                cmd.Parameters.Add("@INDIRIM", SqlDbType.Decimal).Value = bill.Indirim;
                cmd.Parameters.Add("@TOPLAMTUTAR", SqlDbType.Decimal).Value = bill.GenelToplam;

                result = Convert.ToBoolean(cmd.ExecuteNonQuery());
            }
            catch (SqlException ex)
            {
                throw ex;
            }
            finally
            {
                con.Dispose();
                con.Close();
            }

            return result;
        }
        public decimal sumTotalforClientId(int clientId)
        {
            decimal total = 0;

            SqlConnection con = new SqlConnection(gnl.conString);
            // Müşterinin toplam tutarını hesaplayan SQL sorgusu
            SqlCommand cmd = new SqlCommand("Select sum(TOPLAMTUTAR) as total from hesapOdemeleri Where MUSTERIID=@clientId", con);

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                cmd.Parameters.Add("@clientId", SqlDbType.Int).Value = clientId;

                // ExecuteScalar tek bir değer (sum sonucu) döndürdüğü için idealdir
                object result = cmd.ExecuteScalar();

                // Eğer müşterinin hiç kaydı yoksa null dönebilir, kontrol ediyoruz
                if (result != DBNull.Value && result != null)
                {
                    total = Convert.ToDecimal(result);
                }
            }
            catch (SqlException)
            {
                throw;
            }
            finally
            {
                con.Dispose();
                con.Close();
            }

            return total;
        }


    }
    
}

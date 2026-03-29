using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantOtomasyonu
{
        class cRezervasyon
        {
            cGenel gnl = new cGenel();

            #region Fields
            private int _ID;
            private int _TableId;
            private int _ClientId;
            private DateTime _Date;
            private int _ClientCount;
            private string _Description;
            private int _AdditionId;
            #endregion

            #region Properties
            public int ID { get => _ID; set => _ID = value; }
            public int TableId { get => _TableId; set => _TableId = value; }
            public int ClientId { get => _ClientId; set => _ClientId = value; }
            public DateTime Date { get => _Date; set => _Date = value; }
            public int ClientCount { get => _ClientCount; set => _ClientCount = value; }
            public string Description { get => _Description; set => _Description = value; }
            public int AdditionId { get => _AdditionId; set => _AdditionId = value; }
            #endregion

            // Müşteri ID'sine göre en son rezervasyon bilgisini getirir
            public int getByClientIdFromRezervasyon(int clientId)
            {
                int tableId = 0;
                SqlConnection con = new SqlConnection(gnl.conString);
                SqlCommand cmd = new SqlCommand("Select MasaId from Rezervasyonlar where MusteriId=@clientId and Durum=0 order by ID desc", con);

                try
                {
                    if (con.State == ConnectionState.Closed) con.Open();
                    cmd.Parameters.Add("@clientId", SqlDbType.Int).Value = clientId;
                    object res = cmd.ExecuteScalar();
                    if (res != null) tableId = Convert.ToInt32(res);
                }
                catch (SqlException ex) { throw ex; }
                finally { con.Dispose(); con.Close(); }

                return tableId;
            }

            // Rezervasyonu kapatır (Müşteri geldiğinde durum 1 yapılır)
            public bool reservationClose(int additionId)
            {
                bool result = false;
                SqlConnection con = new SqlConnection(gnl.conString);
                SqlCommand cmd = new SqlCommand("Update Rezervasyonlar set Durum=0 where AdisyonId=@additionId", con);

                try
                {
                    if (con.State == ConnectionState.Closed) con.Open();
                    cmd.Parameters.Add("@additionId", SqlDbType.Int).Value = additionId;
                    result = Convert.ToBoolean(cmd.ExecuteNonQuery());
                }
                catch (SqlException ex) { throw ex; }
                finally { con.Dispose(); con.Close(); }

                return result;
            }

            // Yeni rezervasyon ekleme metodu (İlerleyen derslerde hoca burayı detaylandırıyor)
            public bool rezerveEt(cRezervasyon rezerve)
            {
                bool result = false;
                SqlConnection con = new SqlConnection(gnl.conString);
                SqlCommand cmd = new SqlCommand("Insert Into Rezervasyonlar(MusteriId, MasaId, AdisyonId, KisiSayisi, Tarih, Aciklama, Durum) values(@MusteriId, @MasaId, @AdisyonId, @KisiSayisi, @Tarih, @Aciklama, 0)", con);

                try
                {
                    if (con.State == ConnectionState.Closed) con.Open();
                    cmd.Parameters.Add("@MusteriId", SqlDbType.Int).Value = rezerve._ClientId;
                    cmd.Parameters.Add("@MasaId", SqlDbType.Int).Value = rezerve._TableId;
                    cmd.Parameters.Add("@AdisyonId", SqlDbType.Int).Value = rezerve._AdditionId;
                    cmd.Parameters.Add("@KisiSayisi", SqlDbType.Int).Value = rezerve._ClientCount;
                    cmd.Parameters.Add("@Tarih", SqlDbType.DateTime).Value = rezerve._Date;
                    cmd.Parameters.Add("@Aciklama", SqlDbType.VarChar).Value = rezerve._Description;

                    result = Convert.ToBoolean(cmd.ExecuteNonQuery());
                }
                catch (SqlException ex) { throw ex; }
                finally { con.Dispose(); con.Close(); }

                return result;
            }
        }
    
}


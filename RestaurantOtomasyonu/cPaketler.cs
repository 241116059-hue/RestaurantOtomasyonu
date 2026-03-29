using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
namespace RestaurantOtomasyonu
{
    namespace restaurant_otomasyonu
    {
        class cPaketler
        {
            cGenel gnl = new cGenel();

            #region Fields
            private int _ID;
            private int _AdditionID;
            private int _ClientId;
            private string _Description;
            private int _State;
            private int _Paytypeid;
            #endregion

            #region Properties
            public int ID { get => _ID; set => _ID = value; }
            public int AdditionID { get => _AdditionID; set => _AdditionID = value; }
            public int ClientId { get => _ClientId; set => _ClientId = value; }
            public string Description { get => _Description; set => _Description = value; }
            public int State { get => _State; set => _State = value; }
            public int Paytypeid { get => _Paytypeid; set => _Paytypeid = value; }
            #endregion

            // Yeni bir paket servis siparişi ekleme
            public bool OrderSeriveceAdd(cPaketler order)
            {
                bool result = false;
                SqlConnection con = new SqlConnection(gnl.conString);
                SqlCommand cmd = new SqlCommand("Insert Into paketSiparis(ADISYONID,MUSTERIID,ODEMETURID,ACIKLAMA)values(@ADISYONID,@MUSTERIID,@ODEMETURID,@ACIKLAMA)", con);

                try
                {
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    cmd.Parameters.Add("@ADISYONID", SqlDbType.Int).Value = order._AdditionID;
                    cmd.Parameters.Add("@MUSTERIID", SqlDbType.Int).Value = order._ClientId;
                    cmd.Parameters.Add("@ODEMETURID", SqlDbType.Int).Value = order._Paytypeid;
                    cmd.Parameters.Add("@ACIKLAMA", SqlDbType.VarChar).Value = order._Description;

                    result = Convert.ToBoolean(cmd.ExecuteNonQuery());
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

                return result;
            }
            public void OrderSeriveceClose(int AdditionID)
            {
                bool result = false;
                SqlConnection con = new SqlConnection(gnl.conString);

                // Hocanın kullandığı Join'li Update sorgusu:
                SqlCommand cmd = new SqlCommand("Update paketSiparis set paketSiparis.durum=1 from paketSiparis Inner Join adisyonlar on paketSiparis.ADISYONID=adisyonlar.ID where paketSiparis.ADISYONID=@AdditionID", con);

                try
                {
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    cmd.Parameters.Add("@AdditionID", SqlDbType.Int).Value = AdditionID;

                    result = Convert.ToBoolean(cmd.ExecuteNonQuery());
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
            public int OdemeTurIdGetir(int adisyonId)
            {
                int odemeTurID = 0;

                SqlConnection con = new SqlConnection(gnl.conString);
                SqlCommand cmd = new SqlCommand("Select paketSiparis.ODEMETURID from paketSiparis Inner Join Adisyonlar on paketSiparis.ADISYONID=Adisyonlar.ID where adisyonlar.ID=@adisyonId", con);

                try
                {
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }
                    cmd.Parameters.Add("@adisyonId", SqlDbType.Int).Value = adisyonId;

                    // Tek bir değer döneceği için ExecuteScalar kullanıyoruz
                    odemeTurID = Convert.ToInt32(cmd.ExecuteScalar());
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
                return odemeTurID;
            }
            public int musteriSonAdisyonIDGetir(int musteriID)
            {
                int no = 0;

                SqlConnection con = new SqlConnection(gnl.conString);
                // Hem adisyonun hem de paket siparişin durumunun 0 (açık) olduğu kaydı getirir
                SqlCommand cmd = new SqlCommand("Select adisyonlar.ID from adisyonlar Inner Join paketSiparis on paketSiparis.ADISYONID=adisyonlar.ID where (adisyonlar.DURUM=0) and (paketSiparis.DURUM=0) and paketSiparis.MUSTERIID=@musteriID", con);

                try
                {
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }
                    cmd.Parameters.Add("@musteriID", SqlDbType.Int).Value = musteriID;

                    // ExecuteScalar ile dönen ilk sütun ve ilk satırdaki ID'yi alıyoruz
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        no = Convert.ToInt32(result);
                    }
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
                return no;
            }
            public bool getCheckOpenAdditonID(int additionID)
            {
                bool result = false;
                SqlConnection con = new SqlConnection(gnl.conString);
                // Adisyonun hem ID'sini hem de açık olup olmadığını (DURUM=0) sorguluyor
                SqlCommand cmd = new SqlCommand("Select * from adisyonlar where (DURUM=0) and (ID=@additionID)", con);

                try
                {
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    cmd.Parameters.Add("@additionID", SqlDbType.Int).Value = additionID;

                    // ExecuteReader veya ExecuteScalar yerine ExecuteNonQuery kullanılmış (Görseldeki gibi)
                    // Not: Normalde 'Select' sorguları için ExecuteScalar daha uygundur ama görselde bu şekilde tercih edilmiş.
                    result = Convert.ToBoolean(cmd.ExecuteScalar());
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

                return result;
            }
        }
    }
}

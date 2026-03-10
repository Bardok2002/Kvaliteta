using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
namespace DataAccesLayer
{
    public class Repository
    {
        string conr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

       
        public List<Postaja> GetPostaje()
        {
            List<Postaja> users = new List<Postaja>();
            string connectionString = conr;
            using (DbConnection connection = new SqlConnection(connectionString))
            using (DbCommand command = connection.CreateCommand())
            {
                command.CommandText = "SELECT * FROM Bosnjak_Postaje";
                connection.Open();
                using (DbDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(new Postaja()
                        {
                            id = (int)reader["Id"],
                            naziv = (string)reader["Naziv"]
                        });
                    }
                }
            }
            return users;

        }
        public List<Postaja_Tvar> GetPostajaTvar() 
        {
            List<Postaja_Tvar> pt = new List<Postaja_Tvar>();
            string connectionString = conr;
            using (DbConnection connection = new SqlConnection(connectionString))
            using (DbCommand command = connection.CreateCommand())
            {
                command.CommandText = "SELECT * FROM Bosnjak_Postaja_Tvari";
                connection.Open();
                using (DbDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        pt.Add(new Postaja_Tvar()
                        {
                            id = (int)reader["Id"],
                            id_postaje = (int)reader["Id_Postaje"],
                            id_tvari = (int)reader["Id_Tvari"],

                        });
                    }
                }
            }

            return pt;
        }
        public List<OneciscujucaTvar> GetTvari()
        {
            List<OneciscujucaTvar> users2 = new List<OneciscujucaTvar>();
            string connectionString = conr;
            using (DbConnection connection = new SqlConnection(connectionString))
            using (DbCommand command = connection.CreateCommand())
            {
                command.CommandText = "SELECT * FROM Bosnjak_OneciscujucaTvar";
                connection.Open();
                using (DbDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users2.Add(new OneciscujucaTvar()
                        {
                            id = (int)reader["Id"],
                            naziv = (string)reader["Naziv"]
                        });
                    }
                }
            }
            return users2;

        }
        public static string CallRestMethod(string url)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                HttpWebRequest webrequest = (HttpWebRequest)WebRequest.Create(url);
                webrequest.Method = "GET";
                webrequest.ContentType = "application/x-www-form-urlencoded";

                using (HttpWebResponse webresponse = (HttpWebResponse)webrequest.GetResponse())
                using (StreamReader responseStream = new StreamReader(webresponse.GetResponseStream(), Encoding.UTF8))
                {
                    return responseStream.ReadToEnd();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Greška prilikom poziva REST metode: " + ex.Message);
                return null;
            }
        }


        public List<Podatci> GetPodatci(int a, int b, string c, string d)
        {
            List<Podatci> podatci = new List<Podatci>();
            string url = "https://iszz.azo.hr/iskzl/rs/podatak/export/json?postaja=" + a + "&polutant=" + b + "&tipPodatka=0&vrijemeOd=" + c + "&vrijemeDo=" + d;
            string json = CallRestMethod(url);

            if (!string.IsNullOrEmpty(json))
            {
                try
                {
                    JArray json1 = JArray.Parse(json);

                    foreach (JObject item in json1)
                    {
                        Podatci podatak = new Podatci
                        {

                            vrijednost = (double)item["vrijednost"],
                            mjernaJedinica = (string)item["mjernaJedinica"],
                            vrijeme = (string)item["vrijeme"]
                        };

                        podatci.Add(podatak);
                    }
                }
                catch (JsonException ex)
                {
                    Console.WriteLine("Greška prilikom parsiranja JSON-a: " + ex.Message);

                }
            }
        

            return podatci;
        }

        
        public void DeletePostaje(int id)
        {
            string sSqlConnectionString = conr;

            

            try
            {
                using (SqlConnection oConnection = new SqlConnection(sSqlConnectionString))
                {
                    oConnection.Open();

                    using (SqlCommand oCommand = new SqlCommand("DELETE FROM Bosnjak_Favorit WHERE Id = @Id", oConnection))
                    {
                        oCommand.Parameters.AddWithValue("@Id", id);

                        int rowsAffected = oCommand.ExecuteNonQuery();

                        
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Error: " + ex.Message);
            }
            try 
            
            {
                using(SqlConnection oC = new SqlConnection(sSqlConnectionString)) 
                {
                    oC.Open();

                    using (SqlCommand oCommand = new SqlCommand("DELETE FROM Bosnjak_Favoriti WHERE Postaja_id = @Postaja_id", oC))
                    {
                        oCommand.Parameters.AddWithValue("@Postaja_id", id);

                        int rowsAffected = oCommand.ExecuteNonQuery();


                    }
                }
                
            }
            catch(Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Error: " + ex.Message);
            }
        }


        public void AzurirajPostaje(Postaja oPostaje)
        {
            string sSqlConnectionString = conr;

            using (DbConnection oConnection = new SqlConnection(sSqlConnectionString))
            using (DbCommand oCommand = oConnection.CreateCommand())
            {
                oCommand.CommandText = "INSERT INTO Bosnjak_Favorit (Id, Naziv) VALUES  ('" + oPostaje.id + "','" + oPostaje.naziv + "')";
                oConnection.Open();

                int rowsAffected = oCommand.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    
                    //System.Windows.Forms.MessageBox.Show("Postaja uspješno dodana!");
                }
                else
                {
                    
                    //System.Windows.Forms.MessageBox.Show("Greška prilikom dodavanja postaje!");
                }
            }
        }

        public void AzurirajPostaje(Postaja oPostaje, OneciscujucaTvar oneciscujucaTvar, List<Podatci> p)
        {
            string sSqlConnectionString = conr;

            using (SqlConnection oConnection = new SqlConnection(sSqlConnectionString))
            {
                oConnection.Open();

                using (SqlTransaction transaction = oConnection.BeginTransaction())
                using (SqlCommand oCommand = new SqlCommand())
                {
                    oCommand.Connection = oConnection;
                    oCommand.Transaction = transaction;

                    try
                    {
                        foreach (Podatci podatak in p)
                        {
                            oCommand.CommandText = "SELECT COUNT(*) FROM Bosnjak_Refresh_Podatci WHERE Postaja_id = @PostajaId AND Oneciscujuca_tvar_id = @OneciscujucaTvarId AND Datum_i_vrijeme = @DatumIVrijeme";
                            oCommand.Parameters.Clear();
                            oCommand.Parameters.Add(new SqlParameter("@PostajaId", oPostaje.id));
                            oCommand.Parameters.Add(new SqlParameter("@OneciscujucaTvarId", oneciscujucaTvar.id));
                            oCommand.Parameters.Add(new SqlParameter("@DatumIVrijeme", podatak.vrijeme));

                            int existingRecordsCount = (int)oCommand.ExecuteScalar();

                            if (existingRecordsCount > 0)
                            {
                                continue; 
                            }

                            oCommand.CommandText = "INSERT INTO Bosnjak_Refresh_Podatci (Postaja_id, Postaja_naziv, Oneciscujuca_tvar_id, Oneciscujuca_tvar_naziv, Vrijednost, Mjerna_jedinica, Datum_i_vrijeme) " +
                                                  "VALUES (@PostajaId, @PostajaNaziv, @OneciscujucaTvarId, @OneciscujucaTvarNaziv, @Vrijednost, @MjernaJedinica, @DatumIVrijeme)";
                            oCommand.Parameters.Clear();
                            oCommand.Parameters.Add(new SqlParameter("@PostajaId", oPostaje.id));
                            oCommand.Parameters.Add(new SqlParameter("@PostajaNaziv", oPostaje.naziv));
                            oCommand.Parameters.Add(new SqlParameter("@OneciscujucaTvarId", oneciscujucaTvar.id));
                            oCommand.Parameters.Add(new SqlParameter("@OneciscujucaTvarNaziv", oneciscujucaTvar.naziv));
                            oCommand.Parameters.Add(new SqlParameter("@Vrijednost", podatak.vrijednost));
                            oCommand.Parameters.Add(new SqlParameter("@MjernaJedinica", podatak.mjernaJedinica));
                            oCommand.Parameters.Add(new SqlParameter("@DatumIVrijeme", podatak.vrijeme));

                            int rowsAffected = oCommand.ExecuteNonQuery();

                            if (rowsAffected <= 0)
                            {
                                throw new Exception("Pogreška kod dodavanja podataka!");
                            }
                        }

                        transaction.Commit();
                        //System.Windows.Forms.MessageBox.Show("Podatci uspješno spremljeni!");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        //System.Windows.Forms.MessageBox.Show(ex.Message);
                    }
                }
            }
        }

       


        public List<Favorit> UcitajFavorite()
        {
            List<Favorit> favoriti = new List<Favorit>();

            string sSqlConnectionString = conr;
            using (DbConnection oConnection = new SqlConnection(sSqlConnectionString))
            using (DbCommand oCommand = oConnection.CreateCommand())
            {
                oCommand.CommandText = "SELECT Id, Naziv FROM Bosnjak_Favorit";
                oConnection.Open();

                using (DbDataReader oReader = oCommand.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        Favorit postaja = new Favorit
                        {
                            id = (int)oReader["Id"],
                            naziv = (string)oReader["Naziv"]
                        };

                        favoriti.Add(postaja);
                    }
                }
            }

            return favoriti;
        }

        public List<Refresh_Podatci> Ucitaj_Refresh_Podatke()
        {
            List<Refresh_Podatci> p1 = new List<Refresh_Podatci>();
            string sSqlConnectionString = conr;
            using (DbConnection oConnection = new SqlConnection(sSqlConnectionString))
            using (DbCommand oCommand = oConnection.CreateCommand())
            {
                oCommand.CommandText = "SELECT Id, Postaja_naziv, Postaja_id, Oneciscujuca_tvar_naziv, Oneciscujuca_tvar_id, Vrijednost,Mjerna_jedinica, Datum_i_vrijeme FROM Bosnjak_Refresh_Podatci";
                oConnection.Open();

                using (DbDataReader oReader = oCommand.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        Refresh_Podatci postaja = new Refresh_Podatci
                        {
                            id = (int)oReader["Id"],
                            postaja_naziv = (string)oReader["Postaja_naziv"],
                            postaja_id = (int)oReader["Postaja_id"],
                            oneciscujuca_tvar = (string)oReader["Oneciscujuca_tvar_naziv"],
                            oneciscujuca_tvar_id =(int)oReader["Oneciscujuca_tvar_id"],
                            vrijednost = (float)oReader["Vrijednost"],
                            mjerna_jedinica =(string)oReader["Mjerna_jedinica"],
                            datum_i_vrijeme= (string)oReader["Datum_i_vrijeme"]

                        };

                        p1.Add(postaja);
                    }
                }
            }

            return p1;


        }
       
        public void AzurirajPostajeFavoriti(Postaja oPostaje, OneciscujucaTvar oneciscujucaTvar, List<Podatci> p)
        {
            string sSqlConnectionString = conr;

            using (SqlConnection oConnection = new SqlConnection(sSqlConnectionString))
            {
                oConnection.Open();

                using (SqlTransaction transaction = oConnection.BeginTransaction())
                using (SqlCommand oCommand = new SqlCommand())
                {
                    oCommand.Connection = oConnection;
                    oCommand.Transaction = transaction;

                    try
                    {


                        foreach (Podatci podatak in p)
                        {
                            oCommand.CommandText = "SELECT COUNT(*) FROM Bosnjak_Favoriti WHERE Postaja_id = @PostajaId AND Oneciscujuca_tvar_id = @OneciscujucaTvarId AND Datum_i_vrijeme = @DatumIVrijeme";
                            oCommand.Parameters.Clear();
                            oCommand.Parameters.Add(new SqlParameter("@PostajaId", oPostaje.id));
                            oCommand.Parameters.Add(new SqlParameter("@OneciscujucaTvarId", oneciscujucaTvar.id));
                            oCommand.Parameters.Add(new SqlParameter("@DatumIVrijeme", podatak.vrijeme));

                            int existingRecordsCount = (int)oCommand.ExecuteScalar();

                            if (existingRecordsCount > 0)
                            {
                                continue;
                            }

                            oCommand.CommandText = "INSERT INTO Bosnjak_Favoriti ( Postaja_naziv,Postaja_id,Oneciscujuca_tvar_naziv, Oneciscujuca_tvar_id,  Vrijednost, Mjerna_jedinica, Datum_i_vrijeme) " +
                                                  "VALUES (@PostajaNaziv,@PostajaId, @OneciscujucaTvarNaziv,@OneciscujucaTvarId,  @Vrijednost, @MjernaJedinica, @DatumIVrijeme)";
                            oCommand.Parameters.Clear();
                            oCommand.Parameters.Add(new SqlParameter("@PostajaId", oPostaje.id));
                            oCommand.Parameters.Add(new SqlParameter("@PostajaNaziv", oPostaje.naziv));
                            oCommand.Parameters.Add(new SqlParameter("@OneciscujucaTvarId", oneciscujucaTvar.id));
                            oCommand.Parameters.Add(new SqlParameter("@OneciscujucaTvarNaziv", oneciscujucaTvar.naziv));
                            oCommand.Parameters.Add(new SqlParameter("@Vrijednost", podatak.vrijednost));
                            oCommand.Parameters.Add(new SqlParameter("@MjernaJedinica", podatak.mjernaJedinica));
                            oCommand.Parameters.Add(new SqlParameter("@DatumIVrijeme", podatak.vrijeme));

                            int rowsAffected = oCommand.ExecuteNonQuery();

                            if (rowsAffected <= 0)
                            {
                                throw new Exception("Pogreška kod dodavanja podataka!");
                            }
                        }

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                    }
                }
            }
        }

        public List<Refresh_Podatci> Ucitaj_Favoriti_Podatke(string naziv)
        {
            List<Refresh_Podatci> p1 = new List<Refresh_Podatci>();
            string sSqlConnectionString = conr;

            using (DbConnection oConnection = new SqlConnection(sSqlConnectionString))
            using (DbCommand oCommand = oConnection.CreateCommand())
            {
                if (naziv == "Sve")
                {
                    oCommand.CommandText = "SELECT Id, Postaja_naziv, Postaja_id, Oneciscujuca_tvar_naziv, Oneciscujuca_tvar_id, Vrijednost, Mjerna_jedinica, Datum_i_vrijeme FROM Bosnjak_Favoriti";
                }
                else
                {
                    oCommand.CommandText = "SELECT Id, Postaja_naziv, Postaja_id, Oneciscujuca_tvar_naziv, Oneciscujuca_tvar_id, Vrijednost, Mjerna_jedinica, Datum_i_vrijeme FROM Bosnjak_Favoriti WHERE Postaja_naziv = @Naziv";
                    oCommand.Parameters.Add(new SqlParameter("@Naziv", SqlDbType.VarChar) { Value = naziv });
                }

                oConnection.Open();

                using (DbDataReader oReader = oCommand.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        Refresh_Podatci postaja = new Refresh_Podatci
                        {
                            id = (int)oReader["Id"],
                            postaja_id = (int)oReader["Postaja_id"],
                            postaja_naziv = (string)oReader["Postaja_naziv"],
                            oneciscujuca_tvar_id = (int)oReader["Oneciscujuca_tvar_id"],
                            oneciscujuca_tvar = (string)oReader["Oneciscujuca_tvar_naziv"],
                            vrijednost = (float)oReader["Vrijednost"],
                            mjerna_jedinica = (string)oReader["Mjerna_jedinica"],
                            datum_i_vrijeme = (string)oReader["Datum_i_vrijeme"]
                        };

                        p1.Add(postaja);
                    }
                }
            }

            return p1;
        }



    }
}

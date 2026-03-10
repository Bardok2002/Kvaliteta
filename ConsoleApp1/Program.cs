using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccesLayer;

namespace ConsoleApp1
{
    class Program
    {
        
        static void Main()
        {
            Repository r = new Repository();
            /*List<Postaja> postaje = r.GetPostaje();
            List<OneciscujucaTvar> tvari = r.GetTvari();
            List<Postaja_Tvar> postajeTvari = r.GetPostajaTvar();


            var rezultat = from postaja in postaje
                           join pt in postajeTvari on postaja.id equals pt.id_postaje
                           join tvar in tvari on pt.id_tvari equals tvar.id
                           select new { Postaja = postaja, Tvar = tvar };

            foreach (var rez in rezultat)
            {
                Console.WriteLine($"Postaja: {rez.Postaja.naziv}, Onečišćujuća tvar: {rez.Tvar.naziv}");
            }


            List<Refresh_Podatci> rp = r.Ucitaj_Refresh_Podatke();
            List<Povijest_Postaja> pp = new List<Povijest_Postaja>();
            List<Tvari_Povijest> tp = new List<Tvari_Povijest>();


            int selectedPostajaId = 14;

            var grupiraneTvari = rp
            .Where(p => p.postaja_id == selectedPostajaId)
            .GroupBy(p => p.oneciscujuca_tvar)
            .Select(g => new
            {
                NazivTvari = g.Key,
                Vrijednosti = g.Select(p => p.vrijednost).ToList()
            })
            .ToList();

            foreach (var grupa in grupiraneTvari)
            {
                // Izračunaj srednju vrijednost za svaku tvar u grupi
                double srednjaVrijednost = grupa.Vrijednosti.Average();
                Console.WriteLine(srednjaVrijednost);
                pp.Add(new Povijest_Postaja
                {
                    NazivTvari = grupa.NazivTvari,
                    SrednjaVrijednost = srednjaVrijednost
                });
            }
            Anzuriraj();*/
            r.AnzurirajPostajeFavoriti(155);
            Console.ReadKey();
        }
        private static void Anzuriraj() 
        {
            try
            {
                Repository r = new Repository();

                Console.WriteLine("Fetching sveTvari...");
                List<OneciscujucaTvar> sveTvari = r.GetTvari();
                Console.WriteLine($"Fetched {sveTvari.Count} sveTvari.");

                Console.WriteLine("Fetching favoriti...");
                List<Favorit> favoriti = r.UcitajFavorite();
                Console.WriteLine($"Fetched {favoriti.Count} favoriti.");

                foreach (Favorit favorit in favoriti)
                {
                    Console.WriteLine($"Processing favorit with ID: {favorit.id}");
                    Postaja postaja = r.GetPostaje().FirstOrDefault(p => p.id == favorit.id);

                    if (postaja != null)
                    {
                        List<int> tvariIds = r.GetPostajaTvar().Where(x => x.id_postaje == postaja.id).Select(x => x.id_tvari).ToList();
                        List<OneciscujucaTvar> filteredTvari = sveTvari.Where(t => tvariIds.Contains(t.id)).ToList();

                        foreach (OneciscujucaTvar tvar in filteredTvari)
                        {
                            DateTime fromDate = DateTime.Today;

                            Console.WriteLine($"Fetching podatci for postaja ID: {postaja.id}, tvar ID: {tvar.id}...");
                            List<Podatci> podatci = r.GetPodatci(postaja.id, tvar.id, fromDate.ToString(), fromDate.ToString());
                            Console.WriteLine($"Fetched {podatci.Count} podatci.");

                            Console.WriteLine($"Azuriranje postaje favoriti for postaja ID: {postaja.id}, tvar ID: {tvar.id}...");
                            r.AzurirajPostajeFavoriti(postaja, tvar, podatci);
                            Console.WriteLine($"Azuriranje completed for postaja ID: {postaja.id}, tvar ID: {tvar.id}.");
                        }
                    }
                }

                Console.WriteLine("Processing completed successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }



            Console.ReadKey();
        }
    }
       

    }


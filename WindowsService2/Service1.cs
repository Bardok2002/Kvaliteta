using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using DataAccesLayer;
using System.Threading;
using System.IO;

namespace WindowsService2
{
    public partial class Service1 : ServiceBase
    {

        public Service1()
        {
            InitializeComponent();
        }
        public static void ServiceTimer()
        {
            Timer t1 = new Timer(new TimerCallback(SchedularCallback));

            DateTime zVrijeme = DateTime.MinValue;

            int sekunde = 21600;
            zVrijeme = DateTime.Now.AddSeconds(sekunde);
            if (DateTime.Now > zVrijeme)
            {
                zVrijeme = zVrijeme.AddSeconds(sekunde);
            }
            TimeSpan vrijemeO = zVrijeme.Subtract(DateTime.Now);
            string zakazano = string.Format("{0} dan(a) {1} sat(i) {2} minuta {3} sekundi", vrijemeO.Days, vrijemeO.Hours, vrijemeO.Minutes, vrijemeO.Seconds);

            WriteToFile("Servis zaapočinje sa radom  " + zakazano + " {0}");
            int vrijemeD = Convert.ToInt32(vrijemeO.TotalMilliseconds);
            t1.Change(vrijemeD, Timeout.Infinite);

            
        }
        private static void SchedularCallback(object e)
        {
            AnzurirajPodatke();
            WriteToFile("Simple Service Log: {0}");
            ServiceTimer();
            
        }

        private static void WriteToFile(string text)
        {
            string path = "C:\\Users\\anama\\OneDrive\\Radna površina\\Probno.txt";
            using (StreamWriter writer = new StreamWriter(path, true))
            {
                writer.WriteLine(text, string.Format(DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt")));

                writer.Close();
            }
        }

        private static void AnzurirajPodatke() 
        {
                WriteToFile("Započeto: ");
                Repository r = new Repository();
            
                List<OneciscujucaTvar> sveTvari = r.GetTvari();

                List<Favorit> favoriti = r.UcitajFavorite();
                foreach (Favorit favorit in favoriti)
                {
                    Postaja postaja = r.GetPostaje().FirstOrDefault(p => p.id == favorit.id);

                    if (postaja != null)
                    {
                        List<int> tvariIds = r.GetPostajaTvar().Where(x => x.id_postaje == postaja.id).Select(x => x.id_tvari).ToList();
                        List<OneciscujucaTvar> filteredTvari = sveTvari.Where(t => tvariIds.Contains(t.id)).ToList();

                        foreach (OneciscujucaTvar tvar in filteredTvari)
                        {
                            DateTime fromDate = DateTime.Today;

                           
                            List<Podatci> podatci = r.GetPodatci(postaja.id, tvar.id, fromDate.ToString(), fromDate.ToString());
                                                    
                            r.AzurirajPostajeFavoriti(postaja, tvar, podatci);
                           
                        }
                    }
                }

                WriteToFile("Završeno: ");
            
        }

        protected override void OnStart(string[] args)
        {
            WriteToFile("-servis je pokrenut");
            ServiceTimer();
        }

        protected override void OnStop()
        {
            WriteToFile("-servis je ugašen");
        }
    }
}

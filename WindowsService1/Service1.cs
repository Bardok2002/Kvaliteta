using System;
using System.Collections.Generic;
using System.IO;
using System.ServiceProcess;
using DataAccesLayer;
using System.Threading;
using System.Linq;

namespace WindowsService1
{
    public partial class Service1 : ServiceBase
    {
        private Repository r = new Repository();
        private Timer scheduler;

        public Service1()
        {
            InitializeComponent();
        }
        public static void ScheduleService()
        {
            Timer Schedular = new Timer(new TimerCallback(SchedularCallback));

            DateTime scheduledTime = DateTime.MinValue;

            int intervalSeconds = 5;
            scheduledTime = DateTime.Now.AddSeconds(intervalSeconds);
            if (DateTime.Now > scheduledTime)
            {
                scheduledTime = scheduledTime.AddSeconds(intervalSeconds);
            }
            TimeSpan timeSpan = scheduledTime.Subtract(DateTime.Now);
            string schedule = string.Format("{0} day(s) {1} hour(s) {2} minute(s) {3} seconds(s)", timeSpan.Days, timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds);

            WriteToFile("Simple Service scheduled to run after: " + schedule + " {0}");
            //Razlika između trenutnog vremena i planiranog vremena
            int dueTime = Convert.ToInt32(timeSpan.TotalMilliseconds);
            // Promjena vremena izvršavanja metode povratnog poziva.
            Schedular.Change(dueTime, Timeout.Infinite);
        }
        private static void SchedularCallback(object e)
        {
            WriteToFile("Simple Service Log: {0}");
            ScheduleService();
        }

        private static void WriteToFile(string text)
        {
            string path = @"C:\Users\anama\OneDrive\Radna površina\Probno.txt"; ;
            using (StreamWriter writer = new StreamWriter(path, true))
            {
                writer.WriteLine(string.Format(DateTime.Now.ToString("dd/MM/yyyyhh: mm:ss tt")) + text);

                writer.Close();
            }
        }

        protected override void OnStart(string[] args)
        {
            WriteToFile("-servis je pokrenut");
            ScheduleService();
        }

        protected override void OnStop()
        {
            WriteToFile("-servis je ugašen");
        }

        private void AzurirajFavorita()
        {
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
                        try
                        {
                            DateTime fromDate = DateTime.Today;

                            List<Podatci> podatci = r.GetPodatci(postaja.id, tvar.id, fromDate.ToString("dd-MM-yyyy"), fromDate.ToString("dd-MM-yyyy"));

                            r.AzurirajPostajeFavoriti(postaja, tvar, podatci);
                        }
                        catch (Exception ex)
                        {
                            WriteToFile($"Error updating favorita: {ex.Message}");
                        }
                    }
                }
            }
        }

        
    }
}


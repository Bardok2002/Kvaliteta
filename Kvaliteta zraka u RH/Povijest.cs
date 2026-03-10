using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataAccesLayer;
using FontAwesome.Sharp;

namespace Kvaliteta_zraka_u_RH
{
    public partial class Povijest : Form
    {
        Repository r = new Repository();
        BindingSource bs = new BindingSource();
        BindingSource bs1 = new BindingSource();
        BindingSource bs2 = new BindingSource();
        BindingSource bs3 = new BindingSource();
        BindingSource bs4 = new BindingSource();
        private IconButton cbtn;
        List<Tvari_Povijest> tp = new List<Tvari_Povijest>();
        List<Povijest_Postaja> pp = new List<Povijest_Postaja>();
        private IconButton currentlyOpenButton;
        List<Refresh_Podatci> rp = new List<Refresh_Podatci>();
        private Action<object, DataGridViewCellFormattingEventArgs> dataGridView2_CellFormatting;

        public Povijest()
        {
            InitializeComponent();
            List<Postaja> p = r.GetPostaje();
            List<OneciscujucaTvar> o = r.GetTvari();
            bs1.DataSource = p;
            comboBox1.DataSource = bs1;
            comboBox1.DisplayMember = "Naziv";
            bs3.DataSource = o;
            comboBox2.DataSource = bs3;
            comboBox2.DisplayMember = "Naziv";
            pictureBox5.Hide();
            AB(iconButton1, Color.AliceBlue);
        }

        private async void Povijest_Load(object sender, EventArgs e)
        {
            pictureBox5.Show();
            rp = await Task.Run(() => r.Ucitaj_Refresh_Podatke());
            pictureBox5.Hide();

            if (rp != null)
            {
                dataGridView1.Show();
                dataGridView1.AutoGenerateColumns = false;

                // Postavi izvor podataka na DataGridView
                bs.DataSource = rp;
                dataGridView1.DataSource = bs;

                // Dodaj event handler
                dataGridView1.CellFormatting += dataGridView_CellFormatting1;
                dataGridView1.CellFormatting += dataGridView1_CellFormatting;
            }
            else
            {
                dataGridView1.Hide();
            }

            dataGridView2.Hide();
            pictureBox3.Hide();
            dataGridView3.Hide();
            pictureBox4.Hide();
        }

        private void dataGridView_CellFormatting1(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value != null && e.Value is string stringValue)
            {
                e.Value = stringValue.Trim();

                e.FormattingApplied = true;
            }
        }


        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 4 && e.Value != null && e.Value is string)
            {
                string stringValue = (string)e.Value;

                if (long.TryParse(stringValue, out long timestamp))
                {
                    DateTime dateValue = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(timestamp);
                    e.Value = dateValue.ToString("dd.MM.yyyy");
                    e.FormattingApplied = true;
                }
            }
        }
       

        private async void iconButton2_Click(object sender, EventArgs e)
        {
            AB(sender, Color.AliceBlue);
            dataGridView1.Hide();
            pictureBox3.Hide();
            dataGridView3.Hide();
            pictureBox4.Hide();
            dataGridView2.AutoGenerateColumns = false;
            pictureBox5.Show();
            List<Refresh_Podatci> rp = await Task.Run(() => r.Ucitaj_Refresh_Podatke());
            pp = new List<Povijest_Postaja>();
            pictureBox5.Hide();

            Postaja selectedPostaja = (Postaja)comboBox1.SelectedItem;
            int selectedPostajaId = selectedPostaja.id;
            var grupiraneTvari = rp
                    .Where(p => p.postaja_id == selectedPostajaId)
                    .GroupBy(p => p.oneciscujuca_tvar)
                    .Select(g => new
                    {
                        NazivTvari = g.Key.Trim(),
                        Vrijednosti = g.Select(p => p.vrijednost).ToList(),
                        DatumiIVremena = g.Select(x => x.datum_i_vrijeme).ToList()
                    })
                    .ToList();

            foreach (var g in grupiraneTvari)
            {
                double sV = g.Vrijednosti.Average();
                long minTimestamp = long.Parse(g.DatumiIVremena.Min());
                long maxTimestamp = long.Parse(g.DatumiIVremena.Max());

                DateTime minDate = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(minTimestamp);
                DateTime maxDate = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(maxTimestamp);

                string dateRange = $"{minDate:dd.MM.yyyy}-{maxDate:dd.MM.yyyy}";

                pp.Add(new Povijest_Postaja
                {
                    NazivTvari = g.NazivTvari,
                    SrednjaVrijednost = sV,
                    Datum = dateRange
                });
            }

            if (pp.Count == 0)
            {
                dataGridView1.Hide();
                dataGridView2.Hide();
                pictureBox3.Show();
            }
            
            bs2.DataSource = pp;
            dataGridView2.DataSource = bs2;
            dataGridView2_CellFormatting += dataGridView_CellFormatting1;
            dataGridView2.Show();
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            AB(sender, Color.AliceBlue);
            dataGridView2.Hide();
            dataGridView1.Show();
            dataGridView3.Hide();
            pictureBox3.Hide();
            pictureBox4.Hide();
        }

        private void AB(object senderbtn, Color color)
        {
            DAB();
            if (senderbtn != null)
            {
                cbtn = (IconButton)senderbtn;
                cbtn.BackColor = Color.FromArgb(4, 82, 82);
                cbtn.ForeColor = color;
                cbtn.TextAlign = ContentAlignment.MiddleCenter;
                cbtn.IconColor = color;
                cbtn.TextImageRelation = TextImageRelation.TextBeforeImage;
                cbtn.ImageAlign = ContentAlignment.MiddleRight;

                currentlyOpenButton = cbtn;
            }
        }

        private void DAB()
        {
            if (currentlyOpenButton != null)
            {
                currentlyOpenButton.BackColor = Color.FromArgb(2, 100, 100);
                currentlyOpenButton.ForeColor = Color.AliceBlue;
                currentlyOpenButton.TextAlign = ContentAlignment.MiddleLeft;
                currentlyOpenButton.IconColor = Color.AliceBlue;
                currentlyOpenButton.TextImageRelation = TextImageRelation.ImageBeforeText;
                currentlyOpenButton.ImageAlign = ContentAlignment.MiddleLeft;
            }
        }

        private async void iconButton3_Click(object sender, EventArgs e)
        {
            AB(sender, Color.AliceBlue);
            dataGridView1.Hide();
            pictureBox3.Hide();
            dataGridView2.Hide();
            pictureBox4.Hide();
            pictureBox5.Show();
             rp = await Task.Run(() => r.Ucitaj_Refresh_Podatke());
            tp = new List<Tvari_Povijest>();
            pictureBox5.Hide();
            OneciscujucaTvar selectedTvar = (OneciscujucaTvar)comboBox2.SelectedItem;
            int idTvar = selectedTvar.id;

            var grupiranePostaje = rp.Where(x => x.oneciscujuca_tvar_id == idTvar)
                .GroupBy(x => x.postaja_naziv)
                .Select(g =>
                    new
                    {
                        NazivPostaje = g.Key.Trim(),
                        Vrijednost = g.Select(x => x.vrijednost).ToList(),
                        DatumiIVremena = g.Select(x => x.datum_i_vrijeme).ToList()
                    }).ToList();

            foreach (var g in grupiranePostaje)
            {
                double sV = g.Vrijednost.Average();
                long minTimestamp = long.Parse(g.DatumiIVremena.Min());
                long maxTimestamp = long.Parse(g.DatumiIVremena.Max());

                DateTime minDate = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(minTimestamp);
                DateTime maxDate = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(maxTimestamp);

                string dateRange = $"{minDate:dd.MM.yyyy}-{maxDate:dd.MM.yyyy}";

                tp.Add(new Tvari_Povijest
                {
                    naziv = g.NazivPostaje,
                    sv = sV,
                    datum = dateRange
                });
            }

            if (tp.Count == 0)
            {
                dataGridView1.Hide();
                dataGridView2.Hide();
                dataGridView3.Hide();
                pictureBox4.Show();
            }

            bs4.DataSource = tp;
            dataGridView3.DataSource = bs4;
            dataGridView3.Show();
        }

        private void iconButton7_Click(object sender, EventArgs e)
        {
            DAB();
            if (currentlyOpenButton == iconButton1)
            {
                pictureBox5.Visible = true;

                UpisiRefresh(rp);
                

                pictureBox5.Visible = false;
            }
            else if (currentlyOpenButton == iconButton2)
            {
                pictureBox5.Visible = true;

                UpisiPovijestPostaja(pp);

                pictureBox5.Visible = false;
            }
            else if (currentlyOpenButton == iconButton3)
            {
                pictureBox5.Visible = true;

                TvariPovijest(tp);

                pictureBox5.Visible = false;
            }

            currentlyOpenButton = null;
        }
        private void UpisiRefresh(List<Refresh_Podatci> refreshPodatciList)
        {
            string fileName = Generiraj("RefreshPodatci");
            StringBuilder fileContent = new StringBuilder();

            foreach (Refresh_Podatci r in refreshPodatciList)
            {
                fileContent.AppendLine($"Id: {r.id}, PostajaNaziv: {r.postaja_naziv.Trim()}, Vrijednost: {r.vrijednost}");
            }

            Upiši(fileName, fileContent.ToString());
        }

        private void UpisiPovijestPostaja(List<Povijest_Postaja> povijestPostajaList)
        {
            string fileName = Generiraj("PovijestPostaja");
            StringBuilder fileContent = new StringBuilder();

            foreach (Povijest_Postaja p in povijestPostajaList)
            {
                fileContent.AppendLine($"NazivTvari: {p.NazivTvari.Trim()}, SrednjaVrijednost: {p.SrednjaVrijednost}, Datum: {p.Datum}");
            }

            Upiši(fileName, fileContent.ToString());
        }

        private void TvariPovijest(List<Tvari_Povijest> tvariPovijestList)
        {
            string fileName = Generiraj("TvariPovijest");
            StringBuilder fileContent = new StringBuilder();

            foreach (Tvari_Povijest t in tvariPovijestList)
            {
                fileContent.AppendLine($"Naziv: {t.naziv.Trim()}, Sv: {t.sv}, Datum: {t.datum.Trim()}");
            }

            Upiši(fileName, fileContent.ToString());
        }

        private string Generiraj(string fileType)
        {
           
            string timestamp = DateTime.Now.ToString("ddHHyyyyHHmmss");
            return $"{fileType}_{timestamp}.txt";
        }


        private void Upiši(string ime, string content)
        {
            string desktopPut = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string dokumentPut = Path.Combine(desktopPut, "KRH");

            if (!Directory.Exists(dokumentPut))
            {
                Directory.CreateDirectory(dokumentPut);
            }

            string dokumentPut1 = Path.Combine(dokumentPut, ime);

            using (StreamWriter writer = new StreamWriter(dokumentPut1, true))
            {
                writer.WriteLine(content);
            }

            System.Diagnostics.Process.Start(dokumentPut1);
        }



    }
}

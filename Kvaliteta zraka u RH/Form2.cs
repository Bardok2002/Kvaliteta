using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataAccesLayer;

namespace Kvaliteta_zraka_u_RH
{
    public partial class Form2 : Form
    {
        private Repository r = new Repository();
        private BindingSource _combo = new BindingSource();
        private BindingSource _tableBindingSource;
        List<Refresh_Podatci> f3 = new List<Refresh_Podatci>();

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

            dataGridView1.AutoGenerateColumns = false;
            iconButton1.FlatAppearance.BorderSize = 0;
            iconButton2.FlatAppearance.BorderSize = 0;
            RefreshFavorites();
            pictureBox4.Hide();
            Tablica();
            pictureBox1.Hide();
            
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            Form3 f = new Form3();
            f.ShowDialog();
            Tablica1();
        }

        private void iconButton2_Click(object sender, EventArgs e)
        {
            
            Favorit selectedFavorit = comboBox1.SelectedItem as Favorit;
            //if (selectedFavorit == "Sve")
                Form4 f = new Form4(selectedFavorit);
                f.ShowDialog();
            
            Tablica1();
        }

        public void RefreshFavorites()
        {
            List<Favorit> favoriti = r.UcitajFavorite();
            favoriti.Insert(0, new Favorit { naziv = "Sve" });

            _combo.DataSource = favoriti;
            comboBox1.DataSource = _combo;
            comboBox1.DisplayMember = "Naziv"; 
        }
        public async void Tablica1() 
        {
            pictureBox4.Show();

            await Task.Run(() =>
            {
               

                f3 = r.Ucitaj_Favoriti_Podatke("Sve");

            });

            this.Invoke((MethodInvoker)delegate
            {

                pictureBox4.Hide();
                if (f3.Count == 0)
                {
                    pictureBox1.Show();
                    dataGridView1.Hide();
                }
                else
                {
                    dataGridView1.Show();
                    _tableBindingSource = new BindingSource();
                    _tableBindingSource.DataSource = f3;
                    dataGridView1.DataSource = _tableBindingSource;
                    dataGridView1.CellFormatting += dataGridView1_CellFormatting;
                }

            });
        }
        public async void Tablica() 
        {
            pictureBox4.Show();
            
            await Task.Run(() =>
            {
                Favorit selectedNaziv = null;

                this.Invoke((MethodInvoker)delegate
                {
                    selectedNaziv = (Favorit)comboBox1.SelectedItem;
                    
                });

                f3 = r.Ucitaj_Favoriti_Podatke(selectedNaziv.naziv);

            });

            this.Invoke((MethodInvoker)delegate
            {

                pictureBox4.Hide();
                if(f3.Count == 0) 
                {
                    pictureBox1.Show();
                    dataGridView1.Hide();
                }
                else 
                {
                    dataGridView1.Show();
                    _tableBindingSource = new BindingSource();
                    _tableBindingSource.DataSource = f3;
                    dataGridView1.DataSource = _tableBindingSource;
                    dataGridView1.CellFormatting += dataGridView1_CellFormatting;
                }
               
            });
        }

        private void iconButton3_Click(object sender, EventArgs e)
        {
            pictureBox1.Hide();
            Tablica();
        }
        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 3 && e.Value != null && e.Value is string)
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

        private void iconButton7_Click(object sender, EventArgs e)
        {
            Favoriti(f3);
           
        }
        private void Favoriti(List<Refresh_Podatci> rf)
        {
            string imt = Generiraj("Favoriti");
            StringBuilder co= new StringBuilder();
            Favorit fa = (Favorit)comboBox1.SelectedItem;


            foreach (Refresh_Podatci t in rf)
            {
                co.AppendLine(fa.naziv);
                co.AppendLine($"Naziv: {t.oneciscujuca_tvar.Trim()}, Vrijednost: {t.vrijednost}, Mjerna jedinica: {t.mjerna_jedinica}, Datum i vrijeme {t.datum_i_vrijeme} ");
            }

            Upiši(imt, co.ToString());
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

        private void iconButton4_Click(object sender, EventArgs e)
        {
            if (f3 != null)
            {
                Grafiko1 grafikonForm = new Grafiko1();


                grafikonForm.PostaviOdabranuPostaju((Favorit)comboBox1.SelectedItem);


                grafikonForm.PrijenosPodataka(f3);



                grafikonForm.Show();
            }
            else
            {
                MessageBox.Show("U tablici se ne nalazi ni jedan podatak");
            }
        }
    }
}

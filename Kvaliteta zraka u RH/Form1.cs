using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataAccesLayer;
using FontAwesome.Sharp;

namespace Kvaliteta_zraka_u_RH
{
    public partial class Form1 : Form
    {
        private Repository r = new Repository();
        private BindingSource _tableBindingSource = new BindingSource();
        private BindingSource _combo = new BindingSource();
        private BindingSource _combo1 = new BindingSource();
        private IconButton cbtn;
        private Panel p1;
        private Form ccf;
        private Panel p2;
        private List<Podatci> p3;

        public Form1()
        {
            InitializeComponent();
            p1 = new Panel();
            p1.Size = new Size(10, 63);
            panel1.Controls.Add(p1);
            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
            p2 = panel4;
            Load += Form1_Load;
            pictureBox6.Show();
        }

        //Kontrole forme
     
        private void Form1_Load(object sender, EventArgs e)
        {
            List<Postaja> postaje = r.GetPostaje();
            List<OneciscujucaTvar> ot = r.GetTvari();
            

            _combo.DataSource = postaje;
            comboBox4.DataSource = _combo;
            comboBox4.DisplayMember = "Naziv";
            AB(iconButton1, Color.AliceBlue);
            iconButton1.FlatAppearance.BorderSize = 0;
            button3.FlatAppearance.BorderSize = 0;
            iconButton5.FlatAppearance.BorderSize = 0;
            List<Favorit> favoriti = r.UcitajFavorite();

            comboBox4.SelectedIndexChanged += comboBox4_SelectedIndexChanged;

            AnzurirajComboBox3Data();
            pictureBox5.Hide();
            pictureBox6.Show();
            iconButton4.Visible = false;
            iconButton3.Visible = false;

        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            AnzurirajComboBox3Data();
        }

        private void AnzurirajComboBox3Data()
        {
          

            Postaja selectedPostaja = comboBox4.SelectedItem as Postaja;

            if (selectedPostaja != null)
            {
                List<Postaja_Tvar> pt = r.GetPostajaTvar();
                List<OneciscujucaTvar> filteredTvari = r.GetTvari().Where(x => pt.Any(ptItem => ptItem.id_postaje == selectedPostaja.id && ptItem.id_tvari == x.id))
                    .ToList();

                _combo1.DataSource = filteredTvari;
                comboBox3.DataSource = _combo1;
                comboBox3.DisplayMember = "Naziv";
            }
        }


        

        private void iconButton1_Click(object sender, EventArgs e)
        {
            dataGridView1.Show();
            pictureBox6.Show();
            AB(sender, Color.AliceBlue);

            if (ccf != null)
            {

                iconButton4.Visible = false;
                iconButton3.Visible = false;
                p2.Show();
                ccf.Close();
            }
           
        }


        private void iconButton2_Click(object sender, EventArgs e)
        {
            pictureBox6.Hide();
            AB(sender, Color.AliceBlue);
            p2.Hide();
            pictureBox3.Hide();
                      
            dataGridView1.Hide();
            pictureBox5.Hide();


            
            CF(new Form2());
         

        }


        private async void button3_Click(object sender, EventArgs e)
        {
            pictureBox6.Hide();
            pictureBox5.Show();
           
            pictureBox2.Hide();
            pictureBox3.Hide();
            iconButton4.Visible = false;
            iconButton3.Visible = false;
            await Task.Run(() =>
            {
                Postaja selectedNaziv = null;
                OneciscujucaTvar selectedNaziv2 = null;

                this.Invoke((MethodInvoker)delegate
                {
                    selectedNaziv = (Postaja)comboBox4.SelectedItem; 
                    selectedNaziv2 = (OneciscujucaTvar)comboBox3.SelectedItem;
                });

                int a = selectedNaziv.id;
                int b = selectedNaziv2.id;

                DateTime odVrijeme = dateTimePicker1.Value;
                string formattedString = odVrijeme.ToString("dd.MM.yyyy");
                DateTime doVrijeme = dateTimePicker2.Value;
                string formattedString1 = doVrijeme.ToString("dd.MM.yyyy");

                p3 = r.GetPodatci(a, b, formattedString, formattedString1);
                r.AzurirajPostaje(selectedNaziv, selectedNaziv2, p3);
            });

            this.Invoke((MethodInvoker)delegate
            {
                if (p3.Count == 0)
                {
                    pictureBox6.Show();
                }
                else
                {
                    pictureBox5.Hide();
                    _tableBindingSource = new BindingSource();
                    _tableBindingSource.DataSource = p3;
                    dataGridView1.DataSource = _tableBindingSource;
                    dataGridView1.CellFormatting += dataGridView1_CellFormatting;
                    iconButton4.Visible = true;
                    iconButton3.Visible = true;
                }
            });

           
        }
        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 2 && e.Value != null && e.Value is string)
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

                p1.BackColor = color;
                p1.Location = new Point(0, cbtn.Location.Y);
                p1.Visible = true;
                p1.BringToFront();

                icf.IconChar = cbtn.Icon;
                icf.InActiveColor = color;

                lblt.Text = cbtn.Text;

                
                if (cbtn != iconButton1)
                {
                    
                    iconButton4.Visible = false;
                    iconButton3.Visible = false;
                }
                else
                {
                    
                    iconButton4.Visible = true;
                    iconButton3.Visible = true;
                }
            }
        }

        private void DAB()
        {
            if (cbtn != null)
            {

                cbtn.BackColor = Color.Teal;
                cbtn.ForeColor = Color.AliceBlue;
                cbtn.TextAlign = ContentAlignment.MiddleLeft;
                cbtn.IconColor = Color.AliceBlue;
                cbtn.TextImageRelation = TextImageRelation.ImageBeforeText;
                cbtn.ImageAlign = ContentAlignment.MiddleLeft;
            }
        }

        private async void CF(Form cf)
        {
            try
            {
                if (ccf != null)
                {
                    ccf.Close();
                }

                ccf = cf;
                cf.TopLevel = false;
                cf.FormBorderStyle = FormBorderStyle.None;
                cf.Dock = DockStyle.Fill;

                if (cf is Form2)
                {
                    pictureBox2.Show();
                    await Task.Delay(2000);
                }
                else
                {
                    pictureBox3.Show();
                    await Task.Delay(10000);
                }

              

                TaskCompletionSource<bool> formLoaded = new TaskCompletionSource<bool>();

                EventHandler formLoadHandler = null;
                formLoadHandler = (s, e) =>
                {
                    if (!cf.IsDisposed)
                    {
                        cf.Load -= formLoadHandler;
                        panelDesktop.Controls.Add(cf);
                        panelDesktop.Tag = cf;
                        cf.BringToFront();
                        cf.Show();

                        formLoaded.SetResult(true);
                    }
                };

                cf.Load += formLoadHandler;
                cf.Show();

                await formLoaded.Task;
            }
            catch (Exception ex)
            {
                
            }
           
        }




        private void iconButton5_Click_1(object sender, EventArgs e)
        {
            Postaja selectedNaziv = (Postaja)comboBox4.SelectedItem;

            List<Favorit> favoriti = r.UcitajFavorite();

            if (favoriti.Any(postaja => postaja.id == selectedNaziv.id))
            {
                MessageBox.Show("Postaja već dodana u favorite!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                r.AzurirajPostaje(selectedNaziv);

            }
        }

        private void iconButton6_Click(object sender, EventArgs e)
        {
            pictureBox6.Hide();
            AB(sender, Color.AliceBlue);
            p2.Hide();           
            dataGridView1.Hide();
            pictureBox5.Hide();

            Povijest povijestForm = new Povijest();

                pictureBox3.Show();  
                CF(povijestForm);

        }


        private void iconButton4_Click_1(object sender, EventArgs e)
        {
            if (p3 != null)
            {
                Grafikon grafikonForm = new Grafikon();


                grafikonForm.PostaviOdabranuTvar((OneciscujucaTvar)comboBox3.SelectedItem, (Postaja)comboBox4.SelectedItem);


                grafikonForm.PrijenosPodataka(p3);



                grafikonForm.Show();
            }
            else
            {
                MessageBox.Show("U tablici se ne nalazi ni jedan podatak");
            }
        }

        private void iconButton3_Click(object sender, EventArgs e)
        {
            Postaja selectedPostaja = (Postaja)comboBox4.SelectedItem;
            OneciscujucaTvar selectedTvar = (OneciscujucaTvar)comboBox3.SelectedItem;

            List<Podatci> podatci = new List<Podatci>();
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.DataBoundItem != null)
                {
                    Podatci podatak = (Podatci)row.DataBoundItem;
                    podatci.Add(podatak);
                }
            }

            string postajaName = selectedPostaja.naziv.Replace(" ", "-").Substring(0, Math.Min(selectedPostaja.naziv.Length, 10));
            string tvarName = selectedTvar.naziv.Replace(" ", "-").Substring(0, Math.Min(selectedTvar.naziv.Length, 10));
            string timestamp = DateTime.Now.ToString("ddMMyyyyHHmmss");
            string filename = $"{postajaName}_{tvarName}_{timestamp}.txt";

            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            string put = Path.Combine(desktopPath, "KRH");
            if (!Directory.Exists(put))
            {
                Directory.CreateDirectory(put);
            }

            string put1= Path.Combine(put, filename);

            
            using (StreamWriter writer = new StreamWriter(put1, true))
            {
                writer.WriteLine($"Postaja: {selectedPostaja.naziv.Trim()}");
                writer.WriteLine($"Tvar: {selectedTvar.naziv.Trim()}");
                writer.WriteLine("Podatci:");
                foreach (Podatci podatak in podatci)
                {
                    writer.WriteLine($"{podatak.vrijeme}: {podatak.vrijednost}");
                }
            }

          
            System.Diagnostics.Process.Start(put1);
        }

        
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataAccesLayer;

namespace Kvaliteta_zraka_u_RH
{
    
    public partial class Form3 : Form
    {
        private Repository r = new Repository();
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            List<Postaja> postaje = r.GetPostaje();
            List<Favorit> favoriti = r.UcitajFavorite();
            List<string> favoriteNazivi = favoriti.Select(f => f.naziv).ToList();
            List<Postaja> postajeBezFavorita = postaje.Where(p => !favoriteNazivi.Contains(p.naziv)).ToList();
            iconButton1.FlatAppearance.BorderSize = 0;
            comboBox1.DataSource = postajeBezFavorita;
            comboBox1.DisplayMember = "Naziv";


        }

          private void iconButton1_Click(object sender, EventArgs e)
            {
                Postaja selectedNaziv = (Postaja)comboBox1.SelectedItem;

                List<Favorit> favoriti = r.UcitajFavorite();

                if (favoriti.Any(postaja => postaja.id == selectedNaziv.id))
                {
                    MessageBox.Show("Postaja već dodana u favorite!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    r.AzurirajPostaje(selectedNaziv);

                    Form2 form2 = Application.OpenForms.OfType<Form2>().FirstOrDefault();
                    form2?.RefreshFavorites();
                }
            this.Close();
            }

        

        

    }
}

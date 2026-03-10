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
    public partial class Form4 : Form
    {
        Repository r = new Repository();
        Favorit selectedFavorit;

        public Form4(Favorit favorit)
        {
            InitializeComponent();
            selectedFavorit = favorit;
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            if (selectedFavorit != null)
            {
                label5.Text = selectedFavorit.naziv;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (selectedFavorit != null)
            {
                int id = selectedFavorit.id;
                r.DeletePostaje(id);
                Form2 form2 = Application.OpenForms.OfType<Form2>().FirstOrDefault();
                form2?.RefreshFavorites();
            }
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

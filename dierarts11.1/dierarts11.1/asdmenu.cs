using dierh8._3;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace dierarts11._1
{
    public partial class asdmenu : Form
    {
        private Form1 mainForm;

        public asdmenu(Form1 form)
        {
            
            InitializeComponent();
            mainForm = form;


            label1.Text = "Welkom " + Form1.loggedInGebruiker.firstname + " " + Form1.loggedInGebruiker.lastname; // haalt op wie er was ingelogd en laat dat zien
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }


        // wanneer je op een picturebox clickt ga je naar de volgende pagina


        private void pictureBox2_Click(object sender, EventArgs e)
        {
            mainForm.Show();
            this.Close();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            medicatie.overzicht overzicht = new medicatie.overzicht(this);
            overzicht.Show();
            this.Hide();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            forms.dokter docform = new forms.dokter(this);
            docform.Show();
            this.Hide();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            forms.behandelingen behanel = new forms.behandelingen(this);
            behanel.Show();
            this.Hide();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            forms.klant klantjes = new forms.klant(this);
            klantjes.Show();
            this.Hide();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            forms.diertjes diertjes = new forms.diertjes(this);
            diertjes.Show();
            this.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            forms.dashboard dash = new forms.dashboard(this);
            dash.Show();
            this.Hide();
        }

        private void asdmenu_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
           
            forms.userform user = new forms.userform(this);
            user.Show();
            this.Hide();
        }
    }
}

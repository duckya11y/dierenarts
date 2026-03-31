using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace dierarts11._1.forms
{
    public partial class diertjes : Form
    {
        private asdmenu terug;
        public diertjes(asdmenu asdmenu)
        {
            InitializeComponent();
            terug = asdmenu;
        }

        private void diertjes_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            terug.Show();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e) //geend idee waarom die al deze dingen maakte maar daar had die zin in denk
        {

        }

        private void button2_Click(object sender, EventArgs e) // overzicht knop (weer veranderen de namen niet maar werkt het wel)
        {
            listBox1.Items.Clear();
            foreach (classes.dier dierobj in classes.dier.getAnimal())
            {
                listBox1.Items.Add(dierobj);
            }

        }

        private void button3_Click(object sender, EventArgs e) //  wijzigd details voor de geselecteeerde dier
        {
            string id = deid.Text;
            string naam = deNaam.Text;
            string klantId = deKId.Text;
            string soort = deSoort.Text;
            string ras = deRas.Text;
            DateTime dob = dateTimePicker1.Value;
            string geslacht = deGeslacht.Text;

            classes.dier beest = (classes.dier)listBox1.SelectedItem;

            beest.Id = int.Parse(id);
            beest.Name = naam;
            beest.customerId = int.Parse(klantId);
            beest.species = soort;
            beest.breedl = ras;
            beest.dob = dob;
            beest.gender = geslacht;

            beest.wijzig();
            MessageBox.Show("Gewijzigd");

            listBox1.Items.Clear();
            deid.Clear();
            deNaam.Clear();
            deKId.Clear();
            deSoort.Clear();
            deRas.Clear();
            deDob.Clear();
            deGeslacht.Clear();

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e) // toont details voor de geslecteerde dingen in de listbox
        {
            classes.dier dierobj = (classes.dier)listBox1.SelectedItem;

            deid.Text = dierobj.Id.ToString();
            deNaam.Text = dierobj.Name;
            deKId.Text = dierobj.customerId.ToString();
            deSoort.Text = dierobj.species;
            deRas.Text = dierobj.breedl;
            deDob.Text = dierobj.dob.ToString();
            deGeslacht.Text = dierobj.gender;

        }

        private void button4_Click(object sender, EventArgs e) // verwijderd een dier
        {
            if (string.IsNullOrEmpty(deid.Text))
            {
                MessageBox.Show("nee"); // als er niks in staat doet die niks
            }
            else
            {
                classes.dier dierobj = (classes.dier)listBox1.SelectedItem;

                int id = int.Parse(deid.Text);
                dierobj.doei();

                MessageBox.Show("Item verwijderd");

                listBox1.Items.Clear();
                deid.Clear();
                deNaam.Clear();
                deKId.Clear();
                deSoort.Clear();
                deRas.Clear();
                deDob.Clear();
                deGeslacht.Clear();
            }

        }

        private void button5_Click(object sender, EventArgs e) // voegt een dier toe 
        {
            string naam = addNaam.Text;
            string klantId = addKId.Text;
            string soort = addSoort.Text;
            string ras = addRas.Text;
            DateTime dob = dateTimePicker1.Value; 
            string geslacht = addGeslacht.Text;

            classes.dier dier = new classes.dier();

            dier.Name = naam;
            dier.customerId = int.Parse(klantId);
            dier.species = soort;
            dier.breedl = ras;
            dier.dob =  dob;
            dier.gender = geslacht;

            dier.invoer();
            MessageBox.Show("Toegevoegd");

            listBox1.Items.Clear();
            addNaam.Clear();
            addKId.Clear();
            addSoort.Clear();
            addRas.Clear();
            dateTimePicker1.ResetText();
            addGeslacht.Clear();

        }
    }
}

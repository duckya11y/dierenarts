using dierarts11._1.classes;
using dierh8._3;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace dierarts11._1.medicatie
{


    public partial class overzicht : Form
    {

        private asdmenu terug;
        public overzicht(asdmenu asdmenu)
        {
            InitializeComponent();

            terug = asdmenu;

        }

        private void button5_Click(object sender, EventArgs e)
        {
            terug.Show();
            this.Hide();
        }

        private void overzichtbtn_Click(object sender, EventArgs e)
        {

            listBox1.Items.Clear();

            foreach (classes.medicatie medicatie in classes.medicatie.getMedicatie())
            {
                listBox1.Items.Add(medicatie);

            }




        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            classes.medicatie amedicatie = ((classes.medicatie)listBox1.SelectedItem);

            deid.Text = amedicatie.id.ToString();
            deNaam.Text = amedicatie.name;
            deBeschrijving.Text = amedicatie.description;
            dePrijs.Text = amedicatie.price.ToString();
        }

        private void verwijderBtn_Click(object sender, EventArgs e)
        {



            if (string.IsNullOrEmpty(deid.Text))
            { 
                MessageBox.Show("nee");
            }
            else
            {
                classes.medicatie amedicatie = ((classes.medicatie)listBox1.SelectedItem);
                int id = int.Parse(deid.Text);
                amedicatie.doei();
                MessageBox.Show("Item verwijderd");
                listBox1.Items.Clear();
                deid.Clear();
                deNaam.Clear();
                deBeschrijving.Clear();
                dePrijs.Clear();
            }
        }

        

        private void toevoegBtn_Click(object sender, EventArgs e)
        {
            string name = addName.Text;
            string des = addDes.Text;
            double price = double.Parse(addPrice.Text);

            classes.medicatie meds = new classes.medicatie();
            meds.name = name;
            meds.description = des;
            meds.price = price;

            meds.invoer();
            MessageBox.Show("toegevoegd ");
            listBox1.Items.Clear();
            addName.Clear();
            addDes.Clear();
            addPrice.Clear();
        }

        private void aanpasBtn_Click(object sender, EventArgs e)
        {
            string name = deNaam.Text;
            string des = deBeschrijving.Text;
            double price = double.Parse(dePrijs.Text);


            classes.medicatie meds = ((classes.medicatie)listBox1.SelectedItem);
            meds.name = name;
            meds.description = des;
            meds.price = price;
            meds.wijzig();
            MessageBox.Show("gewijzigd");
            listBox1.Items.Clear();
            deid.Clear();
            deNaam.Clear();
            deBeschrijving.Clear();
            dePrijs.Clear();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace dierarts11._1.forms
{
    public partial class klant : Form
    {
        private asdmenu terug;
        public klant(asdmenu asdmenu)
        {
            InitializeComponent();

            terug = asdmenu;
        }

        private void klant_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            terug.Show();
        }

        private void button2_Click(object sender, EventArgs e) // overzicht
        {
            listBox1.Items.Clear();
            foreach (classes.klant klantobj in classes.klant.getKlant())
            {
                listBox1.Items.Add(klantobj);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e) //details tonen
        {
            classes.klant klantje = (classes.klant)listBox1.SelectedItem;

            deid.Text = klantje.Id.ToString();
            devnaam.Text = klantje.fname.ToString();
            deanaam.Text = klantje.lname.ToString();
            deaddress.Text = klantje.addres.ToString();
            dezipcode.Text = klantje.zipcode.ToString();
            destad.Text = klantje.city.ToString();
            deemail.Text = klantje.email.ToString();
            detel.Text = klantje.phone.ToString();

            //        

    }

        private void button3_Click(object sender, EventArgs e) // wijziging
        {
            string id = deid.Text;
            string fname = devnaam.Text;
            string lname = deanaam.Text;
            string address = deaddress.Text;
            string zipcode = dezipcode.Text;
            string city = destad.Text;
            string email = deemail.Text;
            string phone = detel.Text;

            classes.klant klantje = (classes.klant)listBox1.SelectedItem;

            klantje.Id = int.Parse(id);
            klantje.fname = fname;
            klantje.lname = lname;
            klantje.addres = address;
            klantje.zipcode = zipcode;
            klantje.city = city;
            klantje.email = email;
            klantje.phone = phone;

            klantje.wijzig();
            MessageBox.Show("Gewijzigd");

            listBox1.Items.Clear();
            deid.Clear();
            devnaam.Clear();
            deanaam.Clear();
            deaddress.Clear();
            dezipcode.Clear();
            destad.Clear();
            deemail.Clear();
            detel.Clear();

        }

        private void button4_Click(object sender, EventArgs e) // verwijder
        {
            if (string.IsNullOrEmpty(deid.Text))
            {
                MessageBox.Show("nee");
            }
            else
            {
                classes.klant klantje = (classes.klant)listBox1.SelectedItem;

                int id = int.Parse(deid.Text);
                klantje.doei();   

                MessageBox.Show("Item verwijderd");

                listBox1.Items.Clear();
                deid.Clear();
                devnaam.Clear();
                deanaam.Clear();
                deaddress.Clear();
                dezipcode.Clear();
                destad.Clear();
                deemail.Clear();
                detel.Clear();
            }

        }

        private void button5_Click(object sender, EventArgs e) // toevoegen
        {
            string fname = addvnaam.Text;
            string lname = addanaam.Text;
            string address = addaddress.Text;
            string zipcode = addzipcode.Text;
            string city = addstad.Text;
            string email = addemail.Text;
            string phone = addtel.Text;

            classes.klant klantje = new classes.klant();

            klantje.fname = fname;
            klantje.lname = lname;
            klantje.addres = address;
            klantje.zipcode = zipcode;
            klantje.city = city;
            klantje.email = email;
            klantje.phone = phone;

            klantje.invoer();
            MessageBox.Show("toegevoegd");

            listBox1.Items.Clear();
            deid.Clear();
            devnaam.Clear();
            deanaam.Clear();
            deaddress.Clear();
            dezipcode.Clear();
            destad.Clear();
            deemail.Clear();
            detel.Clear();

        }
    }
}

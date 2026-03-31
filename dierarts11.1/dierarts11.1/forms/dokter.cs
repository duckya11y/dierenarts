using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace dierarts11._1.forms
{
    public partial class dokter : Form
    {
        private asdmenu terug;
        public dokter(asdmenu asdmenu)
        {
            InitializeComponent();

            terug = asdmenu;
        }

        private void overzichtbtn_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            foreach (classes.doc docobj in classes.doc.getDocs())
            {
                listBox1.Items.Add(docobj);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            classes.doc docy = (classes.doc)listBox1.SelectedItem;
            
            deid.Text = docy.id.ToString();
            deVNaam.Text = docy.vname.ToString();
            deMNaam.Text = docy.mname.ToString();
            deANaam.Text = docy.aname.ToString();
            deSpecial.Text = docy.special.ToString();
            deEmail.Text = docy.email.ToString();





        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            terug.Show();
        }

        private void verwijderBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(deid.Text))
            {
                MessageBox.Show("nee");
            }
            else
            {
              
                classes.doc docy = ((classes.doc)listBox1.SelectedItem);
                int id = int.Parse(deid.Text);
                docy.doei();
                MessageBox.Show("Item verwijderd");
                listBox1.Items.Clear();
                deid.Clear();
                deVNaam.Clear();
                deMNaam.Clear();
                deANaam.Clear();
                deSpecial.Clear();
                deEmail.Clear();

            }
        }

        private void aanpasBtn_Click(object sender, EventArgs e)
        {
            string vname = deVNaam.Text;
            string mnaam = deMNaam.Text;
            string anaam = deANaam.Text;
            string special = deSpecial.Text;
            string email = deEmail.Text;


            classes.doc docy = (classes.doc)listBox1.SelectedItem;
            
            docy.vname = vname;
            docy.mname = mnaam;
            docy.aname = anaam;
            docy.special = special;
            docy.email = email;
            docy.wijzig();
            MessageBox.Show("gewijzigd");
            listBox1.Items.Clear();
            deid.Clear();
            deVNaam.Clear();
            deMNaam.Clear();
            deANaam.Clear();
            deSpecial.Clear();
            deEmail.Clear();
        }

        private void toevoegBtn_Click(object sender, EventArgs e)
        {


            string vname = addVNaam.Text;
            string mnaam = addMNaam.Text;
            string anaam = addANaam.Text;
            string special = addSpecial.Text;
            string email = addEmail.Text;

            classes.doc docy = new classes.doc();
            docy.vname = vname;
            docy.mname= mnaam;
            docy.aname = anaam;
            docy.special = special;
            docy.email = email;

            docy.invoer();
            MessageBox.Show("toegevoegd ");
            listBox1.Items.Clear();
            deid.Clear();
            deVNaam.Clear();
            deMNaam.Clear();
            deANaam.Clear();
            deSpecial.Clear();
            deEmail.Clear();

        }
    }
}

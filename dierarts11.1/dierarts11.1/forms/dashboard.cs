using dierarts11._1.classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace dierarts11._1.forms
{
    public partial class dashboard : Form
    {
        private asdmenu terug;
        public dashboard(asdmenu asdmenu)
        {
            InitializeComponent();
            terug = asdmenu;
        }

        private void dashboard_Load(object sender, EventArgs e) // als je zeg maar hier op komt doet die alle is hier beneden
        {
            double hoi = classes.klant.alleKlantjePakken(); // laat zien hoeveek klanten er zijn 
            double hai = classes.dier.aantaldiertjes(); // hoeveel dieren
            double hey = classes.doc.aantalDocs(); // hoeveel doktoren
            double hay = classes.treatment.aantalTreatmentdingen(); // hoeveel behandelingen


            textBox1.Text = hoi.ToString();
            textBox2.Text = hai.ToString();
            textBox3.Text = hey.ToString();
            textBox4.Text = hay.ToString();

            listBox1.Items.Clear();
            listBox1.Items.AddRange(classes.klant.StadKlantenPerStad().ToArray()); //  hoeveel mensen per stad
            listBox2.Items.Clear();

            foreach (classes.treatment treaobj in classes.treatment.AantalBehandelingenPerDoctor()) // laat zine hoeveel behandelingen per dokotor er zijn
            {
                // haal doc object op via jouw bestaande methode
                classes.doc docobj = classes.doc.getDocSpecifiekerder(treaobj.id);

                string naam = docobj.vname;
                int id = treaobj.id;
                int aantal = treaobj.aantal;
                



                
                listBox2.Items.Add(naam + ". ID:" + id + ". beandelingen:" + aantal);
            }




        }

        private void button1_Click(object sender, EventArgs e) // veranderd weer niet :(
        {
            this.Close();
            terug.Show();
        }
    }
}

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
    public partial class behandelingen : Form
    {
        private asdmenu terug;
        
        public behandelingen(asdmenu asdmenu)
        {
            InitializeComponent();
            terug = asdmenu; // zodat je terug kan naar het menu 
        }

        private void button1_Click(object sender, EventArgs e) // roept een functie aan om alles treatments uit de db tehalen, geen idee waarom die bij mij op button1_click blijft staan maar hij heet toch echt wel in de design overzichtBtn maar hier doet die het met button1_click en als ik het verander werkt het niet meer lol
        {
            listBox1.Items.Clear();
            foreach (classes.treatment treatobj in classes.treatment.getTreatments())
            {
                listBox1.Items.Add(treatobj);
            }
        }

        private void button2_Click(object sender, EventArgs e) // knopje om terug te gaan naar menu, zelfde gedoe met de naam als die andere
        {
            this.Close();
            terug.Show();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e) // wanneer er iets is geselecteerd in de listbox laat die daar de details van zien in de adere listbox 
        {

            int idvoortreatmeantline;
             

            classes.treatment treatobj = (classes.treatment)listBox1.SelectedItem;
            int docid = int.Parse(treatobj.practitionerId);
            idvoortreatmeantline = treatobj.id;
            int idvoorklanteigelijkisditnietnodig = treatobj.customerId;

            listBox2.Items.Clear();
            foreach(tline lineobj in tline.getTLines(idvoortreatmeantline))
            {
                //listBox2.Items.Add(lineobj);
                classes.dier dierobj = classes.dier.getAnimalSpecifiek(lineobj.animalId);
                classes.medicatie medobj = classes.medicatie.getMedicatieSpecifiek(lineobj.medId);
                classes.doc docobj = classes.doc.getDocSpecifiekerder(docid);
                classes.klant klantobj = classes.klant.getklantjenogeenkeermaardanspecefiekerdererder(idvoorklanteigelijkisditnietnodig);
                listBox2.Items.Add("Dier: " + dierobj.Name + ". medicatie: " +  medobj.name + ". comment: " + lineobj.comment + ". " + lineobj.quantity + "*. DR: " + docobj.aname + ". Klant :" + klantobj.fname +" " + klantobj.lname);
                
            }
            


        }

        private void behandelingen_Load(object sender, EventArgs e) // dit doet niks maar had geen zin om op een knop te klikken dus klikte ik opp die form zelf en maakt die dit aan
        {

        }
    }
}

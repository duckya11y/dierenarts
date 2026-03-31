using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace dierarts11._1.forms
{
    public partial class userform : Form
    {
        private Form1 mainForm;
        private asdmenu terug;
        public userform(asdmenu asdmenu)
        {
            InitializeComponent();
            terug = asdmenu;

            

        }

        private void userform_Load(object sender, EventArgs e)
        {
            
        }

        private void button5_Click(object sender, EventArgs e) // terug
        {
            this.Close();
            terug.Show();

        }

        private void button1_Click(object sender, EventArgs e) // overzicht
        {
            listBox1.Items.Clear();

            foreach (classes.users userobj in classes.users.GetUsers())
            {
                listBox1.Items.Add(userobj);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e) // details
        {
            classes.users users = (classes.users)listBox1.SelectedItem;

            deID.Text = users.id.ToString();
            deName.Text = users.fname.ToString();
            deLastname.Text = users.lname.ToString();
            deEmail.Text = users.email.ToString();
            deUsername.Text = users.username.ToString();
            dePass.Text = "deze blijft leeg";
            deAdmin.Text = users.admin.ToString();
            deRole.Text = users.role.ToString();
        }

        private void button2_Click(object sender, EventArgs e) // aanpassen
        {
            

            string name = deName.Text;
            string lname = deLastname.Text;
            string email = deEmail.Text;
            string username = deUsername.Text;
            string wachtwoordHash = BCrypt.Net.BCrypt.EnhancedHashPassword(dePass.Text);
            string admin = deAdmin.Text;
            string Role = deRole.Text;


            classes.users users = (classes.users)listBox1.SelectedItem;

            users.fname = name;
            users.lname = lname;
            users.email = email;
            users.username = username;
            users.password = wachtwoordHash;
            users.admin = int.Parse(deAdmin.Text);
            users.role = deRole.Text;

            users.update();
            MessageBox.Show("gewijzigd");
            listBox1.Items.Clear();
            deID.Clear();
            deName.Clear();
            deLastname.Clear();
            deEmail.Clear();
            deUsername.Clear();
            dePass.Clear();
            deAdmin.Clear();
            deRole.Clear();

        }

        

        private void button4_Click(object sender, EventArgs e) // toevoegen
        {
            string name = addName.Text;
            string lname = aadLastname.Text;
            string email = addEmail.Text;
            string username = addUsername.Text;
            string wachtwoordHash = BCrypt.Net.BCrypt.EnhancedHashPassword(addPass.Text);
            string admin = addAdmin.Text;
            string Role = addRole.Text;

            classes.users users = new classes.users();
            users.fname = name;
            users.lname = lname;
            users.email = email;
            users.username = username;
            users.password = wachtwoordHash;
            users.admin = int.Parse(admin);
            users.role = Role;

            users.voegtoe();
            MessageBox.Show("toegevoegd ");
            listBox1.Items.Clear();
            deID.Clear();
            deName.Clear();
            deLastname.Clear();
            deEmail.Clear();
            deUsername.Clear();
            dePass.Clear();
            deAdmin.Clear();
            deRole.Clear();
        }

        private void button3_Click(object sender, EventArgs e) // verwijderen
        {
            if (Form1.loggedInGebruiker.username == deUsername.Text) // checken of het de ingelogde gebruiker zelf is of niet
            {
                MessageBox.Show("nee");
            }
            else
            {
                if (string.IsNullOrEmpty(deID.Text))
                {
                    MessageBox.Show("nee");
                }
                else
                {

                    classes.users users = ((classes.users)listBox1.SelectedItem);
                    int id = int.Parse(deID.Text);
                    users.doei();
                    MessageBox.Show("Item verwijderd");
                    listBox1.Items.Clear();
                    deID.Clear();
                    deName.Clear();
                    deLastname.Clear();
                    deEmail.Clear();
                    deUsername.Clear();
                    dePass.Clear();
                    deAdmin.Clear();
                    deRole.Clear();

                }
            }
        }
    }
}

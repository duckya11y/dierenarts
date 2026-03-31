using dierh1;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dierarts11._1.classes
{
    internal class klant
    {

        //  customer_id customer_firstname  customer_lastname customer_address    customer_zipcode customer_city   customer_email customer_phone

        public int Id;
        public string fname;
        public string lname;
        public string addres;
        public string zipcode;
        public string city;
        public string email;
        public string phone;




        // animal_id animal_name animal_customer_id animal_species  animal_breed animal_dob  animal_gender

        public override string ToString()
        {
            return $"{this.Id}  {this.fname}  {this.lname}";
        }
        public static List<klant> getKlant() // haalt alle klanten op
        {
            List<klant> klantlist = new List<klant>();

            MySqlConnection con = Databases.start();
            con.Open();

            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;
            myCommand.CommandText = @"SELECT * FROM customers;";

            MySqlDataReader reader = myCommand.ExecuteReader();


            // customer_id customer_firstname  customer_lastname customer_address    customer_zipcode customer_city   customer_email customer_phone
            while (reader.Read())
            {
                klant klantobj = new klant();
                klantobj.Id = Convert.ToInt32((reader["customer_id"]));
                klantobj.fname = Convert.ToString(reader["customer_firstname"]);
                klantobj.lname = Convert.ToString((reader["customer_lastname"]));
                klantobj.addres = Convert.ToString((reader["customer_address"]));
                klantobj.zipcode = Convert.ToString((reader["customer_zipcode"]));
                klantobj.city = Convert.ToString((reader["customer_city"]));
                klantobj.email = Convert.ToString((reader["customer_email"]));
                klantobj.phone = Convert.ToString((reader["customer_phone"]));
                klantlist.Add(klantobj);
            }

            con.Close();

            return klantlist;
        }


        public static klant getklantjenogeenkeermaardanspecefiekerdererder(int id) // haalt een specefieke klant uit de database 
        {
            klant klantobj = null;

            MySqlConnection con = Databases.start();
            con.Open();

            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;
            myCommand.CommandText = @"SELECT * FROM customers WHERE customer_id = @Id;";
            myCommand.Parameters.AddWithValue("@Id", id);

            MySqlDataReader reader = myCommand.ExecuteReader();

            if (reader.Read()) 
            {
                klantobj = new klant();
                klantobj.Id = Convert.ToInt32(reader["customer_id"]);
                klantobj.fname = Convert.ToString(reader["customer_firstname"]);
                klantobj.lname = Convert.ToString(reader["customer_lastname"]);
                klantobj.addres = Convert.ToString(reader["customer_address"]);
                klantobj.zipcode = Convert.ToString(reader["customer_zipcode"]);
                klantobj.city = Convert.ToString(reader["customer_city"]);
                klantobj.email = Convert.ToString(reader["customer_email"]);
                klantobj.phone = Convert.ToString(reader["customer_phone"]);
            }

            con.Close();

            return klantobj;
        }

        public static int alleKlantjePakken() // telt alle klanten die in de database zijn
        {

            MySqlConnection con = Databases.start();
            con.Open();
            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;
            myCommand.CommandText = @"SELECT COUNT(*) FROM customers;";
            int aantalKlanten = Convert.ToInt32(myCommand.ExecuteScalar().ToString());
            con.Close();
            return aantalKlanten;
        }

        public static List<string> StadKlantenPerStad() // sorteert de klanten op basis van de stad waar ze in leven
        {
            List<string> resultaten = new List<string>();

            using (MySqlConnection con = Databases.start())
            {
                con.Open();
                MySqlCommand myCommand = new MySqlCommand();
                myCommand.Connection = con;
                myCommand.CommandText = @" SELECT customer_city, COUNT(*) AS aantal_personen FROM customers GROUP BY customer_city ORDER BY aantal_personen DESC; ";
                using (MySqlDataReader reader = myCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string stad = reader["customer_city"].ToString();
                        int aantal = Convert.ToInt32(reader["aantal_personen"]);
                        resultaten.Add($"{stad}: {aantal} klanten");
                    }
                }

                con.Close();
            }

            return resultaten;
        }



        public void invoer() // voert een klant in de database
        {
            MySqlConnection con = Databases.start();
            con.Open();

            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;

            myCommand.CommandText = @"
        INSERT INTO customers 
        (customer_firstname, customer_lastname, customer_address, customer_zipcode, customer_city, customer_email, customer_phone)
        VALUES (@fname, @lname, @address, @zipcode, @city, @email, @phone);
    ";

            myCommand.Parameters.AddWithValue("@fname", this.fname);
            myCommand.Parameters.AddWithValue("@lname", this.lname);
            myCommand.Parameters.AddWithValue("@address", this.addres);
            myCommand.Parameters.AddWithValue("@zipcode", this.zipcode);
            myCommand.Parameters.AddWithValue("@city", this.city);
            myCommand.Parameters.AddWithValue("@email", this.email);
            myCommand.Parameters.AddWithValue("@phone", this.phone);

            myCommand.ExecuteNonQuery();
            myCommand.Dispose();
            con.Close();
        }



        public void wijzig() // veranderd de klant in de database
        {
            MySqlConnection con = Databases.start();
            con.Open();

            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;

            myCommand.CommandText = @"UPDATE customers SET customer_firstname = @fname, customer_lastname = @lname, customer_address = @address,customer_zipcode = @zipcode,
            customer_city = @city,customer_email = @email,customer_phone = @phone WHERE customer_id = @Id; ";

            myCommand.Parameters.AddWithValue("@Id", this.Id);
            myCommand.Parameters.AddWithValue("@fname", this.fname);
            myCommand.Parameters.AddWithValue("@lname", this.lname);
            myCommand.Parameters.AddWithValue("@address", this.addres);
            myCommand.Parameters.AddWithValue("@zipcode", this.zipcode);
            myCommand.Parameters.AddWithValue("@city", this.city);
            myCommand.Parameters.AddWithValue("@email", this.email);
            myCommand.Parameters.AddWithValue("@phone", this.phone);

            myCommand.ExecuteNonQuery();
            myCommand.Dispose();
            con.Close();
        }



        public void doei()  // verwijderd de klant uit de database
        {
            MySqlConnection con = Databases.start();
            con.Open();

            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;

            myCommand.CommandText = @"DELETE FROM customers WHERE customer_id = @Id; ";

            myCommand.Parameters.AddWithValue("@Id", this.Id);

            myCommand.ExecuteNonQuery();
            myCommand.Dispose();
            con.Close();
        }


    }
}

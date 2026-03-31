using dierh1;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace dierarts11._1.classes
{
    internal class medicatie
    {

        public int id;
        public string name;
        public string description;
        public double price;


        public override string ToString()
        {
            return $"{this.id}  {this.name}  {this.price}";
        }
        public static List<medicatie> getMedicatie() // haalt alle medicijnen uit de database
        {
            List<medicatie> medicatielist = new List<medicatie>();

            MySqlConnection con = Databases.start();
            con.Open();

            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;
            myCommand.CommandText = @"SELECT * FROM medications;";

            MySqlDataReader reader = myCommand.ExecuteReader();
            // medication_id medication_name medication_description medication_price
            while (reader.Read())
            {
                medicatie drugsobj = new medicatie();
                drugsobj.id = Convert.ToInt32((reader["medication_id"]));
                drugsobj.name = Convert.ToString(reader["medication_name"]);
                drugsobj.description = Convert.ToString((reader["medication_description"]));
                drugsobj.price = Convert.ToInt32(reader["medication_price"]);
                medicatielist.Add(drugsobj);
            }

            con.Close();

            return medicatielist;
        }

        public static medicatie getMedicatieSpecifiek(int id) // haalt een specefiek uit de databse
        {
            medicatie meds = null;

            MySqlConnection con = Databases.start();
            con.Open();

            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;
            myCommand.CommandText = @"SELECT * FROM medications WHERE medication_id = @Id;";
            myCommand.Parameters.AddWithValue("@Id", id);

            MySqlDataReader reader = myCommand.ExecuteReader();

            if (reader.Read())   
            {
                meds = new medicatie();
                meds.id = Convert.ToInt32(reader["medication_id"]);
                meds.name = Convert.ToString(reader["medication_name"]);
                meds.description = Convert.ToString(reader["medication_description"]);
                meds.price = Convert.ToInt32(reader["medication_price"]);
            }

            con.Close();
            return meds;   
        }


        public void doei() // verwijderd een medicijn uit de db
        {
            MySqlConnection con = Databases.start();
            con.Open();
            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;
            myCommand.CommandText = @"DELETE FROM medications WHERE medication_id = @Id;";
            myCommand.Parameters.AddWithValue("@Id", this.id);
            myCommand.ExecuteNonQuery();
            myCommand.Dispose();
            con.Close();



        }

        public void wijzig() // wijzigd een medicijn uit de db
        {
            MySqlConnection con = Databases.start();
            con.Open();
            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;
            myCommand.CommandText = @"UPDATE medications SET medication_name = @naam ,medication_description = @des ,medication_price = @prijs WHERE medication_id = @Id;";
            myCommand.Parameters.AddWithValue("@Id", this.id);
            myCommand.Parameters.AddWithValue("@naam", this.name);
            myCommand.Parameters.AddWithValue("@des", this.description);
            myCommand.Parameters.AddWithValue("@prijs", this.price);
            myCommand.ExecuteNonQuery();
            myCommand.Dispose();
            con.Close();
        }
        public void invoer() //voert een medicijn in de db
        {
            MySqlConnection con = Databases.start();
            con.Open();
            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;
            myCommand.CommandText = @"INSERT INTO medications (medication_name,medication_description,medication_price ) VALUES (@Naam,@des,@Prijs);";
            myCommand.Parameters.AddWithValue("@Naam", this.name);
            myCommand.Parameters.AddWithValue("@des", this.description);
            myCommand.Parameters.AddWithValue("@Prijs", this.price);
            

            myCommand.ExecuteNonQuery();
            myCommand.Dispose();
            con.Close();


        }


    }
}

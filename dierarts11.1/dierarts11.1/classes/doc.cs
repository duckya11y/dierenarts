using dierh1;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dierarts11._1.classes
{
    internal class doc
    {

        public int id;
        public string vname;
        public string mname;
        public string aname;
        public string special;
        public string email;




        public override string ToString()
        {
            return $"{this.id}  {this.vname}  {this.special}";
        }
        public static List<doc> getDocs() // haalt alle doktoren op uit de database
        {
            List<doc> doclist = new List<doc>();

            MySqlConnection con = Databases.start();
            con.Open();

            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;
            myCommand.CommandText = @"SELECT * FROM practitioners;";

            MySqlDataReader reader = myCommand.ExecuteReader();
            

   // practitioner_id practitioner_firstname  practitioner_middlename practitioner_lastname   practitioner_specialism practitioner_email
            while (reader.Read())
            {
                doc docobj = new doc();
                docobj.id = Convert.ToInt32((reader["practitioner_id"]));
                docobj.vname = Convert.ToString(reader["practitioner_firstname"]);
                docobj.mname = Convert.ToString((reader["practitioner_middlename"]));
                docobj.aname = Convert.ToString((reader["practitioner_lastname"]));
                docobj.special = Convert.ToString((reader["practitioner_specialism"]));
                docobj.email = Convert.ToString((reader["practitioner_email"]));
                doclist.Add(docobj);
            }

            con.Close();

            return doclist;
        }

        public static doc getDocSpecifiekerder(int id) // zoekt voor een specefieke doctor aan de hand van meegegeven id
        {
            doc docobj = null;

            MySqlConnection con = Databases.start();
            con.Open();

            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;
            myCommand.CommandText = @"SELECT * FROM practitioners WHERE practitioner_id = @Id;";
            myCommand.Parameters.AddWithValue("@Id", id);

            MySqlDataReader reader = myCommand.ExecuteReader();

            if (reader.Read()) 
            {
                docobj = new doc();
                docobj.id = Convert.ToInt32(reader["practitioner_id"]);
                docobj.vname = Convert.ToString(reader["practitioner_firstname"]);
                docobj.mname = Convert.ToString(reader["practitioner_middlename"]);
                docobj.aname = Convert.ToString(reader["practitioner_lastname"]);
                docobj.special = Convert.ToString(reader["practitioner_specialism"]);
                docobj.email = Convert.ToString(reader["practitioner_email"]);
            }

            con.Close();

            return docobj;
        }



        public static int aantalDocs() // telt hoeveel doktoren er zijn
        {

            MySqlConnection con = Databases.start();
            con.Open();
            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;
            myCommand.CommandText = @"SELECT COUNT(*) FROM practitioners;";
            int aantalDocs = Convert.ToInt32(myCommand.ExecuteScalar().ToString());
            con.Close();
            return aantalDocs;
        }



        public void doei() //verwijderd doktor
        {
            MySqlConnection con = Databases.start();
            con.Open();
            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;
            myCommand.CommandText = @"DELETE FROM practitioners WHERE practitioner_id = @Id;";
            myCommand.Parameters.AddWithValue("@Id", this.id);
            myCommand.ExecuteNonQuery();
            myCommand.Dispose();
            con.Close();



        }


        
        public void wijzig() //veranderd de dokter informatie
        {
            MySqlConnection con = Databases.start();
            con.Open();
            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;
            myCommand.CommandText = @"UPDATE practitioners SET practitioner_firstname = @vnaam ,practitioner_middlename = @mnaam ,practitioner_lastname = @anaam,practitioner_specialism = @special,practitioner_email = @email  WHERE practitioner_id = @Id;";
            myCommand.Parameters.AddWithValue("@Id", this.id);
            myCommand.Parameters.AddWithValue("@vnaam", this.vname);
            myCommand.Parameters.AddWithValue("@mnaam", this.mname);
            myCommand.Parameters.AddWithValue("@anaam", this.aname);
            myCommand.Parameters.AddWithValue("@special", this.special);
            myCommand.Parameters.AddWithValue("@email", this.email);
            myCommand.ExecuteNonQuery();
            myCommand.Dispose();
            con.Close();
        }







        public void invoer() // voert een nieuwe dokter in de databse
        {
            MySqlConnection con = Databases.start();
            con.Open();
            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;
            myCommand.CommandText = @"INSERT INTO practitioners (practitioner_firstname,practitioner_middlename,practitioner_lastname,practitioner_specialism,practitioner_email ) VALUES (@vnaam,@mnaam,@anaam,@special,@email);";
            myCommand.Parameters.AddWithValue("@vnaam", this.vname);
            myCommand.Parameters.AddWithValue("@mnaam", this.mname);
            myCommand.Parameters.AddWithValue("@anaam", this.aname);
            myCommand.Parameters.AddWithValue("@special", this.special);
            myCommand.Parameters.AddWithValue("@email", this.email);


            myCommand.ExecuteNonQuery();
            myCommand.Dispose();
            con.Close();


        }






        }
}

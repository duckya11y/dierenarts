using dierh1;
using dierarts11._1;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Mozilla;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dierh8._3
{
    public class Gebruiker
    {

        public int id;
        public string firstname;
        public string lastname;
        public string email;
        public string username;
        public string password;
        public int admin;
        public string role;


        //Eva@123

        public static Gebruiker logingedoe(string gebruikersnaam, string wachtwoord) // login functie
        {
            Gebruiker gebruikobj = null;
            MySqlConnection con = Databases.start();
            con.Open();
            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;
            myCommand.CommandText = @"SELECT * FROM users WHERE user_username = @gebruikersnaam"; // checkt of de username er is
            myCommand.Parameters.AddWithValue("@gebruikersnaam", gebruikersnaam);

            MySqlDataReader reader = myCommand.ExecuteReader();

            while (reader.Read())
            {
                if (reader.HasRows) // hier kijkt die of het ingevoerde wachtwoord overheen komt met wat het moet zijn
                {
                    string bestaandww = Convert.ToString((reader["user_password"]));
                    bool ismatch = BCrypt.Net.BCrypt.EnhancedVerify(wachtwoord, bestaandww);

                    if (ismatch)
                    {
                        gebruikobj = new Gebruiker();
                        gebruikobj.id = Convert.ToInt32((reader["user_id"]));
                        gebruikobj.firstname = Convert.ToString(reader["user_firstname"]);
                        gebruikobj.lastname = Convert.ToString((reader["user_lastname"]));
                        gebruikobj.email = Convert.ToString(reader["user_email"]);
                        gebruikobj.username = Convert.ToString((reader["user_username"]));
                        gebruikobj.password = Convert.ToString((reader["user_password"]));
                        gebruikobj.admin = Convert.ToInt32((reader["user_admin"]));
                        gebruikobj.role = Convert.ToString((reader["user_role"]));
                    }
                }
            }
            con.Close();
            return gebruikobj;
        }
    }
}

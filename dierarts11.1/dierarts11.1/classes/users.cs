using dierh1;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dierarts11._1.classes
{
    internal class users


        // user_id user_firstname user_lastname user_email user_username user_password user_admin user_role
    {

        public int id;
        public string fname;
        public string lname;
        public string email;
        public string username;
        public string password;
        public int admin;
        public string role;




        public override string ToString()
        {
            return $"{this.id}  {this.fname}  {this.lname}";
        }
        public static List<users> GetUsers() // haalt alle gebruikers uit de database
        {
            List<users> usersList = new List<users>();

            MySqlConnection con = Databases.start();
            con.Open();

            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;
            myCommand.CommandText = @"SELECT * FROM users;";

            MySqlDataReader reader = myCommand.ExecuteReader();

            // user_id user_firstname user_lastname user_email user_username user_password user_admin user_role
            while (reader.Read())
            {
                users userObj = new users();
                userObj.id = Convert.ToInt32(reader["user_id"]);
                userObj.fname = Convert.ToString(reader["user_firstname"]);
                userObj.lname = Convert.ToString(reader["user_lastname"]);
                userObj.email = Convert.ToString(reader["user_email"]);
                userObj.username = Convert.ToString(reader["user_username"]);
                userObj.password = Convert.ToString(reader["user_password"]);
                userObj.admin = Convert.ToInt32(reader["user_admin"]);
                userObj.role = Convert.ToString(reader["user_role"]);

                usersList.Add(userObj);
            }

            con.Close();

            return usersList;
        }

        public void doei() // verwijderd een gebruiker uit de database
        {
            MySqlConnection con = Databases.start();
            con.Open();
            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;
            myCommand.CommandText = @"DELETE FROM users WHERE user_id = @Id;";
            myCommand.Parameters.AddWithValue("@Id", this.id);
            myCommand.ExecuteNonQuery();
            myCommand.Dispose();
            con.Close();
        }


        public void update() //bewerkt een gebruiker uit de database
        {
            MySqlConnection con = Databases.start();
            con.Open();
            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;
            myCommand.CommandText = @"UPDATE users  SET user_firstname = @fname, user_lastname = @lname, user_email = @mail, user_username = @uname, user_password = @pwd, user_admin = @admin,
user_role = @role WHERE user_id = @Id;";
            myCommand.Parameters.AddWithValue("@Id", this.id);
            myCommand.Parameters.AddWithValue("@fname", this.fname);
            myCommand.Parameters.AddWithValue("@lname", this.lname);
            myCommand.Parameters.AddWithValue("@mail", this.email);
            myCommand.Parameters.AddWithValue("@uname", this.username);
            myCommand.Parameters.AddWithValue("@pwd", this.password);
            myCommand.Parameters.AddWithValue("@admin", this.admin);
            myCommand.Parameters.AddWithValue("@role", this.role);

            myCommand.ExecuteNonQuery();
            myCommand.Dispose();
            con.Close();
        }



        public void voegtoe() // voegd een gebruiker toe aan de db
        {
            MySqlConnection con = Databases.start();
            con.Open();
            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;
            myCommand.CommandText = @"INSERT INTO users 
(user_firstname, user_lastname, user_email, user_username, user_password, user_admin, user_role) VALUES 
(@fname, @lname, @mail, @uname, @pwd, @admin, @role);";

            myCommand.Parameters.AddWithValue("@fname", this.fname);
            myCommand.Parameters.AddWithValue("@lname", this.lname);
            myCommand.Parameters.AddWithValue("@mail", this.email);
            myCommand.Parameters.AddWithValue("@uname", this.username);
            myCommand.Parameters.AddWithValue("@pwd", this.password);
            myCommand.Parameters.AddWithValue("@admin", this.admin);
            myCommand.Parameters.AddWithValue("@role", this.role);

            myCommand.ExecuteNonQuery();
            myCommand.Dispose();
            con.Close();
        }




    }
}

using dierh1;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dierarts11._1.classes
{
    internal class dier
    {
        // animal_id animal_name  animal_customer_id animal_species  animal_breed animal_dob  animal_gender

        public int Id;
        public string Name;
        public int customerId;
        public string species;
        public string breedl;
        public DateTime dob;
        public string gender;

        public override string ToString()
        {
            return $"{this.Id}  {this.Name}  {this.species}";
        }
        public static List<dier> getAnimal() // haalt alle dieren op
        {
            List<dier> animallist = new List<dier>();

            MySqlConnection con = Databases.start();
            con.Open();

            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;
            myCommand.CommandText = @"SELECT * FROM animals;";

            MySqlDataReader reader = myCommand.ExecuteReader();

            while (reader.Read())
            {
                dier a = new dier();
                a.Id = Convert.ToInt32(reader["animal_id"]);
                a.Name = Convert.ToString(reader["animal_name"]);
                a.customerId = Convert.ToInt32(reader["animal_customer_id"]);
                a.species = Convert.ToString(reader["animal_species"]);
                a.breedl = Convert.ToString(reader["animal_breed"]);
                a.dob = Convert.ToDateTime(reader["animal_dob"]);
                a.gender = Convert.ToString(reader["animal_gender"]);

                animallist.Add(a);
            }

            con.Close();

            return animallist;
        }

        // animal_id animal_name  animal_customer_id animal_species  animal_breed animal_dob  animal_gender
        public static dier getAnimalSpecifiek(int id)
        {
            dier a = null;

            MySqlConnection con = Databases.start();
            con.Open();

            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;
            myCommand.CommandText = @"SELECT * FROM animals WHERE animal_id = @Id;";
            myCommand.Parameters.AddWithValue("@Id", id);

            MySqlDataReader reader = myCommand.ExecuteReader();

            if (reader.Read()) 
            {
                a = new dier();
                a.Id = Convert.ToInt32(reader["animal_id"]);
                a.Name = Convert.ToString(reader["animal_name"]);
                a.customerId = Convert.ToInt32(reader["animal_customer_id"]);
                a.species = Convert.ToString(reader["animal_species"]);
                a.breedl = Convert.ToString(reader["animal_breed"]);
                a.dob = Convert.ToDateTime(reader["animal_dob"]);
                a.gender = Convert.ToString(reader["animal_gender"]);
            }

            con.Close();

            return a; 
        }
        public static int aantaldiertjes() // telt hoeveel dieren er in de database zijn
        {

            MySqlConnection con = Databases.start();
            con.Open();
            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;
            myCommand.CommandText = @"SELECT COUNT(*) FROM animals;";
            int aantalDieren = Convert.ToInt32(myCommand.ExecuteScalar().ToString());
            con.Close();
            return aantalDieren;
        }
        public void invoer() // voeg de dier toein de database
        {
            MySqlConnection con = Databases.start();
            con.Open();

            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;

            myCommand.CommandText = @" INSERT INTO animals (animal_name, animal_customer_id, animal_species, animal_breed, animal_dob, animal_gender) 
VALUES (@name, @customerId, @species, @breed, @dob, @gender); ";


            myCommand.Parameters.AddWithValue("@name", this.Name);
            myCommand.Parameters.AddWithValue("@customerId", this.customerId);
            myCommand.Parameters.AddWithValue("@species", this.species);
            myCommand.Parameters.AddWithValue("@breed", this.breedl);
            myCommand.Parameters.AddWithValue("@dob", this.dob);
            myCommand.Parameters.AddWithValue("@gender", this.gender);

            myCommand.ExecuteNonQuery();
            myCommand.Dispose();
            con.Close();
        }

        public void wijzig() // veranderd de diers informatie in de database
        {
            MySqlConnection con = Databases.start();
            con.Open();

            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;

            myCommand.CommandText = @" UPDATE animals SET animal_name = @name, animal_customer_id = @customerId, animal_species = @species, animal_breed = @breed, animal_dob = @dob,
            animal_gender = @gender WHERE animal_id = @Id; ";

            myCommand.Parameters.AddWithValue("@Id", this.Id);
            myCommand.Parameters.AddWithValue("@name", this.Name);
            myCommand.Parameters.AddWithValue("@customerId", this.customerId);
            myCommand.Parameters.AddWithValue("@species", this.species);
            myCommand.Parameters.AddWithValue("@breed", this.breedl);
            myCommand.Parameters.AddWithValue("@dob", this.dob);
            myCommand.Parameters.AddWithValue("@gender", this.gender);

            myCommand.ExecuteNonQuery();
            myCommand.Dispose();
            con.Close();
        }
        public void doei() // verwijdered de dier uit de database
        {
            MySqlConnection con = Databases.start();
            con.Open();

            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;

            myCommand.CommandText = @"DELETE FROM animals WHERE animal_id = @Id;";

            myCommand.Parameters.AddWithValue("@Id", this.Id);

            myCommand.ExecuteNonQuery();
            myCommand.Dispose();
            con.Close();
        }




    }
}

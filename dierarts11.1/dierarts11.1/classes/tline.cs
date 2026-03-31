using dierh1;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dierarts11._1.forms
{
    internal class tline
    {
        // treatmentlines_id treatmentlines_treatment_id treatmentlines_medication_id treatment_animal_id treatmentlines_comments treatmentlines_quantity
        public int Id;
        public int treatmentId;
        public int medId;
        public int animalId;
        public string comment;
        public int quantity;


        public override string ToString()
        {
            return $"{this.Id}  {this.treatmentId}  {this.medId}";
        }

        public static List<tline> getTLines(int id) // haalt de treatment line info op voor treatments
        {
            List<tline> tlineList = new List<tline>();

            MySqlConnection con = Databases.start();
            con.Open();

            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;
            myCommand.CommandText = @"SELECT * FROM treatmentlines WHERE treatmentlines_treatment_id = @id;";
            myCommand.Parameters.AddWithValue("@Id", id);

            MySqlDataReader reader = myCommand.ExecuteReader();

            while (reader.Read())
            {
                tline tl = new tline();

                tl.Id = Convert.ToInt32(reader["treatmentlines_id"]);
                tl.treatmentId = Convert.ToInt32(reader["treatmentlines_treatment_id"]);
                tl.medId = Convert.ToInt32(reader["treatmentlines_medication_id"]);
                tl.animalId = Convert.ToInt32(reader["treatment_animal_id"]);
                tl.comment = Convert.ToString(reader["treatmentlines_comments"]);
                tl.quantity = Convert.ToInt32(reader["treatmentlines_quantity"]);

                tlineList.Add(tl);
            }

            con.Close();
            return tlineList;
        }



    }
}

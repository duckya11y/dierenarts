using dierh1;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dierarts11._1.classes
{
    internal class treatment
    {


        // treatment_id treatment_date  treatment_time treatment_customer_id   treatment_practitioner_id

        public int id;
        public DateTime date;
        public TimeSpan time;
        public int customerId;
        public string practitionerId;
        public int aantal;


        public override string ToString()
        {
            return $" behandeling: {this.id}  dag: {this.date:yyyy-MM-dd}  tijd: {this.time} klant: {this.customerId}";
        }

        public static List<treatment> getTreatments() // haalt alle treatments op uit de db
        {
            List<treatment> treatList = new List<treatment>();

            MySqlConnection con = Databases.start();
            con.Open();

            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;
            myCommand.CommandText = @"SELECT * FROM treatments;";

            MySqlDataReader reader = myCommand.ExecuteReader();

            // treatment_id treatment_date treatment_time treatment_customer_id treatment_practitioner_id
            while (reader.Read())
            {
                treatment t = new treatment();

                t.id = Convert.ToInt32(reader["treatment_id"]);

                
                if (reader["treatment_date"] != DBNull.Value)
                    t.date = Convert.ToDateTime(reader["treatment_date"]);

                
                if (reader["treatment_time"] != DBNull.Value)
                    t.time = (TimeSpan)reader["treatment_time"];

                t.customerId = Convert.ToInt32(reader["treatment_customer_id"]);
                t.practitionerId = Convert.ToString(reader["treatment_practitioner_id"]);

                treatList.Add(t);
            }

            con.Close();

            return treatList;
        }
        public static int aantalTreatmentdingen() // telt hoeveel er zijn
        {

            MySqlConnection con = Databases.start();
            con.Open();
            MySqlCommand myCommand = new MySqlCommand();
            myCommand.Connection = con;
            myCommand.CommandText = @"SELECT COUNT(*) FROM treatments;";
            int aantalTreatmentdingen = Convert.ToInt32(myCommand.ExecuteScalar().ToString());
            con.Close();
            return aantalTreatmentdingen;
        }


        public static List<treatment> AantalBehandelingenPerDoctor() // telt hoeveel behandelingen per doktor id er zijn
        {
            List<treatment> result = new List<treatment>();

            MySqlConnection con = Databases.start();
            con.Open();

            MySqlCommand cmd = new MySqlCommand();
            cmd.Connection = con;

            cmd.CommandText = @" 



SELECT treatment_practitioner_id, COUNT(*) AS aantal FROM treatments GROUP BY treatment_practitioner_id ORDER BY aantal DESC; ";




            int aantalgedoe = Convert.ToInt32(cmd.ExecuteScalar().ToString());



            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                treatment item = new treatment();
                item.id = Convert.ToInt32(reader["treatment_practitioner_id"]);
                item.aantal = Convert.ToInt32(reader["aantal"]);


                

                

                result.Add(item);
            }

            con.Close();

            return result;
        }






    }
}

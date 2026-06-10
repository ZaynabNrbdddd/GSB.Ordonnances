using System.Collections.Generic;
using MySql.Data.MySqlClient;
using GSB.Ordonnances.DataAccess;

namespace GSB.Ordonnances.Controllers
{
    public class AllergieController
    {
        public List<string> ObtenirLibelles()
        {
            List<string> libelles = new List<string>();

            string sql = "SELECT libelle FROM ALLERGIE ORDER BY libelle";

            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            using (MySqlDataReader lecteur = cmd.ExecuteReader())
            {
                while (lecteur.Read())
                {
                    libelles.Add(lecteur.GetString("libelle"));
                }
            }

            return libelles;
        }
    }
}
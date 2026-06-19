using System.Collections.Generic;
using MySql.Data.MySqlClient;
using GSB.Ordonnances.DataAccess;
using GSB.Ordonnances.Models;

namespace GSB.Ordonnances.Controllers
{
    public class MedecinController
    {
        public List<Medecin> ObtenirTousLesMedecins()
        {
            List<Medecin> medecins = new List<Medecin>();

            string sql = "SELECT numMedecin, nom, prenom, specialite " +
                         "FROM MEDECIN " +
                         "ORDER BY nom, prenom";

            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            using (MySqlDataReader lecteur = cmd.ExecuteReader())
            {
                while (lecteur.Read())
                {
                    Medecin m = new Medecin();
                    m.Id = lecteur.GetInt32("numMedecin");
                    m.setNom(lecteur.GetString("nom"));
                    m.setPrenom(lecteur.GetString("prenom"));
                    m.setSpecialite(lecteur.GetString("specialite"));
                    medecins.Add(m);
                }
            }

            return medecins;
        }
        public Medecin Authentifier(string numeroRPPS, string motDePasse)
        {
            Medecin medecin = null;

            string sql = "SELECT numMedecin, nom, prenom, specialite, motDePasse " +
                         "FROM MEDECIN " +
                         "WHERE numeroRPPS = @rpps";

            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@rpps", numeroRPPS);

                using (MySqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        string hashStocke = r.GetString("motDePasse");

                        if (!BCrypt.Net.BCrypt.Verify(motDePasse, hashStocke))
                        {
                            return medecin;
                        }
                        medecin = new Medecin();
                        medecin.Id = r.GetInt32("numMedecin");
                        medecin.setNom(r.GetString("nom"));
                        medecin.setPrenom(r.GetString("prenom"));
                        medecin.setSpecialite(r.GetString("specialite"));

                        return medecin;
                    }
                }
            }

            return medecin;
        }

        public void HasherMotsDePasseExistants()
        {
            string sqlSelect = "SELECT numMedecin, motDePasse FROM MEDECIN";

            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            {
                List<KeyValuePair<int, string>> medecins = new List<KeyValuePair<int, string>>();

                using (MySqlCommand cmd = new MySqlCommand(sqlSelect, cnx))
                using (MySqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        medecins.Add(new KeyValuePair<int, string>(
                            r.GetInt32("numMedecin"),
                            r.GetString("motDePasse")));
                    }
                }

                foreach (var m in medecins)
                {
                    if (m.Value.StartsWith("$2"))
                        continue;

                    string hash = BCrypt.Net.BCrypt.HashPassword(m.Value);
                    string sqlUpdate = "UPDATE MEDECIN SET motDePasse = @hash WHERE numMedecin = @id";

                    using (MySqlCommand cmd = new MySqlCommand(sqlUpdate, cnx))
                    {
                        cmd.Parameters.AddWithValue("@hash", hash);
                        cmd.Parameters.AddWithValue("@id", m.Key);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
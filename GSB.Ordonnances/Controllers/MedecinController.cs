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

                        // Comparaison simple pour l'instant
                        // (le prof mentionne bcrypt mais ce n'est pas obligatoire pour le rendu)
                        if (motDePasse == hashStocke)
                        {
                            medecin = new Medecin();
                            medecin.Id = r.GetInt32("numMedecin");
                            medecin.setNom(r.GetString("nom"));
                            medecin.setPrenom(r.GetString("prenom"));
                            medecin.setSpecialite(r.GetString("specialite"));
                        }
                    }
                }
            }

            return medecin;
        }
    }
}
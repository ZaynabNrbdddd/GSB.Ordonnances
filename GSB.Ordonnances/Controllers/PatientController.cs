using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using GSB.Ordonnances.DataAccess;
using GSB.Ordonnances.Models;

namespace GSB.Ordonnances.Controllers
{
    public class PatientController
    {
        // ── TP 1 ────────────────────────────────────────────
        public List<Patient> ObtenirTousLesPatients()
        {
            List<Patient> patients = new List<Patient>();

            string sql = "SELECT numPatient, nom, prenom, " +
                         "dateNaissance, numeroSecu " +
                         "FROM PATIENT " +
                         "ORDER BY nom, prenom";

            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            using (MySqlDataReader lecteur = cmd.ExecuteReader())
            {
                while (lecteur.Read())
                {
                    Patient p = new Patient(
                        lecteur.GetString("nom"),
                        lecteur.GetString("prenom"),
                        lecteur.GetDateTime("dateNaissance"),
                        lecteur.GetString("numeroSecu")
                    );
                    p.Id = lecteur.GetInt32("numPatient");
                    patients.Add(p);
                }
            }

            return patients;
        }

        // ── TP 2 — Recherche par nom ─────────────────────────
        public List<Patient> RechercherParNom(string motCle)
        {
            List<Patient> patients = new List<Patient>();

            string sql = "SELECT numPatient, nom, prenom, " +
                         "dateNaissance, numeroSecu " +
                         "FROM PATIENT " +
                         "WHERE nom LIKE @motCle " +
                         "OR prenom LIKE @motCle " +
                         "ORDER BY nom, prenom";

            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@motCle", "%" + motCle + "%");

                using (MySqlDataReader lecteur = cmd.ExecuteReader())
                {
                    while (lecteur.Read())
                    {
                        Patient p = new Patient(
                            lecteur.GetString("nom"),
                            lecteur.GetString("prenom"),
                            lecteur.GetDateTime("dateNaissance"),
                            lecteur.GetString("numeroSecu")
                        );
                        p.Id = lecteur.GetInt32("numPatient");
                        patients.Add(p);
                    }
                }
            }

            return patients;
        }

        // ── TP 2 — Détail patient ────────────────────────────
        public Patient ObtenirParId(int id)
        {
            Patient patient = null;

            string sql = "SELECT numPatient, nom, prenom, " +
                         "dateNaissance, numeroSecu " +
                         "FROM PATIENT " +
                         "WHERE numPatient = @id";

            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@id", id);

                using (MySqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        patient = new Patient(
                            r.GetString("nom"),
                            r.GetString("prenom"),
                            r.GetDateTime("dateNaissance"),
                            r.GetString("numeroSecu")
                        );
                        patient.Id = r.GetInt32("numPatient");
                    }
                }
            }

            if (patient != null)
                patient.Allergies = ChargerAllergies(id);

            return patient;
        }

        // ── TP 2 — Allergies (méthode privée) ────────────────
        private List<string> ChargerAllergies(int idPatient)
        {
            List<string> allergies = new List<string>();

            string sql = "SELECT a.libelle " +
                         "FROM ETRE_ALLERGIQUE ea " +
                         "JOIN ALLERGIE a ON a.codeAllergie = ea.codeAllergie " +
                         "WHERE ea.numPatient = @id " +
                         "ORDER BY a.libelle";

            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@id", idPatient);

                using (MySqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        allergies.Add(r.GetString("libelle"));
                }
            }

            return allergies;
        }

        // ── TP 2 — Historique ordonnances ────────────────────
        public List<OrdonnanceResume> ObtenirHistorique(int idPatient)
        {
            List<OrdonnanceResume> historique = new List<OrdonnanceResume>();

            string sql = "SELECT o.numOrdonnance, o.dateEmission, " +
                         "m.nom AS medecinNom, " +
                         "m.specialite AS medecinSpecialite " +
                         "FROM ORDONNANCE o " +
                         "JOIN MEDECIN m ON m.numMedecin = o.numMedecin " +
                         "WHERE o.numPatient = @id " +
                         "ORDER BY o.dateEmission DESC";

            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@id", idPatient);

                using (MySqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        historique.Add(new OrdonnanceResume
                        {
                            Id = r.GetInt32("numOrdonnance"),
                            DateEmission = r.GetDateTime("dateEmission"),
                            MedecinNom = r.GetString("medecinNom"),
                            MedecinSpecialite = r.GetString("medecinSpecialite")
                        });
                    }
                }
            }

            return historique;
        }

        // ── TP 3 — Recherche combinée nom + allergie ─────────
        public List<Patient> RechercherParNomEtAllergie(string motCle, string libelleAllergie)
        {
            List<Patient> patients = new List<Patient>();

            string sql = "SELECT DISTINCT p.numPatient, p.nom, p.prenom, " +
                         "p.dateNaissance, p.numeroSecu " +
                         "FROM PATIENT p ";

            if (libelleAllergie != null)
            {
                sql += "JOIN ETRE_ALLERGIQUE ea ON ea.numPatient = p.numPatient " +
                       "JOIN ALLERGIE a ON a.codeAllergie = ea.codeAllergie ";
            }

            sql += "WHERE p.nom LIKE @motCle ";

            if (libelleAllergie != null)
                sql += "AND a.libelle = @libelle ";

            sql += "ORDER BY p.nom, p.prenom";

            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@motCle", "%" + motCle + "%");

                if (libelleAllergie != null)
                    cmd.Parameters.AddWithValue("@libelle", libelleAllergie);

                using (MySqlDataReader lecteur = cmd.ExecuteReader())
                {
                    while (lecteur.Read())
                    {
                        Patient p = new Patient(
                            lecteur.GetString("nom"),
                            lecteur.GetString("prenom"),
                            lecteur.GetDateTime("dateNaissance"),
                            lecteur.GetString("numeroSecu")
                        );
                        p.Id = lecteur.GetInt32("numPatient");
                        patients.Add(p);
                    }
                }
            }

            return patients;
        }

        // ── TP noté — CRUD ───────────────────────────────────
        public void AjouterPatient(string nom, string prenom,
                                    string dateNaissance, string numeroSecu)
        {
            string sql = "INSERT INTO PATIENT (nom, prenom, dateNaissance, numeroSecu) " +
                         "VALUES (@nom, @prenom, @dateNaissance, @numeroSecu)";

            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@nom", nom);
                cmd.Parameters.AddWithValue("@prenom", prenom);
                cmd.Parameters.AddWithValue("@dateNaissance", dateNaissance);
                cmd.Parameters.AddWithValue("@numeroSecu", numeroSecu);
                cmd.ExecuteNonQuery();
            }
        }

        public void ModifierPatient(int id, string nom, string prenom,
                                     string dateNaissance, string numeroSecu)
        {
            string sql = "UPDATE PATIENT SET nom = @nom, prenom = @prenom, " +
                         "dateNaissance = @dateNaissance, numeroSecu = @numeroSecu " +
                         "WHERE numPatient = @id";

            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@nom", nom);
                cmd.Parameters.AddWithValue("@prenom", prenom);
                cmd.Parameters.AddWithValue("@dateNaissance", dateNaissance);
                cmd.Parameters.AddWithValue("@numeroSecu", numeroSecu);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public void SupprimerPatient(int id)
        {
            string sql = "DELETE FROM PATIENT WHERE numPatient = @id";

            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
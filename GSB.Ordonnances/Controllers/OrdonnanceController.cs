using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using GSB.Ordonnances.DataAccess;
using GSB.Ordonnances.Models;

namespace GSB.Ordonnances.Controllers
{
    public class OrdonnanceController
    {
        public void EnregistrerOrdonnance(int idMedecin, int idPatient,
                                          List<LignePrescription> lignes)
        {
            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            {
                MySqlTransaction transaction = cnx.BeginTransaction();

                try
                {
                    // 1) Insertion de l'ordonnance
                    string sqlOrdonnance =
                        "INSERT INTO ORDONNANCE (dateEmission, numMedecin, numPatient) " +
                        "VALUES (@date, @idMedecin, @idPatient)";

                    int idOrdonnance;

                    using (MySqlCommand cmd = new MySqlCommand(sqlOrdonnance, cnx, transaction))
                    {
                        cmd.Parameters.AddWithValue("@date", DateTime.Now);
                        cmd.Parameters.AddWithValue("@idMedecin", idMedecin);
                        cmd.Parameters.AddWithValue("@idPatient", idPatient);
                        cmd.ExecuteNonQuery();
                        idOrdonnance = (int)cmd.LastInsertedId;
                    }

                    // 2) Insertion de chaque ligne de prescription
                    foreach (LignePrescription ligne in lignes)
                    {
                        string sqlLigne =
                            "INSERT INTO CONTENIR (numOrdonnance, codeMedicament, posologie, dureeJours) " +
                            "VALUES (@idOrdonnance, @codeMedicament, @posologie, @dureeJours)";

                        using (MySqlCommand cmd = new MySqlCommand(sqlLigne, cnx, transaction))
                        {
                            cmd.Parameters.AddWithValue("@idOrdonnance", idOrdonnance);
                            cmd.Parameters.AddWithValue("@codeMedicament", ligne.Medicament.Id);
                            cmd.Parameters.AddWithValue("@posologie", ligne.Posologie);
                            cmd.Parameters.AddWithValue("@dureeJours", ligne.DureeJours);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Tout s'est bien passé : on valide
                    transaction.Commit();
                }
                catch (Exception)
                {
                    // Une erreur est survenue : on annule tout
                    transaction.Rollback();
                    throw;
                }
            }
        }
        public List<LignePrescription> ObtenirLignes(int idOrdonnance)
        {
            List<LignePrescription> lignes = new List<LignePrescription>();

            string sql = "SELECT m.codeMedicament, m.nom, m.dosage, " +
                         "c.posologie, c.dureeJours " +
                         "FROM CONTENIR c " +
                         "JOIN MEDICAMENT m ON m.codeMedicament = c.codeMedicament " +
                         "WHERE c.numOrdonnance = @id";

            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@id", idOrdonnance);

                using (MySqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        Medicament med = new Medicament();
                        med.Id = r.GetInt32("codeMedicament");
                        med.setNom(r.GetString("nom"));
                        med.setDosage(r.GetString("dosage"));

                        LignePrescription ligne = new LignePrescription();
                        ligne.setMedicament(med);
                        ligne.setPosologie(r.GetString("posologie"));
                        ligne.setDureeJours(r.GetInt32("dureeJours"));
                        lignes.Add(ligne);
                    }
                }
            }

            return lignes;
        }
        public System.Data.DataTable ObtenirStatsPrescriptions(DateTime debut, DateTime fin)
        {
            System.Data.DataTable table = new System.Data.DataTable();
            table.Columns.Add("Médicament", typeof(string));
            table.Columns.Add("Nombre de prescriptions", typeof(int));

            string sql = "SELECT m.nom, COUNT(*) AS nbPrescriptions " +
                         "FROM CONTENIR c " +
                         "JOIN ORDONNANCE o ON o.numOrdonnance = c.numOrdonnance " +
                         "JOIN MEDICAMENT m ON m.codeMedicament = c.codeMedicament " +
                         "WHERE o.dateEmission BETWEEN @debut AND @fin " +
                         "GROUP BY m.codeMedicament, m.nom " +
                         "ORDER BY nbPrescriptions DESC";

            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@debut", debut);
                cmd.Parameters.AddWithValue("@fin", fin);

                using (MySqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        table.Rows.Add(r.GetString("nom"), r.GetInt32("nbPrescriptions"));
                    }
                }
            }

            return table;
        }
    }
}

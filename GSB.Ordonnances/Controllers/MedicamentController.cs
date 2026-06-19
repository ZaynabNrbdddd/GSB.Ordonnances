using System.Collections.Generic;
using MySql.Data.MySqlClient;
using GSB.Ordonnances.DataAccess;
using GSB.Ordonnances.Models;

namespace GSB.Ordonnances.Controllers
{
    public class MedicamentController
    {
        public List<Medicament> ObtenirTousLesMedicaments()
        {
            List<Medicament> medicaments = new List<Medicament>();

            string sql = "SELECT codeMedicament, nom, dosage " +
                         "FROM MEDICAMENT " +
                         "ORDER BY nom";

            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            using (MySqlDataReader lecteur = cmd.ExecuteReader())
            {
                while (lecteur.Read())
                {
                    Medicament m = new Medicament();
                    m.Id = lecteur.GetInt32("codeMedicament");
                    m.setNom(lecteur.GetString("nom"));
                    m.setDosage(lecteur.GetString("dosage"));
                    medicaments.Add(m);
                }
            }

            return medicaments;
        }

        public List<Molecule> ObtenirMoleculesParMedicament(int codeMedicament)
        {
            List<Molecule> molecules = new List<Molecule>();

            string sql = "SELECT mo.codeMolecule, mo.nom " +
                         "FROM MOLECULE mo " +
                         "JOIN COMPOSER c ON c.codeMolecule = mo.codeMolecule " +
                         "WHERE c.codeMedicament = @code " +
                         "ORDER BY mo.nom";

            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@code", codeMedicament);

                using (MySqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        Molecule mol = new Molecule();
                        mol.Id = r.GetInt32("codeMolecule");
                        mol.setNom(r.GetString("nom"));
                        molecules.Add(mol);
                    }
                }
            }

            return molecules;
        }
    }
}
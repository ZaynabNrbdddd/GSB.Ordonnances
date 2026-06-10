using System;

namespace GSB.Ordonnances.Models
{
    /// <summary>
    /// Objet léger conçu uniquement pour afficher
    /// l'historique d'un patient dans le DataGridView.
    /// C'est un DTO (Data Transfer Object).
    /// </summary>
    public class OrdonnanceResume
    {
        public int Id { get; set; }
        public DateTime DateEmission { get; set; }
        public string MedecinNom { get; set; }
        public string MedecinSpecialite { get; set; }
    }
}
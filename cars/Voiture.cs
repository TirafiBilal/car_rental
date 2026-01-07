using System;

namespace cars
{
    public class Voiture
    {
        public string Modele { get; set; }
        public string ImageUrl { get; set; }
        public int Disponible { get; set; }
        public CategorieVoiture Categorie { get; set; }

        // NEW: Technical Description (Default value provided for testing)
        public string FicheTechnique { get; set; } = "Moteur 1.6L Diesel • 5 Places • Boîte Manuelle • Climatisation • Bluetooth • GPS Intégré";

        public string DisplayPrix => $"{Categorie?.PrixParJour} MAD / jour";
        public string DisplayStock => $"{Disponible} Dispo.";
    }
}
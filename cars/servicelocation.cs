using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;

namespace cars
{
    public static class ServiceLocation
    {
        // ==================== 1. DATA INITIALIZATION (11 Models per Category) ====================
        public static List<CategorieVoiture> Categories = new List<CategorieVoiture>
        {
            // --- ECONOMIQUE ---
            new CategorieVoiture("Economique", 200)
            {
                ListeVoitures = new List<Voiture>
                {
                    new Voiture { Modele = "Dacia Logan", Disponible = 10, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/2/2a/2021_Dacia_Logan_Comfort.jpg" },
                    new Voiture { Modele = "Renault Clio 5", Disponible = 8, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/e/e3/Renault_Clio_V_Esprit_Alpine_E-Tech_Full_Hybrid_145_%28VI%29_%E2%80%93_f_04042024.jpg/420px-Renault_Clio_V_Esprit_Alpine_E-Tech_Full_Hybrid_145_%28VI%29_%E2%80%93_f_04042024.jpg" },
                    new Voiture { Modele = "Peugeot 208", Disponible = 8, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/f/f6/Peugeot_208_II_IMG_4044.jpg/420px-Peugeot_208_II_IMG_4044.jpg" },
                    new Voiture { Modele = "Citroën C3", Disponible = 6, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/0/04/Citroen_C3_III_facelift_2021.jpg/420px-Citroen_C3_III_facelift_2021.jpg" },
                    new Voiture { Modele = "Fiat Panda", Disponible = 5, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/f/fa/Fiat_Panda_Cross_IMG_3662.jpg/420px-Fiat_Panda_Cross_IMG_3662.jpg" },
                    new Voiture { Modele = "Hyundai i10", Disponible = 5, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/6/6f/Hyundai_i10_%28AC3%29_IMG_3593.jpg/420px-Hyundai_i10_%28AC3%29_IMG_3593.jpg" },
                    new Voiture { Modele = "Kia Picanto", Disponible = 4, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/7/76/Kia_Picanto_GT-Line_%28JA%2C_Facelift%29_%E2%80%93_f_17042021.jpg/420px-Kia_Picanto_GT-Line_%28JA%2C_Facelift%29_%E2%80%93_f_17042021.jpg" },
                    new Voiture { Modele = "Toyota Yaris", Disponible = 6, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3e/2020_Toyota_Yaris_Design_HEV_CVT_1.5_Front.jpg/420px-2020_Toyota_Yaris_Design_HEV_CVT_1.5_Front.jpg" },
                    new Voiture { Modele = "Ford Fiesta", Disponible = 3, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/7/7d/2017_Ford_Fiesta_Zetec_Turbo_1.0_Front.jpg/420px-2017_Ford_Fiesta_Zetec_Turbo_1.0_Front.jpg" },
                    new Voiture { Modele = "Opel Corsa", Disponible = 4, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/c/c9/Opel_Corsa_F_IMG_3484.jpg/420px-Opel_Corsa_F_IMG_3484.jpg" },
                    new Voiture { Modele = "Suzuki Swift", Disponible = 5, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/2/22/Suzuki_Swift_VI_IAA_2017.jpg/420px-Suzuki_Swift_VI_IAA_2017.jpg" }
                }
            },

            // --- CLASSIQUE ---
            new CategorieVoiture("Classique", 400)
            {
                ListeVoitures = new List<Voiture>
                {
                    new Voiture { Modele = "Volkswagen Golf 8", Disponible = 5, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/c/ce/VW_Golf_VIII_1.5_eTSI_R-Line_%E2%80%93_f_17042021.jpg/420px-VW_Golf_VIII_1.5_eTSI_R-Line_%E2%80%93_f_17042021.jpg" },
                    new Voiture { Modele = "Hyundai Elantra", Disponible = 4, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/3/30/2021_Hyundai_Elantra_Limited_%28United_States%29_front_view.jpg/420px-2021_Hyundai_Elantra_Limited_%28United_States%29_front_view.jpg" },
                    new Voiture { Modele = "Toyota Corolla", Disponible = 6, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/8/87/Toyota_Corolla_Hybrid_TS_2.0_Lounge_%28E210%29_%E2%80%93_f_17082019.jpg/420px-Toyota_Corolla_Hybrid_TS_2.0_Lounge_%28E210%29_%E2%80%93_f_17082019.jpg" },
                    new Voiture { Modele = "Honda Civic", Disponible = 3, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/2/23/2022_Honda_Civic_Touring_Sedan_in_Platinum_White_Pearl%2C_front_left.jpg/420px-2022_Honda_Civic_Touring_Sedan_in_Platinum_White_Pearl%2C_front_left.jpg" },
                    new Voiture { Modele = "Mazda 3", Disponible = 3, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/9/96/2019_Mazda3_SE-L_Lux_2.0_Front.jpg/420px-2019_Mazda3_SE-L_Lux_2.0_Front.jpg" },
                    new Voiture { Modele = "Ford Focus", Disponible = 4, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/6/69/Ford_Focus_Turnier_ST-Line_%28IV%29_%E2%80%93_f_24032019.jpg/420px-Ford_Focus_Turnier_ST-Line_%28IV%29_%E2%80%93_f_24032019.jpg" },
                    new Voiture { Modele = "Renault Megane", Disponible = 5, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/6/67/Renault_Megane_IV_Grandtour_Facelift_IMG_3396.jpg/420px-Renault_Megane_IV_Grandtour_Facelift_IMG_3396.jpg" },
                    new Voiture { Modele = "Peugeot 308", Disponible = 4, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/a/a2/Peugeot_308_III_IMG_4593.jpg/420px-Peugeot_308_III_IMG_4593.jpg" },
                    new Voiture { Modele = "Audi A3", Disponible = 2, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/e/ee/Audi_A3_8Y_Sportback_35_TFSI_advanced_Ibiswei%C3%9F.jpg/420px-Audi_A3_8Y_Sportback_35_TFSI_advanced_Ibiswei%C3%9F.jpg" },
                    new Voiture { Modele = "BMW 1 Series", Disponible = 2, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/d/d3/2019_BMW_118i_M_Sport_Automatic_1.5_Front.jpg/420px-2019_BMW_118i_M_Sport_Automatic_1.5_Front.jpg" },
                    new Voiture { Modele = "Mercedes A-Class", Disponible = 3, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/f/f7/2018_Mercedes-Benz_A200_AMG_Line_1.3_Front.jpg/420px-2018_Mercedes-Benz_A200_AMG_Line_1.3_Front.jpg" }
                }
            },

            // --- PREMIUM ---
            new CategorieVoiture("Premium", 800)
            {
                ListeVoitures = new List<Voiture>
                {
                    new Voiture { Modele = "Mercedes Class C", Disponible = 2, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/3/30/Mercedes-Benz_W206_IMG_5475.jpg/420px-Mercedes-Benz_W206_IMG_5475.jpg" },
                    new Voiture { Modele = "Range Rover Evoque", Disponible = 2, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/f/f0/Land_Rover_Range_Rover_Evoque_L551_IMG_2339.jpg/420px-Land_Rover_Range_Rover_Evoque_L551_IMG_2339.jpg" },
                    new Voiture { Modele = "BMW 3 Series", Disponible = 3, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/5/5e/BMW_330i_M_Sport_%28G20%29_%E2%80%93_f_16032019.jpg/420px-BMW_330i_M_Sport_%28G20%29_%E2%80%93_f_16032019.jpg" },
                    new Voiture { Modele = "Audi A4", Disponible = 3, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/1/16/Audi_A4_B9_Facelift_Avant_S-Line_V_Daytonagrau.jpg/420px-Audi_A4_B9_Facelift_Avant_S-Line_V_Daytonagrau.jpg" },
                    new Voiture { Modele = "Volvo XC60", Disponible = 2, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/c/c2/Volvo_XC60_II_T8_Twin_Engine_AWD_R-Design_%E2%80%93_f_24032019.jpg/420px-Volvo_XC60_II_T8_Twin_Engine_AWD_R-Design_%E2%80%93_f_24032019.jpg" },
                    new Voiture { Modele = "Jaguar XE", Disponible = 1, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/2/23/Jaguar_XE_Facelift_P300_AWD_HSE_R-Dynamic_%E2%80%93_f_20042019.jpg/420px-Jaguar_XE_Facelift_P300_AWD_HSE_R-Dynamic_%E2%80%93_f_20042019.jpg" },
                    new Voiture { Modele = "Alfa Romeo Giulia", Disponible = 1, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/a/a6/Alfa_Romeo_Giulia_Veloce_%28952%29_IMG_3702.jpg/420px-Alfa_Romeo_Giulia_Veloce_%28952%29_IMG_3702.jpg" },
                    new Voiture { Modele = "Tesla Model 3", Disponible = 2, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/9/91/2019_Tesla_Model_3_Performance_AWD_Front.jpg/420px-2019_Tesla_Model_3_Performance_AWD_Front.jpg" },
                    new Voiture { Modele = "Lexus IS", Disponible = 2, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/1/1e/2017_Lexus_IS_300h_Advance_CVT_2.5_Front.jpg/420px-2017_Lexus_IS_300h_Advance_CVT_2.5_Front.jpg" },
                    new Voiture { Modele = "Porsche Macan", Disponible = 1, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4b/Porsche_Macan_GTS_%28Facelift%29_IMG_3482.jpg/420px-Porsche_Macan_GTS_%28Facelift%29_IMG_3482.jpg" },
                    new Voiture { Modele = "Mercedes GLC", Disponible = 2, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/d/d4/Mercedes-Benz_GLC_220_d_4MATIC_AMG_Line_%28X_253%29_%E2%80%93_f_14042019.jpg/420px-Mercedes-Benz_GLC_220_d_4MATIC_AMG_Line_%28X_253%29_%E2%80%93_f_14042019.jpg" }
                }
            }
        };

        // Static Constructor: Links cars back to their categories automatically
        static ServiceLocation()
        {
            foreach (var cat in Categories)
            {
                foreach (var car in cat.ListeVoitures)
                {
                    car.Categorie = cat;
                }
            }
        }

        // ==================== 2. FILE MANAGEMENT (STOCK & RENTALS) ====================

        private static string dossier = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\cars\\Data");
        private static string fichierStock = Path.Combine(dossier, "stock_models.txt"); // Saves specific model stock
        private static string fichierRentals = Path.Combine(dossier, "rentals.txt");

        public static void Charger()
        {
            if (!Directory.Exists(dossier)) Directory.CreateDirectory(dossier);

            // Create stock file if missing
            if (!File.Exists(fichierStock))
            {
                SauvegarderStock();
                return;
            }

            try
            {
                string[] lignes = File.ReadAllLines(fichierStock);
                foreach (string ligne in lignes)
                {
                    string[] parts = ligne.Split(';');
                    if (parts.Length == 2)
                    {
                        // Find the car by name across ALL categories
                        string modelName = parts[0];
                        if (int.TryParse(parts[1], out int dispo))
                        {
                            foreach (var cat in Categories)
                            {
                                var voiture = cat.ListeVoitures.FirstOrDefault(v => v.Modele == modelName);
                                if (voiture != null)
                                {
                                    voiture.Disponible = dispo;
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur chargement stock: " + ex.Message);
            }
        }

        public static void SauvegarderStock()
        {
            if (!Directory.Exists(dossier)) Directory.CreateDirectory(dossier);

            using (StreamWriter sw = new StreamWriter(fichierStock))
            {
                foreach (var cat in Categories)
                {
                    foreach (var voiture in cat.ListeVoitures)
                    {
                        sw.WriteLine($"{voiture.Modele};{voiture.Disponible}");
                    }
                }
            }
        }

        // ==================== 3. RENTAL LOGIC ====================

        // Rent a SPECIFIC CAR
        // Louer une voiture SPÉCIFIQUE
        // Change 'void' to 'bool'
        public static bool Louer(Utilisateur user, Voiture voiture, int jours)
        {
            // 1. NEW CHECK: Verify if the user already has an active rental for this model
            List<Location> activeRentals = GetActiveRentals(user);
            bool alreadyRented = activeRentals.Any(loc => loc.Voiture.Modele == voiture.Modele);

            if (alreadyRented)
            {
                MessageBox.Show($"Vous avez déjà une location en cours pour le modèle {voiture.Modele}.\nVeuillez retourner le véhicule avant d'en louer un autre.",
                                "Location impossible", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            // 2. STOCK CHECK
            if (voiture.Disponible > 0)
            {
                voiture.Disponible--;
                SauvegarderStock();

                // 3. SAVE TO FILE (With Phone Number)
                // Format: User|ModelName|Days|Date|IsReturned|Phone
                string line = $"{user.Nom}|{voiture.Modele}|{jours}|{DateTime.Now}|false|{user.Telephone}";
                File.AppendAllText(fichierRentals, line + Environment.NewLine);

                return true; // Success
            }
            else
            {
                MessageBox.Show($"{voiture.Modele} n'est plus disponible.", "Stock épuisé", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false; // Failure
            }
        }

        public static decimal Retourner(Location loc)
        {
            if (loc.EstRetournee) return 0;

            loc.Voiture.Disponible++;
            SauvegarderStock();
            UpdateRentalFile(loc);

            loc.EstRetournee = true;
            return loc.DureeJours * loc.Voiture.Categorie.PrixParJour;
        }

        public static List<Location> GetActiveRentals(Utilisateur u)
        {
            var list = new List<Location>();
            if (!File.Exists(fichierRentals)) return list;

            var lines = File.ReadAllLines(fichierRentals);
            foreach (var line in lines)
            {
                var parts = line.Split('|');
                if (parts.Length >= 5)
                {
                    string username = parts[0];
                    string modelName = parts[1];
                    int days = int.Parse(parts[2]);
                    DateTime date = DateTime.Parse(parts[3]);
                    bool isReturned = bool.Parse(parts[4]);

                    if (username == u.Nom && !isReturned)
                    {
                        // Find the car object by name
                        Voiture foundCar = null;
                        foreach (var cat in Categories)
                        {
                            foundCar = cat.ListeVoitures.FirstOrDefault(v => v.Modele == modelName);
                            if (foundCar != null) break;
                        }

                        if (foundCar != null)
                        {
                            list.Add(new Location
                            {
                                User = u,
                                Voiture = foundCar,
                                DureeJours = days,
                                DateLocation = date,
                                EstRetournee = isReturned
                            });
                        }
                    }
                }
            }
            return list;
        }

        private static void UpdateRentalFile(Location locToReturn)
        {
            if (!File.Exists(fichierRentals)) return;
            var lines = File.ReadAllLines(fichierRentals).ToList();

            for (int i = 0; i < lines.Count; i++)
            {
                var parts = lines[i].Split('|');

                // Vérification de la ligne (Nom + Date correspondante)
                if (parts.Length >= 4 &&
                    parts[0] == locToReturn.User.Nom &&
                    parts[3] == locToReturn.DateLocation.ToString())
                {
                    // Reconstruction de la ligne de base : User|Model|Days|Date|TRUE
                    string newLine = $"{parts[0]}|{parts[1]}|{parts[2]}|{parts[3]}|true";

                    // MODIFICATION : Si la ligne contient une 6ème partie (le téléphone), on la garde !
                    if (parts.Length > 5)
                    {
                        newLine += "|" + parts[5];
                    }

                    lines[i] = newLine;
                    break;
                }
            }
            File.WriteAllLines(fichierRentals, lines);
        }
    }
}
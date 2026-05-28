using BLL;

namespace GUI
{
    class Program
    {
        static Garage monGarage = new Garage("Mon Garage - 10 Rue de la Paix");

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bool running = true;

            while (running)
            {
                AfficherMenu();
                string choix = Console.ReadLine()?.Trim() ?? "";

                switch (choix)
                {
                    case "1":
                        AjouterVoiture();
                        break;
                    case "2":
                        AjouterMoto();
                        break;
                    case "3":
                        AfficherTousLesVehicules();
                        break;
                    case "4":
                        SupprimerVehicule();
                        break;
                    case "5":
                        AfficherCaracteristiques();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("\nAu revoir !");
                        break;
                    default:
                        Console.WriteLine("Option invalide. Veuillez réessayer.");
                        break;
                }

                if (running)
                {
                    Console.WriteLine("\nAppuyez sur Entrée pour continuer...");
                    Console.ReadLine();
                }
            }
        }

        static void AfficherMenu()
        {
            Console.Clear();
            Console.WriteLine("╔═══════════════════════════════════╗");
            Console.WriteLine("║         MON GARAGE                ║");
            Console.WriteLine("╠═══════════════════════════════════╣");
            Console.WriteLine("║  1. Ajouter une Voiture           ║");
            Console.WriteLine("║  2. Ajouter une Moto              ║");
            Console.WriteLine("║  3. Afficher tous les véhicules   ║");
            Console.WriteLine("║  4. Supprimer un véhicule         ║");
            Console.WriteLine("║  5. Caractéristiques d'un véhicule║");
            Console.WriteLine("║  0. Quitter                       ║");
            Console.WriteLine("╚═══════════════════════════════════╝");
            Console.Write("\nVotre choix : ");
        }

        static void AjouterVoiture()
        {
            Console.Clear();
            Console.WriteLine("=== Nouvelle Voiture ===\n");

            Console.Write("Immatriculation : ");
            string immat = Console.ReadLine() ?? "";

            Console.Write("Année           : ");
            int annee = int.TryParse(Console.ReadLine(), out int a) ? a : 2024;

            Console.Write("Couleur         : ");
            string couleur = Console.ReadLine() ?? "";

            Console.Write("Marque          : ");
            string marque = Console.ReadLine() ?? "";

            Console.Write("Type            : ");
            string type = Console.ReadLine() ?? "";

            Voiture v = new Voiture(immat, annee, couleur, marque, type);
            monGarage.addAuto(v);

            Console.WriteLine($"\n✔ Voiture '{immat}' ajoutée avec succès !");
        }

        static void AjouterMoto()
        {
            Console.Clear();
            Console.WriteLine("=== Nouvelle Moto ===\n");

            Console.Write("Immatriculation : ");
            string immat = Console.ReadLine() ?? "";

            Console.Write("Année           : ");
            int annee = int.TryParse(Console.ReadLine(), out int a) ? a : 2024;

            Console.Write("Cylindre        : ");
            int cylindre = int.TryParse(Console.ReadLine(), out int c) ? c : 0;

            Console.Write("Vitesse Max     : ");
            int vitesse = int.TryParse(Console.ReadLine(), out int v) ? v : 0;

            Moto m = new Moto(immat, annee, cylindre, vitesse);
            monGarage.addAuto(m);

            Console.WriteLine($"\n✔ Moto '{immat}' ajoutée avec succès !");
        }

        static void AfficherTousLesVehicules()
        {
            Console.Clear();
            Console.WriteLine("=== Liste des Véhicules ===\n");

            var autos = monGarage.GetAutos();
            if (autos.Count == 0)
            {
                Console.WriteLine("Aucun véhicule dans le garage.");
                return;
            }

            Console.WriteLine($"{"#",-4} {"Immatriculation",-20} {"Année",-8} {"Type",-10}");
            Console.WriteLine(new string('-', 45));

            for (int i = 0; i < autos.Count; i++)
            {
                string type = autos[i] is Voiture ? "Voiture" : "Moto";
                Console.WriteLine($"{i,-4} {autos[i].Immatriculation,-20} {autos[i].Annee,-8} {type,-10}");
            }
        }

        static void SupprimerVehicule()
        {
            Console.Clear();
            Console.WriteLine("=== Supprimer un Véhicule ===\n");

            var autos = monGarage.GetAutos();
            if (autos.Count == 0)
            {
                Console.WriteLine("Aucun véhicule dans le garage.");
                return;
            }

            AfficherTousLesVehicules();
            Console.Write("\nEntrez le numéro du véhicule à supprimer : ");
            if (int.TryParse(Console.ReadLine(), out int index))
            {
                if (index >= 0 && index < autos.Count)
                {
                    string immat = autos[index].Immatriculation;
                    monGarage.deleteAuto(index);
                    Console.WriteLine($"\n✔ Véhicule '{immat}' supprimé !");
                }
                else
                {
                    Console.WriteLine("Index invalide.");
                }
            }
        }

        static void AfficherCaracteristiques()
        {
            Console.Clear();
            Console.WriteLine("=== Caractéristiques d'un Véhicule ===\n");

            var autos = monGarage.GetAutos();
            if (autos.Count == 0)
            {
                Console.WriteLine("Aucun véhicule dans le garage.");
                return;
            }

            AfficherTousLesVehicules();
            Console.Write("\nEntrez le numéro du véhicule : ");
            if (int.TryParse(Console.ReadLine(), out int index))
            {
                Automobile auto = monGarage.getAuto(index);
                if (auto != null)
                {
                    Console.WriteLine("\n--- Caractéristiques ---");
                    Console.WriteLine($"Immatriculation : {auto.Immatriculation}");
                    Console.WriteLine($"Année           : {auto.Annee}");

                    if (auto is Voiture v)
                    {
                        Console.WriteLine($"Type            : Voiture");
                        Console.WriteLine($"Couleur         : {v.Couleur}");
                        Console.WriteLine($"Marque          : {v.Marque}");
                        Console.WriteLine($"Type Voiture    : {v.TypeV}");
                    }
                    else if (auto is Moto m)
                    {
                        Console.WriteLine($"Type            : Moto");
                        Console.WriteLine($"Cylindre        : {m.Cylindre}");
                        Console.WriteLine($"Vitesse Max     : {m.VitesseMax} km/h");
                    }
                }
                else
                {
                    Console.WriteLine("Véhicule introuvable.");
                }
            }
        }
    }
}

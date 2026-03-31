using System;
using System.Collections.Generic;

namespace TpClassesAbstraitesAppareils
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("=== Exercice 2 : Ordinateur ===");
            var ordinateur1 = new Ordinateur("Lenovo", "ThinkPad", new DateTime(2021, 5, 10), 15.6);
            ordinateur1.Allumer();
            ordinateur1.AfficherType();
            ordinateur1.AfficherGarantie();
            ordinateur1.AfficherInfos();
            Console.WriteLine(ordinateur1);

            Console.WriteLine();
            Console.WriteLine("=== Exercice 3 : Smartphone ===");
            var smartphone1 = new Smartphone("Samsung", "Galaxy S22", new DateTime(2022, 3, 15), 3);
            smartphone1.Allumer();
            smartphone1.AfficherType();
            smartphone1.AfficherGarantie();
            smartphone1.AfficherInfos();

            Console.WriteLine();
            Console.WriteLine("=== Exercice 4 : Dates et ancienneté ===");
            var ordinateur2 = new Ordinateur("Dell", "XPS 13", new DateTime(2019, 9, 1), 13.4);
            var smartphone2 = new Smartphone("Apple", "iPhone 12", new DateTime(2020, 10, 23), 2);
            Console.WriteLine($"Ordinateur1 ancienneté : {ordinateur1.CalculerAnciennete()} année(s)");
            Console.WriteLine($"Ordinateur2 ancienneté : {ordinateur2.CalculerAnciennete()} année(s)");
            Console.WriteLine($"Smartphone1 ancienneté : {smartphone1.CalculerAnciennete()} année(s)");
            Console.WriteLine($"Smartphone2 ancienneté : {smartphone2.CalculerAnciennete()} année(s)");

            Console.WriteLine();
            Console.WriteLine("=== Exercice 5 : Liste d'appareils ===");
            var appareils = new List<Appareil> { ordinateur1, ordinateur2, smartphone1, smartphone2 };
            foreach (var appareil in appareils)
            {
                appareil.Allumer();
                appareil.AfficherType();
                appareil.AfficherGarantie();
                appareil.AfficherInfos();
                Console.WriteLine();
            }

            Console.WriteLine("=== Exercice 6 : Dictionnaire d'appareils ===");
            var dictionnaire = new Dictionary<string, Appareil>
            {
                [ordinateur1.Modele] = ordinateur1,
                [ordinateur2.Modele] = ordinateur2,
                [smartphone1.Modele] = smartphone1,
                [smartphone2.Modele] = smartphone2
            };

            var cleRecherche = "ThinkPad";
            if (dictionnaire.TryGetValue(cleRecherche, out var appareilTrouve))
            {
                Console.WriteLine($"Appareil trouvé pour la clé '{cleRecherche}' :");
                appareilTrouve.AfficherInfos();
            }
            else
            {
                Console.WriteLine($"Clé '{cleRecherche}' introuvable.");
            }

            Console.WriteLine();
            Console.WriteLine("=== Exercice 7 : CatalogueAppareils avec try/catch ===");
            var catalogue = new CatalogueAppareils();
            catalogue.AjouterAppareil(ordinateur1);
            catalogue.AjouterAppareil(ordinateur2);
            catalogue.AjouterAppareil(smartphone1);
            catalogue.AjouterAppareil(smartphone2);

            Console.WriteLine("Recherche d'un modèle existant :");
            catalogue.RechercherAppareil("XPS 13");

            Console.WriteLine();
            Console.WriteLine("Recherche d'un modèle inexistant :");
            catalogue.RechercherAppareil("Inconnu");
        }
    }
}

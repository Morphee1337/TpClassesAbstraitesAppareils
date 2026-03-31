using System;

namespace TpClassesAbstraitesAppareils
{
    public class Ordinateur : Appareil
    {
        private double tailleEcran;

        public double TailleEcran
        {
            get => tailleEcran;
            set => tailleEcran = value;
        }

        public Ordinateur(string marque, string modele, DateTime dateFabrication, double tailleEcran)
            : base(marque, modele, dateFabrication)
        {
            this.tailleEcran = tailleEcran;
        }

        public override void AfficherType()
        {
            Console.WriteLine("Je suis un ordinateur.");
        }

        public override void AfficherInfos()
        {
            Console.WriteLine($"Marque : {Marque}");
            Console.WriteLine($"Modèle : {Modele}");
            Console.WriteLine($"Date de fabrication : {DateFabrication:d}");
            Console.WriteLine($"Taille d'écran : {TailleEcran}");
            Console.WriteLine($"Ancienneté : {CalculerAnciennete()} année(s)");
        }

        public override int CalculerAnciennete()
        {
            return DateTime.Now.Year - DateFabrication.Year;
        }

        public override string ToString()
        {
            return $"Ordinateur - Marque : {Marque}, Modèle : {Modele}, Taille écran : {TailleEcran}";
        }
    }
}

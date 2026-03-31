using System;

namespace TpClassesAbstraitesAppareils
{
    public class Smartphone : Appareil
    {
        private int nbCapteursPhoto;

        public int NbCapteursPhoto
        {
            get => nbCapteursPhoto;
            set => nbCapteursPhoto = value;
        }

        public Smartphone(string marque, string modele, DateTime dateFabrication, int nbCapteursPhoto)
            : base(marque, modele, dateFabrication)
        {
            this.nbCapteursPhoto = nbCapteursPhoto;
        }

        public override void AfficherInfos()
        {
            Console.WriteLine($"Marque : {Marque}");
            Console.WriteLine($"Modèle : {Modele}");
            Console.WriteLine($"Date de fabrication : {DateFabrication:d}");
            Console.WriteLine($"Nombre de capteurs photo : {NbCapteursPhoto}");
            Console.WriteLine($"Ancienneté : {CalculerAnciennete()} année(s)");
        }

        public override int CalculerAnciennete()
        {
            return DateTime.Now.Year - DateFabrication.Year;
        }
    }
}

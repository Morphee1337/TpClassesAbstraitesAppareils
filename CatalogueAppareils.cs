using System;
using System.Collections.Generic;

namespace TpClassesAbstraitesAppareils
{
    public class CatalogueAppareils
    {
        private Dictionary<string, Appareil> appareils;

        public Dictionary<string, Appareil> Appareils => appareils;

        public CatalogueAppareils()
        {
            appareils = new Dictionary<string, Appareil>();
        }

        public void AjouterAppareil(Appareil appareil)
        {
            if (appareil == null)
            {
                return;
            }

            if (!appareils.ContainsKey(appareil.Modele))
            {
                appareils.Add(appareil.Modele, appareil);
            }
            else
            {
                appareils[appareil.Modele] = appareil;
            }
        }

        public void RechercherAppareil(string modele)
        {
            try
            {
                var appareil = appareils[modele];
                appareil.AfficherInfos();
            }
            catch (KeyNotFoundException)
            {
                Console.WriteLine("Aucun appareil trouvé pour cette clé.");
            }
        }
    }
}

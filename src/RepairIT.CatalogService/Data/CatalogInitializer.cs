using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;

namespace RepairIT.CatalogService.Data;

// Quelques ordinateurs pour ne pas démarrer avec un catalogue vide.
public static class CatalogInitializer
{
    public static void Initialiser(CatalogDbContext context)
    {
        if (context.Ordinateurs.Any())
        {
            return;
        }

        context.Ordinateurs.AddRange(OrdinateursDeDepart());
        context.SaveChanges();
    }

    private static List<Ordinateur> OrdinateursDeDepart()
    {
        return new List<Ordinateur>
        {
            new Ordinateur { Nom = "PC Bureau Pro", Marque = "Dell", Modele = "OptiPlex 7010", NumeroSerie = "DL-7010-001", Processeur = "Intel Core i5-13500", Ram = 16, StockageGo = 512, TypeStockage = TypeStockage.SSD, Prix = 849.99m, QuantiteEnStock = 8, Etat = EtatOrdinateur.Neuf },
            new Ordinateur { Nom = "Portable Étudiant", Marque = "Lenovo", Modele = "IdeaPad 5", NumeroSerie = "LN-IP5-002", Processeur = "AMD Ryzen 5 7530U", Ram = 8, StockageGo = 512, TypeStockage = TypeStockage.NVMe, Prix = 599.00m, QuantiteEnStock = 12, Etat = EtatOrdinateur.Neuf },
            new Ordinateur { Nom = "Ultrabook", Marque = "Apple", Modele = "MacBook Air M2", NumeroSerie = "AP-MBA-003", Processeur = "Apple M2", Ram = 8, StockageGo = 256, TypeStockage = TypeStockage.NVMe, Prix = 1099.00m, QuantiteEnStock = 4, Etat = EtatOrdinateur.Neuf },
            new Ordinateur { Nom = "Portable Gamer", Marque = "Asus", Modele = "ROG Strix G16", NumeroSerie = "AS-ROG-004", Processeur = "Intel Core i7-13650HX", Ram = 32, StockageGo = 1000, TypeStockage = TypeStockage.NVMe, Prix = 1699.99m, QuantiteEnStock = 3, Etat = EtatOrdinateur.Neuf },
            new Ordinateur { Nom = "Portable Pro", Marque = "HP", Modele = "EliteBook 840 G8", NumeroSerie = "HP-840-005", Processeur = "Intel Core i5-1135G7", Ram = 16, StockageGo = 256, TypeStockage = TypeStockage.SSD, Prix = 549.00m, QuantiteEnStock = 6, Etat = EtatOrdinateur.Reconditionne },
            new Ordinateur { Nom = "Tour Bureautique", Marque = "Acer", Modele = "Aspire TC", NumeroSerie = "AC-ATC-006", Processeur = "Intel Core i3-12100", Ram = 8, StockageGo = 1000, TypeStockage = TypeStockage.HDD, Prix = 399.00m, QuantiteEnStock = 10, Etat = EtatOrdinateur.Neuf },
            new Ordinateur { Nom = "Portable Léger", Marque = "Microsoft", Modele = "Surface Laptop 4", NumeroSerie = "MS-SL4-007", Processeur = "AMD Ryzen 5 4680U", Ram = 8, StockageGo = 256, TypeStockage = TypeStockage.SSD, Prix = 499.00m, QuantiteEnStock = 2, Etat = EtatOrdinateur.Occasion },
            new Ordinateur { Nom = "Station de travail", Marque = "Lenovo", Modele = "ThinkStation P360", NumeroSerie = "LN-P360-008", Processeur = "Intel Core i9-12900", Ram = 64, StockageGo = 2000, TypeStockage = TypeStockage.NVMe, Prix = 2299.00m, QuantiteEnStock = 1, Etat = EtatOrdinateur.Neuf },
            new Ordinateur { Nom = "Portable Basique", Marque = "Dell", Modele = "Latitude 5490", NumeroSerie = "DL-5490-009", Processeur = "Intel Core i5-8350U", Ram = 8, StockageGo = 256, TypeStockage = TypeStockage.SSD, Prix = 299.00m, QuantiteEnStock = 7, Etat = EtatOrdinateur.Reconditionne },
            new Ordinateur { Nom = "Mini PC", Marque = "Intel", Modele = "NUC 13 Pro", NumeroSerie = "IN-NUC-010", Processeur = "Intel Core i7-1360P", Ram = 16, StockageGo = 512, TypeStockage = TypeStockage.NVMe, Prix = 749.00m, QuantiteEnStock = 5, Etat = EtatOrdinateur.Neuf }
        };
    }
}

using System;
using System.Collections.Generic;
using System.Linq;

class Categorie
{
    public int Id { get; set; }
    public string Libelle { get; set; }

    public Categorie(int id, string libelle)
    {
        Id = id;
        Libelle = libelle;
    }

    public override string ToString()
    {
        return $"ID: {Id}, Libellé: {Libelle}";
    }
}

class Produit
{
    public int Id { get; set; }
    public string Libelle { get; set; }
    public decimal Prix { get; set; }
    public int QuantiteEnStock { get; set; }
    public Categorie Categorie { get; set; }

    public Produit(int id, string libelle, decimal prix, int quantiteEnStock, Categorie categorie)
    {
        Id = id;
        Libelle = libelle;
        Prix = prix;
        QuantiteEnStock = quantiteEnStock;
        Categorie = categorie;
    }

    public decimal MontantEnStock
    {
        get { return Prix * QuantiteEnStock; }
    }

    public override string ToString()
    {
        return $"ID: {Id}, Libellé: {Libelle}, Prix: {Prix:C}, Qté Stock: {QuantiteEnStock}, " +
               $"Catégorie: {Categorie.Libelle}, Montant en Stock: {MontantEnStock:C}";
    }
}


class GestionnaireStock
{
    private List<Categorie> categories = new List<Categorie>();
    private List<Produit> produits = new List<Produit>();
    private int nextCategorieId = 1;
    private int nextProduitId = 1;

    public void AjouterCategorie()
    {
        Console.WriteLine("\n--- Ajouter une Catégorie ---");
        Console.Write("Entrez le libellé de la catégorie: ");
        string libelle = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(libelle))
        {
            Console.WriteLine("Erreur: Le libellé ne peut pas être vide!");
            return;
        }

        categories.Add(new Categorie(nextCategorieId++, libelle));
        Console.WriteLine("✓ Catégorie ajoutée avec succès!");
    }

    public void ListerCategories()
    {
        Console.WriteLine("\n--- Liste des Catégories ---");
        if (categories.Count == 0)
        {
            Console.WriteLine("Aucune catégorie trouvée.");
            return;
        }

        foreach (var cat in categories)
        {
            Console.WriteLine(cat);
        }
    }

    public void AjouterProduit()
    {
        Console.WriteLine("\n--- Ajouter un Produit ---");

        if (categories.Count == 0)
        {
            Console.WriteLine("Erreur: Veuillez d'abord ajouter une catégorie!");
            return;
        }

        Console.Write("Entrez le libellé du produit: ");
        string libelle = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(libelle))
        {
            Console.WriteLine("Erreur: Le libellé ne peut pas être vide!");
            return;
        }

        Console.Write("Entrez le prix du produit: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal prix) || prix < 0)
        {
            Console.WriteLine("Erreur: Prix invalide!");
            return;
        }

        Console.Write("Entrez la quantité en stock: ");
        if (!int.TryParse(Console.ReadLine(), out int quantite) || quantite < 0)
        {
            Console.WriteLine("Erreur: Quantité invalide!");
            return;
        }

        Console.WriteLine("\nCatégories disponibles:");
        for (int i = 0; i < categories.Count; i++)
        {
            Console.WriteLine($"{categories[i].Id}. {categories[i].Libelle}");
        }

        Console.Write("Sélectionnez l'ID de la catégorie: ");
        if (!int.TryParse(Console.ReadLine(), out int categorieId))
        {
            Console.WriteLine("Erreur: ID de catégorie invalide!");
            return;
        }

        Categorie categorie = categories.FirstOrDefault(c => c.Id == categorieId);
        if (categorie == null)
        {
            Console.WriteLine("Erreur: Catégorie non trouvée!");
            return;
        }

        produits.Add(new Produit(nextProduitId++, libelle, prix, quantite, categorie));
        Console.WriteLine("✓ Produit ajouté avec succès!");
    }

    public void ListerProduits()
    {
        Console.WriteLine("\n--- Liste des Produits ---");
        if (produits.Count == 0)
        {
            Console.WriteLine("Aucun produit trouvé.");
            return;
        }

        foreach (var prod in produits)
        {
            Console.WriteLine(prod);
        }
    }

    public void ListerProduitsParCategorie()
    {
        Console.WriteLine("\n--- Produits par Catégorie ---");

        if (categories.Count == 0)
        {
            Console.WriteLine("Aucune catégorie trouvée.");
            return;
        }

        Console.WriteLine("Catégories disponibles:");
        for (int i = 0; i < categories.Count; i++)
        {
            Console.WriteLine($"{categories[i].Id}. {categories[i].Libelle}");
        }

        Console.Write("Sélectionnez l'ID de la catégorie: ");
        if (!int.TryParse(Console.ReadLine(), out int categorieId))
        {
            Console.WriteLine("Erreur: ID de catégorie invalide!");
            return;
        }

        Categorie categorie = categories.FirstOrDefault(c => c.Id == categorieId);
        if (categorie == null)
        {
            Console.WriteLine("Erreur: Catégorie non trouvée!");
            return;
        }

        var produitsFiltrés = produits.Where(p => p.Categorie.Id == categorieId).ToList();

        if (produitsFiltrés.Count == 0)
        {
            Console.WriteLine($"Aucun produit trouvé pour la catégorie '{categorie.Libelle}'.");
            return;
        }

        Console.WriteLine($"\nProduits de la catégorie '{categorie.Libelle}':");
        foreach (var prod in produitsFiltrés)
        {
            Console.WriteLine(prod);
        }
    }

    public void AfficherProduitPlusCher()
    {
        Console.WriteLine("\n--- Produit le Plus Cher ---");
        if (produits.Count == 0)
        {
            Console.WriteLine("Aucun produit trouvé.");
            return;
        }

        var produitPlusCher = produits.OrderByDescending(p => p.Prix).First();
        Console.WriteLine("Produit le plus cher:");
        Console.WriteLine(produitPlusCher);
    }

    public void AfficherMenu()
    {
        bool continuer = true;

        while (continuer)
        {
            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine("          GESTION DU STOCK DE PRODUITS");
            Console.WriteLine(new string('=', 50));
            Console.WriteLine("1. Ajouter Catégorie");
            Console.WriteLine("2. Lister Catégories");
            Console.WriteLine("3. Ajouter Produit");
            Console.WriteLine("4. Lister Produits");
            Console.WriteLine("5. Lister les produits par catégorie");
            Console.WriteLine("6. Produit le plus cher");
            Console.WriteLine("7. Quitter");
            Console.WriteLine(new string('=', 50));
            Console.Write("Sélectionnez une option (1-7): ");

            string choix = Console.ReadLine();

            switch (choix)
            {
                case "1":
                    AjouterCategorie();
                    break;
                case "2":
                    ListerCategories();
                    break;
                case "3":
                    AjouterProduit();
                    break;
                case "4":
                    ListerProduits();
                    break;
                case "5":
                    ListerProduitsParCategorie();
                    break;
                case "6":
                    AfficherProduitPlusCher();
                    break;
                case "7":
                    Console.WriteLine("\nMerci d'avoir utilisé l'application. Au revoir!");
                    continuer = false;
                    break;
                default:
                    Console.WriteLine("Erreur: Veuillez sélectionner une option valide (1-7)!");
                    break;
            }
        }
    }
}


class Program
{
    static void Main()
    {
        GestionnaireStock gestionnaire = new GestionnaireStock();
        gestionnaire.AfficherMenu();
    }
}

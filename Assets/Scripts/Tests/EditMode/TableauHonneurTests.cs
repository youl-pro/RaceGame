using System;
using System.IO;
using NUnit.Framework;

public class TableauHonneurTests
{
    private PartieTerminee Creer(string gagnant, float temps)
    {
        return new PartieTerminee { gagnant = gagnant, temps = temps, mode = "2 joueurs", date = "2026-12-01 10:00" };
    }

    [Test]
    public void UnHistoriqueNeufEstVide()
    {
        Assert.AreEqual(0, new HistoriqueParties().parties.Count);
    }

    [Test]
    public void AjouterConserveLaPartie()
    {
        HistoriqueParties h = new HistoriqueParties();
        h.Ajouter(Creer("A", 30f));
        Assert.AreEqual(1, h.parties.Count);
    }

    [Test]
    public void LesMeilleuresPartiesSontTrieesParTempsCroissant()
    {
        HistoriqueParties h = new HistoriqueParties();
        h.Ajouter(Creer("A", 30f));
        h.Ajouter(Creer("B", 10f));
        h.Ajouter(Creer("C", 20f));

        var meilleures = h.Meilleures(3);

        Assert.AreEqual(10f, meilleures[0].temps, 0.001f);
        Assert.AreEqual(20f, meilleures[1].temps, 0.001f);
        Assert.AreEqual(30f, meilleures[2].temps, 0.001f);
    }

    [Test]
    public void LesMeilleuresPartiesRespectentLaLimite()
    {
        HistoriqueParties h = new HistoriqueParties();
        for (int i = 1; i <= 5; i++) h.Ajouter(Creer("J" + i, i * 10f));

        var meilleures = h.Meilleures(2);

        Assert.AreEqual(2, meilleures.Count);
        Assert.AreEqual(10f, meilleures[0].temps, 0.001f);
    }

    [Test]
    public void SauvegarderPuisChargerRetrouveLesParties()
    {
        string chemin = Path.Combine(Path.GetTempPath(), "test_historique_" + Guid.NewGuid() + ".json");
        try
        {
            GestionnaireSauvegarde s = new GestionnaireSauvegarde(chemin);
            HistoriqueParties h = new HistoriqueParties();
            h.Ajouter(Creer("Joueur", 12.5f));

            s.Sauvegarder(h);
            HistoriqueParties charge = s.Charger();

            Assert.AreEqual(1, charge.parties.Count);
            Assert.AreEqual("Joueur", charge.parties[0].gagnant);
            Assert.AreEqual(12.5f, charge.parties[0].temps, 0.001f);
        }
        finally
        {
            if (File.Exists(chemin)) File.Delete(chemin);
        }
    }

    [Test]
    public void ChargerSansFichierDonneUnHistoriqueVide()
    {
        string chemin = Path.Combine(Path.GetTempPath(), "fichier_inexistant_" + Guid.NewGuid() + ".json");
        GestionnaireSauvegarde s = new GestionnaireSauvegarde(chemin);
        Assert.AreEqual(0, s.Charger().parties.Count);
    }
}
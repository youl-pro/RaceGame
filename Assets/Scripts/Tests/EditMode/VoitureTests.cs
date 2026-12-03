using NUnit.Framework;

public class VoitureTests
{
    private Voiture voiture;

    [SetUp]
    public void Initialiser()
    {
        voiture = new Voiture("VoitureTest", 20f, 80f, 10f);
    }

    [Test]
    public void NouvelleVoiture_CommenceAvecUneVitesseNulle()
    {
        Assert.AreEqual(0f, voiture.Vitesse);
    }

    [Test]
    public void Avancer_AugmenteLaVitesse()
    {
        voiture.Avancer(1f);
        Assert.AreEqual(4f, voiture.Vitesse);
    }

    [Test]
    public void Avancer_NeDepassePasLaVitesseMaximale()
    {
        voiture.Avancer(10f);
        Assert.AreEqual(20f, voiture.Vitesse);
    }

    [Test]
    public void Decelerer_DiminueLaVitesse()
    {
        voiture.Avancer(2f);
        voiture.Decelerer(2f);
        Assert.AreEqual(4f, voiture.Vitesse);
    }

    [Test]
    public void Freiner_DiminueLaVitesse()
    {
        voiture.Avancer(2f);      // 4 × 2 = 8
        voiture.Freiner(0.5f);    // 10 × 0,5 = 5 de moins
        Assert.AreEqual(3f, voiture.Vitesse);
    }

    [Test]
    public void Freiner_NeDescendPasSousZero()
    {
        voiture.Avancer(1f);
        voiture.Freiner(100f);
        Assert.AreEqual(0f, voiture.Vitesse);
    }

    [Test]
    public void TournerDroite_RetourneUnAnglePositif()
    {
        voiture.Avancer(1f);
        Assert.AreEqual(80f, voiture.TournerDroite(1f));
    }

    [Test]
    public void TournerGauche_RetourneUnAngleNegatif()
    {
        voiture.Avancer(1f);
        Assert.AreEqual(-80f, voiture.TournerGauche(1f));
    }

    [Test]
    public void Tourner_ALArret_RetourneZero()
    {
        Assert.AreEqual(0f, voiture.TournerGauche(1f));
        Assert.AreEqual(0f, voiture.TournerDroite(1f));
    }

    [Test]
    public void Deplacer_RetourneLaDistanceParcourue()
    {
        voiture.Avancer(1f);
        Assert.AreEqual(4f, voiture.Deplacer(1f));
    }

    [Test]
    public void Reculer_RetourneUneDistanceNegative()
    {
        voiture.Reculer(1f);
        Assert.AreEqual(-4f, voiture.Deplacer(1f));
    }
}
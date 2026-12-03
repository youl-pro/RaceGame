using NUnit.Framework;

public class EffetsTests
{
    private Voiture voiture;

    [SetUp]
    public void Preparer()
    {
        voiture = new Voiture("Test", 20f, 80f, 10f);
    }

    private void AccelererAuMax()
    {
        for (int i = 0; i < 100; i++) voiture.Avancer(1f);
    }

    [Test]
    public void BoostAugmenteLaVitesseMaximale()
    {
        voiture.RecevoirEffet(new EffetBoost(1.5f, 2f));
        AccelererAuMax();
        Assert.AreEqual(30f, voiture.Vitesse, 0.001f);
    }

    [Test]
    public void RalentisseurReduitLaVitesseMaximale()
    {
        voiture.RecevoirEffet(new EffetRalentisseur(0.5f, 2f));
        AccelererAuMax();
        Assert.AreEqual(10f, voiture.Vitesse, 0.001f);
    }

    [Test]
    public void BombeImmobiliseLaVoiture()
    {
        AccelererAuMax();
        voiture.RecevoirEffet(new EffetBombe(2f));
        voiture.MettreAJourEffets(0.1f);
        Assert.AreEqual(0f, voiture.Vitesse, 0.001f);
    }

    [Test]
    public void LEffetSeTermineApresSaDuree()
    {
        voiture.RecevoirEffet(new EffetBoost(1.5f, 2f));
        voiture.MettreAJourEffets(3f);
        Assert.IsNull(voiture.EffetActif);
    }

    [Test]
    public void LaVitesseRevientALaNormaleApresLEffet()
    {
        voiture.RecevoirEffet(new EffetBoost(1.5f, 2f));
        AccelererAuMax();                        // 30
        voiture.MettreAJourEffets(3f);           // effet terminé
        Assert.AreEqual(20f, voiture.Vitesse, 0.001f);
    }

    [Test]
    public void UnNouvelEffetRemplaceLAncien()
    {
        IEffet bombe = new EffetBombe(2f);
        IEffet boost = new EffetBoost(1.5f, 2f);
        voiture.RecevoirEffet(bombe);
        voiture.RecevoirEffet(boost);
        Assert.AreSame(boost, voiture.EffetActif);
    }

    [Test]
    public void UnObjetStockePeutEtrePris()
    {
        IEffet boost = new EffetBoost(1.5f, 2f);
        voiture.Stocker(boost);
        Assert.AreSame(boost, voiture.Reserve);
        Assert.AreSame(boost, voiture.PrendreReserve());
        Assert.IsNull(voiture.Reserve);
    }

    [Test]
    public void CaracteristiquesDesEffets()
    {
        Assert.IsTrue(new EffetBombe(2f).VisseAdversaire);
        Assert.IsTrue(new EffetBombe(2f).EstStockable);
        Assert.IsTrue(new EffetBoost(1.5f, 2f).EstStockable);
        Assert.IsFalse(new EffetBoost(1.5f, 2f).VisseAdversaire);
        Assert.IsFalse(new EffetRalentisseur(0.5f, 2f).EstStockable);
        Assert.IsTrue(new EffetPenalite(2f).Clignote);
    }

    [Test]
    public void LaFabriqueCreeLesTroisTypesDEffets()
    {
        bool boost = false, ralentisseur = false, bombe = false;

        for (int i = 0; i < 300; i++)
        {
            IEffet e = FabriqueEffets.CreerAleatoire();
            Assert.IsNotNull(e);
            if (e is EffetBoost) boost = true;
            if (e is EffetRalentisseur) ralentisseur = true;
            if (e is EffetBombe) bombe = true;
        }

        Assert.IsTrue(boost && ralentisseur && bombe);
    }
}
using NUnit.Framework;

public class PiloteOrdinateurTests
{
    private PiloteOrdinateur pilote;

    [SetUp]
    public void Preparer()
    {
        pilote = new PiloteOrdinateur();
    }

    [Test]
    public void UnRepereADroiteFaitTournerADroite()
    {
        CommandesVoiture c = pilote.Decider(45f, 10f);
        Assert.IsTrue(c.Droite);
        Assert.IsFalse(c.Gauche);
    }

    [Test]
    public void UnRepereAGaucheFaitTournerAGauche()
    {
        CommandesVoiture c = pilote.Decider(-45f, 10f);
        Assert.IsTrue(c.Gauche);
        Assert.IsFalse(c.Droite);
    }

    [Test]
    public void UnRepereEnFaceFaitAvancerToutDroit()
    {
        CommandesVoiture c = pilote.Decider(0f, 5f);
        Assert.IsTrue(c.Avancer);
        Assert.IsFalse(c.Gauche);
        Assert.IsFalse(c.Droite);
    }

    [Test]
    public void UnPetitAngleEstIgnore()
    {
        CommandesVoiture c = pilote.Decider(5f, 10f);
        Assert.IsFalse(c.Gauche);
        Assert.IsFalse(c.Droite);
    }

    [Test]
    public void UnVirageSerreAGrandeVitesseFreine()
    {
        CommandesVoiture c = pilote.Decider(80f, 15f);
        Assert.IsTrue(c.Frein);
        Assert.IsFalse(c.Avancer);
    }

    [Test]
    public void UnVirageMoyenAGrandeVitesseLacheLAccelerateur()
    {
        CommandesVoiture c = pilote.Decider(40f, 15f);
        Assert.IsFalse(c.Avancer);
        Assert.IsFalse(c.Frein);
    }
}
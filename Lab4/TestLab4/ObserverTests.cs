using Lab4.Domain.Models;
using Lab4.Domain.Orders;
using Lab4.Domain.Shops;
using Lab4.Patterns.Flyweight;
using Lab4.Patterns.Observer;
using Lab4.Patterns.Strategy;
using TestLab4.TestDoubles;

namespace TestLab4;

[TestFixture]
public class ObserverTests
{
    private IngredientTypeFactory types = null!;

    [SetUp]
    public void SetUp()
    {
        types = new IngredientTypeFactory();
    }

    private BakeryOrder NewOrder() => new BakeryOrder(new PerGramPricing(0.20m));

    [Test]
    public void Add_NotifiesEveryAttachedObserver()
    {
        BakeryOrder order = NewOrder();
        RecordingObserver first = new RecordingObserver();
        RecordingObserver second = new RecordingObserver();

        order.Attach(first);
        order.Attach(second);
        order.Add(new StubBakedItem("A", 100, 0));

        Assert.Multiple(() =>
        {
            Assert.That(first.Kinds, Is.EqualTo(new[] { OrderEventKind.ItemAdded }));
            Assert.That(second.Kinds, Is.EqualTo(new[] { OrderEventKind.ItemAdded }));
            Assert.That(first.Events[0].OrderTotal, Is.EqualTo(20.00m));
        });
    }

    [Test]
    public void Attach_IgnoresTheSameObserverTwice()
    {
        BakeryOrder order = NewOrder();
        RecordingObserver observer = new RecordingObserver();

        order.Attach(observer);
        order.Attach(observer);
        order.Add(new StubBakedItem("A", 100, 0));

        Assert.That(observer.Events, Has.Count.EqualTo(1));
    }

    [Test]
    public void Detach_StopsNotifications()
    {
        BakeryOrder order = NewOrder();
        RecordingObserver observer = new RecordingObserver();

        order.Attach(observer);
        order.Add(new StubBakedItem("A", 100, 0));
        order.Detach(observer);
        order.Add(new StubBakedItem("B", 100, 0));

        Assert.Multiple(() =>
        {
            Assert.That(observer.Events, Has.Count.EqualTo(1));
            Assert.That(order.Items, Has.Count.EqualTo(2));
        });
    }

    [Test]
    public void EveryChangeOfTheOrder_PublishesItsOwnKindOfEvent()
    {
        BakeryOrder order = NewOrder();
        RecordingObserver observer = new RecordingObserver();
        IBakedItem item = new StubBakedItem("A", 100, 0);

        order.Attach(observer);
        order.Add(item);
        order.Remove(item);
        order.UsePricing(new IngredientPricing());
        order.Checkout();

        Assert.That(observer.Kinds, Is.EqualTo(new[]
        {
            OrderEventKind.ItemAdded,
            OrderEventKind.ItemRemoved,
            OrderEventKind.PricingChanged,
            OrderEventKind.CheckedOut
        }));
    }

    [Test]
    public void AllergenWarningObserver_AnnouncesEachAllergenOnce()
    {
        BakeryOrder order = NewOrder();
        AllergenWarningObserver allergens = new AllergenWarningObserver();
        CookieShop cookies = new CookieShop(types);

        order.Attach(allergens);
        order.Add(cookies.Order(1));
        int afterFirst = allergens.Announced.Count;

        order.Add(cookies.Order(1));

        Assert.Multiple(() =>
        {
            Assert.That(afterFirst, Is.GreaterThan(0));
            Assert.That(allergens.Announced, Has.Count.EqualTo(afterFirst));
            Assert.That(allergens.Announced, Is.Unique);
        });
    }

    [Test]
    public void StockLogger_CountsTheGramsOfEveryIngredientType()
    {
        BakeryOrder order = NewOrder();
        StockLogger stock = new StockLogger();
        IngredientType flour = types.Get("All-purpose flour");

        order.Attach(stock);
        order.Add(new StubBakedItem("A", 150, 0, new Ingredient(flour, 100)));
        order.Add(new StubBakedItem("B", 50, 0, new Ingredient(flour, 50)));

        Assert.Multiple(() =>
        {
            Assert.That(stock.UsedGrams["All-purpose flour"], Is.EqualTo(150));
            Assert.That(stock.Report(), Does.Contain("All-purpose flour"));
        });
    }

    [Test]
    public void StockLogger_GivesBackTheGramsOfARemovedItem()
    {
        BakeryOrder order = NewOrder();
        StockLogger stock = new StockLogger();
        IBakedItem cookie = new CookieShop(types).Order(1);

        order.Attach(stock);
        order.Add(cookie);

        Assert.That(stock.UsedGrams, Is.Not.Empty);

        order.Remove(cookie);

        Assert.That(stock.UsedGrams, Is.Empty);
    }

    [Test]
    public void Remove_OfAnItemThatIsNotInTheOrder_PublishesNothing()
    {
        BakeryOrder order = NewOrder();
        RecordingObserver observer = new RecordingObserver();

        order.Attach(observer);

        Assert.Multiple(() =>
        {
            Assert.That(order.Remove(new StubBakedItem("A", 100, 0)), Is.False);
            Assert.That(observer.Events, Is.Empty);
        });
    }
}

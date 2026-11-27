using Lab4.Domain.Models;
using Lab4.Domain.Orders;
using Lab4.Domain.Shops;
using Lab4.Patterns.Command;
using Lab4.Patterns.Composite;
using Lab4.Patterns.Flyweight;
using Lab4.Patterns.Observer;
using Lab4.Patterns.Strategy;
using TestLab4.TestDoubles;

namespace TestLab4;

[TestFixture]
public class CommandTests
{
    private IngredientTypeFactory types = null!;
    private BakeryOrder order = null!;
    private OrderInvoker invoker = null!;

    [SetUp]
    public void SetUp()
    {
        types = new IngredientTypeFactory();
        order = new BakeryOrder(new PerGramPricing(0.20m));
        invoker = new OrderInvoker();
    }

    [Test]
    public void AddProductCommand_Undo_RemovesTheItemAndRestoresTheTotal()
    {
        invoker.Run(new AddProductCommand(order, new StubBakedItem("A", 100, 0)));

        Assert.Multiple(() =>
        {
            Assert.That(order.Items, Has.Count.EqualTo(1));
            Assert.That(order.Total, Is.EqualTo(20.00m));
        });

        invoker.UndoLast();

        Assert.Multiple(() =>
        {
            Assert.That(order.Items, Is.Empty);
            Assert.That(order.Total, Is.EqualTo(0m));
        });
    }

    [Test]
    public void AddGiftBoxCommand_AddsTheWholeBoxAsOneLine()
    {
        GiftBox box = new GiftBox("Box")
            .Add(new StubBakedItem("A", 100, 0))
            .Add(new StubBakedItem("B", 100, 0));

        invoker.Run(new AddGiftBoxCommand(order, box));

        Assert.Multiple(() =>
        {
            Assert.That(order.Items, Has.Count.EqualTo(1));
            Assert.That(order.Items[0], Is.SameAs(box));
            Assert.That(order.TotalWeightInGrams, Is.EqualTo(200));
        });
    }

    [Test]
    public void ChangePricingCommand_Undo_RestoresThePreviousStrategy()
    {
        IPricingStrategy original = order.Pricing;

        invoker.Run(new ChangePricingCommand(order, new IngredientPricing()));

        Assert.That(order.Pricing, Is.Not.SameAs(original));

        invoker.UndoLast();

        Assert.That(order.Pricing, Is.SameAs(original));
    }

    [Test]
    public void Invoker_UndoesInReverseOrder()
    {
        IBakedItem first = new StubBakedItem("A", 100, 0);
        IBakedItem second = new StubBakedItem("B", 100, 0);

        invoker.Run(new AddProductCommand(order, first));
        invoker.Run(new AddProductCommand(order, second));
        invoker.UndoLast();

        Assert.Multiple(() =>
        {
            Assert.That(order.Items, Has.Count.EqualTo(1));
            Assert.That(order.Items[0], Is.SameAs(first));
        });
    }

    [Test]
    public void Invoker_LogsEveryActionAndEveryUndo()
    {
        invoker.Run(new AddProductCommand(order, new StubBakedItem("A", 100, 0)));
        invoker.UndoLast();

        Assert.Multiple(() =>
        {
            Assert.That(invoker.Log, Has.Count.EqualTo(2));
            Assert.That(invoker.Log[0], Is.EqualTo("add A"));
            Assert.That(invoker.Log[1], Is.EqualTo("undo add A"));
        });
    }

    [Test]
    public void Invoker_UndoOnAnEmptyHistory_ReturnsNull()
    {
        Assert.Multiple(() =>
        {
            Assert.That(invoker.CanUndo, Is.False);
            Assert.That(invoker.UndoLast(), Is.Null);
        });
    }

    [Test]
    public void Invoker_CanUndo_FollowsTheHistory()
    {
        invoker.Run(new AddProductCommand(order, new StubBakedItem("A", 100, 0)));

        Assert.That(invoker.CanUndo, Is.True);

        invoker.UndoLast();

        Assert.That(invoker.CanUndo, Is.False);
    }

    [Test]
    public void ACommandThatSwapsAStrategy_IsSeenByTheObserversAndCanBeUndone()
    {
        RecordingObserver observer = new RecordingObserver();
        order.Attach(observer);

        GiftBox box = new GiftBox("Gift box for three")
            .Add(new CookieShop(types).Order(1))
            .Add(new CookieShop(types).Order(2))
            .Add(new MuffinShop(types).Order(1));

        invoker.Run(new AddGiftBoxCommand(order, box));
        decimal beforeDiscount = order.Total;

        invoker.Run(new ChangePricingCommand(
            order,
            new GiftBoxDiscountPricing(new PerGramPricing(0.20m), 3, 0.15m)));

        decimal afterDiscount = order.Total;

        invoker.UndoLast();

        Assert.Multiple(() =>
        {
            Assert.That(afterDiscount, Is.LessThan(beforeDiscount));
            Assert.That(order.Total, Is.EqualTo(beforeDiscount));
            Assert.That(observer.Kinds, Is.EqualTo(new[]
            {
                OrderEventKind.ItemAdded,
                OrderEventKind.PricingChanged,
                OrderEventKind.PricingChanged
            }));
        });
    }

    [Test]
    public void Commands_RejectMissingArguments()
    {
        Assert.Multiple(() =>
        {
            Assert.Throws<ArgumentNullException>(() => new AddProductCommand(order, null!));
            Assert.Throws<ArgumentNullException>(() => new AddGiftBoxCommand(null!, new GiftBox("Box")));
            Assert.Throws<ArgumentNullException>(() => new ChangePricingCommand(order, null!));
            Assert.Throws<ArgumentNullException>(() => invoker.Run(null!));
        });
    }
}

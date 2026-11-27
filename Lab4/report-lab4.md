# Laboratory Work No.4 - Behavioural Design Patterns

## Background

Behavioural design patterns deal with how objects communicate and how responsibility is distributed between them. Creational patterns decide *what* gets created and structural patterns decide how the created objects are connected; behavioural patterns decide who asks whom, in what order, and what happens in response.

They are applied when an algorithm has to be chosen at run time rather than fixed in the code, when a request must be stored, logged, queued or taken back, when one change has to reach several unrelated parties without the sender knowing them, when an object's behaviour depends on its state, or when a traversal or a fixed sequence of steps has to be reused with varying details. Used well, they remove `switch` statements and hard-wired dependencies from the client and turn decisions, requests and notifications into objects that can be replaced one by one.

This laboratory work implements three behavioural patterns (Strategy, Observer and Command) in the same C# console application, the "bakery" of Laboratory Works No.2 and No.3. The creational and structural parts are reused as they were: shops create products through the Factory Method, each product is assembled by a Builder and its Director from an Abstract Factory of ingredients, every ingredient description comes from a Flyweight pool, toppings are Decorators and a gift box is a Composite. On top of it the customer can now:

- see a price for every line of the order and for the order as a whole, computed by a price list that can be changed while the order is open;
- undo the last action, whether it was adding a product, adding a gift box or changing the price list;
- read an action log and a stock report, and get allergen warnings as the order grows.

Lab 3 built products well, but it had no price, no undo, and it printed to the console from inside the domain classes. These three gaps are what the three patterns of this laboratory work fill. Build, run and test instructions are in [`README.md`](README.md).

## Project structure

```
Lab4/                          solution folder
├── Lab4.sln
├── README.md                  build, run and test instructions
├── report-lab4.md             this report
├── docs/images/               screenshots of the passing tests
├── Lab4/                      console application
│   ├── Client/                Program.cs (interactive menu + scripted demo)
│   ├── Domain/
│   │   ├── Models/            IBakedItem.cs, Recipe.cs, Ingredient.cs, Indent.cs          (Lab 2-3)
│   │   ├── Factories/         IRecipeIngredientsFactory.cs + six concrete factories       (Lab 2)
│   │   ├── Builders/          IRecipeBuilder.cs, RecipeBuilder.cs, RecipeDirector.cs      (Lab 2)
│   │   ├── Shops/             BakeryShop.cs, CookieShop.cs, CroissantShop.cs, MuffinShop.cs (Lab 2)
│   │   └── Orders/            BakeryOrder.cs                                              (Lab 4)
│   └── Patterns/
│       ├── Composite/         GiftBox.cs                                                  (Lab 3)
│       ├── Decorator/         BakedItemDecorator.cs + three toppings                      (Lab 3)
│       ├── Flyweight/         IngredientType.cs, IIngredientTypeProvider.cs, IngredientTypeFactory.cs (Lab 3)
│       ├── Strategy/          IPricingStrategy.cs, PerGramPricing.cs, IngredientPricing.cs,
│       │                      GiftBoxDiscountPricing.cs                                   (Lab 4)
│       ├── Observer/          IOrderObserver.cs, IOrderPublisher.cs, OrderEvent.cs,
│       │                      OrderEventKind.cs, ReceiptPrinter.cs,
│       │                      AllergenWarningObserver.cs, StockLogger.cs                  (Lab 4)
│       └── Command/           IOrderCommand.cs, AddProductCommand.cs, AddGiftBoxCommand.cs,
│                              ChangePricingCommand.cs, OrderInvoker.cs                    (Lab 4)
├── TestLab3/                  NUnit tests of the structural patterns (Lab 3)
└── TestLab4/                  NUnit tests of the behavioural patterns
    ├── StrategyTests.cs
    ├── ObserverTests.cs
    ├── CommandTests.cs
    └── TestDoubles/           StubBakedItem.cs, RecordingObserver.cs
```

Where Lab 3 had one common abstraction, `IBakedItem`, this laboratory work adds a second meeting point, `BakeryOrder`. It is the one class the three new patterns share: it is the **context** that holds the pricing strategy, the **subject** the observers listen to, and the **receiver** the commands act on.

```csharp
public class BakeryOrder : IOrderPublisher
{
    public IPricingStrategy Pricing { get; private set; }

    public IReadOnlyList<IBakedItem> Items => contents.Items;

    public decimal Total =>
        Items.Aggregate(0m, (sum, item) => sum + Pricing.PriceOf(item));
}
```

The order keeps its items in a `GiftBox` named "My order", so the Composite of Lab 3 is still what stores the tree; `BakeryOrder` adds the price, the events and the operations that can be undone.

## 1. Strategy

The Strategy pattern defines a family of algorithms, puts each one in its own class and makes them interchangeable behind a common interface. The algorithm can then be chosen, and changed, at run time without the client knowing which one it is using.

**The problem it solves here.** A bakery does not have one way of pricing. It can sell by weight, it can charge for the work a complicated recipe takes, and it can discount a full gift box during a campaign. Written directly, this becomes a `CalculatePrice` method with a growing `switch` over a "price list" enum, edited every time the bakery changes its mind. As a strategy, each price list is a small class implementing `IPricingStrategy`, and `BakeryOrder` holds one of them. Menu option 4 replaces it while the order is open; the items are not touched and nothing else in the program changes.

`GiftBoxDiscountPricing` is itself a strategy that takes another strategy and discounts the result, which shows that strategies compose: the four price lists offered by the client are built from two base strategies and one wrapper.

| Role | Class |
|---|---|
| Strategy | `IPricingStrategy` |
| Concrete strategies | `PerGramPricing`, `IngredientPricing`, `GiftBoxDiscountPricing` |
| Context | `BakeryOrder` (`Pricing`, `UsePricing`, `Total`) |
| Client | `Program` |

### Class diagram

```mermaid
classDiagram
    direction TB

    class IPricingStrategy {
        <<interface Strategy>>
        +Name : string
        +PriceOf(item) decimal
    }

    class PerGramPricing {
        <<ConcreteStrategy>>
        -pricePerGram : decimal
        +PriceOf(item) decimal
    }

    class IngredientPricing {
        <<ConcreteStrategy>>
        -pricePerGram : decimal
        -pricePerIngredient : decimal
        +PriceOf(item) decimal
    }

    class GiftBoxDiscountPricing {
        <<ConcreteStrategy>>
        -inner : IPricingStrategy
        -minimumItems : int
        -discountRate : decimal
        +PriceOf(item) decimal
    }

    class BakeryOrder {
        <<Context>>
        +Pricing : IPricingStrategy
        +UsePricing(pricing) IPricingStrategy
        +Total : decimal
    }

    class Program {
        <<Client>>
    }

    IPricingStrategy <|.. PerGramPricing : implements
    IPricingStrategy <|.. IngredientPricing : implements
    IPricingStrategy <|.. GiftBoxDiscountPricing : implements
    GiftBoxDiscountPricing o-- IPricingStrategy : wraps
    BakeryOrder o-- IPricingStrategy : current price list
    Program ..> BakeryOrder : swaps the strategy
```

### Code snippet

[`Lab4/Patterns/Strategy/IPricingStrategy.cs`](Lab4/Patterns/Strategy/IPricingStrategy.cs) and [`Lab4/Patterns/Strategy/GiftBoxDiscountPricing.cs`](Lab4/Patterns/Strategy/GiftBoxDiscountPricing.cs)

```csharp
public interface IPricingStrategy
{
    string Name { get; }

    decimal PriceOf(IBakedItem item);
}

public class GiftBoxDiscountPricing : IPricingStrategy
{
    private readonly IPricingStrategy inner;

    public decimal PriceOf(IBakedItem item)
    {
        decimal fullPrice = inner.PriceOf(item);

        if (item is GiftBox box && box.Items.Count >= minimumItems)
        {
            return decimal.Round(fullPrice * (1m - discountRate), 2);
        }

        return fullPrice;
    }
}
```

Each strategy takes an `IBakedItem` and returns a price, so a recipe, a decorated recipe and a gift box are all priced through the same call. `PerGramPricing` reads only `TotalWeightInGrams`; `IngredientPricing` also reads `Ingredients.Count`, which makes a decorated item cost more on its own, because every topping adds an ingredient line. Prices are `decimal` and rounded to two places, never `double`.

The client never asks what kind of price list is active. It asks the strategy for its `Name` when printing, and for `PriceOf` when showing a line:

```csharp
foreach (IBakedItem item in order.Items)
{
    Console.WriteLine($"  {item.Name,-45} {order.Pricing.PriceOf(item),8:0.00} lei");
}
```

### Unit tests

File: [`TestLab4/StrategyTests.cs`](TestLab4/StrategyTests.cs)

| Test | What it checks |
|---|---|
| `PerGramPricing_ChargesOnlyForWeight` | At 0.20 lei/g a 100 g item costs 20.00 lei and a 250 g item 50.00 lei. |
| `IngredientPricing_AddsAFeeForEveryIngredientEntry` | Two items of the same 100 g but with one and two ingredient lines cost 11.50 and 13.00 lei. |
| `GiftBoxDiscountPricing_DiscountsAFullBoxOnly` | A box of two 100 g items costs 40.00 lei, a box of three costs 51.00 lei instead of 60.00. |
| `GiftBoxDiscountPricing_LeavesASingleProductAtFullPrice` | A single recipe is priced exactly as the wrapped strategy would price it. |
| `EveryStrategy_PricesARealRecipeWithoutChangingIt` | All four price lists price a Chocolate Chip Cookie above zero and leave its weight untouched. |
| `Pricing_RejectsRatesThatMakeNoSense` | A rate of zero, a discount of 100 % and a missing inner strategy are rejected in the constructor. |

![Strategy tests passing in Rider](docs/images/strategy-tests.png)

## 2. Observer

The Observer pattern defines a one-to-many dependency: when one object changes state, every object that registered with it is notified automatically. The subject knows only the observer interface, never the concrete listeners or how many there are.

**The problem it solves here.** One change in the order concerns several unrelated parties: the customer wants a receipt line, a customer with an allergy wants a warning, and the store room wants to know which ingredients were taken. In Lab 3 all of this was `Console.WriteLine` inside the domain and the client, which is why `IBakedItem` originally had a `Print` method. With the pattern, `BakeryOrder` publishes an `OrderEvent` and three observers react: `ReceiptPrinter` is now the only class in the program that prints money, `AllergenWarningObserver` warns once per allergen that enters the order, and `StockLogger` keeps the grams per ingredient type and gives them back when a line is removed.

The event carries its kind, so one observer can react to adding and ignore a price change. The scripted demo detaches the receipt printer in the middle and keeps adding products: the receipt lines stop and nothing else changes, which is the point of the pattern.

| Role | Class |
|---|---|
| Subject | `IOrderPublisher`, implemented by `BakeryOrder` |
| Observer | `IOrderObserver` |
| Concrete observers | `ReceiptPrinter`, `AllergenWarningObserver`, `StockLogger` |
| Event | `OrderEvent`, `OrderEventKind` |

### Class diagram

```mermaid
classDiagram
    direction TB

    class IOrderPublisher {
        <<interface Subject>>
        +Attach(observer) void
        +Detach(observer) bool
    }

    class BakeryOrder {
        <<ConcreteSubject>>
        -observers : List~IOrderObserver~
        +Add(item) void
        +Remove(item) bool
        +UsePricing(pricing) IPricingStrategy
        +Checkout() void
        -Publish(orderEvent) void
    }

    class IOrderObserver {
        <<interface Observer>>
        +OnOrderEvent(orderEvent) void
    }

    class OrderEvent {
        +Kind : OrderEventKind
        +Message : string
        +Item : IBakedItem
        +OrderTotal : decimal
    }

    class ReceiptPrinter {
        <<ConcreteObserver>>
    }

    class AllergenWarningObserver {
        <<ConcreteObserver>>
        -announced : SortedSet~string~
        +Announced : IReadOnlyCollection~string~
    }

    class StockLogger {
        <<ConcreteObserver>>
        -usedGrams : Dictionary~string, double~
        +Report() string
    }

    IOrderPublisher <|.. BakeryOrder : implements
    IOrderObserver <|.. ReceiptPrinter : implements
    IOrderObserver <|.. AllergenWarningObserver : implements
    IOrderObserver <|.. StockLogger : implements
    BakeryOrder o-- "0..*" IOrderObserver : observers
    BakeryOrder ..> OrderEvent : publishes
    IOrderObserver ..> OrderEvent : receives
```

### Code snippet

[`Lab4/Domain/Orders/BakeryOrder.cs`](Lab4/Domain/Orders/BakeryOrder.cs)

```csharp
public void Add(IBakedItem item)
{
    ArgumentNullException.ThrowIfNull(item);

    contents.Add(item);
    Publish(new OrderEvent(OrderEventKind.ItemAdded, item.Name, item, Total));
}

private void Publish(OrderEvent orderEvent)
{
    foreach (IOrderObserver observer in observers.ToList())
    {
        observer.OnOrderEvent(orderEvent);
    }
}
```

The subject does one thing after changing itself: it publishes. It does not know that a receipt exists. The copy made by `ToList()` is there so that an observer which detaches itself while being notified cannot break the loop it is being notified in. The event is built with `Total`, so every observer sees the same, already recomputed price, and the price it sees is produced by whichever strategy is active.

### Unit tests

File: [`TestLab4/ObserverTests.cs`](TestLab4/ObserverTests.cs)

| Test | What it checks |
|---|---|
| `Add_NotifiesEveryAttachedObserver` | Two observers both receive one `ItemAdded` event carrying the order total of 20.00 lei. |
| `Attach_IgnoresTheSameObserverTwice` | Attaching one observer twice still delivers one event, not two. |
| `Detach_StopsNotifications` | After detaching, the observer receives nothing although the order keeps growing to two items. |
| `EveryChangeOfTheOrder_PublishesItsOwnKindOfEvent` | Add, remove, price change and checkout publish `ItemAdded`, `ItemRemoved`, `PricingChanged`, `CheckedOut` in that order. |
| `AllergenWarningObserver_AnnouncesEachAllergenOnce` | Ordering the same cookie twice does not repeat an allergen; the set stays unique. |
| `StockLogger_CountsTheGramsOfEveryIngredientType` | Two items using 100 g and 50 g of flour give 150 g of flour in the report. |
| `StockLogger_GivesBackTheGramsOfARemovedItem` | Removing the item empties the stock record again. |
| `Remove_OfAnItemThatIsNotInTheOrder_PublishesNothing` | A failed removal returns `false` and publishes no event. |

![Observer tests passing in Rider](docs/images/observer-tests.png)

## 3. Command

The Command pattern turns a request into an object. Because the request is an object, it can be stored, logged, passed around, queued, and reversed; the invoker that runs it needs to know nothing about what it actually does.

**The problem it solves here.** In Lab 3 the menu was a `switch` whose branches called methods directly, so an action existed only while it was running. A customer who adds the wrong product cannot take it back, and there is no record of what was done. With the pattern, each action becomes a class with `Execute` and `Undo`, and `OrderInvoker` runs it and keeps it on a history stack. Menu option 5 undoes the last action and option 6 prints the log.

`ChangePricingCommand` is what ties this to Strategy: it swaps the strategy and keeps the replaced instance, so even a change of price list is reversible. `UsePricing` returns the previous strategy for exactly this reason.

| Role | Class |
|---|---|
| Command | `IOrderCommand` |
| Concrete commands | `AddProductCommand`, `AddGiftBoxCommand`, `ChangePricingCommand` |
| Invoker | `OrderInvoker` |
| Receiver | `BakeryOrder` |
| Client | `Program` |

### Class diagram

```mermaid
classDiagram
    direction TB

    class IOrderCommand {
        <<interface Command>>
        +Description : string
        +Execute() void
        +Undo() void
    }

    class AddProductCommand {
        <<ConcreteCommand>>
        -order : BakeryOrder
        -item : IBakedItem
    }

    class AddGiftBoxCommand {
        <<ConcreteCommand>>
        -order : BakeryOrder
        -box : GiftBox
    }

    class ChangePricingCommand {
        <<ConcreteCommand>>
        -order : BakeryOrder
        -pricing : IPricingStrategy
        -previous : IPricingStrategy
    }

    class OrderInvoker {
        <<Invoker>>
        -done : Stack~IOrderCommand~
        -log : List~string~
        +Run(command) void
        +UndoLast() string
        +CanUndo : bool
    }

    class BakeryOrder {
        <<Receiver>>
        +Add(item) void
        +Remove(item) bool
        +UsePricing(pricing) IPricingStrategy
    }

    class Program {
        <<Client>>
    }

    IOrderCommand <|.. AddProductCommand : implements
    IOrderCommand <|.. AddGiftBoxCommand : implements
    IOrderCommand <|.. ChangePricingCommand : implements
    OrderInvoker o-- "0..*" IOrderCommand : history
    AddProductCommand ..> BakeryOrder : acts on
    AddGiftBoxCommand ..> BakeryOrder : acts on
    ChangePricingCommand ..> BakeryOrder : acts on
    Program ..> OrderInvoker : runs commands
```

### Code snippet

[`Lab4/Patterns/Command/ChangePricingCommand.cs`](Lab4/Patterns/Command/ChangePricingCommand.cs) and [`Lab4/Patterns/Command/OrderInvoker.cs`](Lab4/Patterns/Command/OrderInvoker.cs)

```csharp
public class ChangePricingCommand : IOrderCommand
{
    private IPricingStrategy? previous;

    public void Execute() => previous = order.UsePricing(pricing);

    public void Undo()
    {
        if (previous != null)
        {
            order.UsePricing(previous);
            previous = null;
        }
    }
}

public class OrderInvoker
{
    private readonly Stack<IOrderCommand> done = new Stack<IOrderCommand>();

    public void Run(IOrderCommand command)
    {
        command.Execute();
        done.Push(command);
        log.Add(command.Description);
    }

    public string? UndoLast()
    {
        if (done.Count == 0)
        {
            return null;
        }

        IOrderCommand command = done.Pop();
        command.Undo();
        log.Add($"undo {command.Description}");

        return command.Description;
    }
}
```

The invoker only calls `Execute` and `Undo`; it has no idea whether it is adding a muffin or changing a price list, which is why one `OrderInvoker` serves every menu action. Each command carries what it needs to reverse itself: the add commands keep the reference to the item they added, and `GiftBox.Remove` removes exactly that instance, so undoing is not a search by name. A stack gives the reverse order for free.

### Unit tests

File: [`TestLab4/CommandTests.cs`](TestLab4/CommandTests.cs)

| Test | What it checks |
|---|---|
| `AddProductCommand_Undo_RemovesTheItemAndRestoresTheTotal` | A 100 g item brings the order to 20.00 lei; after undo the order is empty and the total is 0. |
| `AddGiftBoxCommand_AddsTheWholeBoxAsOneLine` | A box of two items is a single order line of 200 g, and the stored instance is the box itself. |
| `ChangePricingCommand_Undo_RestoresThePreviousStrategy` | After undo the order holds the very same strategy instance it held before (`Is.SameAs`). |
| `Invoker_UndoesInReverseOrder` | Of two added products, undo removes the second and leaves the first. |
| `Invoker_LogsEveryActionAndEveryUndo` | The log reads `add A` then `undo add A`. |
| `Invoker_UndoOnAnEmptyHistory_ReturnsNull` | Undo with nothing to undo returns `null` instead of throwing. |
| `Invoker_CanUndo_FollowsTheHistory` | `CanUndo` is true after a command and false again after the undo. |
| `ACommandThatSwapsAStrategy_IsSeenByTheObserversAndCanBeUndone` | A box of three priced at 0.20 lei/g costs less after the discount command, the observers see `ItemAdded`, `PricingChanged`, `PricingChanged`, and undo restores the original total. |
| `Commands_RejectMissingArguments` | A missing order, item or strategy is rejected in the constructor, and the invoker rejects a null command. |

![Command tests passing in Rider](docs/images/command-tests.png)

## How the patterns work together

The three patterns are not three separate demonstrations; one action of the customer passes through all of them. Choosing a product still goes through the **Factory Method** of the shop, the **Builder** and its director, the **Abstract Factory** of the ingredients and the **Flyweight** pool, and the toppings are still **Decorators**; the order itself is still the **Composite** gift box of Lab 3.

What is new starts at the moment the product is finished. The client does not add it to the order: it builds an `AddProductCommand` and hands it to the invoker, which runs it and keeps it in its history. The command calls `Add` on `BakeryOrder`, the receiver. `BakeryOrder` puts the item in its gift box, asks the current **Strategy** for the new total, and publishes one `OrderEvent`. The three **Observers** react to it, and the receipt line the customer reads is a price the strategy produced. If the customer then undoes the action, the command removes the same instance and a second event is published, so the receipt, the allergen set and the stock report all follow.

```mermaid
sequenceDiagram
    participant Client as Program
    participant Invoker as OrderInvoker
    participant Command as AddProductCommand
    participant Order as BakeryOrder
    participant Strategy as IPricingStrategy
    participant Observers as IOrderObserver

    Client->>Invoker: Run(command)
    Invoker->>Command: Execute()
    Command->>Order: Add(item)
    Order->>Order: contents.Add(item)
    Order->>Strategy: PriceOf(item) for every line
    Strategy-->>Order: total
    Order->>Observers: OnOrderEvent(ItemAdded, total)
    Note over Invoker: the command is kept on the history stack
    Client->>Invoker: UndoLast()
    Invoker->>Command: Undo()
    Command->>Order: Remove(item)
    Order->>Observers: OnOrderEvent(ItemRemoved, total)
```

The client depends only on abstractions for everything it does: it runs `IOrderCommand`s, prints through `IPricingStrategy` and never calls an observer itself. The project stays open for extension in the places that change most often:

- a new price list is one new class implementing `IPricingStrategy` and one line in `CreatePricingOptions`;
- a new listener, for example a kitchen display or a loyalty counter, is one new class implementing `IOrderObserver` and one `Attach` call, with no change to `BakeryOrder`;
- a new menu action is one new class implementing `IOrderCommand`, and it gets undo and logging for free.

## Why these three patterns

The task asks for three behavioural patterns and for the rest to be understood. The three were chosen because each one fills a gap Lab 3 actually left, and because they answer three different questions: how something is computed, who is told about it, and what can be taken back.

| Pattern | Decision for this project |
|---|---|
| Strategy | **Implemented** - price did not exist yet, so it was a clean slot, and the algorithm genuinely varies with the bakery's campaign. |
| Observer | **Implemented** - removes the console output from the domain classes, which was a real weakness of Lab 3, and gives three listeners with nothing in common. |
| Command | **Implemented** - the menu was already a `switch` of actions, and undo is a feature a customer really wants. |
| State | Considered - the order lifecycle (empty, building, paid, collected) is short, and the classes would be nearly empty. |
| Chain of Responsibility | Considered - a validation pipeline over allergens, weight and stock would work, but the checks are thin and would overlap Strategy. |
| Template Method | Rejected - the fixed build sequence is already covered by the Builder and its director from Lab 2, so it would repeat an existing pattern. |
| Memento | Rejected - the history of the invoker already provides undo; a snapshot of the whole order would duplicate it. |
| Visitor | Rejected - double dispatch through the decorator chain would force a change in `IBakedItem`, the interface everything else depends on. |
| Iterator | Rejected - `IEnumerable` and `yield` make the traversal of the gift box tree a language feature rather than a pattern. |
| Mediator | Rejected - the three shops barely talk to each other, so a mediator would have nothing to mediate. |
| Interpreter | Rejected - an order language would be a large grammar for very little value in a console menu. |

## Results

### Products priced by the two base strategies

| Shop | Product | Weight | Ingredient lines | Per gram, 0.18 lei/g | Per gram + per ingredient, 0.12 + 1.50 |
|---|---|---|---|---|---|
| Cookie shop | Chocolate Chip Cookie | 1262 g | 9 | 227.16 lei | 164.94 lei |
| Cookie shop | Oatmeal Raisin Cookie | 1165 g | 11 | 209.70 lei | 156.30 lei |
| Croissant shop | Plain Butter Croissant | 1130 g | 8 | 203.40 lei | 147.60 lei |
| Croissant shop | Pain au Chocolat | 1458 g | 7 | 262.44 lei | 185.46 lei |
| Muffin shop | Blueberry Muffin | 1091 g | 10 | 196.38 lei | 145.92 lei |
| Muffin shop | Banana Nut Muffin | 1020 g | 9 | 183.60 lei | 135.90 lei |

### The gift box discount

| Box | Weight | Per gram, 0.18 lei/g | With the 15 % discount |
|---|---|---|---|
| Oatmeal Raisin Cookie + Plain Butter Croissant + Blueberry Muffin | 3386 g | 609.48 lei | 518.06 lei |

The same three products bought one by one are not discounted, because the strategy discounts a `GiftBox` of three items or more, not a weight.

### Menu of the application

```
Main menu
  1) Order a product
  2) Make a gift box
  3) View my order
  4) Change the price list
  5) Undo the last action
  6) Action log and stock report
  7) Run the pattern demo
  0) Checkout and exit
```

## Conclusion

The bakery now shows three behavioural patterns, each solving a problem the previous laboratory work left open. Strategy turned the price into a replaceable algorithm, so a campaign is a new class and not an edit to the order. Observer took the console output out of the domain and let three unrelated listeners react to one change, with the subject knowing none of them. Command turned each menu action into an object, which gave undo and an action log almost for free, and made even a change of price list reversible.

**What was harder than expected.** The hardest part was again making the patterns cooperate instead of sitting side by side. The event has to carry a total, but the total is produced by the strategy, so `BakeryOrder` had to recompute the price before publishing rather than after; doing it the other way round gave observers the old total. Undo of a price change needed the previous strategy, which is why `UsePricing` returns the strategy it replaced instead of being a plain setter. Undoing an addition also had to remove the exact instance, not an item with the same name, since two cookies of the same kind are equal in everything but identity.

**What I would design differently.** The order is priced line by line, which is what lets a gift box earn its discount, but it means a discount on the whole order cannot be expressed by the current strategies; a strategy that prices the whole order rather than one item would be more general. The undo history grows without a limit and holds every item that was ever added, which would be worth capping in a real till. A redo stack would be two more methods on the invoker, since the commands are already reversible. Finally, `ReceiptPrinter` writes straight to the console, so testing it means reading console output; giving it a `TextWriter` would make it as testable as the other two observers.

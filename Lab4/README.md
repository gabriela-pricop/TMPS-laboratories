# Laboratory Work No.4 - Behavioural Design Patterns

A C# console application, a "bakery", that implements three behavioural design patterns (**Strategy**, **Observer** and **Command**) on top of the creational patterns of Laboratory Work No.2 (Factory Method, Abstract Factory, Builder) and the structural patterns of Laboratory Work No.3 (Composite, Decorator, Flyweight).

The customer chooses products from three shops, adds toppings to them, packs them into gift boxes, sees a price for every line, changes the price list while the order is open and can undo the last action.

The full description of the patterns, class diagrams and test results is in [`report-lab4.md`](report-lab4.md).

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Optional: JetBrains Rider or Visual Studio (the solution file is `Lab4.sln`)

## Project layout

```
Lab4/                 solution folder (run the commands below from here)
├── Lab4.sln
├── Lab4/             console application
├── TestLab3/         NUnit tests of the structural patterns
├── TestLab4/         NUnit tests of the behavioural patterns
├── docs/images/      screenshots used in the report
├── README.md
└── report-lab4.md
```

## Build

```
dotnet build
```

## Run

Interactive bakery:

```
dotnet run --project Lab4
```

Scripted demonstration of every pattern, without any input:

```
dotnet run --project Lab4 -- --demo
```

In Rider, select the `Lab4` run configuration and press **Run**.

### Using the interactive bakery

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

- **Order a product**: choose a shop, then a product, then add toppings one by one (`0` = done). After each product the shop list is shown again, so several products can be ordered in a row; `0` at the shop list returns to the main menu. Adding the product runs an `AddProductCommand`, so it can be undone.
- **Make a gift box**: give the box a name, then add products to it the same way (each with its own toppings). `0` at the shop list closes the box and adds it to the order as one line. An empty box is not added.
- **View my order**: prints the order as a tree, then the price of every line, the total weight, calories, allergens, the number of shared ingredient types in memory and the total price.
- **Change the price list**: choose one of four pricing strategies. The change itself is a command, so it can be undone like any other action.
- **Undo the last action**: takes back the last product, gift box or price change.
- **Action log and stock report**: prints every action and undo in order, and the grams taken from stock per ingredient type.
- **Run the pattern demo**: the same output as `--demo`, on a fresh set of shops.
- **Checkout and exit**: publishes the checkout event and prints a short summary.

Enter numbers only; any other input is rejected and the question is asked again.

### Price lists

| Price list | How it prices |
|---|---|
| Per gram | 0.18 lei for every gram. |
| Per gram + per ingredient | 0.12 lei per gram plus 1.50 lei for every ingredient line, so a complicated recipe and a decorated item cost more. |
| Per gram, 15 % off boxes of 3+ | The per gram list, with 15 % off any gift box of three items or more. |
| Per gram + per ingredient, 15 % off boxes of 3+ | The same discount over the second list. |

## Test

```
dotnet test
```

This runs the 12 NUnit tests of `TestLab3` (`CompositeTests`, `DecoratorTests`, `FlyweightTests`) and the 23 NUnit tests of `TestLab4` (`StrategyTests`, `ObserverTests`, `CommandTests`).

To run one project only:

```
dotnet test TestLab4
```

In Rider, right-click `TestLab4` and choose **Run Unit Tests**.

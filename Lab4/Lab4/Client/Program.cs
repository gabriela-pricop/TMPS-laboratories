using Lab4.Domain.Models;
using Lab4.Domain.Orders;
using Lab4.Domain.Shops;
using Lab4.Patterns.Command;
using Lab4.Patterns.Composite;
using Lab4.Patterns.Decorator;
using Lab4.Patterns.Flyweight;
using Lab4.Patterns.Observer;
using Lab4.Patterns.Strategy;

namespace Lab4.Client;

class Program
{
    private static readonly IReadOnlyList<(string Name, Func<IBakedItem, IIngredientTypeProvider, IBakedItem> Apply)>
        Toppings = new List<(string, Func<IBakedItem, IIngredientTypeProvider, IBakedItem>)>
        {
            ("Sea salt", (item, types) => new SeaSaltTopping(item, types)),
            ("Chocolate drizzle", (item, types) => new ChocolateDrizzle(item, types)),
            ("Walnut coating", (item, types) => new WalnutCoating(item, types))
        };

    static void Main(string[] args)
    {
        if (args.Contains("--demo"))
        {
            RunFreshPatternDemo();
            return;
        }

        IngredientTypeFactory types = new IngredientTypeFactory();

        RunInteractive(types, CreateShops(types));
    }

    private static IReadOnlyList<BakeryShop> CreateShops(IIngredientTypeProvider types) =>
        new List<BakeryShop>
        {
            new CookieShop(types),
            new CroissantShop(types),
            new MuffinShop(types)
        };

    private static IReadOnlyList<IPricingStrategy> CreatePricingOptions() =>
        new List<IPricingStrategy>
        {
            new PerGramPricing(),
            new IngredientPricing(),
            new GiftBoxDiscountPricing(new PerGramPricing()),
            new GiftBoxDiscountPricing(new IngredientPricing())
        };
    
    private static void RunInteractive(IngredientTypeFactory types, IReadOnlyList<BakeryShop> shops)
    {
        BakeryOrder order = new BakeryOrder(new GiftBoxDiscountPricing(new PerGramPricing()));

        AllergenWarningObserver allergens = new AllergenWarningObserver();
        StockLogger stock = new StockLogger();

        order.Attach(new ReceiptPrinter());
        order.Attach(allergens);
        order.Attach(stock);

        OrderInvoker invoker = new OrderInvoker();

        Console.WriteLine(new string('=', 70));
        Console.WriteLine("  Welcome to the Bakery");
        Console.WriteLine(new string('=', 70));
        Console.WriteLine($"Price list: {order.Pricing.Name}");

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Main menu");
            Console.WriteLine("  1) Order a product");
            Console.WriteLine("  2) Make a gift box");
            Console.WriteLine("  3) View my order");
            Console.WriteLine("  4) Change the price list");
            Console.WriteLine("  5) Undo the last action");
            Console.WriteLine("  6) Action log and stock report");
            Console.WriteLine("  7) Run the pattern demo");
            Console.WriteLine("  0) Checkout and exit");

            switch (ReadChoice(0, 7))
            {
                case 1:
                    OrderProduct(types, shops, order, invoker);
                    break;
                case 2:
                    OrderGiftBox(types, shops, order, invoker);
                    break;
                case 3:
                    ShowOrder(types, order, allergens);
                    break;
                case 4:
                    ChangePricing(order, invoker);
                    break;
                case 5:
                    UndoLast(invoker);
                    break;
                case 6:
                    ShowLogAndStock(invoker, stock);
                    break;
                case 7:
                    RunFreshPatternDemo();
                    break;
                case 0:
                    Checkout(order);
                    return;
            }
        }
    }

    private static void OrderProduct(
        IngredientTypeFactory types,
        IReadOnlyList<BakeryShop> shops,
        BakeryOrder order,
        OrderInvoker invoker)
    {
        while (true)
        {
            IBakedItem? item = ChooseProduct(shops, "");

            if (item == null)
            {
                return;
            }

            IBakedItem finished = ChooseToppings(types, item, "");

            Console.WriteLine();
            invoker.Run(new AddProductCommand(order, finished));
            Console.WriteLine("Added to your order.");
        }
    }

    private static void OrderGiftBox(
        IngredientTypeFactory types,
        IReadOnlyList<BakeryShop> shops,
        BakeryOrder order,
        OrderInvoker invoker)
    {
        Console.WriteLine();
        string name = ReadText("Name of the gift box: ", "Gift box");
        GiftBox box = new GiftBox(name);

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine($"Add products to \"{box.Name}\" (0 = close the box)");

            IBakedItem? item = ChooseProduct(shops, "  ");

            if (item == null)
            {
                break;
            }

            box.Add(ChooseToppings(types, item, "  "));
            Console.WriteLine($"  Added. Box now has {box.Items.Count} item(s).");
        }

        if (box.Items.Count == 0)
        {
            Console.WriteLine("The box is empty, so it was not added to your order.");
            return;
        }

        Console.WriteLine($"Box closed: [{box.Name}] - {box.Items.Count} item(s), {box.TotalWeightInGrams} g");

        Console.WriteLine();
        invoker.Run(new AddGiftBoxCommand(order, box));
        Console.WriteLine("Added to your order.");
    }

    private static IBakedItem? ChooseProduct(IReadOnlyList<BakeryShop> shops, string pad)
    {
        Console.WriteLine();
        Console.WriteLine($"{pad}Shops in this bakery:");

        for (int i = 0; i < shops.Count; i++)
        {
            Console.WriteLine($"{pad}  {i + 1}) {shops[i].ShopName}");
        }

        Console.WriteLine($"{pad}  0) Back");

        int shopPosition = ReadChoice(0, shops.Count, pad);

        if (shopPosition == 0)
        {
            return null;
        }

        BakeryShop shop = shops[shopPosition - 1];

        Console.WriteLine();
        Console.WriteLine($"{pad}{shop.ShopName}");

        for (int i = 0; i < shop.Menu.Count; i++)
        {
            Console.WriteLine($"{pad}  {i + 1}) {shop.Menu[i]}");
        }

        Console.WriteLine($"{pad}  0) Back");

        int menuPosition = ReadChoice(0, shop.Menu.Count, pad);

        if (menuPosition == 0)
        {
            return null;
        }

        IBakedItem item = shop.Order(menuPosition);

        Console.WriteLine();
        Console.WriteLine($"{pad}Built: {item.Name} ({item.TotalWeightInGrams} g)");

        return item;
    }

    private static IBakedItem ChooseToppings(IIngredientTypeProvider types, IBakedItem item, string pad)
    {
        Console.WriteLine();
        Console.WriteLine($"{pad}Add a topping to {item.Name}? (0 = done)");

        for (int i = 0; i < Toppings.Count; i++)
        {
            Console.WriteLine($"{pad}  {i + 1}) {Toppings[i].Name}");
        }

        while (true)
        {
            int choice = ReadChoice(0, Toppings.Count, pad);

            if (choice == 0)
            {
                return item;
            }

            item = Toppings[choice - 1].Apply(item, types);
            Console.WriteLine($"{pad}  -> {item.Name} ({item.TotalWeightInGrams} g)");
        }
    }

    private static void ChangePricing(BakeryOrder order, OrderInvoker invoker)
    {
        IReadOnlyList<IPricingStrategy> options = CreatePricingOptions();

        Console.WriteLine();
        Console.WriteLine($"Current price list: {order.Pricing.Name}");
        Console.WriteLine("Price lists:");

        for (int i = 0; i < options.Count; i++)
        {
            Console.WriteLine($"  {i + 1}) {options[i].Name}");
        }

        Console.WriteLine("  0) Back");

        int choice = ReadChoice(0, options.Count);

        if (choice == 0)
        {
            return;
        }

        Console.WriteLine();
        invoker.Run(new ChangePricingCommand(order, options[choice - 1]));
    }

    private static void UndoLast(OrderInvoker invoker)
    {
        Console.WriteLine();

        if (!invoker.CanUndo)
        {
            Console.WriteLine("There is nothing to undo.");
            return;
        }

        string? undone = invoker.UndoLast();
        Console.WriteLine($"Undone: {undone}");
    }

    private static void ShowLogAndStock(OrderInvoker invoker, StockLogger stock)
    {
        Console.WriteLine();
        Console.WriteLine("Actions so far:");

        if (invoker.Log.Count == 0)
        {
            Console.WriteLine("  none");
        }
        else
        {
            for (int i = 0; i < invoker.Log.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {invoker.Log[i]}");
            }
        }

        Console.WriteLine();
        Console.WriteLine("Taken from stock:");
        Console.Write(stock.Report());
    }

    private static void ShowOrder(
        IngredientTypeFactory types,
        BakeryOrder order,
        AllergenWarningObserver allergens)
    {
        Console.WriteLine();

        if (order.IsEmpty)
        {
            Console.WriteLine("Your order is empty.");
            return;
        }

        Console.Write(order.Describe());
        Console.WriteLine();

        Console.WriteLine($"Price list        : {order.Pricing.Name}");

        foreach (IBakedItem item in order.Items)
        {
            Console.WriteLine($"  {item.Name,-45} {order.Pricing.PriceOf(item),8:0.00} lei");
        }

        Console.WriteLine();
        Console.WriteLine($"Total weight      : {order.TotalWeightInGrams} g");
        Console.WriteLine($"Total calories    : {Math.Round(order.TotalCalories)} kcal");
        Console.WriteLine($"Allergens         : {string.Join(", ", allergens.Announced)}");
        Console.WriteLine($"Ingredient entries: {order.Contents.Ingredients.Count}");
        Console.WriteLine($"Shared types      : {types.PooledTypeCount}");
        Console.WriteLine($"Total price       : {order.Total:0.00} lei");
    }

    private static void Checkout(BakeryOrder order)
    {
        Console.WriteLine();

        if (order.IsEmpty)
        {
            Console.WriteLine("Nothing ordered. Goodbye!");
            return;
        }

        order.Checkout();

        Console.WriteLine(
            $"Thank you! Your order of {order.Items.Count} item(s), "
            + $"{order.TotalWeightInGrams} g, {order.Total:0.00} lei, is ready.");
    }

    private static int ReadChoice(int min, int max, string pad = "")
    {
        while (true)
        {
            Console.Write($"{pad}> ");
            string? line = Console.ReadLine();

            if (line == null)
            {
                return 0;
            }

            if (int.TryParse(line.Trim(), out int choice) && choice >= min && choice <= max)
            {
                return choice;
            }

            Console.WriteLine($"{pad}Please enter a number between {min} and {max}.");
        }
    }

    private static string ReadText(string prompt, string fallback)
    {
        Console.Write(prompt);
        string? line = Console.ReadLine();

        return string.IsNullOrWhiteSpace(line) ? fallback : line.Trim();
    }

    private static void RunFreshPatternDemo()
    {
        IngredientTypeFactory types = new IngredientTypeFactory();

        RunPatternDemo(types, CreateShops(types));
    }

    private static void RunPatternDemo(IngredientTypeFactory types, IReadOnlyList<BakeryShop> shops)
    {
        Section("1. Strategy - the same item priced by every price list");
        DemonstrateStrategy(types, shops);

        Section("2. Observer - one order change, three listeners react");
        DemonstrateObserver(shops);

        Section("3. Command - actions are objects, so they can be undone");
        DemonstrateCommand(types, shops);

        Section("4. All three behavioural patterns on one order");
        DemonstrateCombined(types, shops);
    }

    private static void DemonstrateStrategy(IngredientTypeFactory types, IReadOnlyList<BakeryShop> shops)
    {
        IBakedItem cookie = new ChocolateDrizzle(
            new SeaSaltTopping(shops[0].Order(1), types),
            types);

        GiftBox box = new GiftBox("Weekend hamper");
        box.Add(shops[0].Order(2));
        box.Add(shops[1].Order(1));
        box.Add(shops[2].Order(1));

        Console.WriteLine($"Item A: {cookie.Name} ({cookie.TotalWeightInGrams} g, "
                          + $"{cookie.Ingredients.Count} ingredient entries)");
        Console.WriteLine($"Item B: [{box.Name}] ({box.Items.Count} items, {box.TotalWeightInGrams} g)");
        Console.WriteLine();

        foreach (IPricingStrategy pricing in CreatePricingOptions())
        {
            Console.WriteLine($"{pricing.Name}");
            Console.WriteLine($"    A: {pricing.PriceOf(cookie),8:0.00} lei");
            Console.WriteLine($"    B: {pricing.PriceOf(box),8:0.00} lei");
        }

        Console.WriteLine();
        Console.WriteLine("The items never changed. Only the strategy did.");
    }

    private static void DemonstrateObserver(IReadOnlyList<BakeryShop> shops)
    {
        BakeryOrder order = new BakeryOrder(new PerGramPricing());

        ReceiptPrinter receipt = new ReceiptPrinter();
        AllergenWarningObserver allergens = new AllergenWarningObserver();
        StockLogger stock = new StockLogger();

        order.Attach(receipt);
        order.Attach(allergens);
        order.Attach(stock);

        Console.WriteLine("Three observers attached. Adding two products:");
        Console.WriteLine();

        order.Add(shops[0].Order(1));
        order.Add(shops[2].Order(2));

        Console.WriteLine();
        Console.WriteLine($"Allergens collected: {string.Join(", ", allergens.Announced)}");
        Console.WriteLine("Stock report:");
        Console.Write(stock.Report());

        Console.WriteLine();
        Console.WriteLine("Detaching the receipt printer, then adding one more product:");
        Console.WriteLine();

        order.Detach(receipt);
        order.Add(shops[1].Order(1));

        Console.WriteLine();
        Console.WriteLine("No receipt line above: the subject does not know who listens.");
        Console.WriteLine($"Order still priced at {order.Total:0.00} lei.");
    }

    private static void DemonstrateCommand(IngredientTypeFactory types, IReadOnlyList<BakeryShop> shops)
    {
        BakeryOrder order = new BakeryOrder(new PerGramPricing());
        OrderInvoker invoker = new OrderInvoker();

        GiftBox box = new GiftBox("Office box");
        box.Add(shops[0].Order(1));
        box.Add(shops[0].Order(2));
        box.Add(shops[2].Order(1));

        invoker.Run(new AddProductCommand(order, new WalnutCoating(shops[2].Order(2), types)));
        invoker.Run(new AddGiftBoxCommand(order, box));

        Console.WriteLine($"After two commands: {order.Items.Count} line(s), {order.Total:0.00} lei");
        Console.WriteLine();

        Console.WriteLine($"Undone: {invoker.UndoLast()}");
        Console.WriteLine($"After undo        : {order.Items.Count} line(s), {order.Total:0.00} lei");
        Console.WriteLine($"Undone: {invoker.UndoLast()}");
        Console.WriteLine($"After undo        : {order.Items.Count} line(s), {order.Total:0.00} lei");
        Console.WriteLine($"Nothing left to undo: {invoker.UndoLast() == null}");

        Console.WriteLine();
        Console.WriteLine("Action log:");

        foreach (string entry in invoker.Log)
        {
            Console.WriteLine($"  {entry}");
        }
    }

    private static void DemonstrateCombined(IngredientTypeFactory types, IReadOnlyList<BakeryShop> shops)
    {
        BakeryOrder order = new BakeryOrder(new PerGramPricing());
        OrderInvoker invoker = new OrderInvoker();

        order.Attach(new ReceiptPrinter());
        order.Attach(new AllergenWarningObserver());

        GiftBox box = new GiftBox("Gift box for three");
        box.Add(new SeaSaltTopping(shops[0].Order(1), types));
        box.Add(new ChocolateDrizzle(shops[1].Order(1), types));
        box.Add(shops[2].Order(1));

        invoker.Run(new AddGiftBoxCommand(order, box));
        invoker.Run(new ChangePricingCommand(order, new GiftBoxDiscountPricing(new IngredientPricing())));

        Console.WriteLine();
        Console.WriteLine($"Priced with: {order.Pricing.Name}");
        Console.WriteLine($"Order total: {order.Total:0.00} lei");
        Console.WriteLine();

        Console.WriteLine($"Undone: {invoker.UndoLast()}");
        Console.WriteLine($"Back to    : {order.Pricing.Name}");
        Console.WriteLine($"Order total: {order.Total:0.00} lei");
        Console.WriteLine();

        Console.Write(order.Describe());
        Console.WriteLine();
        Console.WriteLine("The order passed through the factory method of the shop, the builder and");
        Console.WriteLine("its director, the abstract factory of the ingredients, the flyweight pool,");
        Console.WriteLine("the decorators and the composite box, and was then driven by commands,");
        Console.WriteLine("priced by a strategy and reported by observers.");
    }

    private static void Section(string title)
    {
        Console.WriteLine();
        Console.WriteLine(new string('=', 70));
        Console.WriteLine(title);
        Console.WriteLine(new string('=', 70));
        Console.WriteLine();
    }
}

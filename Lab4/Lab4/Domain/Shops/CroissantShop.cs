using Lab4.Domain.Factories;
using Lab4.Patterns.Flyweight;

namespace Lab4.Domain.Shops;

public class CroissantShop : BakeryShop
{
    public CroissantShop(IIngredientTypeProvider types)
        : base(types)
    {
        AddProduct("Plain Butter Croissant", t => new ButterCroissantIngredientsFactory(t));
        AddProduct("Pain au Chocolat", t => new PainAuChocolatIngredientsFactory(t));
    }

    public override string ShopName => "Croissant shop";

    protected override string Category => "Croissant";
}
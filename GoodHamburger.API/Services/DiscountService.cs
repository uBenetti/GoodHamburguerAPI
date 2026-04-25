using GoodHamburguer.API.Models;

namespace GoodHamburguer.API.Services
{
    /*Regras de desconto:
    - Sanduiche + batata + refrigerante = 20% off
    - Sanduiche + refrigerante = 15% off
    - Sanduiche + batata = 10% off
    - Sanduiche somente = 0% off*/

    public class DiscountService
    {
        public decimal CalculateDiscountPercent(List<OrderItem> items)
        {
            bool hasSandwich = false;
            foreach (var item in items)
            {
                if (item.Type == MenuItemType.Sandwich)
                {
                    hasSandwich = true;
                }
            }

            bool hasFries = false;
            foreach (var item in items)
            {
                if (item.Name == "Batata frita")
                {
                    hasFries = true;
                }
            }

            bool hasDrink = false;
            foreach (var item in items)
            {
                if (item.Name == "Refrigerante")
                {
                    hasDrink = true;
                }
            }

            if (hasSandwich && hasFries && hasDrink)
            {
                return 20m;
            }

            if (hasSandwich && hasDrink)
            {
                return 15m;
            }

            if (hasSandwich && hasFries)
            {
                return 10m;
            }

            return 0m;
        }
    }
}
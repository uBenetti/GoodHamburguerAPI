using GoodHamburguer.API.Models;
using GoodHamburguer.API.Services;

namespace GoodHamburguer.Tests
{
    //classe de teste pro DiscountService
    public class DiscountServiceTests
    {
    private readonly DiscountService _discountService;

        public DiscountServiceTests()
        {
            _discountService = new DiscountService();
        }

        //Teste 1: sanduiche + batata + refri = 20% off
        [Fact]
        public void DeveRetornar20PorCento_QuandoPedidoTemSanduicheBatataERefrigerante()
        {
            List<OrderItem> items = new List<OrderItem>
            {
                new OrderItem()
                {
                    MenuItemId = 1,
                    Name = "X Burguer",
                    Price = 5.00m,
                    Type = MenuItemType.Sandwich
                },
                new OrderItem()
                {
                    MenuItemId = 4,
                    Name = "Batata frita",
                    Price = 2.00m,
                    Type = MenuItemType.Side
                },
                new OrderItem()
                {
                    MenuItemId = 5,
                    Name = "Refrigerante",
                    Price = 2.50m,
                    Type = MenuItemType.Side
                }
            };

            //método para realizar o teste
            decimal resultado = _discountService.CalculateDiscountPercent(items);

            //verificacao do resultado
            Assert.Equal(20m, resultado);
        }

        //teste 2: sanduiche + refri = 15% off
        [Fact]
        public void DeveRetornar15PorCento_QuandoPedidoTemSanduicheERefrigerante()
        {
            List<OrderItem> items = new List<OrderItem>()
            {
                new OrderItem()
                {
                    MenuItemId = 1,
                    Name = "X Burger",
                    Price = 5.00m,
                    Type = MenuItemType.Sandwich
                },
                new OrderItem()
                {
                    MenuItemId = 5,
                    Name = "Refrigerante",
                    Price = 2.50m,
                    Type = MenuItemType.Side
                }
            };

            decimal resultado = _discountService.CalculateDiscountPercent(items);

            Assert.Equal(15m, resultado);
        }

        //teste 3: sanduiche + batata = 10% off
        [Fact]
        public void DeveRetornar10PorCento_QuandoPedidoTemSanduicheEBatata()
        {
            
            List<OrderItem> items = new List<OrderItem>()
            {
                new OrderItem()
                {
                    MenuItemId = 1,
                    Name = "X Burger",
                    Price = 5.00m,
                    Type = MenuItemType.Sandwich
                },
                new OrderItem()
                {
                    MenuItemId = 4,
                    Name = "Batata frita",
                    Price = 2.00m,
                    Type = MenuItemType.Side
                }
            };

            // Act
            decimal resultado = _discountService.CalculateDiscountPercent(items);

            // Assert
            Assert.Equal(10m, resultado);
        }

        //teste 4: so sanduiche = 0% off
        [Fact]
        public void DeveRetornarZero_QuandoPedidoTemApenasOSanduiche()
        {
            // Arrange
            List<OrderItem> items = new List<OrderItem>()
            {
                new OrderItem()
                {
                    MenuItemId = 1,
                    Name = "X Burger",
                    Price = 5.00m,
                    Type = MenuItemType.Sandwich
                }
            };

            // Act
            decimal resultado = _discountService.CalculateDiscountPercent(items);

            // Assert
            Assert.Equal(0m, resultado);
        }

        //teste 5: nada na lista = sem desconto
        [Fact]
        public void DeveRetornarZero_QuandoListaDeItensEstaVazia()
        {
            List<OrderItem> items = new List<OrderItem>();

            decimal resultado = _discountService.CalculateDiscountPercent(items);

            Assert.Equal(0m, resultado);
        }
    }
}
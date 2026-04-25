using GoodHamburguer.API.Models;
using GoodHamburguer.API.Services;

namespace GoodHamburger.Tests
{
    // Classe de testes para o OrderService
    // Testa as validações e regras de negócio dos pedidos
    public class OrderServiceTests
    {
        // Serviços que vamos usar nos testes
        private readonly OrderService _orderService;
        private readonly MenuService _menuService;
        private readonly DiscountService _discountService;

        // O construtor cria instâncias limpas antes de cada teste
        public OrderServiceTests()
        {
            _menuService = new MenuService();
            _discountService = new DiscountService();
            _orderService = new OrderService(_menuService, _discountService);
        }

        // Teste 1: Criar pedido com desconto de 20%
        [Fact]
        public void DeveCriarPedidoComDesconto20_QuandoTemSanduicheBatataERefrigerante()
        {
            // Arrange
            List<int> ids = new List<int>() { 1, 4, 5 };

            // Act
            Order pedido = _orderService.CreateOrder(ids);

            // Assert
            Assert.Equal(9.50m, pedido.Subtotal);
            Assert.Equal(20m, pedido.DiscountPercent);
            Assert.Equal(1.90m, pedido.DiscountAmount);
            Assert.Equal(7.60m, pedido.Total);
        }

        // Teste 2: Criar pedido com desconto de 15%
        [Fact]
        public void DeveCriarPedidoComDesconto15_QuandoTemSanduicheERefrigerante()
        {
            // Arrange
            List<int> ids = new List<int>() { 1, 5 };

            // Act
            Order pedido = _orderService.CreateOrder(ids);

            // Assert
            Assert.Equal(7.50m, pedido.Subtotal);
            Assert.Equal(15m, pedido.DiscountPercent);
            Assert.Equal(1.125m, pedido.DiscountAmount);
            Assert.Equal(6.375m, pedido.Total);
        }

        // Teste 3: Criar pedido com desconto de 10%
        [Fact]
        public void DeveCriarPedidoComDesconto10_QuandoTemSanduicheEBatata()
        {
            // Arrange
            List<int> ids = new List<int>() { 1, 4 };

            // Act
            Order pedido = _orderService.CreateOrder(ids);

            // Assert
            Assert.Equal(7.00m, pedido.Subtotal);
            Assert.Equal(10m, pedido.DiscountPercent);
            Assert.Equal(0.70m, pedido.DiscountAmount);
            Assert.Equal(6.30m, pedido.Total);
        }

        // Teste 4: Lançar exceção quando item duplicado
        [Fact]
        public void DeveLancarExcecao_QuandoItemEstaDuplicado()
        {
            // Arrange
            List<int> ids = new List<int>() { 1, 1 };

            // Act e Assert juntos
            // Verificamos que uma exceção é lançada com a mensagem correta
            Exception excecao = Assert.Throws<Exception>(() => _orderService.CreateOrder(ids));
            Assert.Contains("duplicado", excecao.Message);
        }

        // Teste 5: Lançar exceção quando lista está vazia
        [Fact]
        public void DeveLancarExcecao_QuandoListaDeItensEstaVazia()
        {
            // Arrange
            List<int> ids = new List<int>();

            // Act e Assert
            Exception excecao = Assert.Throws<Exception>(() => _orderService.CreateOrder(ids));
            Assert.Contains("pelo menos um item", excecao.Message);
        }

        // Teste 6: Lançar exceção quando tem mais de um sanduíche
        [Fact]
        public void DeveLancarExcecao_QuandoPedidoTemMaisDeUmSanduiche()
        {
            // Arrange — IDs 1 e 2 são ambos sanduíches
            List<int> ids = new List<int>() { 1, 2 };

            // Act e Assert
            Exception excecao = Assert.Throws<Exception>(() => _orderService.CreateOrder(ids));
            Assert.Contains("sanduíche", excecao.Message);
        }

        // Teste 7: Lançar exceção quando item não existe no cardápio
        [Fact]
        public void DeveLancarExcecao_QuandoItemNaoExisteNoCardapio()
        {
            // Arrange — ID 99 não existe no cardápio
            List<int> ids = new List<int>() { 99 };

            // Act e Assert
            Exception excecao = Assert.Throws<Exception>(() => _orderService.CreateOrder(ids));
            Assert.Contains("não encontrado", excecao.Message);
        }

        // Teste 8: Buscar pedido por ID
        [Fact]
        public void DeveRetornarPedido_QuandoBuscarPorIdExistente()
        {
            // Arrange — primeiro criamos um pedido
            List<int> ids = new List<int>() { 1 };
            Order pedidoCriado = _orderService.CreateOrder(ids);

            // Act
            Order? pedidoEncontrado = _orderService.GetOrderById(pedidoCriado.Id);

            // Assert
            Assert.NotNull(pedidoEncontrado);
            Assert.Equal(pedidoCriado.Id, pedidoEncontrado.Id);
        }

        // Teste 9: Retornar null quando pedido não existe
        [Fact]
        public void DeveRetornarNull_QuandoBuscarPorIdInexistente()
        {
            // Act
            Order? pedido = _orderService.GetOrderById(999);

            // Assert
            Assert.Null(pedido);
        }

        // Teste 10: Deletar pedido existente
        [Fact]
        public void DeveRetornarTrue_QuandoDeletarPedidoExistente()
        {
            // Arrange
            List<int> ids = new List<int>() { 1 };
            Order pedido = _orderService.CreateOrder(ids);

            // Act
            bool resultado = _orderService.DeleteOrder(pedido.Id);

            // Assert
            Assert.True(resultado);
            Assert.Null(_orderService.GetOrderById(pedido.Id));
        }
    }
}
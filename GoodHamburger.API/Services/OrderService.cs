using GoodHamburguer.API.Models;
using GoodHamburguer.API.Services;

namespace GoodHamburguer.API.Services
{
    //Classe lógica do pedido que busca os itens e calcula os possiveis descontos
    public class OrderService
    {
        //Lista dos pedidos, que são armazenados na memória
        private readonly List<Models.Order> _orders;
        
        //gerador de ID para cada pedido
        private int _nextId;
        
        //busca de novos itens do cardápio
        private readonly MenuService _menuService;

        //calculo de percentual de desconto
        private readonly DiscountService _discountService;

        public OrderService(MenuService menuService, DiscountService discountService)
        {
            _orders = new List<Models.Order>();
            _nextId = 1;
            _menuService = menuService;
            _discountService = discountService;
        }

        public List<Models.Order> GetAllOrders()
        {
            return _orders;
        }

        //buscar pedido pelo ID
        public Models.Order? GetOrderById(int id)
        {
            Models.Order? foundOrder=null;

            foreach (var order in _orders)
            {
                if (order.Id == id)
                {
                    foundOrder = order;
                }
            }
            return foundOrder;
        }

        //criaçao de um novo pedido com lancamento de exceção caso haja algum problema
        public Models.Order CreateOrder(List<int> menuItemIds)
        {
            if(menuItemIds == null || menuItemIds.Count == 0)
            {
                throw new Exception("O pedido deve conter pelo menos um item.");
            }

            List<int> idsVistos = new List<int>();
            foreach (var id in menuItemIds)
            {
                if (idsVistos.Contains(id))
                {
                    throw new Exception($"Item duplicado no pedido. O item com ID {id} foi informado mais de uma vez.");
                }
                idsVistos.Add(id);
            }

            List<Models.OrderItem> orderItems = new List<Models.OrderItem>();
            foreach (var menuItemId in menuItemIds)
            {
                Models.MenuItem? menuItem = _menuService.GetItemById(menuItemId);

                if(menuItem == null)
                {
                    throw new Exception($"Item com ID {menuItemId} não encontrado");
                }

                Models.OrderItem orderItem = new Models.OrderItem()
                {
                    MenuItemId = menuItem.Id,
                    Name = menuItem.Name,
                    Price = menuItem.Price,
                    Type = menuItem.Type
                };

                orderItems.Add(orderItem);
            }

            int sandwichCount = 0;
            foreach (var item in orderItems)
            {
                if(item.Type == Models.MenuItemType.Sandwich)
                {
                    sandwichCount = sandwichCount + 1;
                }
            }
            if (sandwichCount > 1)
            {
                throw new Exception("O pedido só pode ter um sanduíche");
            }

            int friesCount = 0;
            foreach (var item in orderItems)
            {
                if (item.Name == "Batata frita")
                {
                    friesCount = friesCount + 1;
                }
            }
            if (friesCount > 1)
            {
                throw new Exception("O pedido só pode ter uma batata frita ");
            }

            int drinkCount = 0;
            foreach (var item in orderItems)
            {
                if (item.Name == "Refrigerante")
                {
                    drinkCount = drinkCount + 1;
                }
            }
            if (drinkCount > 1)
            {
                throw new Exception("O pedido só pode ter um refrigerante");
            }

            decimal subtotal = 0m;
            foreach (var item in orderItems)
            {
                subtotal = subtotal + item.Price;
            }

            decimal discountPercent = _discountService.CalculateDiscountPercent(orderItems);
            decimal discountAmount = subtotal * discountPercent / 100m;
            decimal total = subtotal - discountAmount;

            Models.Order newOrder = new Models.Order()
            {
                Id = _nextId,
                Items = orderItems,
                Subtotal = subtotal,
                DiscountPercent = discountPercent,
                DiscountAmount = discountAmount,
                Total = total,
                CreateAt = DateTime.UtcNow
            };

            _nextId = _nextId + 1;
            _orders.Add(newOrder);

            return newOrder;
        }

        //atualização de um pedido existente
        public Models.Order UpdateOrder(int id, List<int> menuItemIds)
        {
            Models.Order? existingOrder = GetOrderById(id);

            if(existingOrder == null)
            {
                throw new Exception ($"Pedido com ID {id} não encontrado");
            }

            if(menuItemIds == null || menuItemIds.Count == 0)
            {
                throw new Exception("O pedido deve conter pelo menos um item");
            }

            List<int> idsVistos = new List<int>();
            foreach (var menuItemId in menuItemIds)
            {
                if (idsVistos.Contains(menuItemId))
                {
                    throw new Exception ($"Item duplicado no pedido. O item com o ID {menuItemId} foi informado mais de uma vez.");
                }
                idsVistos.Add(menuItemId);
            }

            List<Models.OrderItem> newItems=new List<Models.OrderItem>();
            foreach (var menuItemId in menuItemIds)
            {
                Models.MenuItem? menuItem = _menuService.GetItemById(menuItemId);
                if(menuItem == null)
                {
                    throw new Exception($"Item com ID {menuItemId} não encontrados no cardápio");
                }

                Models.OrderItem orderItem = new Models.OrderItem()
                {
                    MenuItemId = menuItem.Id,
                    Name = menuItem.Name,
                    Price = menuItem.Price,
                    Type = menuItem.Type
                };

                newItems.Add(orderItem);
            }

            int sandwichCount = 0;
            foreach (var item in newItems)
            {
                if (item.Type == Models.MenuItemType.Sandwich)
                {
                    sandwichCount = sandwichCount +1;
                }
            }
            if (sandwichCount > 1)
            {
                throw new Exception ("O pedido pode conter apenas um sanduíche");
            }

            int friesCount = 0;
            foreach (var item in newItems)
            {
                if (item.Name == "Batata frita")
                {
                    friesCount = friesCount +1;
                }
            }
            if (friesCount > 1)
            {
                throw new Exception("O pedido pode conter apenas uma batata frita");
            }
            int drinkCount = 0;
            foreach (var item in newItems)
            {
                if(item.Name == "Refrigerante")
                {
                    drinkCount = drinkCount +1;
                }
            }
            if (drinkCount > 1)
            {
                throw new Exception("O pedido pode conter apenas um refrigerante");
            }

            decimal subtotal = 0m;
            foreach (var item in newItems)
            {
                subtotal = subtotal + item.Price;
            }

            decimal discountPercent = _discountService.CalculateDiscountPercent(newItems);
            decimal discountAmount = subtotal * discountPercent / 100m;
            decimal total = subtotal - discountAmount;

            existingOrder.Items = newItems;
            existingOrder.Subtotal = subtotal;
            existingOrder.DiscountPercent = discountPercent;
            existingOrder.DiscountAmount = discountAmount;
            existingOrder.Total = total;

            return existingOrder;
        }

        //remover pedido pelo ID
        public bool DeleteOrder(int id)
        {
            Models.Order? orderToDelete = GetOrderById(id);

            if(orderToDelete == null)
            {
                return false;
            }
            _orders.Remove(orderToDelete);
            return true;
        }
    }
}
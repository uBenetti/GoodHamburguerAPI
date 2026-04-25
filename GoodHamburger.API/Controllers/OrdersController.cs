using Microsoft.AspNetCore.Mvc;
using GoodHamburguer.API.Services;

namespace GoodHamburguer.API.Controllers
{
    //recebimento dos dados do pedido feito pelo cliente, classe utilizada no post e put
    public class CreateOrderRequest
    {
        //Lista de IDS do pedido do cliente
        public List<int> MenuItemIds { get; set; } = new List<int>();
    }

    [ApiController]
    [Route("[controller]")]
    public class OrdersController  : ControllerBase
    {
        private readonly OrderService _orderService;

        public OrdersController (OrderService orderService)
        {
            _orderService = orderService;
        }

        //retorno dos pedidos com GET / order
        [HttpGet]
        public IActionResult GetAllOrders()
        {
            var orders = _orderService.GetAllOrders();
            return Ok(orders);
        }

        //retorno de um pedido específico pelo ID
        [HttpGet("{id}")]
        public IActionResult GetOrderById(int id)
        {
            var order = _orderService.GetOrderById(id);

            //retorno em caso de 404 Not Found
            if (order == null)
            {
                return NotFound(new {message = $"Pedido com ID {id} não foi encontrado"});
            }

            return Ok(order);
        }

        //criaçao de um novo pedido
        [HttpPost]
        public IActionResult CreateOrder(CreateOrderRequest request)
        {
            //resposta para os erros emitidos pelo OrderService e retorno como rosposta com 400 Bad Request
            try
            {
                var order = _orderService.CreateOrder(request.MenuItemIds);

                return CreatedAtAction(nameof(GetOrderById), new { id = order.Id}, order);
            }
            catch (Exception ex)
            {
                return BadRequest(new {message = ex.Message});
            }
        }

        //atualizacao de um pedido já existente
        [HttpPut("{id}")]
        public IActionResult UpdateOrder(int id, CreateOrderRequest request)
        {
            try
            {
                var order = _orderService.UpdateOrder(id, request.MenuItemIds);
                return Ok(order);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("não encontrado"))
                {
                    return NotFound(new {message=ex.Message});
                }

                return BadRequest(new {message = ex.Message});
            }
        }

        //remocao de pedido pelo ID
        [HttpDelete("{id}")]
        public IActionResult DeleteOrder(int id)
        {
            bool deleted = _orderService.DeleteOrder(id);

            if(deleted == false)
            {
                return NotFound(new {message = $"Pedido com ID {id} não encontrado"});
            }

            return NoContent();
        }
    }
}
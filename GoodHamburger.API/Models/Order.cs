namespace GoodHamburguer.API.Models
{
    public class Order
    {
        public int Id{get;set;}
        public List<OrderItem> Items{get; set;} = new List<OrderItem>();
        public decimal Subtotal{get;set;}
        public decimal DiscountPercent{get; set;}
        public decimal DiscountAmount{get;set;}
        public decimal Total{get;set;}
        public DateTime CreateAt{get;set;} = DateTime.UtcNow;
    }
}
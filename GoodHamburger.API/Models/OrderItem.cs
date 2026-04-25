namespace GoodHamburguer.API.Models
{
    public class OrderItem
    {
        public int MenuItemId{get;set;}
        public string Name{get;set;} = string.Empty;
        public decimal Price{get;set;}
        public MenuItemType Type{get;set;}
    }
}
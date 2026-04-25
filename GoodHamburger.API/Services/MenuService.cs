namespace GoodHamburguer.API.Services
{
    //Fornecimento do cardápio da lanchonete com os objetos fixos
    public class MenuService
    {
        private readonly List<Models.MenuItem> _menuItems;

        public MenuService()
        {
            _menuItems = new List<Models.MenuItem>()
            {
                new Models.MenuItem()
                {
                    Id=1,
                    Name = "X Burguer",
                    Price = 5.00m,
                    Type = Models.MenuItemType.Sandwich
                },
                new Models.MenuItem()
                {
                    Id=2,
                    Name = "X Egg",
                    Price = 4.50m,
                    Type = Models.MenuItemType.Sandwich
                },
                new Models.MenuItem()
                {
                    Id=3,
                    Name = "X Bacon",
                    Price = 7.00m,
                    Type = Models.MenuItemType.Sandwich
                },
                new Models.MenuItem()
                {
                    Id=4,
                    Name = "Batata frita",
                    Price = 2.00m,
                    Type = Models.MenuItemType.Side
                },
                new Models.MenuItem()
                {
                    Id=5,
                    Name = "Refrigerante",
                    Price = 2.50m,
                    Type = Models.MenuItemType.Side
                },
            };
        }

        public List<Models.MenuItem> GetAllItems()
        {
            return _menuItems;
        }

        //Busca de item do cardápio pelo ID
        public Models.MenuItem? GetItemById(int id)
        {
            Models.MenuItem? foundItem=null;

            foreach (var item in _menuItems)
            {
                if (item.Id == id)
                {
                    foundItem = item;
                }
            }
            return foundItem;
        }
    }
}
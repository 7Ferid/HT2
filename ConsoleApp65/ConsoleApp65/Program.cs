using System.Runtime.CompilerServices;
using System.Security.Cryptography;

namespace ConsoleApp65
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Category x = new Category(1, "isti yemekler ", "esas yemekler");
            Category y = new Category(2, "Desertler", "Sirin ");
            Dish d1 = new Dish(1, "Dolma", 8.4, x);
            Dish d2 = new Dish(2, "Kabab", 7.8, x);
            Dish d3 = new Dish(3, "paxlava ", 6.2, y);
            Dish[] alldishes = { d1, d2, d3 };
            Restaurant z = new Restaurant("Baki", "xetai kucesi");
            z.AddDishToMenu(d1);
            z.AddDishToMenu(d2);
            z.AddDishToMenu(d3);
            Console.WriteLine("desetler kateqoriyasina aid yemekler ");
            Dish[] desserts = Dish.FindDishesByCategory(alldishes, y);
            foreach (var dish in desserts)
            {


                Console.WriteLine(dish.Name);
            }
            //birdene sifaris 
            Dish[] orderDishes = { d1, d3 };
            Order order1 = new Order(1, orderDishes);
            z.PlaceOrder(order1);

            // id nern sifaris tapmaq ucun 
            var foundOrder = z.GetOrderById(1);
            if (foundOrder != null)
            {
                Console.WriteLine($"Tapilan sifaris id:{foundOrder.Id},Mebleg{foundOrder.TotalAmount}");

            }
        }
        public class Category
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public Dish[] Dishes { get; set; }

            public Category(int id, string name, string description)
            {
                if (id <= 0) throw new ArgumentOutOfRangeException("id duzgun deyil");

                Id = id;
                Name = name;
                Description = description;
                Dishes = new Dish[0];
            }

        }
        public class Dish
        {

            public int Id { get; set; }
            public string Name { get; set; }
            public double Price { get; set; }
            public Category Category { get; set; }
            public Dish(int id, string name, double price, Category category)
            {


                if (id <= 0) throw new ArgumentOutOfRangeException("id duzgun deyil");
                if (price <= 0) throw new ArgumentOutOfRangeException("qiymet 0 ve ya menfi ola bilmez ");
                if (category == null) throw new ArgumentNullException("Kateqoriya tetin edilmemisdi");
                Id = id;
                Name = name;
                Price = price; Category = category;
            }
            public static Dish[] FindDishesByCategory(Dish[] alldishes, Category category)
            {
                int count = 0;
                foreach (var dish in alldishes)
                {
                    if (dish.Category.Id == category.Id) count++;

                }
                Dish[] result = new Dish[count];
                int index = 0;
                foreach (var dish in alldishes)
                {
                    if (dish.Category.Id == category.Id) { result[index++] = dish; index++; }
                }
                return result;

            }



        }
        public class Order
        {
            public int Id { get; set; }
            public Dish[] Dishes { get; set; }
            public double TotalAmount { get; set; }
            public Order(int id, Dish[] dishes)
            {
                if (id <= 0) throw new ArgumentException("orderin id si duzgun deyil ");
                if (dishes == null || dishes.Length == 0) throw new ArgumentException("Sifarisde hec bir yemek yoxdur");
                Id = id;
                Dishes = dishes;
                double sum = 0;
                foreach (var dish in dishes) sum += dish.Price;


                TotalAmount = sum;


            }
        }
        public class Restaurant
        {

            public string Name { get; set; }
            public string Address { get; set; }
            public Dish[] Menu { get; set; }
            public Order[] Orders { get; set; }
            public Restaurant(string name, string adress)
            {
                Name = name;
                Address = adress;
                Menu = [];
                Orders = [];

            }
            public void AddDishToMenu(Dish dish)
            {
                Dish[] newMenu = new Dish[Menu.Length + 1];
                for (int i = 0; i < Menu.Length; i++)
                {
                    newMenu[i] = Menu[i];
                }

                newMenu[newMenu.Length - 1] = dish;
                Menu = newMenu;
                Console.WriteLine($"{dish.Name}menyuya elave olundu");
            }
            public void PlaceOrder(Order order)
            {
                Order[] newOrders = new Order[Orders.Length + 1];
                for (int j = 0; j < Orders.Length; j++)
                {
                    newOrders[j] = Orders[j];
                }
                newOrders[newOrders.Length - 1] = order;
                Orders = newOrders;
                Console.WriteLine($"Yeni sifaris elave olundu Order ID{order.Id}mebleg:{order.TotalAmount}");
            }
            public Order GetOrderById(int id)
            {
                foreach (var order in Orders)
                {
                    if (order.Id == id)
                    {
                        return order;
                    }
                }
                return null;
            }


        }
    }
}







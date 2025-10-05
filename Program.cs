using Restaraunt;
using System;

namespace RestaurantApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Chef chef = new Chef("Іван", 100);

            Restaurant restaurant = new Restaurant(chef);

            restaurant.Menu.AddItem(new MenuItem("Борщ", 50));
            restaurant.Menu.AddItem(new MenuItem("Салат", 30));
            restaurant.Menu.AddItem(new MenuItem("Котлета", 70));

            Client client1 = new Client("Олег");
            Order order1 = client1.CreateOrder();
            order1.AddItem(restaurant.Menu.GetItemByName("Борщ"));
            order1.AddItem(restaurant.Menu.GetItemByName("Котлета"));

            Client client2 = new Client("Марія");
            Order order2 = client2.CreateOrder();
            order2.AddItem(restaurant.Menu.GetItemByName("Салат"));
            order2.AddItem(restaurant.Menu.GetItemByName("Котлета"));

            restaurant.TakeOrder(order1);
            restaurant.TakeOrder(order2);

            PaymentService paymentService = new PaymentService();
            Console.WriteLine($"Виплачено зарплату кухарю: {paymentService.PayChef(chef)} грн");

            Console.WriteLine($"Загальний дохід ресторану: {restaurant.ShowRevenue()} грн");

            Console.WriteLine("Програма завершена.");
        }
    }
}
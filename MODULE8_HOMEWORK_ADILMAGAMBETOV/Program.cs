using System;

public interface IBeverage
{
    string GetDescription();
    double Cost();
}

public class Espresso : IBeverage
{
    public string GetDescription() { return "Эспрессо"; }
    public double Cost() { return 500; }
}

public class Tea : IBeverage
{
    public string GetDescription() { return "Чай"; }
    public double Cost() { return 300; }
}

public class Latte : IBeverage
{
    public string GetDescription() { return "Латте"; }
    public double Cost() { return 600; }
}

public class Mocha : IBeverage
{
    public string GetDescription() { return "Мокко"; }
    public double Cost() { return 700; }
}

public class Milk : IBeverage
{
    IBeverage beverage;
    public Milk(IBeverage beverage) { this.beverage = beverage; }

    public string GetDescription() { return beverage.GetDescription() + ", Молоко"; }
    public double Cost() { return beverage.Cost() + 100; }
}

public class Sugar : IBeverage
{
    IBeverage beverage;
    public Sugar(IBeverage beverage) { this.beverage = beverage; }

    public string GetDescription() { return beverage.GetDescription() + ", Сахар"; }
    public double Cost() { return beverage.Cost() + 50; }
}

public class WhippedCream : IBeverage
{
    IBeverage beverage;
    public WhippedCream(IBeverage beverage) { this.beverage = beverage; }

    public string GetDescription() { return beverage.GetDescription() + ", Взбитые сливки"; }
    public double Cost() { return beverage.Cost() + 150; }
}

public interface IPaymentProcessor
{
    void ProcessPayment(double amount);
}

public class PayPalPaymentProcessor : IPaymentProcessor
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine($"[PayPal] Оплата {amount} тг прошла успешно!");
    }
}

public class StripePaymentService
{
    public void MakeTransaction(double totalAmount)
    {
        Console.WriteLine($"[Stripe] Транзакция на {totalAmount} тг выполнена!");
    }
}

public class StripePaymentAdapter : IPaymentProcessor
{
    StripePaymentService stripe;
    public StripePaymentAdapter(StripePaymentService stripe) { this.stripe = stripe; }

    public void ProcessPayment(double amount)
    {
        stripe.MakeTransaction(amount);
    }
}

public class KaspiPaymentService
{
    public void Pay(double sum)
    {
        Console.WriteLine($"[Kaspi] Оплата на {sum} тг прошла успешно!");
    }
}

public class KaspiPaymentAdapter : IPaymentProcessor
{
    KaspiPaymentService kaspi;
    public KaspiPaymentAdapter(KaspiPaymentService kaspi) { this.kaspi = kaspi; }

    public void ProcessPayment(double amount)
    {
        kaspi.Pay(amount);
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine(" Декоратор: напитки\n");

        IBeverage drink = new Espresso();
        drink = new Milk(drink);
        drink = new Sugar(drink);
        drink = new WhippedCream(drink);

        Console.WriteLine("Вы заказали: " + drink.GetDescription());
        Console.WriteLine("Стоимость: " + drink.Cost() + " тг");

        Console.WriteLine("\n Адаптер: платёжные системы\n");

        IPaymentProcessor paypal = new PayPalPaymentProcessor();
        paypal.ProcessPayment(drink.Cost());

        IPaymentProcessor stripe = new StripePaymentAdapter(new StripePaymentService());
        stripe.ProcessPayment(drink.Cost());

        IPaymentProcessor kaspi = new KaspiPaymentAdapter(new KaspiPaymentService());
        kaspi.ProcessPayment(drink.Cost());

        Console.WriteLine("\nСпасибо за заказ! :)");
    }
}

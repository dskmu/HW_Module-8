public abstract class Beverage
{
    public abstract string GetDescription();
    public abstract double Cost();
}

public class Espresso : Beverage
{
    public override string GetDescription() => "Espresso";
    public override double Cost() => 500;
}

public class Tea : Beverage
{
    public override string GetDescription() => "Tea";
    public override double Cost() => 300;
}

public class Latte : Beverage
{
    public override string GetDescription() => "Latte";
    public override double Cost() => 700;
}

public class Mocha : Beverage
{
    public override string GetDescription() => "Mocha";
    public override double Cost() => 800;
}

public abstract class BeverageDecorator : Beverage
{
    protected Beverage beverage;

    public BeverageDecorator(Beverage beverage)
    {
        this.beverage = beverage;
    }

    public override string GetDescription()
    {
        return beverage.GetDescription();
    }

    public override double Cost()
    {
        return beverage.Cost();
    }
}

public class Milk : BeverageDecorator
{
    public Milk(Beverage beverage) : base(beverage) { }

    public override string GetDescription()
    {
        return beverage.GetDescription() + ", Milk";
    }

    public override double Cost()
    {
        return beverage.Cost() + 100;
    }
}

public class Sugar : BeverageDecorator
{
    public Sugar(Beverage beverage) : base(beverage) { }

    public override string GetDescription()
    {
        return beverage.GetDescription() + ", Sugar";
    }

    public override double Cost()
    {
        return beverage.Cost() + 50;
    }
}

public class WhippedCream : BeverageDecorator
{
    public WhippedCream(Beverage beverage) : base(beverage) { }

    public override string GetDescription()
    {
        return beverage.GetDescription() + ", Cream";
    }

    public override double Cost()
    {
        return beverage.Cost() + 150;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Beverage drink = new Espresso();
        drink = new Milk(drink);
        drink = new Sugar(drink);

        Console.WriteLine(drink.GetDescription());
        Console.WriteLine("Cost: " + drink.Cost());

    }
}

// ======================================
public interface IPaymentProcessor
{
    void ProcessPayment(double amount);
}

public class PayPalPaymentProcessor : IPaymentProcessor
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine($"PayPal paid: {amount}");
    }
}

public class StripePaymentService
{
    public void MakeTransaction(double totalAmount)
    {
        Console.WriteLine($"Stripe transaction: {totalAmount}");
    }
}

public class StripePaymentAdapter : IPaymentProcessor
{
    private readonly StripePaymentService _stripe;

    public StripePaymentAdapter(StripePaymentService stripe)
    {
        _stripe = stripe;
    }

    public void ProcessPayment(double amount)
    {
        _stripe.MakeTransaction(amount);
    }
}

public class KaspiPaymentService
{
    public void Pay(double sum)
    {
        Console.WriteLine($"Kaspi paid: {sum}");
    }
}

public class KaspiPaymentAdapter : IPaymentProcessor
{
    private readonly KaspiPaymentService _kaspi;

    public KaspiPaymentAdapter(KaspiPaymentService kaspi)
    {
        _kaspi = kaspi;
    }

    public void ProcessPayment(double amount)
    {
        _kaspi.Pay(amount);
    }
}

class Client
{
    static void Main(string[] args)
    {
        IPaymentProcessor paypal = new PayPalPaymentProcessor();
        paypal.ProcessPayment(1000);

        IPaymentProcessor stripe = new StripePaymentAdapter(new StripePaymentService());
        stripe.ProcessPayment(2000);

        IPaymentProcessor kaspi = new KaspiPaymentAdapter(new KaspiPaymentService());
        kaspi.ProcessPayment(3000);
    }
}
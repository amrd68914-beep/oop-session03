#nullable disable

/*
================ THEORETICAL QUESTIONS ================

Q1. Overloading, Overriding, and Binding

a) What is the difference between Method Overloading and Method Overriding?

Method Overloading:
Defining multiple methods with the same name but different parameters.
It is an example of compile-time polymorphism.

Method Overriding:
Redefining a virtual method in a derived class with the same name
and signature as the base class method.
It is an example of runtime polymorphism.

b) What is the difference between Static Binding and Dynamic Binding?

Static Binding:
The method call is resolved at compile time.

Dynamic Binding:
The method call is resolved at runtime based on the actual object type.


Q2. Sealed Classes and Methods

a) What is the purpose of the sealed keyword when applied to a class?

The sealed keyword prevents other classes from inheriting from that class.

b) What is the difference between a sealed class and a sealed method?

Sealed Class:
Prevents inheritance from the entire class.

Sealed Method:
Prevents derived classes from overriding a specific method further.

c) Can a sealed method be overridden? Why?

No, a sealed method cannot be overridden by further derived classes
because the sealed keyword prevents additional overriding.

=======================================================
*/

using System;
using System.Collections.Generic;

class DeliveryAddress
{
    public string Street { get; set; }
    public string City { get; set; }

    public DeliveryAddress(string street, string city)
    {
        Street = street;
        City = city;
    }
}

class Shipment
{
    public string TrackingNumber { get; set; }
    public string Description { get; set; }
    public double Weight { get; set; }
    public double DeliveryFee { get; set; }

    public DeliveryAddress Address { get; private set; }

    public Shipment(string trackingNumber, string description,
        double weight, double deliveryFee,
        string street, string city)
    {
        TrackingNumber = trackingNumber;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;

        Address = new DeliveryAddress(street, city);
    }

    public virtual double EstimatedCost
    {
        get
        {
            return DeliveryFee + (Weight * 5);
        }
    }

    public virtual void PrintShipment()
    {
        Console.WriteLine("Tracking Code     : " + TrackingNumber);
        Console.WriteLine("Description       : " + Description);
        Console.WriteLine("Weight            : " + Weight + " KG");
        Console.WriteLine("Delivery Fee      : " + DeliveryFee + " EGP");
        Console.WriteLine("Estimated Cost    : " + EstimatedCost + " EGP");
    }

    public void UpdateWeight(double newWeight)
    {
        Weight = newWeight;
    }

    public void UpdateWeight(double newWeight, double extraPackingWeight)
    {
        Weight = newWeight + extraPackingWeight;
    }
}

class StandardShipment : Shipment
{
    public StandardShipment(string trackingNumber, string description,
        double weight, double deliveryFee,
        string street, string city)
        : base(trackingNumber, description, weight,
              deliveryFee, street, city)
    {
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\nStandard Shipment\n");
        base.PrintShipment();
    }
}

class ExpressShipment : Shipment
{
    public double ExtraFee { get; set; }

    public ExpressShipment(string trackingNumber, string description,
        double weight, double deliveryFee, double extraFee,
        string street, string city)
        : base(trackingNumber, description, weight,
              deliveryFee, street, city)
    {
        ExtraFee = extraFee;
    }

    public override double EstimatedCost
    {
        get
        {
            return DeliveryFee + (Weight * 5) + ExtraFee;
        }
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\nExpress Shipment\n");

        Console.WriteLine("Tracking Code     : " + TrackingNumber);
        Console.WriteLine("Description       : " + Description);
        Console.WriteLine("Weight            : " + Weight + " KG");
        Console.WriteLine("Delivery Fee      : " + DeliveryFee + " EGP");
        Console.WriteLine("Extra Fee         : " + ExtraFee + " EGP");
        Console.WriteLine("Estimated Cost    : " + EstimatedCost + " EGP");
    }
}

class InternationalShipment : Shipment
{
    public string DestinationCountry { get; set; }
    public double CustomsFee { get; set; }

    public InternationalShipment(string trackingNumber,
        string description, double weight, double deliveryFee,
        string destinationCountry, double customsFee,
        string street, string city)
        : base(trackingNumber, description, weight,
              deliveryFee, street, city)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    public override double EstimatedCost
    {
        get
        {
            return DeliveryFee + (Weight * 5) + CustomsFee;
        }
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\nInternational Shipment\n");

        Console.WriteLine("Tracking Code      : " + TrackingNumber);
        Console.WriteLine("Description        : " + Description);
        Console.WriteLine("Weight             : " + Weight + " KG");
        Console.WriteLine("Delivery Fee       : " + DeliveryFee + " EGP");
        Console.WriteLine("Destination Country: " + DestinationCountry);
        Console.WriteLine("Customs Fee        : " + CustomsFee + " EGP");
        Console.WriteLine("Estimated Cost     : " + EstimatedCost + " EGP");
    }

    public virtual void GenerateCustomsReport()
    {
        Console.WriteLine("\nCustoms Report");
        Console.WriteLine("Tracking Code: " + TrackingNumber);
        Console.WriteLine("Country: " + DestinationCountry);
        Console.WriteLine("Customs Fee: " + CustomsFee);
    }
}

class PriorityInternationalShipment : InternationalShipment
{
    public PriorityInternationalShipment(string trackingNumber,
        string description, double weight, double deliveryFee,
        string destinationCountry, double customsFee,
        string street, string city)
        : base(trackingNumber, description, weight,
              deliveryFee, destinationCountry, customsFee,
              street, city)
    {
    }

    public sealed override void GenerateCustomsReport()
    {
        Console.WriteLine("\nPriority Customs Report");
        Console.WriteLine("Tracking Code: " + TrackingNumber);
        Console.WriteLine("Country: " + DestinationCountry);
        Console.WriteLine("Priority Customs Fee: " + CustomsFee);
    }
}

sealed class CompletedShipment : Shipment
{
    public CompletedShipment(string trackingNumber,
        string description, double weight, double deliveryFee,
        string street, string city)
        : base(trackingNumber, description, weight,
              deliveryFee, street, city)
    {
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\nCompleted Shipment");
        base.PrintShipment();
        Console.WriteLine("Status: Completed");
    }
}

class Driver
{
    public int DriverId { get; set; }
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }

    public Driver(int driverId, string fullName, string phoneNumber)
    {
        DriverId = driverId;
        FullName = fullName;
        PhoneNumber = phoneNumber;
    }
}

class DeliveryCenter
{
    private Shipment[] shipments;
    private int count;

    private Dictionary<string, Shipment> trackingIndex;
    private Dictionary<string, Shipment> descriptionIndex;

    public Driver Driver { get; set; }

    public DeliveryCenter()
    {
        shipments = new Shipment[100];
        count = 0;

        trackingIndex = new Dictionary<string, Shipment>();
        descriptionIndex = new Dictionary<string, Shipment>();
    }

    public void AddShipment(Shipment shipment)
    {
        if (count < shipments.Length)
        {
            shipments[count] = shipment;

            trackingIndex[shipment.TrackingNumber] = shipment;
            descriptionIndex[shipment.Description] = shipment;

            count++;
        }
    }

    public void RemoveShipment(string trackingNumber)
    {
        if (trackingIndex.ContainsKey(trackingNumber))
        {
            Shipment shipment = trackingIndex[trackingNumber];

            for (int i = 0; i < count; i++)
            {
                if (shipments[i] == shipment)
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }

                    count--;
                    break;
                }
            }

            trackingIndex.Remove(trackingNumber);
            descriptionIndex.Remove(shipment.Description);
        }
    }

    public void PrintAllShipments()
    {
        for (int i = 0; i < count; i++)
        {
            shipments[i].PrintShipment();

            Console.WriteLine("----------------------------------------");
        }
    }

    public Shipment FindByTrackingNumber(string trackingNumber)
    {
        if (trackingIndex.ContainsKey(trackingNumber))
        {
            return trackingIndex[trackingNumber];
        }

        return null;
    }

    public Shipment FindByDescription(string description)
    {
        if (descriptionIndex.ContainsKey(description))
        {
            return descriptionIndex[description];
        }

        return null;
    }
}

static class DeliveryHelper
{
    public static void PrintShipmentDetails(Shipment shipment)
    {
        shipment.PrintShipment();
    }
}

class Program
{
    static void Main(string[] args)
    {
        Driver driver = new Driver(
            1, "Ahmed Mohamed", "01012345678");

        DeliveryCenter center = new DeliveryCenter();

        center.Driver = driver;

        StandardShipment standard = new StandardShipment(
            "SH001", "Laptop", 3, 80,
            "Street 1", "Cairo");

        ExpressShipment express = new ExpressShipment(
            "SH002", "Mobile Phone", 2, 60, 30,
            "Street 2", "Cairo");

        InternationalShipment international =
            new InternationalShipment(
                "SH003", "Television", 8, 120,
                "Germany", 100,
                "Street 3", "Germany");

        PriorityInternationalShipment priority =
            new PriorityInternationalShipment(
                "SH004", "Documents", 4, 100,
                "France", 50,
                "Street 4", "Cairo");

        CompletedShipment completed = new CompletedShipment(
            "SH005", "Furniture", 10, 70,
            "Street 5", "Giza");

        center.AddShipment(standard);
        center.AddShipment(express);
        center.AddShipment(international);
        center.AddShipment(priority);
        center.AddShipment(completed);

        Console.WriteLine("========================================");
        Console.WriteLine("Delivery Center");
        Console.WriteLine("========================================");

        Console.WriteLine("\nDriver : " + center.Driver.FullName);

        Console.WriteLine("\n----------------------------------------");

        center.PrintAllShipments();

        Console.WriteLine("========================================");

        Console.WriteLine("\nPrinting Using DeliveryHelper...\n");

        DeliveryHelper.PrintShipmentDetails(standard);
        Console.WriteLine("Standard Shipment Printed Successfully.\n");

        DeliveryHelper.PrintShipmentDetails(express);
        Console.WriteLine("Express Shipment Printed Successfully.\n");

        DeliveryHelper.PrintShipmentDetails(international);
        Console.WriteLine("International Shipment Printed Successfully.\n");

        Console.WriteLine("========================================");

        Console.WriteLine("\nUpdating Weight...\n");

        Console.WriteLine("Original Weight : " + standard.Weight + " KG");

        standard.UpdateWeight(5);

        Console.WriteLine("\nUpdated Weight : " + standard.Weight + " KG");

        standard.UpdateWeight(5, 0.5);

        Console.WriteLine("\nUpdated Weight After Packing : "
            + standard.Weight + " KG");

        Console.WriteLine("\n========================================");

        Console.WriteLine("\nPrinting Using Shipment[]...\n");

        Shipment[] mixedShipments =
        {
            standard,
            express,
            international
        };

        foreach (Shipment s in mixedShipments)
        {
            if (s is StandardShipment)
                Console.WriteLine("Standard Shipment...");

            else if (s is ExpressShipment)
                Console.WriteLine("Express Shipment...");

            else if (s is InternationalShipment)
                Console.WriteLine("International Shipment...");
        }

        Console.WriteLine("\n========================================");

        Console.WriteLine("\nCustoms Report Demonstration:");

        priority.GenerateCustomsReport();

        Console.WriteLine("\n========================================");

        Console.WriteLine("\nSealed Class Demonstration:");

        Console.WriteLine(typeof(CompletedShipment).IsSealed);

        Console.WriteLine("\nSealed Method Demonstration:");

        Console.WriteLine(
            typeof(PriorityInternationalShipment)
            .GetMethod("GenerateCustomsReport").IsFinal);

        Console.WriteLine("\n========================================");

        Console.ReadLine();
    }
}
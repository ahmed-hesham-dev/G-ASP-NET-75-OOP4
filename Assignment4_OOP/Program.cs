using System;

namespace Assignment4_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Theoretical Questions1
            // Q1 - Abstraction 
            // 
            // a) Abstraction is an OOP concept that hides unnecessary implementation 
            // details and shows only the essential features of an object to the user. 
            // 
            // b) Abstraction is one of the four pillars of OOP because it reduces 
            // complexity and allows the programmer to focus on what an object does 
            // instead of how it works internally. 
            #endregion

            #region Theoretical Questions2
            // Q2 - Abstract Classes vs. Interfaces 
            // 
            // a) An Abstract Class is a class that cannot be instantiated directly. 
            // It can contain abstract methods, implemented methods, fields, properties, 
            // and constructors. 
            // 
            // An Interface defines a contract that a class must follow. A class that 
            // implements an interface must provide implementations for its required 
            // members. Interfaces are mainly used to define common behavior between 
            // different and unrelated classes. 
            // 
            // b) We choose an Interface when we want different classes to share the 
            // same behavior or contract without requiring them to have a common base 
            // class. It is also useful when a class needs to implement multiple 
            // behaviors. 
            // 
            // c) A class cannot inherit from multiple abstract classes because C# 
            // supports single class inheritance. 
            // 
            // However, a class can implement multiple interfaces because C# allows 
            // multiple interface implementation. 
            #endregion


            #region Main Checklist

            // a. Create one StandardShipment
            StandardShipment standard = new StandardShipment(
                "SH001",
                "Laptop",
                5,
                50,
                new DeliveryAddress("Egypt", "Cairo", 123)
            );

            // b. Create one ExpressShipment
            ExpressShipment express = new ExpressShipment(
                "SH002",
                "Express Package",
                4,
                50,
                30,
                new DeliveryAddress("Egypt", "Cairo", 456)
            );

            // c. Create one InternationalShipment
            InternationalShipment international = new InternationalShipment(
                "SH003",
                "International Package",
                10,
                50,
                new DeliveryAddress("Germany", "Berlin", 789)
            );


            // Create DeliveryCenter
            DeliveryCenter center = new DeliveryCenter("Delivery Center");


            // d. Add all shipments to the DeliveryCenter
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);


            // e. Print all shipment details
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");

            standard.PrintShipment();

            Console.WriteLine("------------------------------------------");

            express.PrintShipment();

            Console.WriteLine("------------------------------------------");

            international.PrintShipment();


            // f. Print the tracking status of every shipment
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Tracking Status");
            Console.WriteLine("==========================================");

            center.PrintTrackingStatuses();


            // g. Print the insurance cost of every shipment
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Insurance");
            Console.WriteLine("==========================================");

            DeliveryReport report = new DeliveryReport();

            report.PrintInsurance(standard);
            report.PrintInsurance(express);
            report.PrintInsurance(international);


            // h. Store shipment objects in ITrackable[] array
            //    and print their tracking statuses
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("ITrackable Interface Polymorphism");
            Console.WriteLine("==========================================");

            ITrackable[] trackableShipments =
            {
                standard,
                express,
                international
            };

            foreach (ITrackable shipment in trackableShipments)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
            }


            // i. Store shipment objects in IInsurable[] array
            //    and print their insurance values
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("IInsurable Interface Polymorphism");
            Console.WriteLine("==========================================");

            IInsurable[] insurableShipments =
            {
                standard,
                express,
                international
            };

            foreach (IInsurable shipment in insurableShipments)
            {
                Console.WriteLine(
                    $"Insurance Cost: {shipment.CalculateInsurance():F2} EGP"
                );
            }


            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
            Console.WriteLine("==========================================");

            #endregion


            Console.WriteLine();
            Console.ReadKey();
        }
    }
}
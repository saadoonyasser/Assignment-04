using System;

namespace Trying
{
    internal class Program
    {
        static void Main()
        {

            #region Part 1 Theoretical Questions
            // Q1 

            // a
            // Abstraction hiding unnecessary implementation details and showing only the important features

            // b
            //because it reduces complexity also hide unnecessary details and makes code easier to understand


            // Q2

            //a 
            //abstract class can contain fields, constructors, properties, concrete methods, and abstract methods. A class can inherit from only one abstract class.
            // interface defines a contract that a class must follow. A class can implement multiple interfaces.

            // b
            // choose interface when u have different classes need to apply or define same contract or behavior.


            // c
            // No 
            // Yes 
            #endregion



            #region Part 2 practical checklist in Main
            // a. 
            DeliveryAddress standardAddress = new DeliveryAddress("Cairo", "Nasr City", 10);

            StandardShipment standardShipment = new StandardShipment("SH001", "Laptop", 5, 70, standardAddress);


            // b. 
            DeliveryAddress expressAddress = new DeliveryAddress("Giza", "Dokki", 20);

            ExpressShipment expressShipment = new ExpressShipment("SH002", "Documents", 4, 50, expressAddress, 30);


            // c. 
            DeliveryAddress internationalAddress = new DeliveryAddress("Berlin", "Alexanderplatz", 30);

            InternationalShipment internationalShipment = new InternationalShipment("SH003", "Electronics", 6, 50, internationalAddress, "Germany", 180);


            // d. 
            DeliveryCenter center = new DeliveryCenter
            {
                CenterName = "Delivery Center"
            };

            center.AddShipment(standardShipment);
            center.AddShipment(expressShipment);
            center.AddShipment(internationalShipment);


            Console.WriteLine("==========================================");
            Console.WriteLine(center.CenterName);
            Console.WriteLine("==========================================");
            Console.WriteLine();


            // e. 
            center.PrintAllShipments();


            // f.
            // h.

            ITrackable[] trackableShipments =
            {
                standardShipment,
                expressShipment,
                internationalShipment
            };

            Console.WriteLine("==========================================");
            Console.WriteLine("Tracking Status");
            Console.WriteLine("==========================================");

            foreach (ITrackable shipment in trackableShipments)
            {
                DeliveryReport.PrintShipment(shipment);
            }

            Console.WriteLine();


            // g. 
            // i. 

            IInsurable[] insurableShipments =
            {
                standardShipment,
                expressShipment,
                internationalShipment
            };

            Console.WriteLine("==========================================");
            Console.WriteLine("Insurance");
            Console.WriteLine("==========================================");

            foreach (IInsurable shipment in insurableShipments)
            {
                DeliveryReport.PrintInsurance(shipment);
            }

            Console.WriteLine();


            Console.WriteLine("==========================================");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully."); 
            #endregion
        }
    }
}
using System;
using System.Collections.Generic;
using System.Text;

namespace OOPSessionThreeAssignment.Part_2_Practical
{
    internal class Program
    {
        public static void Main(string[] args)
        {

            DeliveryCenter deliveryCenter = new DeliveryCenter();
            StandardShipment standardShipment = new StandardShipment();
            ExpressShipment expressShipment = new ExpressShipment();
            InternationalShipment internationalShipment = new InternationalShipment();
            Shipment shipment = new Shipment();
            Driver driver = new Driver();
            deliveryCenter.Driver = driver;

            string trackingCode, description, destinationCountry;
            decimal weight, deliveryFee, extraFee, customsFee;

            string[] shipmentTypes = ["Standard Shipment", "Express Shipment", "InternationalShipment"];

            for (int index = 0; index < shipmentTypes.Length; index++)
            {
                Console.WriteLine(shipmentTypes[index]);

                DeliveryAddress destination = new DeliveryAddress();

                Console.Write("Tracking Code: ");
                trackingCode = Console.ReadLine();

                Console.Write("Description: ");
                description = Console.ReadLine();

                Console.Write("Weight: ");
                weight = decimal.Parse(Console.ReadLine());

                Console.Write("Delivery Fee: ");
                deliveryFee = decimal.Parse(Console.ReadLine());

                Console.Write("City: ");
                destination.City = Console.ReadLine();

                Console.Write("Street: ");
                destination.Street = Console.ReadLine();

                Console.Write("Building Number: ");
                destination.BuildingNumber = int.Parse(Console.ReadLine());

                if (index == 0)
                {
                    standardShipment = new StandardShipment(trackingCode, description, weight, deliveryFee, destination);

                    if (deliveryCenter.AddShipment(standardShipment))
                    {
                        Console.WriteLine("\nShipment added successfuly\n");
                    }
                }
                else if (index == 1)
                {
                    Console.Write("Extra Fee: ");
                    extraFee = decimal.Parse(Console.ReadLine());

                    expressShipment = new ExpressShipment(trackingCode, description, weight, deliveryFee, extraFee, destination);

                    if (deliveryCenter.AddShipment(expressShipment))
                    {
                        Console.WriteLine("\nShipment added successfuly\n");
                    }
                }
                else
                {
                    Console.Write("Destination Country: ");
                    destinationCountry = Console.ReadLine();

                    Console.Write("Customs Fee: ");
                    customsFee = decimal.Parse(Console.ReadLine());

                    internationalShipment = new InternationalShipment(trackingCode, description, weight, deliveryFee, destinationCountry, destination,  customsFee);

                    if (deliveryCenter.AddShipment(internationalShipment))
                    {
                        Console.WriteLine("\nShipment added successfuly\n");
                    }
                }


            }


            Console.WriteLine("\n\n==== Standard Shipment =======\n");
            DeliveryHelper.PrintShipmentDetails(standardShipment);

            Console.WriteLine("\n\n==== Express Shipment ========\n");
            DeliveryHelper.PrintShipmentDetails(expressShipment);

            Console.WriteLine("\n\n==== International Shipment ==\n");
            DeliveryHelper.PrintShipmentDetails(internationalShipment);


            standardShipment.UpdateWeight(5m);
            Console.WriteLine($"Updated Weight : {standardShipment.Weight} KG\n");

            standardShipment.UpdateWeight(5m, 0.5m);
            Console.WriteLine($"Updated Weight After Packing : {standardShipment.Weight} KG\n");


            Console.Write("\n\nEnter a tracking code to search: ");
            trackingCode = Console.ReadLine();

            shipment = deliveryCenter[trackingCode];

            if (shipment != null)
            {
                Console.WriteLine("\nShipment found: ");
                shipment.PrintShipment();

            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }


            Console.Write("\n\nEnter shipment deletion tracking code: ");
            trackingCode = Console.ReadLine();

            deliveryCenter.RemoveShipment(trackingCode);


            Console.WriteLine("\n==== The Remaining Shipments ==");

            for (int index = 0; index < shipmentTypes.Length; index++)
            {
                shipment = deliveryCenter[index];

                if (shipment != null)
                {
                    Console.WriteLine();
                    shipment.PrintShipment();
                }
            }

        }
    }
}

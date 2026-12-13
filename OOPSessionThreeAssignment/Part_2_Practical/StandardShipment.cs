using System;
using System.Collections.Generic;
using System.Text;

namespace OOPSessionThreeAssignment.Part_2_Practical
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment() { }
        public StandardShipment(string trackingCode, string description, decimal weight, 
                                decimal deliveryFee, DeliveryAddress destination)

            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"The tracking code is: {TrackingCode}");
            Console.WriteLine($"The description is: {Description}");
            Console.WriteLine($"The Weight is: {Weight} KG");
            Console.WriteLine($"The delivery fee is: {DeliveryFee} EGP");
            Console.WriteLine($"The destination is: {Destination.GetFullAddress()}");
            Console.WriteLine($"The estimated cost is: {EstimatedCost} EGP");

        }
    }
}

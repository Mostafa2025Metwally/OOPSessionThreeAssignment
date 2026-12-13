using System;
using System.Collections.Generic;
using System.Text;

namespace OOPSessionThreeAssignment.Part_2_Practical
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, 
                                                string description, 
                                                decimal weight,
                                                decimal deliveryFee, 
                                                string destinationCountry,
                                                DeliveryAddress destination, decimal customsFee)

        : base(trackingCode, description, weight, deliveryFee, destinationCountry, destination, customsFee)

        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"[PRIORITY] Fast-track customs report for {TrackingCode} -> {DestinationCountry}");
        }
    
    }
}

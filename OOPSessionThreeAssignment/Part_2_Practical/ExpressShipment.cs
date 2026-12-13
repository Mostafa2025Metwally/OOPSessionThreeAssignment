using System;
using System.Collections.Generic;
using System.Text;

namespace OOPSessionThreeAssignment.Part_2_Practical
{
    internal class ExpressShipment : Shipment
    {
        public ExpressShipment() { }

        public ExpressShipment(string trackingCode, 
                                string description, 
                                decimal weight, 
                                decimal deliveryFee, 
                                decimal extraFee,
                                DeliveryAddress destination)

            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;            
        }

        private  decimal _extraFee;
        public decimal ExtraFee 
        { 
            get
            {
                return _extraFee;
            }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Extra Fee must be greater than 0");
                _extraFee = value;
            }
        }
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + Weight * 5 + _extraFee;
            }
        }


        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery fee: {DeliveryFee}");
            Console.WriteLine($"Extra fee: {ExtraFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated cost: {EstimatedCost}");

        }
    }
}

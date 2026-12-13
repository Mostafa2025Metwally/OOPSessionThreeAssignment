using System;
using System.Collections.Generic;
using System.Text;

namespace OOPSessionThreeAssignment.Part_2_Practical
{
    internal class InternationalShipment : Shipment
    {
        public InternationalShipment() { }

        public InternationalShipment(string trackingCode, 
                                        string description, 
                                        decimal weight,
                                        decimal deliveryFee, 
                                        string destinationCountry,
                                        DeliveryAddress destination,
                                        decimal customsFee)

            : base(trackingCode, description, weight, deliveryFee, destination) 
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        private string _destinationCountry;
        private decimal _customsFee;
        public string DestinationCountry
        {
            get
            {
                return _destinationCountry;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Invalid Country");
                _destinationCountry = value;
            }
        }
        public decimal CustomsFee
        {
            get
            {
                return _customsFee;
            }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Customs Fee must be greater than or equal to 0");
                _customsFee = value;
            }
        }
        public override decimal EstimatedCost
        {
            get
            {
                return base.EstimatedCost + _customsFee;
            }
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs report for {TrackingCode} -> {DestinationCountry}, customs fee: {CustomsFee} EGP");
        }


        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery fee: {DeliveryFee} EGP");
            Console.WriteLine($"Customs fee: {CustomsFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Destination: {DestinationCountry} EGP");
            Console.WriteLine($"Estimated cost: {EstimatedCost} EGP");

        }
    }
}

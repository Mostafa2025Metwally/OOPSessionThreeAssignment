using System;
using System.Collections.Generic;
using System.Text;

namespace OOPSessionThreeAssignment.Part_2_Practical
{
    internal class Shipment
    {
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;
        private decimal _extraPackingWeight;

        public string TrackingCode 
        { 
            get
            {
                return _trackingCode;
            }
        }

        public string Description
        {
            get
            {
                return _description;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Invalid String.");
                _description = value;
            }
        }

        public decimal Weight 
        { 
            get
            {
                return _weight;
            }
            set
            {
                if (value <= 0)
                    throw new ArgumentException(" Weight must be greater than 0.");
                _weight = value;
            }
        }

        public decimal DeliveryFee 
        {
            get
            {
                return _deliveryFee;
            }
            set
            {
                if (value <= 0)
                    throw new ArgumentException(" Delivery Fee must be greater than 0.");
                _deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        public virtual decimal EstimatedCost
        {
            get
            {
                return _deliveryFee + _weight * 5;
            }
        }


        public Shipment() { }

        public Shipment (string trackingCode)
        {
            _trackingCode = trackingCode;
            _description = "Unknown";
            _weight = 0;
            _deliveryFee = 50;
            Destination = new DeliveryAddress("Cairo", "Tahrir Street", 15);
        }


        public Shipment (string trackingCode, string description, 
            decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Invalid String");
            _trackingCode = trackingCode;

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Invalid String.");
            _description = description;

            if (weight <= 0)
                throw new ArgumentException(" Weight must be greater than 0.");
            _weight = weight;

            if (deliveryFee <= 0)
                throw new ArgumentException(" Delivery Fee must be greater than 0.");
            _deliveryFee = deliveryFee;
            Destination = destination;
        }


        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee <= 0)
                throw new ArgumentException("The New Fee must be greater than 0");
            _deliveryFee = newFee;
        }


        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight <= 0)
                throw new ArgumentException("The weight must be greater than 0");
            _weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (newWeight <= 0)
                throw new ArgumentException("The weight must be greater than 0");
            if (extraPackingWeight < 0)
                throw new ArgumentException("Extra packing weight cannot be negative");
            _extraPackingWeight = extraPackingWeight;
            _weight = newWeight + _extraPackingWeight;
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"The tracking code is: {_trackingCode}");
            Console.WriteLine($"The description is: {_description}");
            Console.WriteLine($"The Weight is: {_weight}");
            Console.WriteLine($"The delivery fee is: {_deliveryFee}");
            Console.WriteLine($"The destination is: {Destination.GetFullAddress()}");
            Console.WriteLine($"The estimated cost is: {EstimatedCost}");

        }
    }
}

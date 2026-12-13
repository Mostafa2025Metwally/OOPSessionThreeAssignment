using System;
using System.Collections.Generic;
using System.Text;

namespace OOPSessionThreeAssignment.Part_2_Practical
{
    internal struct DeliveryAddress
    {
        private string _city;
        private string _street;
        private int _buildingNumber;

        public string City 
        { 
            get
            {
                return _city;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Invalid City name.");
                _city = value;
            }
        }

        public string Street 
        { 
            get
            {
                return _street;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Invalid Street name.");
                _street = value;
            }
        }

        public int BuildingNumber
        {
            get
            {
                return _buildingNumber;
            }
            set
            {
                if (value <= 0)
                    throw new ArgumentException(" BuildingNumber cannot be 0.");
                _buildingNumber = value;
            }
        }


        public DeliveryAddress() { }


        public DeliveryAddress (string city, string street, int buildingNumber)
        {
            if (string.IsNullOrWhiteSpace(city))
                throw new ArgumentException("Invalid City name.");
            _city = city;

            if (string.IsNullOrWhiteSpace(street))
                throw new ArgumentException("Invalid street name.");
            _street = street;

            if (buildingNumber <= 0)
                throw new ArgumentException(" BuildingNumber cannot be 0.");
            _buildingNumber = buildingNumber;

        }


        public string GetFullAddress()
        {
            return $"{_buildingNumber} {_street}, {_city}";
        }
    }
}

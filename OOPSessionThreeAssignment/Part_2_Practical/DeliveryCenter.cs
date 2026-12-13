using System;
using System.Collections.Generic;
using System.Text;

namespace OOPSessionThreeAssignment.Part_2_Practical
{
    internal class DeliveryCenter
    {
        private const int length = 20;
        private Shipment[] _shipments = new Shipment[length];

        public string CenterName { get; set; }

        public Driver Driver { get; set; }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < length)
                    return _shipments[index];
                return default;
            }
            set
            {
                if (index < 0 || index >= length)
                    throw new IndexOutOfRangeException();
                _shipments[index] = value;
            }
        }


        public Shipment this[string trackingCode]
        { 
            get
            {
                for (int index = 0; index < length; index++)
                    if (_shipments[index] != null && _shipments[index].TrackingCode == trackingCode)
                        return _shipments[index];
                return default;
            }
        }


        public bool AddShipment(Shipment shipment)
        {
            for (int index = 0; index < length; index++)
            {
                if (_shipments[index] == null)
                {
                    _shipments[index] = shipment;
                    return true;
                }
            }
            return false;  
        }


        public bool RemoveShipment(string trackingCode)
        {
            for (int index = 0; index < length; index++)
            {
                if (_shipments[index] != null && _shipments[index].TrackingCode == trackingCode)
                {
                    _shipments[index] = null;
                    return true;
                }
            }
            return false;
        }
        

        public void PrintAllShipments()
        {
            for (int index = 0; index < length; index++)
            {
                if (_shipments[index] != null)
                {
                    _shipments[index].PrintShipment();
                }
            }
        }
    }
}

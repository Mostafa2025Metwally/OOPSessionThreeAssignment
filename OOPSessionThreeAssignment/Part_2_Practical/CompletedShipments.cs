using System;
using System.Collections.Generic;
using System.Text;

namespace OOPSessionThreeAssignment.Part_2_Practical
{
    internal sealed class CompletedShipments : Shipment
    {
        public CompletedShipments(string trackingCode, 
                                    string description, 
                                    decimal weight,
                                    decimal deliveryFee, 
                                    DeliveryAddress destination)

            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
    }
}

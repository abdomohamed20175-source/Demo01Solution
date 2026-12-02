using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment()
        {
        }
        public StandardShipment(string trackingCode, string description, int weight, int deliveryFee) :
            base(trackingCode, description, weight, deliveryFee)
        {
        }

    }
}

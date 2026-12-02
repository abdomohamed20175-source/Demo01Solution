using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    internal struct DeliveryCenter
    {
        private Shipment[] shipments = new Shipment[20];
        public string CenterName;

        public DeliveryCenter()
        {
            shipments = new Shipment[20];
        }


        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                {
                    return shipments[index];
                }

                return default;
            }

            set
            {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }
            }
        }


        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }

                return default;
            }
        }


        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (string.IsNullOrEmpty(shipments[i].TrackingCode))
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    return true;
                }
            }
            return false;



        }
        public void PrintAllShipments()
        {
            for (int i = 0; i < 3; i++)
            {
                if (string.IsNullOrWhiteSpace(shipments[i].TrackingCode))
                {
                    Console.WriteLine($"trackingCode :{shipments[i].TrackingCode}    destination: {shipments[i].Destination}   weight: {shipments[i].Weight}   Delvry fee{shipments[i].DeliveryFee}" +
                        $" Estimated Cost: {shipments[i].EstimatedCost}"  
                        );
                }
            }
        }
    }
}


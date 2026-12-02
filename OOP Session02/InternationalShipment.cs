using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    internal class InternationalShipment : Shipment
    {
        public InternationalShipment()
        {
        }
        public InternationalShipment(string trackingCode, string description, int weight, int deliveryFee, string destinationCountry, int customsFee) :
            base(trackingCode, description, weight, deliveryFee)
        {
            this.destinationCountry = destinationCountry;
            this.customsFee = customsFee;
        }
        private string destinationCountry;
        private int customsFee;

        public int CustomFee
        {
            get { return customsFee; }

            set
            {

                if (value < 0)
                {
                    throw new ArgumentException("invalid customFee");
                }
                else
                {
                    customsFee = value;
                }

            }


        }

        public override int EstimatedCost
        {
            get { return base.DeliveryFee + (Weight * 5) + CustomFee; }
        }
        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("invalid destination country");
                }
                else destinationCountry = value;
            }
        }

    }
}

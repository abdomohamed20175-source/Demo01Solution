using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace OOP_Session01
{
    internal struct Shipment
    {

        private string trackingCode;
        private string description;
        private int weight;
        private int Deliveryfee;


        public DeliveryAddress Destination { get; set; }
        public Shipment(string trackingCode, string description, int weight, int Deliveryfee, DeliveryAddress Destination)
        {

            this.trackingCode = trackingCode;
            this.description = description;
            this.weight = weight;
            this.DeliveryFee = DeliveryFee;
            this.Destination = Destination;

        }
        public Shipment(string trackingCode)
        {
            this.trackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = default;

        }



        public string TrackingCode
        {
            get
            {
                return trackingCode;
            }
            private set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("invalid tracking code");

                }
                trackingCode = value;

            }


        }
        public string Description
        {
            set
            {

                if (string.IsNullOrEmpty(value) || string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("invalid description");
                }
                description = value;
            }
            get { return description; }
        }
        public int Weight
        {
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("invalid weight");
                }
                weight = value;
            }
            get { return weight; }


        }
        public int DeliveryFee
        {
            private set
            {
                if (value < 0)
                {
                    Console.WriteLine("invalid DeliveryFee");
                }
                Deliveryfee = value;
            }
            get { return weight; }

        }
        public int EstimatedCost
        {

            get { return DeliveryFee + (weight * 5); }

        }


        public int UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            { newFee += DeliveryFee; }
            return (int)newFee;
        }
        public void PrintShipment()
        {

            Console.WriteLine($"trackingCode :{trackingCode}  ,description :{description}  ,weight:{weight} , Deliveryfee: {Deliveryfee} ,Deliveryfee:{Deliveryfee}");
        }


    }





}

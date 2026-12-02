using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    internal class ExpressShipment : Shipment

    {
        public decimal ExtraFee
        {
            set
            {
                if (value > 0)
                {
                    ExtraFee += value;
                }
                else
                {
                    throw new ArgumentException("Extra fee must be a positive value.");
                }

            }
            get { return ExtraFee; }


        }
        public ExpressShipment(string trackingcode, string describtion, int weight, int deliveryFee, DeliveryAddress destination,decimal ExtraFee) :
            base(trackingcode, describtion, weight, deliveryFee, destination)
        {
            this.ExtraFee = ExtraFee;
        }
        public override int EstimatedCost
        {
            get { return base.DeliveryFee + (Weight * 5 + (int)ExtraFee); }
        }



    }
}

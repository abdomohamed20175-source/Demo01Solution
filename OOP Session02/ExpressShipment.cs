using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    internal class ExpressShipment : Shipment

    {
        public decimal extraFee;
        public decimal ExtraFee
        {
            set
            {
                if (value < 0)
                {
                throw new ArgumentException("Extra fee must be a positive value.");
                }
                
                    extraFee = value;
                
                

            }
            get { return extraFee; }


        }
        public ExpressShipment(string trackingcode, string describtion, int weight, int deliveryFee,decimal ExtraFee) :
            base(trackingcode, describtion, weight, deliveryFee)
        {
            this.ExtraFee = ExtraFee;
        }
        public override int EstimatedCost
        {
            get { return base.DeliveryFee + (Weight * 5 + (int)ExtraFee); }
        }



    }
}

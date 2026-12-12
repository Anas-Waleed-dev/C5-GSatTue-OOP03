using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP_03
{
    public class ExpressShipment : Shipment
    {
        private decimal _extraFee;
        public decimal ExtraFee
        {
            get
            {
                return _extraFee;
            }
            set
            {
                if (value >= 0)
                {
                    _extraFee = value;
                }
            }
        }
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }
        public ExpressShipment(string TrackingCode, string Description,
                               decimal Weight, decimal DeliveryFee,
                               DeliveryAddress Destination, decimal ExtraFee)
                              : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
            this.ExtraFee = ExtraFee;


        }
        public override void PrintShipment()
        {
            Console.WriteLine("ExpressShipment");
            base.PrintShipment();
            Console.WriteLine($"ExtraFee: {ExtraFee} EGP");
        }
    }
}


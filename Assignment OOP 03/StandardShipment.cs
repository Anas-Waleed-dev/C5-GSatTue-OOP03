using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP_03
{
    public class StandardShipment : Shipment
    {
        public StandardShipment(string TrackingCode, string Description,
                                decimal Weight, decimal DeliveryFee, DeliveryAddress Destination)
                               : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {

        }
        public override void PrintShipment()
        {
            Console.WriteLine("StandardShipment");
            base.PrintShipment();
        }
    }
}


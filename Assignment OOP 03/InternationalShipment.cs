using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP_03
{
    public class InternationalShipment : Shipment
    {
        private string _destinationCountry;
        private decimal _customsFee;
        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _destinationCountry = value;

                }
            }
        }
        public decimal CustomsFee
        {
            get { return _customsFee; }
            set { if (value >= 0) { _customsFee = value; } }
        }
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }
        public InternationalShipment(string TrackingCode, string Description,
                                     decimal Weight, decimal DeliveryFee, DeliveryAddress Destination,
                                     string DestinationCountry, decimal CustomsFee)
                                    : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
            this.DestinationCountry = DestinationCountry;
            this.CustomsFee= CustomsFee;
        }
        public override void PrintShipment()
        {
            Console.WriteLine("InternationalShipment");
            base.PrintShipment();
            Console.WriteLine($"DestinationCountry: {DestinationCountry}");
            Console.WriteLine($"CustomsFee: {CustomsFee} EGP");
        }
        //sealed method
        public  virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Customs Report Generated.");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP_03
{
    public class PriorityInternationalShipment :InternationalShipment
    {
        public PriorityInternationalShipment(string TrackingCode, string Description,
                                             decimal Weight, decimal DeliveryFee,DeliveryAddress Destination,
                                              string DestinationCountry, decimal CustomsFee):base(TrackingCode
                                                  ,Description,Weight, DeliveryFee,Destination, DestinationCountry, CustomsFee)
        {

        }
        //inherte from sealed method
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Priority Customs Report Generated.");
        }
    }
}

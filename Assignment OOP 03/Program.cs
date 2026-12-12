namespace Assignment_OOP_03
{
    internal class Program
    {
        static string ReadString(string massage)
        {
            string value;
            while (true)
            {
                Console.Write(massage);
                value = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value;
                }
                Console.WriteLine("Invalid Input Try Again.");

            }
        }
        static decimal ReadDecimal(string massage)
        {
            decimal value;
            while(true)
            {
                Console.Write(massage);
                if(decimal.TryParse(Console.ReadLine(), out value) && value>=0) {
                   
                    return value;

                }
                Console.WriteLine("Invalid Input. Try Again.");


            }
        }

        static void Main(string[] args)
        {
            #region Part 01 — Theoretical Questions
            #region Question 1
            /*Q1 Overloading, Overriding, and Binding
            a) What is the difference between Method Overloading and Method Overriding?
            b) What is the difference between Static Binding and Dynamic Binding?
             */
            //---------------Answer : a------------
            /*
             * Overloading : Allow a class to have amultiple methods have the same name but different number and type and order of parameters and accessmodifiers can be different.
             * 
             * OVerriding : can a derived class provides a new implementation of a method inherited from the base class
             * the method override in parent class must be declared a virtual and the derived class must be use the override.
             */

            //---------------Answer : b------------
            /*
             * static Binding: The method call is resolved at compile time based on the declared type and method signature.
             
               Dynamic Binding: The method implementation  at runtime based on theactual object type usually through virtual and override methods. 
             */

            #endregion
            #region Quection 2
            /*Q2 Sealed Classes and Methods
            a) What is the purpose of the sealed keyword when applied to a class?
            b) What is the difference between a sealed class and a sealed method?
            c) Can a sealed method be overridden? Why?

             */
            //--------Answer a---------------
            /*
             The sealed prevents other classes from inherite from the sealed class.
             */
            //--------Answer b---------------
            /*
             *  Sealed Class: Prevents other classes from inherite from it.
               Sealed Method: Prevents further override of an overridden method in derived classes.
             */
            //--------Answer c---------------
            /*
             *  sealed method cannot be overridden again because the sealed keyword prevents further override in derived classes.
             */

            #endregion

            #endregion
            #region Part 02 — Practical
            string CenterName = ReadString("Enter Delivery Center Name : ");
            Driver driver = new Driver( 1, "Ahmed Mohamed", "01234567891");
            DeliveryCenter center = new DeliveryCenter(CenterName);
            center.Driver = driver;

            Console.WriteLine("===================================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("===================================================");
            Console.WriteLine("Driver : "+center.Driver.FullName);
            Console.WriteLine();
            Console.WriteLine("---------------------------------------------------");
            Console.WriteLine("\nStanderd shipment\n");
            string TrackingCodeStandard = ReadString("Tracking Code : ");
            string DescriptionStanderd = ReadString("Description   : ");
            decimal Weight = ReadDecimal("Weight        : "  );
            decimal DeliveryFee = ReadDecimal("DeliveryFee   : ");
            decimal EstimedCost = ReadDecimal("Estimated Cost: ");
            DeliveryAddress AddressStanderd = new DeliveryAddress( "Cairo", "NasrCity", 110);
            StandardShipment standardShipment = new StandardShipment(TrackingCodeStandard, DescriptionStanderd,  
                                                                     Weight,DeliveryFee,AddressStanderd );
            center.AddShipment( standardShipment );                 
            Console.WriteLine("\n-----------------------------------------------\n");


            //Express Shipment
            Console.WriteLine("Express Shipment\n");

            string trackingCodeExpress = ReadString("Tracking Code: ");
            string descriptionExpress = ReadString("Description: ");
            decimal weightExpress = ReadDecimal("Weight (KG): ");
            decimal deliveryFeeExpress = ReadDecimal("Delivery Fee (EGP): ");
            decimal extraFee = ReadDecimal("Extra Fee (EGP): ");

            DeliveryAddress addressExpress =
                new DeliveryAddress("Cairo", "NasrCity", 210);

            ExpressShipment expressShipment =
                new ExpressShipment(
                    trackingCodeExpress,
                    descriptionExpress,
                    weightExpress,
                    deliveryFeeExpress,
                    addressExpress,
                    extraFee
                );

            center.AddShipment(expressShipment);
            //International Shipment
            Console.WriteLine("\n------------------------------------------");
            Console.WriteLine("International Shipment\n");

            string trackingCodeInternational =ReadString("Tracking Code: ");

            string descriptionInternational =ReadString("Description: ");

            decimal weightInternational =ReadDecimal("Weight (KG): ");

            decimal deliveryFeeInternational = ReadDecimal("Delivery Fee (EGP): ");

            string destinationCountry =ReadString("Destination Country: ");

            decimal customsFee = ReadDecimal("Customs Fee (EGP): ");

            DeliveryAddress addressInternational = new DeliveryAddress("tanta", "Albhar street", 10);

            InternationalShipment internationalShipment =
                new InternationalShipment(
                    trackingCodeInternational,
                    descriptionInternational,
                    weightInternational,
                    deliveryFeeInternational,
                    addressInternational,
                    destinationCountry,
                    customsFee
                );

            center.AddShipment(internationalShipment);
            //Print the Shipment
            Console.WriteLine("\n==========================================");
            center.PrintAllShipments();
            //Print useing DeliveryHelper

            Console.WriteLine("\nPrinting Using DeliveryHelper...\n");
         

            DeliveryHelper.PrintShipmentDetails(standardShipment);
            Console.WriteLine("Standard Shipment Printed Successfully.");

            DeliveryHelper.PrintShipmentDetails(expressShipment);
            Console.WriteLine("Express Shipment Printed Successfully.");

            DeliveryHelper.PrintShipmentDetails(internationalShipment);
            Console.WriteLine("International Shipment Printed Successfully.");


            Console.WriteLine("\n==========================================");
            Console.WriteLine("Updating Weight...\n");

            Console.WriteLine("Original Weight : " + standardShipment.Weight + " KG");

            standardShipment.UpdateWeight(5);

            Console.WriteLine("Updated Weight : " + standardShipment.Weight + " KG");

            standardShipment.UpdateWeight(5, 0.5m);

            Console.WriteLine("Updated Weight After Packing : " +
                standardShipment.Weight + " KG");
            //Print using the Shipments[]
            Console.WriteLine("\n==========================================");
        

            Shipment[] allShipments =
            {  standardShipment,expressShipment,internationalShipment };


            Console.WriteLine("\nPrinting Using Shipment[]...\n");

            for (int i = 0; i < allShipments.Length; i++)
            {
                Console.WriteLine(allShipments[i].GetType().Name + "...");
                Console.WriteLine();
            }
            Console.WriteLine("\n==========================================");
            // Sealed Class:
            // CompletedShipment is sealed
            // Sealed Method:
            // GenerateCustomsReport()
            #endregion
        }
    }
}

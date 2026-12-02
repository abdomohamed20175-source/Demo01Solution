namespace OOP_Session02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01 : Theoretical Questions
            //Question 1:
            // A) struct is value type and not supported inhertance ,
            //  class is reference type and supported inhertance
            //B) bec: object in class stay a long time in memory and object in struct stay a short time in memory

            //Question 2:
            // a) the parent class is Shipment
            // b) the child class is ExpressShipment
            // c) the members is Trackingcode
            // d) to reuse the code aMaintainability

            #endregion


            #region Part02 : Practical

            DeliveryCenter deliveryCenter = new DeliveryCenter();
            Console.Write("Enter Delivery Center Name:");
            deliveryCenter.CenterName = Console.ReadLine();
            Console.WriteLine("=====================================");
            Console.WriteLine($"Delivery Center: {deliveryCenter.CenterName}");
            Console.WriteLine("=====================================");
            StandardShipment standardShipment = new StandardShipment("SH001", "Labtop", 3, 80);
            InternationalShipment internationalShipment = new InternationalShipment("SH003", "Television", 8, 120, "Germany", 100);
            ExpressShipment expressShipment = new ExpressShipment("SH002","Mobile Phone",2,60,30);
            Console.WriteLine("Standard Shipment:");
            Console.WriteLine($"Tracking Code: {standardShipment.TrackingCode}");
            Console.WriteLine($"Description: {standardShipment.Description}");
            Console.WriteLine($"Weight: {standardShipment.Weight}");
            Console.WriteLine($"Delivery Fee: {standardShipment.DeliveryFee}");
            Console.WriteLine($"Estimated Cost: {standardShipment.EstimatedCost}");
            Console.WriteLine("----------------------------------------------------------");

            Console.WriteLine("International Shipment:");
            Console.WriteLine($"Tracking Code: {internationalShipment.TrackingCode}");
            Console.WriteLine($"Description: {internationalShipment.Description}");
            Console.WriteLine($"Weight: {internationalShipment.Weight}");
            Console.WriteLine($"Delivery Fee: {internationalShipment.DeliveryFee}");
            Console.WriteLine($"Destination Country: {internationalShipment.DestinationCountry}");
            Console.WriteLine($"Customs Fee: {internationalShipment.CustomFee}");
            Console.WriteLine($"Estimated Cost: {internationalShipment.EstimatedCost}");
            Console.WriteLine("----------------------------------------------------------");

            Console.WriteLine("Express Shipment:");
            Console.WriteLine($"Tracking Code: {expressShipment.TrackingCode}");
            Console.WriteLine($"Description: {expressShipment.Description}");
            Console.WriteLine($"Weight: {expressShipment.Weight}");
            Console.WriteLine($"Delivery Fee: {expressShipment.DeliveryFee}");
            Console.WriteLine($"Extra Fee: {expressShipment.ExtraFee}");
            Console.WriteLine($"Estimated Cost: {expressShipment.EstimatedCost}");
            Console.WriteLine("----------------------------------------------------------");

            // هو عندى مشكله ف ال print لل shipment اللى فى ال delivery center
            // و ال deliveryFee 

            #endregion



        }
    }
}

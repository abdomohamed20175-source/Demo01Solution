using OOP_Session01.OOP_Session01;
using System.Runtime.InteropServices.Marshalling;

namespace OOP_Session01
{
    internal class Program
    {
        static void Main(string[] args)
        {


            #region Part01:Theoretical Questions
            #region Question01
            // Question 1:
            // a) the copy is take by value bec DeliveryAddress is Struct is value type ,
            // and when the copy is modefied The orignal is not Changed
            // b) the copy is take by reference bec Customer is Class => reference type
            // and when the copy is modefied The orignal is Changed  
            #endregion
            #region Questio02
            // Question 2:
            // a) 1- when Change inside Class or Struct we should Change outSide the class or struct
            // يعنى لما بغير فى العالم الداخلى العالم الخارجى بيحس ب التغير
            //  2- we cannot put a Validation 
            // 3- seprate definition the data from its use

            // b) 1- private fields improve bec we can put a Validation for attributes 
            //    2-   we can put access for user categorys


            #endregion

            #endregion


            #region MyRegion
            //DeliveryAddress address01 = new DeliveryAddress("Alexandria", "Miami", 7);
            //DeliveryAddress address02 = new DeliveryAddress("Cairo", "Main Street", 23);
            //Console.WriteLine("***********Before Assign***********:");
            //Console.WriteLine(address01.GetFullAddress());
            //Console.WriteLine(address02.GetFullAddress());
            //address02 = address01; // Copying the value of address01 to address02
            //Console.WriteLine("***********After Assign***********:");
            //Console.WriteLine(address01.GetFullAddress());
            //Console.WriteLine(address02.GetFullAddress());

            //address02.City = "Giza"; 
            //address02.Street = "Alharm Street";
            //Console.WriteLine("***********After Modification***********:");
            //Console.WriteLine(address01.GetFullAddress());
            //Console.WriteLine(address02.GetFullAddress());
            // A. Create DeliveryCenter 
            #endregion



                // A. Create DeliveryCenter
                DeliveryCenter center = new DeliveryCenter();

                // B & C. Read data for three shipments
                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine($"Enter Shipment {i + 1} Data");

                    Console.Write("Tracking Code: ");
                    string trackingCode = Console.ReadLine();

                    Console.Write("Description: ");
                    string description = Console.ReadLine();

                    Console.Write("Weight: ");
                    int weight = int.Parse(Console.ReadLine());

                    Console.Write("Delivery Fee: ");
                    int deliveryFee = int.Parse(Console.ReadLine());

                    Console.Write("City: ");
                    string city = Console.ReadLine();

                    Console.Write("Street: ");
                    string street = Console.ReadLine();

                    Console.Write("Building Number: ");
                    int buildingNumber = int.Parse(Console.ReadLine());

                    DeliveryAddress address =
                        new DeliveryAddress(city, street, buildingNumber);

                    Shipment shipment = new Shipment(trackingCode,description, weight,deliveryFee,address);

                    if (center.AddShipment(shipment))
                    {
                        Console.WriteLine("Shipment added successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Delivery Center is full.");
                    }

                    Console.WriteLine();
                }

                // D. Print shipments using integer indexer
                Console.WriteLine("--- All Shipments ---");

                for (int i = 0; i < 3; i++)
                {
                    Shipment shipment = center[i];

                    Console.WriteLine($"Tracking Code: {shipment.TrackingCode}");
                    Console.WriteLine($"Description: {shipment.Description}");
                    Console.WriteLine($"Weight: {shipment.Weight} KG");
                    Console.WriteLine($"Delivery Fee: {shipment.DeliveryFee} EGP");

                    Console.WriteLine( $"Destination: {shipment.Destination.GetFullAddress()}");

                    Console.WriteLine( $"Estimated Cost: {shipment.EstimatedCost} EGP");

                    Console.WriteLine();
                }

                // E. Ask user for tracking code
                Console.Write("Enter a tracking code to search: ");
                string searchCode = Console.ReadLine();

                // F. Search using string indexer
                Shipment foundShipment = center[searchCode];

                // G. Print if found
                if (!string.IsNullOrWhiteSpace(foundShipment.TrackingCode))
                {
                    Console.WriteLine( $"Shipment found: {foundShipment.TrackingCode} - {foundShipment.Description}");
                }
                else
                {
                    Console.WriteLine("Shipment not found.");
                }

                // H. Demonstrate struct copy behavior
                Console.WriteLine();
                Console.WriteLine("--- Struct Copy Test ---");

                DeliveryAddress originalAddress =
                    new DeliveryAddress("Cairo","15 Tahrir Street",15 );

                DeliveryAddress copiedAddress = originalAddress;

                copiedAddress.Street = "20 Makram Ebeid Street";

                Console.WriteLine($"Original Address: {originalAddress.GetFullAddress()}");

                Console.WriteLine( $"Copied Address: {copiedAddress.GetFullAddress()}");
            }
        }
    }



namespace Assignment_OOP_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Theoretical Questions
            Console.WriteLine("---------------------------   Theoretical Questions   -----------------------------\n");

            #region Q1
            Console.WriteLine("---------------- Q1 ----------------");

            Console.WriteLine("a) After Taking Copy then Modified The Copied variable will be Changed to the latest Update\n " +
                "  Because Struct is Value Type But the Original Variable won't be changed\n");
            Console.WriteLine("b) Class is Reference Type So Coping The variable will copy the reference\n" +
                "   So any change in any one with change in other");

            Console.WriteLine();
            #endregion

            #region Q2
            Console.WriteLine("---------------- Q2 ----------------");

            Console.WriteLine("a) 1- Variables are Public, so any external code can read and modify direct\n" +
                "   2- Fields must Be Validate [Weights or deliveryfee can be negative]\n" +
                "   3- Any Changing in internal code may break the code that be used\n");
            Console.WriteLine("b) Making the fields private protects the data, so they can only be accessed through properties\n" +
                "   Set can validate values, and a property can be made read-only");

            #endregion

            Console.WriteLine("===================================================================================\n");
            #endregion

            #region Practical Questions
            Console.WriteLine("----------------------------   Practical Questions   -------------------------------\n");

            #region Q1
            Console.WriteLine("------------------------- Q1 ----------------------");
            DeliveryAddress deliveryAddress01 = new DeliveryAddress("Cairo" , "Elsadat" , 12);

            DeliveryAddress deliveryAddress02 = deliveryAddress01;

            Console.WriteLine(deliveryAddress01.GetFullAddress());
            Console.WriteLine(deliveryAddress02.GetFullAddress());

            deliveryAddress02.City = "Giza";
            deliveryAddress02.BuildingNumber = 24;
            deliveryAddress02.Street = "Gamal abdelnaser";

            Console.WriteLine("\n---------------- After Modifing deliveryAddress02-------------------\n");

            Console.WriteLine(deliveryAddress01.GetFullAddress());
            Console.WriteLine(deliveryAddress02.GetFullAddress());

            Console.WriteLine("\nThe Original Variable {deliveryAddress01} didn't change\n");
            Console.WriteLine("=================================================================");
            #endregion


            DelivaryCenter delivaryCenter = new DelivaryCenter();
            
            for(int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"Shipment {i} Data");

                #region Validate tracking code input
                   string? trackingcode;
                   do
                   {
                       Console.Write("Enter Tracking Code: ");
                       trackingcode = Console.ReadLine();
                   
                   } while (string.IsNullOrWhiteSpace(trackingcode));

                #endregion

                #region Validate Description Input

                   string? description;
                   do
                   {
                       Console.Write("Enter The Description: ");
                       description = Console.ReadLine();
                   
                   } while (string.IsNullOrWhiteSpace(description));

                #endregion

                #region Validate weight input
                
                   double weight;
                   bool isParsed;
                   do
                   {
                       Console.Write("Enter Weight: ");
                       isParsed = double.TryParse(Console.ReadLine(), out weight);
                   } while (!isParsed || weight <= 0);

                #endregion

                #region Validate DeliveryFee input
                
                   decimal deliveryfee;
                   do
                   {
                       Console.Write("Enter DeliveryFee: ");
                       isParsed = decimal.TryParse(Console.ReadLine(), out deliveryfee);
                   } while (!isParsed || deliveryfee <= 0);

                #endregion

                #region Validate City Input

                   string? city;
                   do
                   {
                       Console.Write("Enter Your City: ");
                       city = Console.ReadLine();
                   
                   } while (string.IsNullOrWhiteSpace(city));

                #endregion

                #region Validate Street Input
                
                   string? street;
                   do
                   {
                       Console.Write("Enter Your Street: ");
                       street = Console.ReadLine();
                   
                   } while (string.IsNullOrWhiteSpace(street));

                #endregion

                #region Validate Building number input
                
                   int buildingNumber;
                   do
                   {
                       Console.Write("Enter Your Building Number: ");
                       isParsed = int.TryParse(Console.ReadLine(), out buildingNumber);
                   
                   } while (!isParsed || buildingNumber <= 0 || buildingNumber >= 100); 

                #endregion

                DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);
                Shipment shipment = new Shipment(trackingcode , description , weight , deliveryfee , address);

                Console.WriteLine(!delivaryCenter.AddShipment(shipment) ? "Shipment is Full" : "\nAdded Successfully\n");
            }

            #region Print three Shipments
            
               Console.WriteLine("\n------------------------ All Shipments -----------------------------");
               for (int i = 0; i < 3; i++)
               {
                   delivaryCenter[i].PrintShipment();
                   Console.WriteLine();
               
               }

            #endregion

            #region Searching with Tracking code
            
               string? searchCode;
               do
               {
                   Console.Write("Enter Tracking code for search: ");
                   searchCode = Console.ReadLine();
               
               } while (string.IsNullOrWhiteSpace(searchCode));
               
               Shipment found = delivaryCenter[searchCode];
               if (found.TrackingCode is not null)
                   found.PrintShipment();
               else
                   Console.WriteLine("Shipment not found"); 

            #endregion


            #endregion

        }
    }
}

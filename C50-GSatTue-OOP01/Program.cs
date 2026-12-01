using System.Security.Cryptography;
using System.Threading.Channels;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C50_GSatTue_OOP01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region  Q01
            //a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            // The value is copied, not the reference. Modifying the copied variable does not affect the original variable.            

            //b) What happens when a Customer variable is copied into another variable and one variable modifies the object
            //It is a reference type, so the reference is copied.Both variables refer to the same object in the heap. Modifying the object through one variable affects the same object seen by the other variable
            #endregion


            #region Q02
            // a) Identify at least three problems with this design from an encapsulation perspective.
            // 1-public fields  2-doesn't have property  3-anyone can change the values directly  4- doesn't has any validation 

            // b) How can private fields and public properties improve this design?
            /*Private fields cannot be accessed directly from outside their containing type.
             Public properties provide controlled access to these fields. They can include validation logic and control how the fields are read and modified.*/

            #endregion


            #region PART02
            #region Q01
            //Create one DeliveryAddress value, copy it into a second variable, modify the copy, and print both values to prove that
            //the original did not change.
            DeliveryAddress address1 = new DeliveryAddress("city1", "street1", 1);
            DeliveryAddress address2 = address1;
            address2.City = "changedCity";
            address2.Street = "changedStreet";
            address2.BuildingNumber = 2;
            Console.WriteLine($"this is first address {address1.City} ,{address1.Street} ,{address1.BuildingNumber}");
            Console.WriteLine($"this copied  address {address2.City} ,{address2.Street} ,{address2.BuildingNumber}");


            #endregion

            #region Q02



            #endregion

            #endregion


            #region Q04
            int counter = 0;
            DeliveryCenter d1 = new DeliveryCenter();
            while(counter<3)
            {
                Console.WriteLine($"Enter shipment {counter+1} Data");
                Console.WriteLine("traking Code: ");
                var trakingCode = Console.ReadLine();
                Console.WriteLine("description: ");
                var description = Console.ReadLine();
                Console.WriteLine("Weight: ");
                double weight;
                bool isValid = double.TryParse(Console.ReadLine(),out weight);
                if (!isValid)
                {
                    Console.WriteLine("please enter a valid weight");
                    break;
                 };
                Console.WriteLine("deliveryFee: ");
                decimal deliveryFee;
                bool isValid2 = decimal.TryParse(Console.ReadLine(), out deliveryFee);
                if (!isValid2)
                {
                    Console.WriteLine("please enter a valid deliveryFee");
                    break;
                }
                ;
                Console.WriteLine("City: ");
                var city = Console.ReadLine();
                Console.WriteLine("street: ");
                var street = Console.ReadLine();
                Console.WriteLine("buildingNumber: ");
                int buildingNumber;
                bool isValid3=int.TryParse( Console.ReadLine(),out buildingNumber);
               
                if(!isValid3)
                {
                    Console.WriteLine("please enter a valid building number");
                    break;
                }
                DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);
                Shipment shipment = new Shipment(trakingCode, description, weight, deliveryFee, address);
                if(d1.AddShipment(shipment))
                {
                    counter++;
                    shipment.PrintShipment();

                }
                else
                {
                    Console.WriteLine("shipment not added ");

                }
                



            }

            


            #endregion



        }
    }
}

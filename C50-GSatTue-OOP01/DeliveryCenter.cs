using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;

namespace C50_GSatTue_OOP01
{
    /*
     * 5. Create a DeliveryCenter struct
        Note: For this assignment, implement DeliveryCenter as a struct. In the next assignment, after
       learning Classes and Inheritance, you will refactor it into a class.
        The DeliveryCenter struct should store up to 10 shipments using a private Shipment[] array.
     *Add Method named AddShipment:
     ● Adds the shipment to the first available position.
     ● Returns true if the shipment was added successfully.
     ● Returns false if the delivery center is full
     *
     
     
     
     
     */
    public struct DeliveryCenter
    {
        private Shipment[] shipments ;
        private int counter;
        public DeliveryCenter()
        {
            shipments = new Shipment[10];
            counter = 0;
        }
            


       public bool  AddShipment(Shipment shipment)
        {
            if (counter == 10) return false;
            shipments[counter] = shipment;
            counter++;
           return true;

        }
    }
}

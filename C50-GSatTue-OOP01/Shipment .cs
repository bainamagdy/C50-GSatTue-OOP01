using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace C50_GSatTue_OOP01
{ 
    public struct Shipment
    {
        #region Q02.1
        /*
         The struct should contain the following private fields:
         ● TrackingCode
         ● Description
         ● Weight
          ● DeliveryFee
        */
        private string trakingCode;
        private string description;
        private double weight;
        private decimal deliveryFee;

        /*
         * It should also contain a public property:
         ● Destination (DeliveryAddress)
        */
        public string DeliveryAdress { get; set; }


        /*
        Apply proper encapsulation using public properties with the following validation rules:
        ● TrackingCode cannot be null, empty, or whitespace.
        ● Description cannot be null, empty, or whitespace.
        ● Weight must be greater than 0.
        ● DeliveryFee must be greater than 0.
        ● If an invalid value is assigned, keep the previous valid value


        Add the following properties:
        ● TrackingCode: read-only from outside the struct.
        ● Description: read/write property with validation.
        ● Weight: read/write property with validation.
        ● DeliveryFee: public getter and private setter.
        ● Destination: public read/write property.
        ● EstimatedCost: a calculated property that returns: DeliveryFee + (Weight × 5)
        */

        public string TrakingCode
        {
            get
            {
                return trakingCode;
            }

           private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trakingCode = value;

            }
        }
        public string Description
        {
            get
            {
                return description;

            }
            set
            {
                if(!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }

            }
        }
        public double Weight
        {
            get
            {
                return weight;

            }
            set
            {
                if (value > 0) weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get
            {
                return deliveryFee;

            }
           private set
            {
                if (value > 0) deliveryFee = value;
            }
        }
        public DeliveryAddress Destination { get; set; }
        public  double EstimatedCost
        {
            get
            {
                double value = (double) deliveryFee + (weight * 5);
                return value;
            }
        }
        #endregion

        #region Q02.2
/*2. Add constructor overloading to Shipment:
     • The first constructor receives only trackingCode.
     • The first constructor uses default values: Description = "Unknown", Weight = 1, DeliveryFee = 50, and a
     default destination.
     • The second constructor receives trackingCode, description, weight, deliveryFee, and destination.
     • Each constructor must initialize the object with valid data.*/

    public Shipment(string trakingCode)
        {
            TrakingCode = trakingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress();

        }

        public Shipment(string trakingCode,string description, double weight , decimal deliveryFee ,DeliveryAddress destination)
        {
            TrakingCode = trakingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;

        }


        #endregion

        #region Q02.3
        /*
         * 3. Add the following methods to Shipment:
          • UpdateDeliveryFee(decimal newFee): updates the fee only when newFee is greater than 0.
          • PrintShipment(): prints all shipment information, including the estimated cost.
         */

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0) DeliveryFee = newFee;
        }

        public void PrintShipment()
        {
            Console.WriteLine($"shipment data is TrakingCode: {TrakingCode}" +
                $"\nDescription: {Description} " +
                $"\nWeight: {Weight}, DeliveryFee: {DeliveryFee}" +
                $"\nDestination: {Destination.City} {Destination.Street} {Destination.BuildingNumber}" +
                $"\nEstimatedCost: {EstimatedCost} ");
        }
        #endregion
    }
}

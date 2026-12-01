using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace C50_GSatTue_OOP01
{ 
    public struct Shipment
    {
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
        private int deliveryFee;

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

        public int DeliveryFee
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
        public  double EstimatedCos
        {
            get
            {
                double value = deliveryFee + (weight * 5);
                return value;
            }
        }
    }
}

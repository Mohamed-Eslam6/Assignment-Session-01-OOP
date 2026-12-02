using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP_01
{
    public struct Shipment
    {
        private string trackingCode;
        private string description;
        private double weight;
        private decimal delivaryFee;
        public DeliveryAddress Destination { get; set; }
        public string TrackingCode
        {
            get => trackingCode;
            private set 
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value;
                }
                
            }
        }
        public string Description
        {
            get => description;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
                
            }
        }
        public double Weight 
        {
            get => weight;
            set
            {
                if (value > 0) weight = value;

            }
           
        }
        public decimal DeliveryFee
        {
            get => delivaryFee;
            private set
            {
                if (value >  0) delivaryFee = value;

            }

        }
        public double EstimatedCost 
        {
            get => (double)delivaryFee + (weight * 5);
        }

        public Shipment(string trackingCode): this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 1))
        {
        }
        public Shipment(string trackingcode , string description , double weight , decimal deliveryfee , DeliveryAddress destination)
        {
            if (string.IsNullOrWhiteSpace(trackingcode))
            {
                throw new ArgumentException("Tracking Code Can't be null or empty");
            }
            TrackingCode = trackingcode;
            Description = string.IsNullOrWhiteSpace(description) ? "Unknown" : description;
            Weight = weight > 0 ? weight : 1 ;
            DeliveryFee = deliveryfee > 0 ? deliveryfee : 50;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;              // Property already be validated
        }

        public void PrintShipment()
        {
            Console.WriteLine("-------------------Shipment Information-----------------\n");
            Console.WriteLine($"Tracking code is: {TrackingCode}\n" +
                $"Description: {Description}\n" +
                $"Weight: {Weight}\n" +
                $"DeliveryFee: {DeliveryFee}\n" +
                $"Destination: {Destination.GetFullAddress()}\n" +
                $"Estimated Cost: {EstimatedCost}");
        }



    }
}

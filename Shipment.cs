using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP02
{
 public class Shipment
    {
        
        public string TrackingCode { get; set; }
        public string  Description { get; set; }
        public decimal weight { get; set; }
        public decimal DeliveryFee { get; set; }

        public DeliveryAddress Destination { get; set; }
        public virtual decimal EstimatedCost { get { return DeliveryFee + ((decimal)weight * 5); } }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            this.weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }
        public Shipment()
        {
            Description = "Unknown";
            weight = 1;
            DeliveryFee = 50;
            TrackingCode = default;
        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (DeliveryFee < newFee)
            {
                DeliveryFee = newFee;
            }
        }
        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination: {Destination}");
        }
        public string GetTrackingCode()
        {
            return TrackingCode;
        }
    }
}

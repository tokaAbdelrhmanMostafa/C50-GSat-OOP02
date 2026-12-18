using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP02
{
  public class DeliveryCenter_Class : Shipment
    {
        public string CenterName { get; set; }
        private Shipment[] shipments;

        public DeliveryCenter_Class()
        {
            this.CenterName = default;
            this.shipments = new Shipment[20];
        }

        public DeliveryCenter_Class(string CenterName, Shipment[] shipments, string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee)
        {
            this.CenterName = CenterName;
            this.shipments = shipments;
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                {
                    return shipments[index];
                }
                return default;
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }

            }

        }

        public Shipment this[string TraceCode]
        {
            get
            {
                foreach (var sh in shipments)
                {
                    if (sh.GetTrackingCode() == TraceCode)
                    {
                        return sh;
                    }

                }
                return default;
            }


        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment  (string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i].GetTrackingCode() == trackingCode)
                {
                    shipments[i] = default;
                    return true;
                }
            }
            return false;
        }

        public void  PrintAllShipments()
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                Console.WriteLine($"Tracking Code: {shipments[i].TrackingCode}");
                Console.WriteLine($"Description: {shipments[i].Description}");
                Console.WriteLine($"Weight: {shipments[i].weight}");
                Console.WriteLine($"Delivery Fee: {shipments[i].DeliveryFee}");
              //  Console.WriteLine($"Destination: {shipments[i].Destination}");
                Console.WriteLine("______________________________________");
            }
            }
    }
}




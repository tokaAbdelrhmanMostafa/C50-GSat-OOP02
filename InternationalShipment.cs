using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP02
{
    public class InternationalShipment : Shipment
    {
       
        public InternationalShipment() { }


        public decimal CustomsFee { get; set { CustomsFee = CustomsFee> 0 ? CustomsFee : 0; } }
        public  string DestinationCountry { get; set { DestinationCountry = string.IsNullOrWhiteSpace(DestinationCountry) ? "" : DestinationCountry; } }
        public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;

        public InternationalShipment(decimal CustomsFee, string DestinationCountry,  string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee)
        {
            this.CustomsFee=CustomsFee;
            this.DestinationCountry = DestinationCountry;
        }
    }
}

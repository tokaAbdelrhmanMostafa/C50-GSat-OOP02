using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP02
{
 public class ExpressShipment : Shipment
    {

        public ExpressShipment() { }


        public decimal ExtraFee;
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee) : base(trackingCode, description, weight, deliveryFee)
        {
           ExtraFee= SetExtraFee(extraFee);
        }
        public decimal SetExtraFee(decimal extraFee)
        {
          return  ExtraFee = extraFee >= 0?  extraFee :ExtraFee;
          
        }
        public override decimal EstimatedCost => base.EstimatedCost + ExtraFee;
      

    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Trying
{
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customFee)
            : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customFee)
        {
            DestinationCountry = destinationCountry;
        }
    public sealed override string GenerateCustomsReport()
        {
            return "Priority " + base.GenerateCustomsReport();
        }
    }
}
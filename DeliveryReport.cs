using System;

namespace Trying
{
    public static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            if (shipment != null)
                Console.WriteLine(shipment.GetTrackingStatus());
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            if (shipment == null)
                return;

            string shipmentType;

            if (shipment is StandardShipment)
            {
                shipmentType = "Standard Shipment";
            }
            else if (shipment is ExpressShipment)
            {
                shipmentType = "Express Shipment";
            }
            else if (shipment is InternationalShipment)
            {
                shipmentType = "International Shipment";
            }
            else
            {
                shipmentType = shipment.GetType().Name;
            }

            Console.WriteLine($"{shipmentType} Insurance : {shipment.CalculateInsurance():0.00} EGP");
        }
    }
}

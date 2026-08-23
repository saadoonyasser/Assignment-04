using System;

namespace Trying
{
    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string destinationCountry;
        private decimal customFee;

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomFee = customFee;
        }

        public string DestinationCountry
        {
            get
            {
                return destinationCountry;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrEmpty(value))
                    destinationCountry = value;
            }
        }

        public decimal CustomFee
        {
            get
            {
                return customFee;
            }
            set
            {
                if (value >= 0)
                    customFee = value;
            }
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + CustomFee;

        public virtual string GenerateCustomsReport()
        {
            return "Customs Report: " + DestinationCountry + " - Customs Fee: " + CustomFee + " EGP";
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine();
            Console.WriteLine("Tracking Code : " + TrackingCode);
            Console.WriteLine("Destination Country : " + DestinationCountry);
            Console.WriteLine("Estimated Cost : " + EstimatedCost + " EGP");
        }

        public virtual string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }

        public virtual decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
    }
}

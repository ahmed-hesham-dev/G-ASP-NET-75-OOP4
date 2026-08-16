using System;

namespace Assignment3_OOP.classes
{
    public class DeliveryReport
    {
        public DeliveryReport()
        {
        }

        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(
                $"TrackingStatus > {shipment.GetTrackingStatus()}"
            );
        }

        public void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine(
                $"CalculateInsurance > {shipment.CalculateInsurance()}"
            );
        }
    }
}
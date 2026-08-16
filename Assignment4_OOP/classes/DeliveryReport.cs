using System;

public class DeliveryReport
{
	public DeliveryReport()
	{

		public string PrintShipment(ITrackable shipment)
	      {
		Console.WriteLine($"TrackingStatus > {shipment.GetTrackingStatus()}"
	
	       }



		public string PrintInsurance(IInsurable shipment)
	      {
		Console.WriteLine($"CalculateInsurance > {shipment.CalculateInsurance()}"
	
	      }


    }
}

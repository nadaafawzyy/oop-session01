using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session01
{


    //##### Question two ######
    // classes in OOP Session 02
    class Shipment
    {
        private string? _trackingCode
        {
            get => field = "UNKNOWN";
            set;
            // get-only, no set
        }
        public string TrackingCode => _trackingCode;   // public, read-only outside

        private string _description = "Unknown";
        public string Description
        {
            get => _description;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }
        public int Weight
        {
            get => field;
            set
            {
                if (value > 0)
                    field = value;
            }
        }
        private decimal _deliveryFee = 50;
        public decimal DeliveryFee
        {
            get => field;
            private set
            {
                if (field > 0)
                {
                    field = value;
                }
            }
        }

        public DeliveryAddress Destination { get; set; }

        public decimal EstimatedCost => DeliveryFee + (Weight * 5);





        //##########Q3###########
        public Shipment(string trackingCode)
        {
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);

            if (!string.IsNullOrWhiteSpace(trackingCode))
                _trackingCode = trackingCode;
        }
        public Shipment(string _trackingCode, string description, int weight, decimal deliveryFee, DeliveryAddress destination)
        {
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            this._trackingCode = _trackingCode;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);

        }




     //##########Q4###########
        public Shipment()
        {
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }
        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {_trackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session01
{

    //##### Question 5 ######
    class DeliveryCenter
    {

        private Shipment?[] _shipments = new Shipment?[10];
        public Shipment? this[int index]
        {
            get
            {
                if (index < 0 || index >= _shipments.Length)
                    return null;
                return _shipments[index];
            }
            set
            {
                if (index >= 0 && index < _shipments.Length)
                    _shipments[index] = value;
            }
        }


        public Shipment? this[string trackingCode]
        {
            get
            {
                foreach (Shipment? shipmentIndexer in _shipments)
                {
                    if (shipmentIndexer != null && shipmentIndexer.TrackingCode == trackingCode)
                        return shipmentIndexer;
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }


    }
}

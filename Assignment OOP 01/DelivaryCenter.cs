using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP_01
{
    public struct DelivaryCenter
    {
        private Shipment []shipments;

        public DelivaryCenter()
        {
            shipments = new Shipment[10];
        }

        // Integer Idexer
        public Shipment this[int index]
        {
            get
            {
                if(shipments is null || index < 0 || index >= shipments.Length)
                {
                    return default;
                }
                return shipments[index];
            }
            set
            {
                if(shipments is null || index < 0 || index >= shipments.Length)
                {
                    return;
                }
                shipments[index] = value;
            }

        }

        // String Indexer
        public Shipment this[string trackingcode]
        {
            get
            {
                if (shipments is null || string.IsNullOrWhiteSpace(trackingcode)) return default;

                for(int i = 0; i < shipments.Length; i++)
                {
                    if (trackingcode == shipments[i].TrackingCode) return shipments[i];
                }
                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if(shipments is null)
            {
                shipments = new Shipment[10];
            }

            for(int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i].Description is null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }
    }
}

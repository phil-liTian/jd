using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mc.OuterAPI.AllClient.Entity.SteamerTicket
{
    public class SteamerTicketRequest: RequestModel
    {

        public string AppKey { get; set; }
        public string ADDate { get; set; }
        public string IeFlag { get; set; }
        public string IePort { get; set; }
        public string ShipCode { get; set; }
        public string ShipType { get; set; }

        public string Voyage { get; set; }


        public List<Leader> Leaders { get; set; }

        public List<Visitor> Visitors { get; set; }
    }

    public class Leader
    {
        public string TeamNo { get; set; }

        public string Name { get; set; }

        public string CardNo { get; set; }

        public string Mobile { get; set; }
    }

    public class Visitor
    {
        public string CardNo { get; set; }

        public string NameCh { get; set; }

        public string Birthday { get; set; }

        public string RoomNo { get; set; }

        public string TeamNo { get; set; }

        public string CardType { get; set; }

        public string Mobile { get; set; }

        public string NameEn { get; set; }

        public string Remark { get; set; }

        public string IdNum { get; set; }

        public string Nationality { get; set; }

        public string TicketCode { get; set; }

        public string BookingNo { get; set; }

        public string QrCode { get; set; }

        public string AdTime { get; set; }

        public string IeFlag { get; set; }

        public string ShipCode { get; set; }

        public string BarCode { get; set; }
    }

}

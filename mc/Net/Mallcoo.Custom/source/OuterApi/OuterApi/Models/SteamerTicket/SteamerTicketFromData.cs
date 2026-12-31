using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Serialization;

namespace OuterApi.Models.SteamerTicket
{
    [XmlRoot("data")]
    public class SteamerTicketFromData
    {
        [XmlArray("leader_list")]
        [XmlArrayItem("leader")]
        public List<Leader> Leaders { get; set; }

        [XmlArray("vistor_list")]
        [XmlArrayItem("vistor")]
        public List<Visitor> Visitors { get; set; }
    }

    public class Leader
    {
        [XmlElement("team_no")]
        public string TeamNo { get; set; }

        [XmlElement("name")]
        public string Name { get; set; }

        [XmlElement("card_no")]
        public string CardNo { get; set; }

        [XmlElement("mobile")]
        public string Mobile { get; set; }
    }

    public class Visitor
    {
        [XmlElement("card_no")]
        public string CardNo { get; set; }

        [XmlElement("name_ch")]
        public string NameCh { get; set; }

        [XmlElement("birthday")]
        public string Birthday { get; set; }

        [XmlElement("room_no")]
        public string RoomNo { get; set; }

        [XmlElement("team_no")]
        public string TeamNo { get; set; }

        [XmlElement("card_type")]
        public string CardType { get; set; }

        [XmlElement("mobile")]
        public string Mobile { get; set; }

        [XmlElement("name_en")]
        public string NameEn { get; set; }

        [XmlElement("remark")]
        public string Remark { get; set; }

        [XmlElement("id_num")]
        public string IdNum { get; set; }

        [XmlElement("nationality")]
        public string Nationality { get; set; }

        [XmlElement("ticket_code")]
        public string TicketCode { get; set; }

        [XmlElement("booking_no")]
        public string BookingNo { get; set; }

        [XmlElement("qr_code")]
        public string QrCode { get; set; }

        [XmlElement("ad_time")]
        public string AdTime { get; set; }

        [XmlElement("ie_flag")]
        public string IeFlag { get; set; }

        [XmlElement("ship_code")]
        public string ShipCode { get; set; }

        [XmlElement("bar_code")]
        public string BarCode { get; set; }
    }

}
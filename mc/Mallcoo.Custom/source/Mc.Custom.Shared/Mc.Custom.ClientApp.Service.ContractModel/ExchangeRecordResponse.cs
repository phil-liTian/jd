using Mc.Custom.Entity;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mc.Custom.ClientApp.Service.ContractModel
{
    public class ExchangeRecordModel
    {
        /// <summary>
        /// 最后一条id
        /// </summary>
        public string LastID { get; set; }

        /// <summary>
        /// 兑换记录列表
        /// </summary>
        public List<VipPointCoupon> ExchangeRecordList { get; set; }
    }

    public class ExchangeRecordResponse : ResponseModel<ExchangeRecordModel>
    {
    }

    [XmlRoot(ElementName = "VipPointCoupon")]
    public class VipPointCoupon
    {
        [JsonProperty("ID")]
        [XmlElement(ElementName = "BillId")]
        public int BillId { get; set; }

        [JsonProperty("ExchangeTime")]
        [XmlElement(ElementName = "Time")]
        public string Time { get; set; }

        [XmlElement(ElementName = "CardCode")]
        public string CardCode { get; set; }

        [JsonProperty("GiftType")]
        [XmlElement(ElementName = "CouponName")]
        public string CouponName { get; set; }

        [JsonProperty("Cash")]
        [XmlElement(ElementName = "CouponBalance")]
        public string CouponBalance { get; set; }

        [JsonProperty("EffectivityTime")]
        [XmlElement(ElementName = "CouponDate")]
        public string CouponDate { get; set; }

        [JsonProperty("UsedPoint")]
        [XmlElement(ElementName = "ChangeCent")]
        public string ChangeCent { get; set; }

        [XmlElement(ElementName = "FromId")]
        public string FromId { get; set; }
    }

    [XmlRoot(ElementName = "VipPointCoupons")]
    public class VipPointCoupons
    {
        [XmlElement("VipPointCoupon")]
        public List<VipPointCoupon> VipPointCouponList { get; set; }
    }


    //[XmlRoot("VipPointCoupon")]
    //public class VipPointCoupon
    //{
    //    public string BillId;
    //    public string Time;
    //    public string CardCode;
    //    public string CouponName;
    //    public string CouponBalance;
    //    public string CouponDate;
    //    public string ChangeCent;
    //    public string FromId;
    //}
}

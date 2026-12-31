using Mallcoo.Lib.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    //获取支付方式DTO
    [DataContract]
    public class PayTypeSModel
    {
        /// <summary>
        /// 支付方式
        /// </summary>
        [DataMember(Name = "pt")]
        public PayType PayType { get; set; }

        /// <summary>
        /// 支付方式名称
        /// </summary>
        [DataMember(Name = "pn")]
        public string PayTypeName { get; set; }
    }

    #region 微信公众平台配置
    /// <summary>
    /// 微信公众平台配置
    /// </summary>
    public class MpPayConfigSModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public string _id;

        /// <summary>
        /// 配置类型,1|商场，2|商家
        /// </summary>
        public long ConfigType { get; set; }

        /// <summary>
        /// 支付对象列表
        /// </summary>
        public List<long> PayTargetList { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long? MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        /// 电商异步回调地址
        /// </summary>
        public string MMallNotifyUrl { get; set; }

        /// <summary>
        /// 账号AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 账号密钥
        /// </summary>
        public string AppSecret { get; set; }

        /// <summary>
        /// 账号公钥
        /// </summary>
        public string AppKey { get; set; }

        /// <summary>
        /// 商户号(partner)
        /// </summary>
        public string MchID { get; set; }

        /// <summary>
        /// 公众平台-回调地址
        /// </summary>
        public string MpNotifyUrl { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 结算费率（%）
        /// </summary>
        public double SettlementRate { get; set; }
    }
    #endregion
}

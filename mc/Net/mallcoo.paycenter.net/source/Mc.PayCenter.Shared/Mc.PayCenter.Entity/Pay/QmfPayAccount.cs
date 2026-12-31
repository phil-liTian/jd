using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Pay
{
    /// <summary>
    /// 银联商务全民付移动支付账号
    /// </summary>
    [BsonIgnoreExtraElements]
    public class QmfPayAccount: BasePayAccount
    {
        /// <summary>
        /// 商户号
        /// </summary>
        public string MerId { get; set; }
        /// <summary>
        /// 支付密钥
        /// </summary>
        public string PayKey { get; set; }
        public string Name { get; set; }
        /// <summary>
        /// 终端号
        /// </summary>
        public string Tid { get; set; }
        /// <summary>
        /// 机构商户号
        /// </summary>
        public string InstMid { get; set; }
        /// <summary>
        /// 来源编号
        /// </summary>

        public string MsgSrcId { get; set; }
        /// <summary>
        /// 微信小程序AppID
        /// </summary>
        public string WxAppID { get; set; }

        /// <summary>
        /// 银商产品ID
        /// </summary>
        public string AppID { get; set; }
        /// <summary>
        /// 银商产品密钥
        /// </summary>
        public string AppKey { get; set; }


        [BsonIgnore]
        public override bool Enabled => !string.IsNullOrWhiteSpace(MerId);
        /// <summary>
        /// 获取AppId
        /// </summary>
        /// <returns></returns>
        public override string GetAppId()
        {
            return WxAppID;
        }
        /// <summary>
        /// 获取商户Id
        /// </summary>
        /// <returns></returns>
        public override string GetMchId()
        {
            return MerId;
        }
    }
}

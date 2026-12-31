using Mc.PayCenter.Entity.Pay;
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.PayCenter.SDK.WxPayNew.WxRequest
{
    public class WxPayV2Model
    {
        /// <summary>
        /// 公众号appid
        /// </summary>
        [HttpParam("appid")]
        public string appid { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        [HttpParam("mch_id")]
        public string mch_id { get; set; }
        /// <summary>
        /// 签名
        /// </summary>
        [HttpParam("sign", false)]
        public string sign { get; set; }

        /// <summary>
        /// 签名类型
        /// </summary>
        [HttpParam("sign_type")]
        public string sign_type { get; set; }

        /// <summary>
        /// 支付密钥
        /// </summary>
        [BsonIgnore]
        public string PayKey { get; set; }


        /// <summary>
        /// 通过微信账户信息生成请求数据
        /// </summary>
        /// <param name="account"></param>
        private void FromAccount(WxPayAccount account)
        {
            if (!account.IsSubAccount)
            {
                appid = account.AppId;
                mch_id = account.MchId;
                PayKey = account.PayKey;
            }
            else
            {
                appid = account.ParentAppId;
                mch_id = account.ParentMchId;
                PayKey = account.ParentPayKey;
            }
            sign_type = "MD5";
        }

        public void FromOrder<T>(T order, WxPayAccount account)
        {
            FromAccount(account);
            SetOrderData(order);
        }

        protected virtual void SetOrderData<T>(T order)
        {

        }
    }
}

using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.SDK.WxPay.WxRequest
{
    /// <summary>
    /// 发起支付的参数
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxPayParams:IEntity<String>
    {
        /// <summary>
        /// Key
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }
        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderId { get; set; }

        public string AppId { get; set; }
        public  string MchId { get; set; }

        /// <summary>
        /// 时间戳
        /// </summary>
        public string TimeStamp { get; set; }
        /// <summary>
        /// 随机字符串
        /// </summary>
        public string NoceStr { get; set; }
        public string SignType { get; set; }

        /// <summary>
        /// 统一下单接口返回的预支付Id
        /// </summary>
        public string PrepayId { get; set; }
        /// <summary>
        /// 支付签名
        /// </summary>
        public string PaySign { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 微信支付金额 以分为单位
        /// </summary>
        public int Amount { get; set; }

        public void MakeSign(string payKey,bool isApp,string partnerid)
        {
            var sortDic = new SortedDictionary<string, string>();
            if (isApp)
            {
                sortDic.Add("appid", AppId);
                sortDic.Add("timestamp", TimeStamp);
                sortDic.Add("noncestr", NoceStr);
                sortDic.Add("package", "Sign=WXPay");
                sortDic.Add("prepayid",PrepayId);
                sortDic.Add("partnerid",partnerid);
            }
            else
            {
                sortDic.Add("appId", AppId);
                sortDic.Add("timeStamp", TimeStamp);
                sortDic.Add("nonceStr", NoceStr);
                sortDic.Add("signType", "MD5");
                sortDic.Add("package", $"prepay_id={PrepayId}");
            }
            var sb=new StringBuilder();
            foreach (var item in sortDic)
            {
                if(isApp)
                sb.Append($"{item.Key.ToLower()}={item.Value}&");
                else
                    sb.Append($"{item.Key}={item.Value}&");
            }
            sb.Append($"key={payKey}");
            //MD5加密
            var md5 = MD5.Create();
            var bs = md5.ComputeHash(Encoding.UTF8.GetBytes(sb.ToString()));
            sb = new StringBuilder();
            foreach (byte b in bs)
            {
                sb.Append(b.ToString("x2"));
            }
            //所有字符转为大写
            PaySign= sb.ToString().ToUpper();
        }
    }
    
}

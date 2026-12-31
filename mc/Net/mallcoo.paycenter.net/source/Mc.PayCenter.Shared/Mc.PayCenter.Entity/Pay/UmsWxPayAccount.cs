using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.PayChannels;
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.PayCenter.Entity.Pay
{
    [BsonIgnoreExtraElements]
    public class UmsWxPayAccount:BasePayAccount
    {
        public string MerId { get; set; }
        public string PayKey { get; set; }
        public string Name { get; set; }
        public string Tid { get; set; }
        public string MsgSrc { get; set; }
        public string InstMid { get; set; }
        public string MsgSrcId { get; set; }
        /// <summary>
        /// 账号AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 账号密钥
        /// </summary>
        public string AppSecret { get; set; }
        [BsonIgnore]
        public override bool Enabled => !string.IsNullOrWhiteSpace(MerId);

        public UmsWxPayAccount Copy(PayChannel channel)
        {
            return new UmsWxPayAccount
            {
                Channel = (int)channel,
                Description = Description,
                IconUrl = IconUrl,
                InstMid = InstMid,
                MerId = MerId,
                MsgSrc = MsgSrc,
                MsgSrcId = MsgSrcId,
                Name = Name,
                PayKey = PayKey,
                Tid = Tid,
                AppID=AppID,
                AppSecret=AppSecret
            };
        }

        public override string GetAppId()
        {
            if (Channel == (int)PayChannel.UmsMinPay)
            {
                return AppID;
            }
            return MerId;
        }

        public override string GetMchId()
        {
            return MerId;
        }
    }
}

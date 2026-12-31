using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.ZhuoYueGroup
{
    public class ZhuoYueCoupon : LBaseMPEntity
    {
        /// <summary>
        /// 密文券码
        /// </summary>
        public string EncryptCode { get; set; }
        /// <summary>
        /// 请求该Url后表示券可以使用
        /// </summary>
        public string RedirectUrl { get; set; }
        /// <summary>
        /// 明文券码
        /// </summary>
        [SubDisplayName("Code")]
        public string CouponNo { get; set; }
        /// <summary>
        /// 券码状态
        /// 1：未使用
        /// 2：已使用
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 券有效期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime deadline { get; set; }

        [BsonIgnore]
        public string txtStatus
        {
            get
            {
                switch (Status)
                {
                    case 0:
                        return "不可使用";
                    case 1:
                        return "未导出";
                    case 2:
                        return "已导出";
                }
                return null;
            }
        }
    }
}

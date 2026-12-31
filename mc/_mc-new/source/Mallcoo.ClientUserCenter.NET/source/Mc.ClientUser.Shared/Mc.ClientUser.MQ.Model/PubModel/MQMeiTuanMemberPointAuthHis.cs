using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model.PubModel
{
    /// <summary>
    /// 美团点评会员卡无感积分授权记录
    /// </summary>
    public class MQMeiTuanMemberPointAuthHis
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 请求唯一ID
        /// </summary>
        public string UniqueId { get; set; }

        /// <summary>
        /// 平台用户ID（混淆）
        /// </summary>
        public string OpUserId { get; set; }

        /**
         * 三方会员卡号ID, 关联到mallCardDistributeRecord.RefID，MallCardSNS.RefID
         */
        public string MemberCard { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 所属平台，美团-MT，大众点评-DP
        /// </summary>
        public string Source { get; set; }

        /// <summary>
        /// snstype
        /// </summary>
        public SNSType SNSType { get; set; }

        /// <summary>
        /// 美团门店id（混淆）
        /// </summary>
        public string OpPoiId { get; set; }

        /// <summary>
        /// 会员卡方案适用门店三方编码
        /// </summary>
        public string PlanShopExternalCode { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}

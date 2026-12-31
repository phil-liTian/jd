using Mc.Custom.Enum.Coupon;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Coupons
{
    /// <summary>
    /// 券撤销核销记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponCancelUseRecord : LIDEntity
    {
        /// <summary>
        /// 待处理业务类型
        /// </summary>
        public CouponCancelUseRecordBusinessType Type { get; set; }
        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }
        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }
        #region 渠道ID相关
        /// <summary>
        /// 第三方ID【一级渠道ID】
        /// </summary>
        public string ThirdPartyID { get; set; }

        /// <summary>
        /// 第三方ID子项ID(比如优惠的奖励计划ID)【二级渠道ID】
        /// </summary>
        public string ThirdPartyItemID { get; set; }

        /// <summary>
        /// 事务ID【三级渠道ID】
        /// </summary>
        public string BussinessID { get; set; }

        /// <summary>
        /// 追踪ID【四级渠道ID】
        /// </summary>
        public string TraceID { get; set; }
        #endregion
        /// <summary>
        /// 撤销核销时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UseCancelTime { get; set; }
    }
}

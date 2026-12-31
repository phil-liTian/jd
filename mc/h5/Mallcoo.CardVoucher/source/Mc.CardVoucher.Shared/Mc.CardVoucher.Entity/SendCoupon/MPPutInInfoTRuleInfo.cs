using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity
{
    /// <summary>
    /// 记录发券之后 发券的详细信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MPPutInInfoTRuleInfo : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 后台发券模板ID
        /// </summary>
        [BsonElement(MPPutInCouponRule.MPPICRID)]
        public long MPPutInCouponRuleID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNumber { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 券ID
        /// </summary>
        [BsonElement(CardVoucherInfo.CVIID)]
        public long CardVoucherInfoID { get; set; }

        /// <summary>
        /// 券编号
        /// </summary>
        public string CouponRuleNo { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string CouponName { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        [BsonElement(CardVoucherRule.CVRID)]
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 是否启用（当判断数据有问题时(重复、无效)则状态改为false，当值为false时代表check失败不会发送券）
        /// </summary>
        public bool? IsEnable { get; set; }

        /// <summary>
        /// 是否已经发送
        /// </summary>
        public bool? IsSend { get; set; }

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool? IsSuccess { get; set; }

        /// <summary>
        /// 描述（重复用户、无效用户）
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public MPPutInInfoTRuleInfo()
        {
            CreateTime = DateTime.Now;
        }

    }
}

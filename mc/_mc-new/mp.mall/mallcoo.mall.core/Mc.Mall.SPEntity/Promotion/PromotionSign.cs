using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 活动报名记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PromotionSign : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///所在商城ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///活动ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        /// 活动参与人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        ///活动名称
        /// </summary>
        public string PromotionName { get; set; }

        /// <summary>
        ///报名人手机
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        ///报名会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 报名人姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 报名人头像
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        ///报名时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SignTime { get; set; }

        /// <summary>
        /// 是否已推送（是否已经推送过消息）
        /// </summary>
        public bool IsPush { get; set; }

        #region 报名审核相关

        /// <summary>
        /// 报名审核状态（null表示不需要审核）
        /// </summary>
        public AuditStatus? AuditStatus { get; set; }

        /// <summary>
        ///报名审核时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? AuditTime { get; set; }

        /// <summary>
        /// 报名审核操作人ID
        /// </summary>
        public long AuditOperatorID { get; set; }

        /// <summary>
        /// 报名审核操作人
        /// </summary>
        public string AuditOperator { get; set; }

        #region 报名自动审核相关
        /// <summary>
        /// 是否是自动审核的
        /// </summary>
        public bool IsAutoCheck { get; set; }
        #endregion

        #endregion

        #region 报名入场券核销相关
        /// <summary>
        ///报名入场券是否已核销
        /// </summary>
        public bool IsConsumed { get; set; }
        /// <summary>
        ///报名入场券核销时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ConsumeTime { get; set; }
        /// <summary>
        ///报名入场券核销操作人ID （一般是来自cmsuser表）
        /// </summary>
        public long ConsumeOperatorID { get; set; }
        /// <summary>
        ///报名入场券核销操作人
        /// </summary>
        public string ConsumeOperator { get; set; }

        #endregion

        /// <summary>
        /// 报名成功后领取的券ID（若没有成功则为0）
        /// </summary>
        public long CouponID { get; set; }


        /// <summary>
        /// 集团券码
        /// </summary>
        public string Vcode { get; set; }


        #region 报名单流转

        /// <summary>
        /// 状态
        /// 删除|-1          是已经被服务处理掉的有问题的报名单
        /// 冻结或禁用|0     是有问题的报名单，等待被后台服务处理
        /// 正常或启用|1     是正常且提交成功的报名单
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 扣减的积分值（正数）
        /// 若此值为0则表示没有扣除过积分
        /// </summary>
        public double DeductionBonus { get; set; }

        /// <summary>
        /// 唯一标识（GUID）（积分操作和发券操作的唯一单号, 只允许单次操作积分和发券）  
        /// </summary>
        public string IdentityID { get; set; }

        #endregion

        #region 报名字段值
        /// <summary>
        /// 报名字段值
        /// </summary>
        public List<PromotionSignFieldValue> PSingleFieldValueList { get; set; }
        #endregion

        #region 多场次相关

        /// <summary>
        /// 是否是多场次
        /// </summary>
        public bool IsMultiSession;

        /// <summary>
        /// 场次类型 1|单场次 2|多场次 3|周期场次
        /// </summary>
        public PromotionSessionType SessionType;


        /// <summary>
        ///场次开始时间,年月日时分（多场次的情况下）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SessionStartTime { get; set; }

        /// <summary>
        ///场次结束时间,年月日时分（多场次的情况下）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SessionEndTime { get; set; }

        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }             

        /// <summary>
        /// 1：老版本；2：新版本
        /// </summary>
        public int Version;

        /// <summary>
        /// 是否无效(false:有效;true:无效)
        /// </summary>
        public bool IsInValidate { get; set; }
        #endregion

        /// <summary>
        ///编辑时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 报名来源
        /// </summary>
        public SignSource SignSource { get; set; }


        /// <summary>
        ///  1.猫酷券系统  2.集团券系统(印力券)
        /// </summary>
        public int CouponSysType { get; set; }
        /// <summary>
        /// 是否付费会员报名
        /// </summary>
        public bool IsSvip { get; set; }
        /// <summary>
        /// 是否商户创建
        /// </summary>
        public bool IsMerchantCreation { get; set; } = false;
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; } = 0;
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 是否支持过期自动退
        /// </summary>
        public bool IsAutoExpiredRefund { get; set; } = false;
        /// <summary>
        /// 自动过期退款时间
        /// </summary>
        public DateTime? AutoExpiredTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public PromotionSign()
        {
            IsAutoCheck = false;
            Status = Status.Normal;
            CouponSysType = 1;
        }
    }
}

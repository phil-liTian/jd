#if Mc_ClientUser_Entity
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
#else
using Mallcoo.Lib.Enum;
#endif
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 会员积分变更历史，索引字段 MalID，UserID
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BonusHistoryUser : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///商家ID
        /// </summary>
        public long? ShopID { get; set; }
        /// <summary>
        ///用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 会员卡主键
        /// </summary>
        public long MallCardID { get; set; }

        ///会员卡No
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        ///外部编号（第三方会员卡编号）
        /// </summary>
        public string OpenCardNo { get; set; }

        /// <summary>
        /// 用户手机
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 积分时间（产生积分业务的时间）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BonusTime { get; set; }
        /// <summary>
        /// 外部单据号,积分操作关联业务唯一ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        ///积分动作
        /// </summary>
        public Enum.BonusAction BonusAction { get; set; }
        /// <summary>
        /// 积分渠道(相应的动作的渠道枚举值)
        /// </summary>
        public int BonusChannel { get; set; }
        /// <summary>
        /// 积分渠道名称
        /// </summary>
        public string BonusChannelName { get; set; }
        /// <summary>
        /// 应用渠道ID
        /// </summary>
        public string AppchannelID { get; set; }
        /// <summary>
        /// 应用渠道名称
        /// </summary>
        public string AppchannelName { get; set; }

        /// <summary>           
        ///动作名称
        /// </summary>
        public string ActionName { get; set; }

        /// <summary>
        ///积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 可用积分
        /// </summary>
        public double UsableBonus { get; set; }
        /// <summary>
        /// 实际积分
        /// </summary>
        public double RealBonus { get; set; }
        /// <summary>
        /// 是否属于积分退还（积分退还业务部触发升降级）
        /// </summary>
        public bool IsReturnBonus { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary> 
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary> 
        /// 客服备注
        /// </summary>
        public string KfDesc { get; set; }

        /// <summary>
        /// 预留拓展字段
        /// </summary>
        public string Other { get; set; }
        /// <summary>
        /// 计算时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CalculateTime { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }


        /// <summary>
        /// 订单单号
        /// </summary>
        public string Remark1 { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string Remark2 { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public string Remark3 { get; set; }
        /// <summary>
        /// 消费时间
        /// </summary>
        public string Remark4 { get; set; }
        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }

        /// <summary>
        /// 会员卡当前卡等级ID
        /// </summary>
        public long CardTypeID { get; set; }

        #region 积分审核字段
        /// <summary>
        /// 期望积分
        /// </summary>
        public double DesiredBonus { get; set; }
        /// <summary>
        /// 积分审核状态
        /// </summary>
        public BonusVerifyStatus? AuditStatus { get; set; }
        /// <summary>
        /// 积分审核时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? AuditorTime { get; set; }
        #endregion

        /// <summary>
        /// 数据状态
        /// </summary>
        public DataStatus DataStatus { get; set; }
        /// <summary>
        /// 作废时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? InvalidTime { get; set; }
        /// <summary>
        /// 备注(作废原因)
        /// </summary>
        public string InvalidDesc { get; set; }

        /// <summary>
        /// 业务积分清零时间(暂时仅作用于传参) 2022-12-21 CRM3.0定制项目
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? BusBonusClearTime { get; set; }

        /// <summary>
        /// 积分异步处理状态
        /// </summary>
        public BonusAsyncStatus? BonusAsyncStatus { get; set; }
        /// <summary>
        /// 构造函数
        /// </summary>
        public BonusHistoryUser()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
            IsReturnBonus = false;
            AuditStatus = Enum.BonusVerifyStatus.Normal;
            DataStatus = DataStatus.Normal;
        }
    }
}

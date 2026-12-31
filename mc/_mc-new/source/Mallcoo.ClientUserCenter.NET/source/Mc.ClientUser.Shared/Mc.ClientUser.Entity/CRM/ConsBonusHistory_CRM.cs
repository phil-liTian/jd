
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.CRM
{
    /// <summary>
    /// 消费积分历史
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ConsBonusHistory_CRM : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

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
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 集团名称
        /// </summary>
        public string GroupName { get; set; }
        /// <summary>
        /// 子集团ID
        /// </summary>
        public long SubGroupID { get; set; }
        /// <summary>
        /// 子集团名称
        /// </summary>
        public string SubGroupName { get; set; }
        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        #region 数据来源
        /// <summary>
        /// <summary>
        /// 应用一级渠道
        /// </summary>
        public string Channel1 { get; set; }
        /// <summary>
        /// 应用二级渠道
        /// </summary>
        public string Channel2 { get; set; }
        /// <summary>
        /// 应用三级渠道
        /// </summary>
        public string Channel3 { get; set; }
        /// <summary>
        /// 应用一级渠道名称
        /// </summary>
        public string Channel1Name { get; set; }
        /// <summary>
        /// 应用二级渠道
        /// </summary>
        public string Channel2Name { get; set; }
        /// <summary>
        /// 应用三级渠道
        /// </summary>
        public string Channel3Name { get; set; }
        /// <summary>
        /// 拓展渠道
        /// </summary>
        public string Expand { get; set; }

        #endregion

        /// <summary>
        ///商家ID
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 商户编号（ShopID、ShopCode）
        /// </summary>
        public string ShopCode { get; set; }

        /// <summary>
        ///用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        ///用户姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        ///会员卡No
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 用户手机
        /// </summary>
        public string Mobile { get; set; }

        #region 消费积分相关
        /// <summary>
        ///业态ID
        /// </summary>
        public int? CommercialTypeID { get; set; }

        /// <summary>   
        /// 业态名称
        /// </summary>
        public string CommercialTypeName { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 实际消费金额
        /// </summary>
        public double RealAmount { get; set; }
        /// <summary>
        /// 已退消费金额
        /// </summary>
        public double ReturnAmount { get; set; }
        /// <summary>
        /// 已退消费积分
        /// </summary>
        public double ReturnBonus { get; set; }
        /// <summary>
        /// 退货单lock
        /// </summary>
        public bool ReturnLock { get; set; }
        /// <summary>
        /// 退单状态
        /// </summary>
        public ConsRefundType ConsRefundType { get; set; }
        /// <summary>
        /// 是否参与满赠
        /// </summary>
        public bool IsJoinReturn { get; set; }
        /// <summary>
        /// 当前处理的退单ID
        /// </summary>
        public long CurrentReturnID { get; set; }

        /// <summary>
        /// 积分消费比例
        /// </summary>
        public double Scale { get; set; }
        /// <summary>
        ///内部交易编号
        /// </summary>
        public string TradeID { get; set; }
        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeNo { get; set; }
        /// <summary>
        /// 交易流水号（监听盒子生成的唯一的交易流水号）
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public string DeviceID { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? TradeTime { get; set; }
        /// <summary>
        /// 消费积分来源
        /// </summary>
        public ConsBonusOrigin ConsBonusOrigin { get; set; }
        #endregion

        ///// <summary>
        ///// 积分类型
        ///// </summary>
        //public BonusAction BonusAction { get; set; }
        /// <summary>
        /// 第三个CRM系统，是否拍照积分只使用审批功能
        /// </summary>
        public bool IsOnlyMark { get; set; }
        /// <summary>
        ///积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 实际积分
        /// </summary>
        public double RealBonus { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 预留拓展字段
        /// </summary>
        public string Other { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public ConsBonusHistory_CRM()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
            ReturnLock = false;
            IsJoinReturn = false;
            ConsRefundType = ConsRefundType.UnRefund;
        }
    }
}

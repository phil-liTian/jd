
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using Mc.ClientUser.Enum;

namespace Mc.ClientUser.Entity.CRM
{
    /// <summary>
    /// 会员积分变更历史，索引字段 MalID，UserID
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BonusHistoryUser_CRM : IAutoIncr<long>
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
        /// 设备类型
        /// </summary>
        //public OSType DeviceType { get; set; }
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
        /// 拓展渠道
        /// </summary>
        public string Expand { get; set; }

        #endregion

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
        public BonusAction BonusAction { get; set; }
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
        /// 描述
        /// </summary>
        public string Desc { get; set; }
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
        /// 构造函数
        /// </summary>
        public BonusHistoryUser_CRM()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
            IsReturnBonus = false;
        }
    }
}

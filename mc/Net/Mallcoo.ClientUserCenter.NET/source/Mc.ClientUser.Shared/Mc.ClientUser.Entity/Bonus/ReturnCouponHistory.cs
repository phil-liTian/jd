using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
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
    /// 退货退券记录单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ReturnCouponHistory : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        #region 单据部分

        /// <summary>
        /// 消费积分表关联ID
        /// </summary>
        public long ConsBonusHistoryID { get; set; }
        /// <summary>
        /// 退货退积分表关联ID
        /// </summary>
        public long ReturnBonusHistoryID { get; set; }
        /// <summary>
        /// 当前退单ID
        /// </summary>
        public long CurrentReturnID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 交易ID
        /// </summary>
        public string TradeID { get; set; }
        /// <summary>
        /// 渠道
        /// </summary>
        public ReturnChannelType Channel { get; set; }
        #endregion

        #region 券部分
        /// <summary>
        /// 券表关联ID集合
        /// </summary>
        public List<long> CouponIDList { get; set; }
        /// <summary>
        /// 券三级渠道ID集合
        /// </summary>
        public List<string> BussinessIDList { get; set; }
        /// <summary>
        /// 券差价
        /// </summary>
        public double CouponDifference { get; set; }

        #endregion

        #region 基础字段
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary> 
        public Status Status { get; set; }

        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public ReturnCouponHistory()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
            Channel = ReturnChannelType.Backstage;
        }
    }
}

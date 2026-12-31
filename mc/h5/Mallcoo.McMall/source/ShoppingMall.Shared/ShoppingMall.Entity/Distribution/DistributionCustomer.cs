using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Distribution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 分销客户表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DistributionCustomer : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 分销员编号
        /// </summary>
        public string DistributerNo { get; set; }

        /// <summary>
        /// 客户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 客户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 订单数据来源， 最新参与渠道， 取订单的订单来源转换
        /// </summary>
        public DisCustomerSource DataSource { get; set; }

        /// <summary>
        /// 最新交易时间，即Order的支付时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? PayTime { get; set; }

        /// <summary>
        /// 绑定开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BindingStartTime { get; set; }

        /// <summary>
        /// 绑定结束时间（已解绑时此字段为真实值）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BindingEndTime { get; set; }

        /// <summary>
        /// 绑定状态
        /// </summary>
        public DisBindingStatus BindingStatus { get; set; }

        #region other
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public DistributionCustomer()
        {
            CreateTime = DateTime.Now;
            UpdateTime = CreateTime;
            Status = Status.Normal;
        }
    }
}

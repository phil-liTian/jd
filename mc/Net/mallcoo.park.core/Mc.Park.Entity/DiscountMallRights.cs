using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 商场权益
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DiscountMallRights : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public int BusiType { get; set; }

        /// <summary>
        /// 主动缴费选项
        /// </summary>
        public List<DiscountMallRightsItem> Standard { get; set; }
        /// <summary>
        /// 无感支付选项
        /// </summary>
        public List<DiscountMallRightsItem> Nosec { get; set; }

        /// <summary>
        /// 是否开启【只有当前会员绑定的车辆】才可以使用权益支付
        /// </summary>
        public bool IsRightsUsedOnlyByMember { get; set; }

        /// <summary>
        /// 无感C端权益配置说明
        /// </summary>
        public string DeduContent { get; set; }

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
        /// 
        /// </summary>
        public DiscountMallRights()
        {
            UpdateTime = DateTime.Now;
        }
    }

    /// <summary>
    /// 优惠项
    /// </summary>
    public class DiscountMallRightsItem
    {
        /// <summary>
        /// 优惠编码OrderRecord
        /// </summary>

        public string OrderRecord { get; set; }
        /// <summary>
        /// 优惠开关
        /// </summary>

        public bool IsOpen { get; set; }
    }
}

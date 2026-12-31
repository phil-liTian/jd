using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 物流公司
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ExpressCompany : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 快递公司编号
        /// </summary>
        public string CompanyCode { get; set; }
        /// <summary>
        /// 快递公司名称
        /// </summary>
        public string CompanyName { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 微信运力Id
        /// </summary>
        public string WxDeliveryID { get; set; }

        /// <summary>
        /// 微信运力名称
        /// </summary>
        public string WxDeliveryName { get; set; }

        #region other
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 修改人编号
        /// </summary>
        public long UpdatorID { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Mc.Mall.Enum.Status Status { get; set; }
        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public ExpressCompany()
        {
            CreateTime = DateTime.Now;
            Status = Mc.Mall.Enum.Status.Normal;
        }
    }
}

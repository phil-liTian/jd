using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.XGCoupon
{
    /// <summary>
    /// 西瓜券明细
    /// </summary>
    [BsonIgnoreExtraElements]
    public class XGCouponDetail : Repository.IEntity.IAutoIncr<long>
    {
        public XGCouponDetail()
        {
            CreateTime = DateTime.Now;
            Status = Status.Normal;
        }


        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

     

        /// <summary>
        /// 西瓜券投放ID
        /// </summary>
        public long XGPutInID { get; set; }

        /// <summary>
        /// 券模板编号
        /// </summary>
        public string CouponCode { get; set; }

        /// <summary>
        /// 西瓜券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 是否为免费
        /// </summary>
        public bool IsFree { get; set; }


        /// <summary>
        /// 投放批次号
        /// </summary>
        public string PutInCode { get; set; }

        /// <summary>
        /// 核销商场
        /// </summary>
        public string VerifyMall { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }
}

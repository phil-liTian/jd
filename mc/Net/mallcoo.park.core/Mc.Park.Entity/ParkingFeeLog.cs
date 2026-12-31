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
    /// 查费记录 缴费成功后，查询停车费，记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ParkingFeeLog : IAutoIncr<long>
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
        /// 车场ID
        /// </summary>
        public long ParkID { get; set; }

        public string PlateNo { get; set; }

        /// <summary>
        /// 已支付的订单金额
        /// </summary>
        public double PayedOrderPrice { get; set; }

        /// <summary>
        /// 订单缴费时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime PayedTime { get; set; }

        /// <summary>
        /// 再次查费总金额
        /// </summary>
        public double TotalFee { get; set; }

        /// <summary>
        /// 再次查费待付金额
        /// </summary>
        public double ParkingFee { get; set; }

        /// <summary>
        /// 再次查费优惠金额
        /// </summary>
        public double FreeAmount { get; set; }
        
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public ParkingFeeLog()
        {
            //PayedTime = DateTime.Now;
            CreateTime = DateTime.Now;
        }
    }
}

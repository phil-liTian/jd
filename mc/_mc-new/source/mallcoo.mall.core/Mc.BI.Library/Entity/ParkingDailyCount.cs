using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.BI.Library.Entity
{
    /// <summary>
    /// 停车缴费
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ParkingDailyCount : BaseEntity
    {
        /// <summary>
        /// 停车缴费成功笔数
        /// </summary>
        public int? AmontTimes { get; set; }

        /// <summary>
        /// 实缴停车费金额
        /// </summary>
        public double? OrderPrice { get; set; }
    }
}

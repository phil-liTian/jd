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
    /// 券规则配置
    /// 1.常州环球港，当用户车辆停车时长小于等于临界点时，可用绑定列表内规则停车券；当用户车辆停车时长高于临界点时，可用另外绑定列表内规则停车券
    /// </summary>
    [BsonIgnoreExtraElements]
    public class HqgParkCouponSet : IAutoIncr<long>
    {
        /// <summary>
        /// ID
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

        /// <summary>
        /// 停车时长临界点X分钟 （分钟）
        /// </summary>
        public int Minute { get; set; }

        /// <summary>
        /// 规则id 小于等于临界点可用券规则
        /// </summary>
        public List<string> RuleIdsLteMinutes { get; set; }

        /// <summary>
        /// 规则id 大于临界点可用券规则
        /// </summary>
        public List<string> RuleIdsGtMinutes { get; set; }

        /// <summary>
        /// 券使用限制  1:每天x张|2:每次x张|0:不限
        /// </summary>
        public int CouponLimitType { get; set; }

        /// <summary>
        /// 券使用限制 设定每天使用张数
        /// </summary>
        public int CouponUseNumber { get; set; }

        /// <summary>
        /// 券使用限制 设定每次使用张数
        /// </summary>
        public int CouponUseNumberEveryTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public HqgParkCouponSet()
        {
            RuleIdsLteMinutes = new List<string>();
            RuleIdsGtMinutes = new List<string>();
            CreateTime = DateTime.Now;
            CouponUseNumber = 1;
            CouponUseNumberEveryTime = 1;
        }
    }
}

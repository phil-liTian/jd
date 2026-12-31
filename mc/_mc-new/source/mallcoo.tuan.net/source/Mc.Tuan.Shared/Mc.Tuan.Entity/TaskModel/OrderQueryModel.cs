using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity.TaskModel
{
    public class OrderQueryModel
    {
        public long MallId { get; set; }
        public DateTime? BeginCreateTime { get; set; }
        public DateTime? EndCreateTime { get; set; }
        public DateTime? BeginPayTime { get; set; }
        public DateTime? EndPayTime { get; set; }
        public string Id { get; set; }
        public string TuanId { get; set; }
        public string OrderStatus { get; set; }
        public string PayType { get; set; }
        public string Keyword { get; set; }
        public string OrderName { get; set; }
        public string TuanType { get; set; }
        public string GroupStatus { get; set; }
        public string ScoreStatus { get; set; }
        /// <summary>
        /// 活动Id
        /// </summary>
        public string ActivityId { get; set; }
        /// <summary>
        /// 拼单Id
        /// </summary>
        public string GId { get; set; }
        /// <summary>
        /// 用户Id
        /// </summary>
        public string UserId { get; set; }
        /// <summary>
        /// 发券状态
        /// </summary>
        public string SendCouponStatus { get; set; }
        
    }
}

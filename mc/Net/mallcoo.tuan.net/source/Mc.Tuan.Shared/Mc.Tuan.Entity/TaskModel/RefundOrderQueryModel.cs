using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity.TaskModel
{
    public class RefundOrderQueryModel
    {
        public long MallId { get; set; }
        public DateTime? BeginCreateTime { get; set; }
        public DateTime? EndCreateTime { get; set; }
        public DateTime? BeginRefundTime { get; set; }
        public DateTime? EndRefundTime { get; set; }
        public string Id { get; set; }
        public string TuanId { get; set; }
        public string OrderRefundStatus { get; set; }
        public string PayType { get; set; }
        public string Keyword { get; set; }
        public string OrderName { get; set; }
        public string TuanType { get; set; }
        public string OrderId { get; set; }
        public string ScoreRefundStatus { get; set; }
    }
}

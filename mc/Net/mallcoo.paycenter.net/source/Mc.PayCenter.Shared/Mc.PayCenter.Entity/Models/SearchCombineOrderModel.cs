using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Models
{
    public class SearchCombineOrderModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public int MallID { get; set; }

        /// <summary>
        /// key
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 支付状态
        /// </summary>
        public PayState PayState { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public string Channel { get; set; }

        /// <summary>
        /// 应用类型
        /// </summary>
        public int PayTarget { get; set; }
        /// <summary>
        /// 
        /// 开始时间(创建时间)
        /// </summary>
        public DateTime? StartCreateTime { get; set; }

        /// <summary>
        /// 结束时间(创建时间)
        /// </summary>
        public DateTime? EndCreateTime { get; set; }
        /// <summary>
        /// 支付合单订单号
        /// </summary>
        public string CombineOrderNo { get; set; }
    }
}

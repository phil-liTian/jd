using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Seckill
{
    /// <summary>
    /// 商户秒杀活动审批
    /// </summary>
    public class SeckillAuditRequest
    {

        /// <summary>
        /// 秒杀活动Id
        /// </summary>
        public long SeckillID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get;set; }

        /// <summary>
        /// 驳回理由
        /// </summary>
        public string RejectReason { get; set; }
    }
}

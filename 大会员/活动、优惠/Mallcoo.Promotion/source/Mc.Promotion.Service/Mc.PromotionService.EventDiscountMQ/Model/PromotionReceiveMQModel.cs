using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PromotionService.EventDiscountMQ.Model
{
    /// <summary>
    /// 领取结果
    /// </summary>
    public class PromotionReceiveMQModel
    {
        /// <summary>
        ///所在商城ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 优惠ID
        /// </summary>
        public long PromotionID { get; set; }
        /// <summary>
        /// 参数
        /// </summary>
        public string BusinessPara { get; set; }
        /// <summary>
        /// 领取人ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 总共领取数量
        /// </summary>
        public long TotalCount { get; set; }
        /// <summary>
        /// 领取成功数量
        /// </summary>
        public long ReceiveCount { get; set; }

    }
}

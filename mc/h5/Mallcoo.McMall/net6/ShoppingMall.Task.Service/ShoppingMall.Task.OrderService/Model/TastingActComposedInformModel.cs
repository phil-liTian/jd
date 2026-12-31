using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Model
{
    /// <summary>
    /// 酒局活动合成后消息通知任务 通知Model
    /// </summary>
    public class TastingActComposedInformModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 酒局活动ID（TastingActivity.ID）
        /// </summary>
        public long TaID { get; set; }

        /// <summary>
        /// 参与人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 合成时间
        /// </summary>
        public DateTime ComposedTime { get; set; }
    }
}

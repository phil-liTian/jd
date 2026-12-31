using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Business.Restaurant.RestaurantBus
{
    /// <summary>
    /// 商户排号状态
    /// </summary>
    public class ShopQueueDModel
    {
        public long ShopID { get; set; }

        /// <summary>
        /// 排号状态
        /// </summary>
        public ShopQueueStatus ShopQueueStatus { get; set; }

        /// <summary>
        /// 状态描述1
        /// </summary>
        public string StatusDesc1 { get; set; }

        /// <summary>
        /// 状态描述2
        /// </summary>
        public string StatusDesc2 { get; set; }

        public List<SeatDModel> SeatDModelList { get; set; }
    }

    public class SeatDModel
    {
        /// <summary>
        /// 座位类型名称
        /// </summary>
        public string SeatName { get; set; }
        /// <summary>
        /// 每座几人
        /// </summary>
        public string PersonNum { get; set; }
        /// <summary>
        /// 等待数
        /// </summary>
        public int WaitNum { get; set; }
        /// <summary>
        /// 当前叫号
        /// </summary>
        public string CurrentNum { get; set; }

    }
}

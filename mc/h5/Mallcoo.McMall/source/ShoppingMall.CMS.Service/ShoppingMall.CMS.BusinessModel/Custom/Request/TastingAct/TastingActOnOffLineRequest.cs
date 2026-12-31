using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 活动上下线操作接口入参
    /// </summary>
    public class TastingActOnOffLineRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 品鉴会活动ID
        /// </summary>
        public string TacID { get; set; }

        /// <summary>
        /// 上下线状态
        /// </summary>
        public TastingActOnlineState OnlineState { get; set; }
    }
}

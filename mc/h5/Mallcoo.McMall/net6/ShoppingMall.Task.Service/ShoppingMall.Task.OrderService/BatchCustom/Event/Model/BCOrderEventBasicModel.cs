using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.BatchCustom.Event.Model
{
    /// <summary>
    /// 团单推送事件基础对象
    /// </summary>
    public  class BCOrderEventBasicModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 下单人用户UserID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 团单单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单总额
        /// </summary>
        public decimal OrderAmount { get; set; }

        /// <summary>
        ///下单时间
        /// </summary>
        public string OrderTime { get; set; }

        /// <summary>
        /// 下单人昵称
        /// </summary>
        public string UserName { get;set; }

        /// <summary>
        /// 下单人手机号
        /// </summary>
        public string Mobile { get;set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public string PayType { get;set; }
    }
}

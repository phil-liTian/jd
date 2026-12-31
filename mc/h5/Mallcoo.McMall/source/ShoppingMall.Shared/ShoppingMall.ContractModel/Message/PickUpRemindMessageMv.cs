using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Message
{
    public class PickUpRemindMessageMv
    {
        /// <summary>
        /// 订单di
        /// </summary>
        public long OrderId { get; set; }
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 待提货商品
        /// </summary>
        public string ProductName { get; set; }
        /// <summary>
        /// 截止提货时间 格式 yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string PickupExpTime { get; set; }
        /// <summary>
        /// 自提点
        /// </summary>
        public string PickupAddress { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Model.Custom
{
    /// <summary>
    /// 分组实体
    /// </summary>
    public class GroupAddressModel
    {
        /// <summary>
        /// 收货人
        /// </summary>
        public string Receiver { get; set; }

        /// <summary>
        /// 收货人电话
        /// </summary>
        public string ReceiverPhone { get; set; }

        /// <summary>
        /// 所属省
        /// </summary>
        public string Province { get; set; }


        /// <summary>
        /// 所属城市ID
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 所属街区ID
        /// </summary>
        public string District { get; set; }


        /// <summary>
        /// 收货地址
        /// </summary>
        public string ReceiveAddress { get; set; }
    }
}

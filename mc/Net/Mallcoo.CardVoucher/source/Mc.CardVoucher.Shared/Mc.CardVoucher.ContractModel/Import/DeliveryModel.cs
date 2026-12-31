using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 投放点导入
    /// </summary>
    public class DeliveryModel
    {
        /// <summary>
        /// 导入投放的商户ID
        /// </summary>
        public string ShopID { get; set; }
        /// <summary>
        /// 投放名称
        /// </summary>
        public string DeliveryName { get; set; }

        /// <summary>
        /// 投放数量
        /// </summary>
        public string DeliveryCount { get; set; }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Order
{
    /// <summary>
    /// 订单列表查询请求参数
    /// </summary>
    public class OrderListParam : UserRequestBase
    {
        /// <summary>
        /// 查询数量
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 最后一次返回的ID
        /// </summary>
        public string PreviousID { get; set; }

        /// <summary>
        /// 分类ID列表
        /// </summary>
        public List<long> CategoryIDs { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNO { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public string OrderStatus { get; set; }
    }
}

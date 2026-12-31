using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Message
{
    /// <summary>
    /// 拼团成功/失败消息推送
    /// </summary>
    public class GroupMessageMv
    {
        /// <summary>
        /// 拼团订单ID
        /// </summary>
        public long GOrderID { get; set; }
    }
}

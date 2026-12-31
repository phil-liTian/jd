using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Model
{
    /// <summary>
    /// 虚拟订单退单消息
    /// </summary>
    public class VirtualRefundMsgModel
    {
        /// <summary>
        /// 第三方单号
        /// </summary>
        public string ThirdOrderId { get; set; }

        /// <summary>
        /// 订单类型
        /// </summary>
        public int Type { get; set; }


        /// <summary>
        /// 退单状态 20 退单成功  30 退单失败
        /// </summary>
        public int State { get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        public string FailMsg { get; set; }

        public VirtualRefundMsgModel()
        {
        }

        public VirtualRefundMsgModel(string thirdOrderId, int type, int state, string failMsg)
        {
            ThirdOrderId = thirdOrderId;
            Type = type;
            State = state;
            FailMsg = failMsg;
        }
    }
}

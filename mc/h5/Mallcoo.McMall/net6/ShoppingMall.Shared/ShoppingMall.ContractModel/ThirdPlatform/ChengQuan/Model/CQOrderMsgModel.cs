using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Model
{
    /// <summary>
    /// 订单消息实体
    /// </summary>
    public class CQOrderMsgModel
    {
        /// <summary>
        /// 第三方单号
        /// </summary>
        public string ThirdOrderId { get; set; }

        /// <summary>
        /// 订单类型
        /// </summary>
        public int Type {  get; set; }

        /// <summary>
        /// 订单状态 20 充值成功  30 充值失败
        /// </summary>
        public int State { get; set; }

        public CQOrderMsgModel()
        {
        }

        public CQOrderMsgModel(string thirdOrderId, int type, int state)
        {
            ThirdOrderId = thirdOrderId;
            Type = type;
            State = state;
        }
    }
}

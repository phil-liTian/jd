using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 酒窖转库接口 入参
    /// </summary>
    public class CellarChangeRequest: RequestModel
    {
        /// <summary>
        /// 酒窖ID
        /// </summary>
        public long CellarID { get; set; }

        /// <summary>
        /// 转库数量 （可能存在部分转库）
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 寄存方式唯一标识
        /// </summary>
        public string DepositUniqueID { get; set; }

        /// <summary>
        /// 订阅消息 用户授权Id
        /// </summary>
        public string MsgAuthApplyId { get; set; }
    }
}

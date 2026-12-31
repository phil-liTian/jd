using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.MallcooPayOrder.Service.ContractModel
{
    public class AddUUIDTaskRequest : RequestModel, ISearchKey
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// UUID 未登录用户自动生成 根据手机特征码生成
        /// </summary>
        public string UUID { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{UID}_{UUID}";
        }
    }

    public class CreateOrderModel
    {
        /// <summary>
        /// 买单 订单id
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 支付中心订单id
        /// </summary>
        public string PayOrderID { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class AddUUIDTaskResponse : Mc.MallcooPayOrder.Service.ContractModel.ResponseModel<CreateOrderModel>
    {

    }
}

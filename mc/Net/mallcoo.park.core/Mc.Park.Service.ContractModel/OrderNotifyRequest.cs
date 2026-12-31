using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Mc.Park.Service.ContractModel
{
    public class OrderNotifyRequest : RequestModel
    {
        /// <summary>
        /// 订单的信息
        /// </summary>
        public string OrderStr { get; set; }
    }

    public class OrderNotifyResponse : ResponseModel
    {

    }
}

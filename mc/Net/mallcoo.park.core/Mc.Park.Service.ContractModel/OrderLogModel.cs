using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class OrderLogModel
    {
        /// <summary>        
        /// 操作说明        
        /// </summary>        
        public string OperationDesc { get; set; }

        /// <summary>        
        /// 创建时间        
        /// </summary>        
        public DateTime CreateTime { get; set; }
    }

    public class OrderLogRequest : RequestModel, ISearchKey
    {
        public string OrderTradeNo { get; set; }

        public string GetSearchKey()
        {
            return $"{OrderTradeNo}";
        }
    }

    public class OrderLogResponse : ResponseModel<List<OrderLogModel>>
    {

    }
}
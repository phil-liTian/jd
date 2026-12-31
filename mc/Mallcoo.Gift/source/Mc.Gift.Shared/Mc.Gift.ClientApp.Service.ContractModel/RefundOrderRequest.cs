using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 退款
    /// </summary>
    public  class RefundOrderRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 订单Id
        /// </summary>
        public long OrderId { get; set; }
        /// <summary>
        /// 退款
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 退款原因
        /// </summary>
        public string Reason { get; set; }
        /// <summary>
        /// 来源
        /// </summary>
        public DataSource DataSource { get; set; } = DataSource.Web;
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID};OrderId:{OrderId}";
        }
    }
}

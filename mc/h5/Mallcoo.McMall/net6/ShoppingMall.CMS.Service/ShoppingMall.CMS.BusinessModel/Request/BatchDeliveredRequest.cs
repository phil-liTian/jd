using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 批量确认退款接口入参
    /// </summary>
    public class BatchDeliveredRequest: Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 退款单id集合
        /// </summary>
        public List<long> IdList { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        public BatchDeliveredRequest()
        {
            IdList = new List<long>();
        }

    }
}

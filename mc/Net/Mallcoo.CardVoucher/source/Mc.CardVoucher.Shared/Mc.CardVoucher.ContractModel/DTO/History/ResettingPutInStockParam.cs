using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 重置投放的库存接口参数
    /// </summary>
    public class ResettingPutInStockParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 投放ID
        /// </summary>
        public long id { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallID { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long userID { get; set; }

        /// <summary>
        /// 操作人姓名
        /// </summary>
        public string userName { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public ResettingPutInStockParam()
        {
        }
    }
}

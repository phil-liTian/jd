using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 检查是否可以团购撤销接口参数
    /// </summary>
    public class CheckGroupbuyCancelParam : Raven.Rpc.IContractModel.RequestModel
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
        /// 事务ID
        /// </summary>
        public string BussinessID { get; set; }
    }
}

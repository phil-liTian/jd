using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.TuanDetail
{
    /// <summary>
    /// 退款说明请求
    /// </summary>
    public class RefundReadmeRequest : RequestModel
    {
        /// <summary>
        /// 商场编号
        /// </summary>
        public long MallId { get; set; }
    }
}

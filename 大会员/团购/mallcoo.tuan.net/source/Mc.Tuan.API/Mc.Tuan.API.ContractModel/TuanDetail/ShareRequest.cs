using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.TuanDetail
{
    /// <summary>
    /// 分享信息请求
    /// </summary>
    public class ShareRequest : RequestModel
    {
        /// <summary>
        /// 商场编号
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 团购编号
        /// </summary>
        public long TuanId { get; set; }
    }
}

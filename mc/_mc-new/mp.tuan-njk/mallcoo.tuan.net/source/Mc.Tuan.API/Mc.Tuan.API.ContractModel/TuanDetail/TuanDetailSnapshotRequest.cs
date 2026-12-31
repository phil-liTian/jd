using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.TuanDetail
{
    /// <summary>
    /// 团购详情快照请求
    /// </summary>
    public class TuanDetailSnapshotRequest : TuanDetailRequest
    {
        /// <summary>
        /// 团购版本
        /// </summary>
        public int Version { get; set; }
    }
}

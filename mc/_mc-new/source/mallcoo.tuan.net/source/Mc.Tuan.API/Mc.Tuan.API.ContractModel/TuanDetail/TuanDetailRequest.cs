using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.TuanDetail
{
    /// <summary>
    /// 团购详情页请求
    /// </summary>
    public class TuanDetailRequest : DiagRequest
    {
        /// <summary>
        /// 商场编号
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 团购编号
        /// </summary>
        public long TuanId { get; set; }
        /// <summary>
        /// 用户编号
        /// </summary>
        public long? UserId { get; set; }
        /// <summary>
        /// 拼团Id
        /// </summary>
        public long GroupId { get; set; }
        /// <summary>
        /// 是否拼单
        /// </summary>
        public bool IsGroupOrder { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        public int? DataSource { get; set; }
    }
}

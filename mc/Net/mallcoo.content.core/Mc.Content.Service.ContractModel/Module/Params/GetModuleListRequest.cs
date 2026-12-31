using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Content.Service.ContractModel.Module.Params
{
    /// <summary>
    /// 获取服务模块列表入参
    /// </summary>
    public class GetModuleListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 状态（0查询所有；1查询Status=1的）
        /// </summary>
        public int Status { get; set; } = 0;

        /// <summary>
        /// 页码（默认1）
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 每页条数（默认20）
        /// </summary>
        public int PageSize { get; set; } = 20;
    }
}
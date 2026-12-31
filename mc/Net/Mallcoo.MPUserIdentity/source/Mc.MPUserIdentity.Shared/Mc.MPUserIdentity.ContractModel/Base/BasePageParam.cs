using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.MPUserIdentity.ContractModel
{
    /// <summary>
    /// 基础分页参数
    /// </summary>
    public class BasePageParam : BaseParam
    {
        /// <summary>
        /// 条数
        /// </summary>
        public int PageSize { get; set; } = 10;
        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; } = 1;
    }
}

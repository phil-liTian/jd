using Mc.MPUserIdentity.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.ContractModel.Backstage
{
    /// <summary>
    /// 查询站点列表
    /// </summary>
    public class GetSiteListParam: BaseParam
    {
        /// <summary>
        /// 站点名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 是否查询所有
        /// </summary>
        public bool IsSearchAll { get; set; }

    }
}

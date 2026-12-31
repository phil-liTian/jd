using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.ContractModel.Params
{
    /// <summary>
    /// 模糊搜索用户入参
    /// </summary>
    public class SearchCMSUserParam : BaseParam
    {
        /// <summary>
        /// 账号关键字
        /// </summary>
        public long Key { get; set; }
        /// <summary>
        /// 查询数量，默认10个
        /// </summary>
        public int SearchCount { get; set; } = 10;
    }
}

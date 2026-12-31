using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.XFZS
{
    /// <summary>
    /// DivScenario 接口入参
    /// </summary>
    public class DivScenarioRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户输入内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 会话ID
        /// </summary>
        public string SessionID { get; set; }

        /// <summary>
        /// 场景Id
        /// </summary>
        public string ScenarioIdNo { get; set; }
    }
}

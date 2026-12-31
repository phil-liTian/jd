using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.MemberPro.ContractModel.MP.Config
{
    /// <summary>
    /// 规格名称自动补全接口入参
    /// </summary>
    public class AutoSkuDDlRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 关键字
        /// </summary>
        public string Keyword { get; set; }
    }
}

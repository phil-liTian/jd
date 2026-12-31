using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.MemberPro.ContractModel.MP.Config
{
    /// <summary>
    /// 卡级名称自动补全 接口入参
    /// </summary>
    public class AutoCardLevelDDlRequest : BaseRequest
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

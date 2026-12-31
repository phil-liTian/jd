using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel
{
    /// <summary>
    /// 招商银行授权信息
    /// </summary>
    public class CmbchinaAuthInfoModel
    {
        /// <summary>
        /// mallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 招商银行商户号
        /// </summary>
        public string AppID { get; set; }
        /// <summary>
        /// 招商银行秘钥
        /// </summary>
        public string AppSecrect { get; set; }
    }
}

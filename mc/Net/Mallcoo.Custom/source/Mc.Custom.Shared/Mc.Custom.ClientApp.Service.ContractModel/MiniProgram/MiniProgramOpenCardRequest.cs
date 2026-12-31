using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MiniProgram
{
    public class MiniProgramOpenCardRequest : RequestModel
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 加密算法的初始向量
        /// </summary>
        public string Iv { get; set; }

        /// <summary>
        /// 加密数据
        /// </summary>
        public string EencryptedData { get; set; }

        /// <summary>
        /// 加密SessionKey
        /// </summary>
        public string SessionKey { get; set; }

        /// <summary>
        /// 重定向页面
        /// </summary>
        public string RedirectUrl { get; set; }

        /// <summary>
        /// OpenID
        /// </summary>
        public string  OpenID { get; set; }
    }
}

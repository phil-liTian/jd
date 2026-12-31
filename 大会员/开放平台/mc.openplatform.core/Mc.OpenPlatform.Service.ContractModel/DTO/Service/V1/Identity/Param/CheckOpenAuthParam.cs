using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.Identity
{
    /// <summary>
    /// CheckOpenAuthParam
    /// </summary>
    public class CheckOpenAuthParam:BaseParam
    {
        /// <summary>
        /// ClientName
        /// </summary>
        public string ClientName { get; set; }

        /// <summary>
        /// 接口名称（包含版本号）
        /// </summary>
        public string APIName { get; set; }

        /// <summary>
        /// AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public string MallID { get; set; }
        /// <summary>
        /// PublicKey
        /// </summary>
        public string PublicKey { get; set; }

        /// <summary>
        /// TimeStamp
        /// </summary>
        public string TimeStamp { get; set; }

        /// <summary>
        /// Sign
        /// </summary>
        public string Sign { get; set; }

        /// <summary>
        /// JsonData
        /// </summary>
        public string JsonData { get; set; }

        /// <summary>
        /// Host
        /// </summary>
        public string Host { get; set; }

        /// <summary>
        /// TraceID
        /// </summary>
        public string TraceID { get; set; }

    }
}

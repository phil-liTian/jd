using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 京东聚合账单结果集
    /// </summary>
    public class JdABillDownLoadResult
    {
        /// <summary>
        /// 下载地址
        /// </summary>
        [JsonProperty("downloadUrl")]
        public string DownloadUrl { get; set; }
    }
}

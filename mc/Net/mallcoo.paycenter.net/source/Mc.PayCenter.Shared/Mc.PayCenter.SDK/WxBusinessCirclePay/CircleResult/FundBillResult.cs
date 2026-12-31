using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay.CircleResult
{
    public class FundBillResult
    {
        /// <summary>
        /// 哈希类型,原始账单（gzip需要解压缩）的摘要值，用于校验文件的完整性。
        /// </summary>
        public string hash_type { get; set; }

        /// <summary>
        /// 哈希值,原始账单（gzip需要解压缩）的摘要值，用于校验文件的完整性。 
        /// </summary>
        public string hash_value { get; set; }

        /// <summary>
        /// 账单下载地址,供下一步请求账单文件的下载地址，该地址30s内有效。 
        /// </summary>
        public string download_url { get; set; }
    }
}

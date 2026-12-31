using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay.CircleResult
{
    /// <summary>
    /// 商户资金账单
    /// </summary>
    public class MerchantFundFlowBillDownLoadResult
    {
        /// <summary>
        /// 下载信息总数
        /// </summary>
        public int download_bill_count { get; set; }
        /// <summary>
        /// 下载信息明细
        /// </summary>
        public List<MerchantDownLoadBillDetail> download_bill_list { get; set; }
    }
    /// <summary>
    /// 下载信息明细
    /// </summary>
    public class MerchantDownLoadBillDetail
    {
        /// <summary>
        /// 账单文件序号
        /// </summary>
        public int bill_sequence { get; set; }

        /// <summary>
        /// 哈希类型 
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

        /// <summary>
        /// 加密密钥,加密账单文件使用的加密密钥。密钥用商户证书的公钥进行加密，然后进行Base64编码 
        /// </summary>
        public string encrypt_key { get; set; }
        /// <summary>
        /// 随机字符串
        /// </summary>
        public string nonce { get; set; }
    }
}

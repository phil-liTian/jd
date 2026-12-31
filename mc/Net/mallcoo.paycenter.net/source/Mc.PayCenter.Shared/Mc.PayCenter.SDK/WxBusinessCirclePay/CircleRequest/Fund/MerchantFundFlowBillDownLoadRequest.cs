using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay.Request
{
    public class MerchantFundFlowBillDownLoadRequest
    {
        /// <summary>
        /// 账单日期，格式YYYY-MM-DD 仅支持三个月内的账单下载申请。
        /// </summary>
        public string bill_date { get; set; }
        /// <summary>
        /// 资金账户类型,ALL：所有账户 
        /// </summary>
        public long account_type { get; set; }

        /// <summary>
        ///压缩类型,不填则默认是数据流 枚举值：GZIP：返回格式为.gzip的压缩包账单
        /// </summary>
        public string tar_type { get; set; }

        /// <summary>
        ///加密算法,AEAD_AES_256_GCM：AEAD_AES_256_GCM加密算法 
        /// </summary>
        public string algorithm { get; set; }
    }
}

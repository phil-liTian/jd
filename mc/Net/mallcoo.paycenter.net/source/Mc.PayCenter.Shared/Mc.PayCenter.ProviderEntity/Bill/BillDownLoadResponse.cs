using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.ProviderEntity
{
    /// <summary>
    /// 账单下载返回参数
    /// </summary>
    public class BillDownLoadResponse
    {
        /// <summary>
        /// 是否成功	
        /// </summary>
        public bool IsSuccess { get; set; }
        /// <summary>
        /// 微信结果	
        /// </summary>
        public string WxResult { get; set; }
        /// <summary>
        /// 京东聚合支付结果	
        /// </summary>
        public string JdAResult { get; set; }
    }
}

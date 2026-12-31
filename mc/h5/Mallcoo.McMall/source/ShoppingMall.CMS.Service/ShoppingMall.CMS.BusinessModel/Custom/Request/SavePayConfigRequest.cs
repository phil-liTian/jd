using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 保存线下支付配置
    /// </summary>
    public class SavePayConfigRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 收款户名
        /// </summary>
        public string AccountName { get; set; }

        /// <summary>
        /// 收款账号
        /// </summary>
        public string AccountNbr { get; set; }

        /// <summary>
        /// 银行
        /// </summary>
        public string Bank { get; set; }


        /// <summary>
        /// 收款网点地址
        /// </summary>
        public string BankAddr { get; set; }

        /// <summary>
        /// 提醒文案
        /// </summary>
        public string CopyWriter { get; set; }

        /// <summary>
        /// 有效时间 （小时）
        /// </summary>
        public decimal ValidTime { get; set; }
    }
}

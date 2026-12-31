using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 获取线下打款配置
    /// </summary>
    public class PayConfigModel
    {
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
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 线下汇款金额
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// 线下汇款状态 0| 无意义 1| 待汇款 100|待审核 110|确认打款
        /// </summary>
        public int RemitStatus { get; set; }
    }
}

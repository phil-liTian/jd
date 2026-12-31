using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business.Model.Customs
{
    public class CustomsNotifyBody
    {
        /// <summary>
        /// 申报订单的订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 海关发起请求时，平台接收的会话ID。
        /// </summary>
        public string SessionID { get; set; }

        /// <summary>
        /// 调用时的系统时间(时间戳)
        /// </summary>
        public string ServiceTime { get; set; }
    }
}

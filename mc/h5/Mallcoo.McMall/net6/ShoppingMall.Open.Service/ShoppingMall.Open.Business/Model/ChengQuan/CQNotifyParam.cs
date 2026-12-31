using ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business.Model.ChengQuan
{
    public class CQNotifyParam:CQBaseRequest
    {
        /// <summary>
        /// 业务订单号
        /// </summary>
        public string order_no { get; set; }

        /// <summary>
        /// 订单状态(SUCCESS 成功，FAILURE 失败) 
        /// </summary>
        public string state { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business.Model.XiGuaCoupon
{
    /// <summary>
    /// 西瓜券发货结果
    /// </summary>
    public class XGResponse
    {
        /// <summary>
        /// 成功返回0，代表通知成功
        /// </summary>
        public int code { get; set; } = 0;

        /// <summary>
        /// 描述信息
        /// </summary>
        public string message { get;set; }  
    }
}

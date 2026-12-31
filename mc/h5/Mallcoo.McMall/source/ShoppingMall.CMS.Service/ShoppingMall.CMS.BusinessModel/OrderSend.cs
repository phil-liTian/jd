using Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 订单收货
    /// </summary>
    public class OrderSend
    {        
        /// <summary>
        ///  快递公司Id
        /// </summary>
        public long ExpressCompanyID { get; set; }

        /// <summary>
        /// 快递编号
        /// </summary>
        public string ExpressNo { get; set; }

        public void Valid()
        {
            if (string.IsNullOrWhiteSpace(this.ExpressNo))
            {
                throw new Exception("快递编号为空");
            }
            if (this.ExpressCompanyID <= 0)
            {
                throw new Exception("快递公司不存在");
            }
        }
    }
}

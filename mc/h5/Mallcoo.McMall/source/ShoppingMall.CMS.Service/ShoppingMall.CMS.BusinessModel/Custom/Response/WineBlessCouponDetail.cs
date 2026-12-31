using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    public class WineBlessCouponDetail
    {
        /// <summary>
        /// 收下祝福得券数量
        /// </summary>
        public long AcceptBlessCouponCount { get; set; }

        /// <summary>
        /// 发出祝福得券数量
        /// </summary>
        public long SendBlessCouponCount { get; set; }
    }
}

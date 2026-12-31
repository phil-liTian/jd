using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.WebApi.ContractModel.V1.Stocks
{
    /// <summary>
    /// 同步指定商场券模板接口入参
    /// </summary>
    public class AsyncStockByMallParam : BaseParam
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }
}

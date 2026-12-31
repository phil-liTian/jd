using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.WebApi.ContractModel.V1.Stocks
{
    public class AsyncStockJoinShopParam : BaseParam
    {
        /// <summary>
        /// 所属商场
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 微信券批次
        /// </summary>
        public string StockID { get; set; }

    }
}
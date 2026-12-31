using Mc.Promotion.Service.ContractModel.Activity.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Promotion.Service.ContractModel.Activity.Param
{
    /// <summary>
    /// 促销返回
    /// </summary>
    public class MarketResponse:ResponseModel<MarketModelItem>
    {
    }

    public class MarketModelItem
    {
        /// <summary>
        /// 总记录数量
        /// </summary>
        public long TotalCount { get; set; }
        /// <summary>
        /// 记录数据
        /// </summary>
        public List<MarketModel> MarketModels { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class HasMarketResponse : ResponseModel<MarketItem> { }
}

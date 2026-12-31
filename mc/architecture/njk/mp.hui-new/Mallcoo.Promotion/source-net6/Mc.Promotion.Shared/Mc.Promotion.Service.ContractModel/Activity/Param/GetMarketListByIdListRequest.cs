using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Promotion.Service.ContractModel.Activity.Param
{
    public class GetMarketListByIdListRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 查询促销数据
        /// </summary>
        public List<MarketListItem> MarketItemList { get; set; }
        /// <summary>
        /// 默认查所有【1、有效；】
        /// </summary>
        public int Status { get; set; } = 0;

    }

    /// <summary>
    /// 查询促销数据
    /// </summary>
    public class MarketListItem
    {
        /// <summary>
        /// 促销类型[1、活动；2、优惠]
        /// </summary>
        public int MarketType { get; set; } = 1;
        /// <summary>
        /// Id集合
        /// </summary>
        public List<long> IdList { get; set; }
    }


    public class GetMarketListByIdListResponse:ResponseModel<List<GetMarketListByIdListItem>> { }

    /// <summary>
    /// 
    /// </summary>
    public class GetMarketListByIdListItem: GetConsumeCardListModel
    {
        /// <summary>
        /// 状态[-1、删除；0、禁用；1、启用]
        /// </summary>
        public int Status { get; set; }
    }

}

using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Tuan.API.ContractModel.TuanMarket
{
    /// <summary>
    /// id集合查询
    /// </summary>
    public class GetMarketListByIdListRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 促销类型[3、团购；]
        /// </summary>
        public int MarketType { get; set; } = 1;
        /// <summary>
        /// Id集合
        /// </summary>
        public List<long> IdList { get; set; }
        /// <summary>
        /// 默认查所有【1、有效；】
        /// </summary>
        public int Status { get; set; } = 0;
    }

    public class GetMarketListByIdListResponse : ResponseModel<List<GetMarketListByIdListItem>> { }

    /// <summary>
    /// 因要和卡片返回一样，所以直接继承卡片实体，然后做新增字段
    /// </summary>
    public class GetMarketListByIdListItem: GetConsumeCardListModel
    {
        /// <summary>
        /// 状态[-1、删除；0、禁用；1、启用]
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// [3、团购；4、拼团；5、秒杀]
        /// </summary>
        public int ShowMarketType { get;set; }
    }
}

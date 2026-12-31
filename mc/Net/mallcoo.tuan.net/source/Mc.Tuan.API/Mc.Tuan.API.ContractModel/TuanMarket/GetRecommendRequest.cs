using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Tuan.API.ContractModel.TuanMarket
{
    public class GetRecommendRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 促销类型[3、团购；4、拼团；5、秒杀]
        /// </summary>
        public int MarketType { get; set; } = 3;
        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; } = 1;
        /// <summary>
        /// 每页数据
        /// </summary>
        public int PageSize { get; set; } = 10;
    }

    public class GetRecommendPageListResponse: ResponseModel<GetRecommendListResponse> { }

    public class GetRecommendListResponse 
    { 
        /// <summary>
        /// 总数量
        /// </summary>
        public long TotalCount { get; set; }
        /// <summary>
        /// 记录
        /// </summary>
        public List<GetRecommendListItem> Items { get; set; }
    }

    
    public class GetRecommendListItem
    {
        /// <summary>
        /// 促销类型[3、团购；4、拼团；5、秒杀]
        /// </summary>
        public int MarketType { get; set; }
        /// <summary>
        /// id
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 业务名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 有效期
        /// </summary>
        public string EffectTime { get; set; }

    }

}

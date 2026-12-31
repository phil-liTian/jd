using Mc.Tuan.Enum;
using System;
using System.Collections.Generic;

namespace Mc.Tuan.API.ContractModel
{
    public class GetGoodsLimitActivityListResult : ResponseModel<GoodsLimitActivityListResultModel>
    {

    }


    public class GoodsLimitActivityListResultModel
    {
        /// <summary>
        /// 活动列表
        /// </summary>
        public List<GoodsLimitActivityResultModel> ActivityList { get; set; }

        /// <summary>
        /// 记录条数
        /// </summary>
        public long Count { get; set; }
    }

    public class GoodsLimitActivityResultModel
    {
        /// <summary>
        /// 团购ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 活动分类
        /// </summary>
        public TuanActivityType Type { get; set; }
        /// <summary>
        /// 标签名称
        /// </summary>
        public string TagName { get; set; }
        /// <summary>
        /// 参加活动商品数量
        /// </summary>
        public int GoodsNumber { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}

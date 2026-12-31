using Raven.Rpc.IContractModel;
using System.Collections.Generic;

namespace Mc.Custom.ClientApp.Service.ContractModel.Internal
{
    /// <summary>
    /// 查询 - Request
    /// </summary>
    public class GetEShopGoodsModelRequest : RequestModel
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// CategoryID
        /// </summary>
        public string CategoryID { get; set; }

        /// <summary>
        /// 类型 0全部 1团购  2礼品
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// PageIndex
        /// </summary>
        public int PageIndex { get; set; } = 1;
        /// <summary>
        /// PageSize
        /// </summary>
        public int PageSize { get; set; } = 10;

        //
        // 摘要:
        //     对展示进行过滤
        public bool? ShowLimit { get; set; } = true;
    }

    /// <summary>
    /// 查询 - Response
    /// </summary>
    public class GetEShopGoodsModelResponse : ResponseModel<EShopGoodsListModel>
    {

    }

    /// <summary>
    /// EShopGoodsListModel
    /// </summary>
    public class EShopGoodsListModel
    {
        public List<EShopGoodsModel> TuanList { get; set; }

        public List<EShopGoodsModel> GiftList { get; set; }

        public List<EShopGoodsModel> GiftChildList { get; set; }

        public int Count { get; set; }
    }

    /// <summary>
    /// EShopGoodsModel
    /// </summary>
    public class EShopGoodsModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 图片
        /// </summary>
        public string BigImage { get; set; }


        /// <summary>
        /// 图片
        /// </summary>
        public string BImage { get; set; }

        /// <summary>
        /// 小图
        /// </summary>
        public string SmallImage { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public string StartTime { get; set; }

        /// <summary>
        /// 兑换开始时间
        /// </summary>
        public string ExchangeStartTime { get; set; }

        /// <summary>
        /// 兑换结束时间
        /// </summary>
        public string ExchangeEndTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public string EndTime { get; set; }

        /// <summary>
        /// 是否提醒
        /// </summary>
        public bool IsRemind { get; set; } = false;

        /// <summary>
        /// 价格
        /// </summary>
        public double Price { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public double Weight { get; set; }

        /// <summary>
        /// 是否是礼品
        /// </summary>
        public bool IsGift { get; set; }
    }
}

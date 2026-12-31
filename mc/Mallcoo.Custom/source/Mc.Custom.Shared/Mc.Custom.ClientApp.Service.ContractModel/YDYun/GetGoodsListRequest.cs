using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.YDYun
{
    public class GetGoodsListRequest : RequestModel, ISearchKey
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
        /// 类型 0全部 1团购  2礼品 3 活动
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


        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }


    /// <summary>
    /// 查询 - Response
    /// </summary>
    public class GetGoodsModelResponse : ResponseModel<List<GetGoodsModel>>
    {

    }
    /// <summary>
    /// EShopGoodsModel
    /// </summary>
    public class GetGoodsModel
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
        /// 结束时间
        /// </summary>
        public string EndTime { get; set; }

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

        /// <summary>
        /// 是否是团购
        /// </summary>
        public bool IsTuan { get; set; }

        /// <summary>
        /// 是否是活动
        /// </summary>
        public bool IsActivity { get; set; }
    }



    public class GetDiscoverListRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 礼品分类
        /// </summary>
        public string GCID { get; set; } 

        /// <summary>
        /// 活动分类ID
        /// </summary>
        public string ACID { get; set; }

        /// <summary>
        /// PageIndex
        /// </summary>
        public int PageIndex { get; set; } = 1;
        /// <summary>
        /// PageSize
        /// </summary>
        public int PageSize { get; set; } = 10;


        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }


    /// <summary>
    /// 查询 - Response
    /// </summary>
    public class GetDiscoverModelResponse : ResponseModel<List<GetDiscoverModel>>
    {

    }
    /// <summary>
    /// EShopGoodsModel
    /// </summary>
    public class GetDiscoverModel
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
        /// 结束时间
        /// </summary>
        public string EndTime { get; set; }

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

        /// <summary>
        /// 是否是活动
        /// </summary>
        public bool IsActivity { get; set; }

        /// <summary>
        /// 状态（1:即将开始，2:进行中，3:已结束）
        /// </summary>
        public int State { get; set; }
    }


}

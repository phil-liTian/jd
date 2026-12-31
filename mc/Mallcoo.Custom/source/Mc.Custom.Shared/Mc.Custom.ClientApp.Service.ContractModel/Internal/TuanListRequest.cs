using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Internal
{
    public class TuanListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 分类编号
        /// </summary>
        public string CategoryID { get; set; }

        /// <summary>
        /// 分类编号
        /// </summary>
        public long[] CatIDs { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public int? pageIndex { get; set; } = 1;

        /// <summary>
        /// 页面大小
        /// </summary>
        public int? pageSize { get; set; } = 10;

        /// <summary>
        /// 是否分页
        /// </summary>
        public bool paging { get; set; }

        /// <summary>
        /// 团购名称
        /// </summary>
        public string TuanName { get; set; }

        /// <summary>
        /// 搜索关键字
        /// </summary>
        public string KeyWord { get; set; }

        /// <summary>
        /// 对展示是否过滤
        /// （只过滤出有效数据，排除过期数据）
        /// </summary>
        public bool? ShowLimit { get; set; } = false;

        ///// <summary>
        ///// 是否降序排序
        ///// </summary>
        //public bool IsOrderByDescending { get; set; } = false;

        ///// <summary>
        ///// 排序字段
        ///// </summary>
        //public string OrderBy { get; set; }

        ///// <summary>
        ///// 价格排序字段
        ///// null:没有排序，0:升序，1:降序
        ///// </summary>
        //public string OrderByPrice { get; set; }

        /// <summary>
        /// 团购排序查询条件，默认最热
        /// </summary>
        public TuanSort TuanSort { get; set; }
    }

    public enum TuanSort
    {
        [Description("未知")] None,
        [Description("默认权重，创建时间")] Hot,
        [Description("创建时间，倒序")] Newest,
        [Description("创建时间，顺序")] oldest,
        [Description("价格，从高到低")] PriceDown,
        [Description("价格，从低到高")] PriceUp,
    }

    /// <summary>
    /// 查询 - Response
    /// </summary>
    public class TuanListModelResponse : ResponseModel<TuanListModel>
    {

    }

    /// <summary>
    /// EShopGoodsListModel
    /// </summary>
    public class TuanListModel
    {
        public List<TuanModel> TuanList { get; set; }

        public int Count { get; set; }
    }

    /// <summary>
    /// EShopGoodsModel
    /// </summary>
    public class TuanModel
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
        /// 是否提醒
        /// </summary>
        public bool IsRemind { get; set; } = false;

        /// <summary>
        /// 价格
        /// </summary>
        public double Price { get; set; }

        /// <summary>
        /// 市场价
        /// </summary>
        public double MarketPrice { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public double Weight { get; set; }

        /// <summary>
        /// 已购人数
        /// </summary>
        public int TotalSaled { get; set; }

        /// <summary>
        /// 团购类型
        /// （普通团购 Common,秒杀 Flash）
        /// </summary>
        public string Type { get; set; }

    }

    /// <summary>
    /// 查询团购分类列表 - Response
    /// </summary>
    public class TuanCategoryListModelResponse : ResponseModel<TuanCategoryListModel>
    {

    }

    /// <summary>
    /// 团购分类列表
    /// </summary>
    public class TuanCategoryListModel
    {
        public List<TuanCategoryModel> TuanCategoryList { get; set; }

        public int Count { get; set; }
    }

    /// <summary>
    /// 团购分类对象
    /// </summary>
    public class TuanCategoryModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 排序权重
        /// </summary>
        public int Weight { get; set; }

    }

}

using Mc.Tuan.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Mc.Tuan.API.ContractModel.Customization
{
    /// <summary>
    /// 获取团购
    /// </summary>
    public class GetTuanListRequest : RequestModel
    {
        /// <summary>
        /// 商场编号
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 团购名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 团购类型
        /// </summary>
        public TuanType? TuanType { get; set; }
        /// <summary>
        /// 分类ID
        /// </summary>
        public int CategoryID { get; set; }
        /// <summary>
        /// 搜索类型【0、全部；1、即将开始；2、进行中；3、已结束】
        /// </summary>
        public int SearchType { get; set; } = 0;
        /// <summary>
        /// 团购排序查询条件，默认最热
        /// </summary>
        public TuanSort TuanSort { get; set; }
        /// <summary>
        /// 1、查询在列表中展示的
        /// </summary>
        public int ShowType { get; set; } = 0;
        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; } = 1;
        /// <summary>
        /// 每页数据
        /// </summary>
        public int PageSize { get; set; } = 10;

        public string GetCacheKey()
        {
            var cid = $"{(TuanType.HasValue?TuanType.Value:0)}:{ShowType}:{PageIndex}";
            return $"getcustomizationtuanlist:{MallID}:{CategoryID}:{SearchType}:{Name}:{cid}:{TuanSort}";
        }
    }

    /// <summary>
    /// 团购列表返回数据
    /// </summary>
    public class TuanListResponseModel: ResponseModel<TuanModelListItem>
    {
    }
    /// <summary>
    /// 团购返回数据
    /// </summary>
    public class TuanModelListItem
    {
        /// <summary>
        /// 团购详细数据集合
        /// </summary>
        public List<TuanListModelItem> TuanListModelItems { get; set; }
        /// <summary>
        /// 当前分类推荐图片
        /// </summary>
        public string CurrentCategoryImage { get; set; }
        /// <summary>
        /// 列表页浏览模式
        /// 0   精选模式
        /// 1   小图模式
        /// </summary>
        public int? TuanListType { get; set; }
        /// <summary>
        /// 服务器时间戳
        /// </summary>
        public long ServerTime { get; set; }
        /// <summary>
        /// 列表页显示已售罄
        /// </summary>
        public bool ShowSoldout { get; set; }
        /// <summary>
        /// 团购详情头图展现方式,1:长方形，2：方形
        /// </summary>
        public int? TuanImageShowType { get; set; }

        public TuanModelListItem()
        {
            TuanListModelItems = new List<TuanListModelItem>();
        }
    }

    /// <summary>
    /// 团购列表返回
    /// </summary>
    public class TuanListModelItem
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
        /// 类型
        /// 1、团购；2、拼团；3、秒杀
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 分类名称
        /// </summary>
        public string CategoryName { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public string StartTime { get; set; }
        /// <summary>
        /// 开始时间戳
        /// </summary>
        public long StarTimeStamp { get; set; }             
        /// <summary>
        /// 结束时间
        /// </summary>
        public string EndTime { get; set; }
        /// <summary>
        /// 结束时间戳
        /// </summary>
        public long EndTimeStamp { get; set; }      
        /// <summary>
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }
        /// <summary>
        /// 团购价
        /// </summary>
        public decimal Price { get; set; }
        /// <summary>
        /// 大图
        /// </summary>
        public string BigImage { get; set; }
        /// <summary>
        /// 小图
        /// </summary>
        public string SmallImage { get; set; }
        /// <summary>
        /// 团购状态 (1：即将开始；2:进行中；3：已结束)
        /// </summary>
        public int TuanStatus { get; set; }
        /// <summary>
        /// 标签列表
        /// </summary>
        public List<TuanLabelItem> Remarks { get; set; }
    }

    public class TuanLabelItem
    {
        /// <summary>
        /// 标签名称
        /// </summary>
        public string Text { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int Order { get; set; }
    }

}

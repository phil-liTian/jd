using Mallcoo.Lib.Enum;
using ShoppingMall.ClientApp.BusinessModel.Custom;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 获取主题列表
    /// </summary>
    public class GetTitleConfigListResponse
    {
        /// <summary>
        /// 主题信息
        /// </summary>
        public List<TilteConfigSModel> TitleConfigs { get; set; }
    }

    /// <summary>
    /// 获取主题下模板列表
    /// </summary>
    public class GetTitleTemplateListResponse
    {

        /// <summary>
        /// 主题名称
        /// </summary>
        public string TitleName { get; set; }

        /// <summary>
        /// 主题模板信息
        /// </summary>
        public List<TitleTemplateSModel> TitleTemplates { get; set; }
    }


    /// <summary>
    /// 获取主题模板信息
    /// </summary>
    public class GetTitleTemplateResponse
    {
        public long ID { get; set; }

        /// <summary>
        /// 主题配置ID（CustomTitleConfig表ID）
        /// </summary>
        public long TitleConfigID { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 总人数 = 初始使用人数 + 实际使用人数
        /// </summary>
        public long SumCount { get; set; }

        /// <summary>
        /// 详情介绍
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 瓶身预览图
        /// </summary>
        public string PrePhoto { get; set; }
    }

    /// <summary>
    /// 获取主题下酒标徽标集合
    /// </summary>
    public class TitleLabelListResponse
    {

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActID { get; set; }

        /// <summary>
        /// 徽标集合(原酒标)
        /// </summary>
        public List<WineLabelAndBackSModel> WineLabelList { get; set; }

        /// <summary>
        /// 酒标集合(原酒标背景)
        /// </summary>
        public List<WineLabelAndBackSModel> WineLabelBackList { get; set; }

        public TitleLabelListResponse()
        {
            this.WineLabelList = new List<WineLabelAndBackSModel>();
            this.WineLabelBackList = new List<WineLabelAndBackSModel>();
        }
    }

    /// <summary>
    /// 主题信息
    /// </summary>
    public class TilteConfigSModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 主题缩略图地址
        /// </summary>
        public string ThumbImg { get; set; }

        ///// <summary>
        ///// 初始使用人数
        ///// </summary>
        //public long InitialUsedCount { get; set; }

        ///// <summary>
        ///// 实际使用人数
        ///// </summary>
        //public long UsedCount { get; set; }

        /// <summary>
        /// 总人数 = 初始使用人数 + 实际使用人数
        /// </summary>
        public long SumCount { get; set; }

        /// <summary>
        /// 标签类型 1| 热门 2|上新
        /// </summary>
        public CustomTitleConfigLabelType LabelType { get; set; }


        
        /// <summary>
        /// 仅一个模板
        /// </summary>
        public bool OnlyOneTemplate { get; set; }

        /// <summary>
        /// 模板ID  OnlyOneTemplate为true时，TemplateID有值
        /// </summary>
        public long TemplateID { get; set; }

        /// <summary>
        /// 市场价，默认399起
        /// </summary>
        public decimal MarketPrice { get; set; }

        public TilteConfigSModel()
        {
            this.MarketPrice = 699;
        }

    }

    /// <summary>
    /// 主题模板信息
    /// </summary>
    public class TitleTemplateSModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 模板缩略图地址
        /// </summary>
        public string TempImg { get; set; }


        /// <summary>
        /// 总人数 = 初始使用人数 + 实际使用人数
        /// </summary>
        public long SumCount { get; set; }

        /// <summary>
        /// 标签类型 1| 热门 2|上新
        /// </summary>
        public CustomTitleConfigLabelType LabelType { get; set; }

        /// <summary>
        /// 详情介绍
        /// </summary>
        public string Desc { get; set; }

    }

}

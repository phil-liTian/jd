using ShoppingMall.ClientApp.BusinessModel.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 获取定制商品预览信息接口出参
    /// </summary>
    public class GetCProductPreDataModel
    {

        /// <summary>
        /// 定制活动Id
        /// </summary>
        public long ActID { get; set; }

        /// <summary>
        /// 下单提醒文案
        /// </summary>
        public string Tips { get; set; }

        /// <summary>
        /// 是否开启会员等级折扣（默认false：不开启）
        /// </summary>
        public bool IsOpenCLDiscount { get; set; }

        /// <summary>
        /// 售价(未优惠前)
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 销售价
        /// </summary>
        public decimal SumPrice { get; set; }

        /// <summary>
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 折扣
        /// </summary>
        public decimal Discount { get; set; }

        /// <summary>
        /// 折扣描述
        /// </summary>
        public string DiscountDesc { get; set; }

        /// <summary>
        /// 商品折扣后的售价
        /// </summary>
        public decimal Price2 { get; set; }

        /// <summary>
        /// 商品售价优惠金额【Price - Price2】
        /// </summary>
        public decimal DiscountPrice { get; set; }

        /// <summary>
        /// 售后服务政策说明
        /// </summary>
        public string AfterSalePolicy { get; set; }

        /// <summary>
        /// 主题
        /// </summary>
        public CustomConfigTitleModel CustomTitleConfigBody { get; set; }

        /// <summary>
        /// 模板
        /// </summary>
        public CustomTitleTemplateModel CustomTitleTemplateBody { get; set; }

        /// <summary>
        /// 酒体
        /// </summary>
        public WineBodyModel WineBody { get; set; }

        /// <summary>
        /// 风味
        /// </summary>
        public RelishSModel Relish { get; set; }

        /// <summary>
        /// 酒标
        /// </summary>
        public WineLabelAndBackSModel WineLabel { get; set; }

        /// <summary>
        /// 酒标背景
        /// </summary>
        public WineLabelAndBackSModel WinLabelBack { get; set; }

        /// <summary>
        /// 寄语配置
        /// </summary>
        public WishesSModel Wishes { get; set; }

        /// <summary>
        /// 是否可以寄存
        /// </summary>
        public bool IsDeposit { get; set; }

        /// <summary>
        /// 缓存数据
        /// </summary>
        public GetArgumentsModel ArgModel { get; set; }

        /// <summary>
        /// 瓶型  liquor 标准瓶型  liquor_gold 金标瓶型
        /// </summary>
        public string BottleType { get; set; }

    }

    public class WineBodyModel {
        /// <summary>
        /// 商品属性值Id  product_property_value表ID
        /// </summary>
        public long PropertyValueID { get; set; }

        /// <summary>
        /// 商品属性值名称 product_property_value表name
        /// </summary>
        public string PropertyValueName { get; set; }

        /// <summary>
        /// 年份
        /// </summary>
        public string Year { get; set; }

        /// <summary>
        /// 单酒体简介
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 示意图
        /// </summary>
        public string Photo { get; set; }
    }

    public class CustomConfigTitleModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 是否有效
        /// </summary>
        public bool IsValid { get; set; }

        public CustomConfigTitleModel()
        {
            this.IsValid = true;
        }

    }

    public class CustomTitleTemplateModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 是否有效
        /// </summary>
        public bool IsValid { get; set; }

        public CustomTitleTemplateModel()
        {
            this.IsValid = true;
        }

    }
}

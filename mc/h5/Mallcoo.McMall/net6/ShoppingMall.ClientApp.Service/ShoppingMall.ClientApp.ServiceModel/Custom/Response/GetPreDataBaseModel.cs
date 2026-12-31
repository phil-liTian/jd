using ShoppingMall.ClientApp.BusinessModel.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 获取预览页数据基类
    /// </summary>
    public class GetPreDataBaseModel
    {
        /// <summary>
        /// 定制活动Id
        /// </summary>
        public long ActID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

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
        /// 寄语主题合成图
        /// </summary>
        public string TitleImg { get; set; }

        /// <summary>
        /// 寄语内容合成图
        /// </summary>
        public string ContentImg { get; set; }

        /// <summary>
        /// 寄语主题字体
        /// </summary>
        public string WTFont { get; set; }

        /// <summary>
        /// 寄语内容字体
        /// </summary>
        public string WCFont { get; set; }

        /// <summary>
        /// 寄语内容字体大小
        /// </summary>
        public string WCFontSize { get; set; }

        /// <summary>
        /// 保存key值
        /// </summary>
        public string UniqueCode { get; set; }

        /// <summary>
        /// 寄语横向位置
        /// </summary>
        public string WCTextAlign { get; set; }

        /// <summary>
        /// 寄语垂直位置
        /// </summary>
        public string WCVerticalAlign { get; set; }

        /// <summary>
        /// 是否手动添加
        /// </summary>
        public bool IsWordHand { get; set; }

        /// <summary>
        /// 瓶型  liquor 标准瓶型  liquor_gold 金标瓶型
        /// </summary>
        public string BottleType { get; set; }
    }
}

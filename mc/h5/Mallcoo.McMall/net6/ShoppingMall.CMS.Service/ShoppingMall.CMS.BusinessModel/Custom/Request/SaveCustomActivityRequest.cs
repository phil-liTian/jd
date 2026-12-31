using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 保存商品定制活动接口入参
    /// </summary>
    public class SaveCustomActivityRequest
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 定制预计总耗时
        /// </summary>
        public int EstimateTime { get; set; }

        /// <summary>
        /// 下单提醒文案
        /// </summary>
        public string Tips { get; set; }

        /// <summary>
        /// 酒体说明
        /// </summary>
        public string WineBodyDesc { get; set; }

        /// <summary>
        /// 售后服务政策说明
        /// </summary>
        public string AfterSalePolicy { get; set; }

        /// <summary>
        /// 批次号说明
        /// </summary>
        public string BatchDesc { get; set; }


        /// <summary>
        /// 是否支持寄存
        /// </summary>
        public bool IsDeposit { get; set; }

        /// <summary>
        /// 是否支持转赠
        /// </summary>
        public bool IsGift { get; set; }

        /// <summary>
        /// 酒体头图
        /// </summary>
        public string WineBodyImg { get; set; }

        /// <summary>
        /// 风味头图
        /// </summary>
        public string RelishImg { get; set; }

        /// <summary>
        /// 酒体属性
        /// </summary>
        public List<WineBodyModel> WineBody { get; set; }

        /// <summary>
        /// 风味配置
        /// </summary>
        public List<WineRelishModel> WineRelish { get; set; }

        /// <summary>
        /// 酒标
        /// </summary>
        public List<WineLabelModel> WineLabel { get; set; }

        /// <summary>
        /// 酒标背景
        /// </summary>
        public List<WineLabelBackModel> WineLabelBack { get; set; }

        /// <summary>
        /// 定制文字
        /// </summary>
        public WineWishModel WineWish { get; set; }

        /// <summary>
        /// 定制文字 尺寸配置
        /// </summary>
        public List<WishSizeModel> WishSize { get; set; }

        /// <summary>
        /// 定制文字 颜色配置
        /// </summary>
        public List<WishColorModel> WishColor { get; set; }

        /// <summary>
        /// 寄语文案配置
        /// </summary>
        public List<WishConfigModel> WishConfig { get; set; }


        public SaveCustomActivityRequest()
        {
            WineBody = new List<WineBodyModel>();
            WineRelish = new List<WineRelishModel>();
            WineLabel = new List<WineLabelModel>();
            WineLabelBack = new List<WineLabelBackModel>();
            WineWish = new WineWishModel();
            WishSize = new List<WishSizeModel>();
            WishColor = new List<WishColorModel>();
            WishConfig = new List<WishConfigModel>();
        }

    }



    /// <summary>
    /// 酒体配置
    /// </summary>
    public class WineBodyModel
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 规格ID
        /// </summary>
        public long PropertyValueID { get; set; }

        /// <summary>
        /// 酒体简介
        /// </summary>
        public string Property1 { get; set; }

        /// <summary>
        /// 存储年份
        /// </summary>
        public string Property2 { get; set; }

        /// <summary>
        /// 限量
        /// </summary>
        public string Property3 { get; set; }

        /// <summary>
        /// 瓶型
        /// </summary>
        public string Property4 { get; set; }

        /// <summary>
        /// 酒体示意图
        /// </summary>
        public string Photo1 { get; set; }
    }

    /// <summary>
    /// 风味配置
    /// </summary>
    public class WineRelishModel
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 规格ID
        /// </summary>
        public long PropertyValueID { get; set; }

        /// <summary>
        /// 口感
        /// </summary>
        public string Property1 { get; set; }

        /// <summary>
        /// 风味简介
        /// </summary>
        public string Property2 { get; set; }

        /// <summary>
        /// 酒体示意图
        /// </summary>
        public string Photo1 { get; set; }
    }

    /// <summary>
    /// 酒标配置
    /// </summary>
    public class WineLabelModel
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 编号
        /// </summary>
        public string Property1 { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Property2 { get; set; }

        /// <summary>
        /// 酒体示意图
        /// </summary>
        public string Photo1 { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Sort { get; set; }
    }
    /// <summary>
    /// 酒标背景配置
    /// </summary>
    public class WineLabelBackModel
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 编号
        /// </summary>
        public string Property1 { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Property2 { get; set; }

        /// <summary>
        /// 酒体示意图
        /// </summary>
        public string Photo1 { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Sort { get; set; }
    }

    /// <summary>
    /// 定制字体
    /// </summary>
    public class WineWishModel
    {

        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 主标题文案示例
        /// </summary>
        public string Property1 { get; set; }

        /// <summary>
        /// 寄语文案示例
        /// </summary>
        public string Property2 { get; set; }

        /// <summary>
        /// 定制酒瓶预览图
        /// </summary>
        public string Photo1 { get; set; }

        /// <summary>
        /// 酒瓶背面效果图
        /// </summary>
        public string Photo2 { get; set; }

    }

    /// <summary>
    /// 定制字体 尺寸
    /// </summary>
    public class WishSizeModel
    {
        /// <summary>
        /// 尺寸类型
        /// </summary>
        public SizeTypeEnum Type { get; set; }

        /// <summary>
        /// 高 /mm
        /// </summary>
        public string Height { get; set; }

        /// <summary>
        /// 宽 /mm
        /// </summary>
        public string Width { get; set; }

        /// <summary>
        /// 距离顶部距离 /mm
        /// </summary>
        public string Top { get; set; }

        /// <summary>
        /// 左边缘与酒瓶左侧距离 /mm
        /// </summary>
        public string Left { get; set; }
    }

    /// <summary>
    /// 定制字体 颜色
    /// </summary>
    public class WishColorModel
    {
        /// <summary>
        /// 类型
        /// </summary>
        public ColorTypeEnum Type { get; set; }

        /// <summary>
        /// 大小
        /// </summary>
        public string Size { get; set; }

        /// <summary>
        /// 字数限制
        /// </summary>
        public int Limit { get; set; }

        /// <summary>
        /// 颜色
        /// </summary>
        public string Color { get; set; }
    }

    /// <summary>
    /// 寄语示例配置
    /// </summary>
    public class WishConfigModel
    {
        /// <summary>
        /// 记录ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        public string Content { get; set; }

    }
}

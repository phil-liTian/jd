using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 保存创世版商品定制活动接口入参
    /// </summary>
    public class SaveCreationActRequest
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
        /// 是否支持寄存
        /// </summary>
        public bool IsDeposit { get; set; }

        /// <summary>
        /// 是否支持转赠
        /// </summary>
        public bool IsGift { get; set; }

        /// <summary>
        /// 酒体属性
        /// </summary>
        public List<WineBodyModel> WineBody { get; set; }

        /// <summary>
        /// 酒标 
        /// </summary>
        public List<WineLabelCreationModel> WineLabel { get; set; }

        /// <summary>
        /// 酒标背景
        /// </summary>
        public List<WineLabelBackCreationModel> WineLabelBack { get; set; }

        /// <summary>
        /// 定制文字
        /// </summary>
        public List<WineWishCreationModel> WineWish { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        public ActTypeEnum ActType { get; set; }

        public SaveCreationActRequest()
        {
            WineLabel = new List<WineLabelCreationModel>();
            WineWish = new List<WineWishCreationModel>();
        }
    }

    /// <summary>
    /// 创世版 酒标
    /// </summary>
    public class WineLabelCreationModel
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商品sku
        /// </summary>
        public string SkuID { get; set; }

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
    /// 创世版 酒标背景
    /// </summary>
    public class WineLabelBackCreationModel: WineLabelCreationModel
    { 
    
    }

    /// <summary>
    /// 创世版 寄语
    /// </summary>
    public class WineWishCreationModel {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商品sku
        /// </summary>
        public string SkuID { get; set; }

        /// <summary>
        /// 主标题文案示例
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 寄语文案示例
        /// </summary>
        public string SubTitle { get; set; }


        /// <summary>
        /// 主题文案字体
        /// </summary>
        public string TitleFont { get; set; }

        /// <summary>
        /// 寄语
        /// </summary>
        public string SubTitleFont { get; set; }

        /// <summary>
        /// 大小
        /// </summary>
        public string FontSize { get; set; }

        /// <summary>
        /// 寄语主题合成图片
        /// </summary>
        public string Photo1 { get; set; }

        /// <summary>
        /// 寄语内容合成图片
        /// </summary>
        public string Photo2 { get; set; }
    }
}

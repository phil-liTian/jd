using Mallcoo.Lib.Enum;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.WebSite.Core.Util
{
    public static class ShoppingMall_DataDict
    {
        /// <summary>
        /// 虚拟目录地址
        /// </summary>
        public static string DynamicImagePath = System.Configuration.ConfigurationManager.AppSettings["DynamicImagePath"];


        #region  商品精选
        /// <summary>
        /// 显示方式字典
        /// </summary>
        public readonly static Dictionary<DisplayType, string> DisplayTypeDict = new Dictionary<DisplayType, string>()
        {
            {DisplayType.Matrix, "矩阵风格"},
            {DisplayType.ImageWord, "图文风格"},
            //{DisplayType.BigImage, "大图风格"} //产品需求，剔除掉
        };

        /// <summary>
        /// 内容类型字典
        /// </summary>
        public readonly static Dictionary<ContentType, string> ContentTypeDict = new Dictionary<ContentType, string>()
        {
            {ContentType.Item, "商品"}
            //{ContentType.Brand, "品牌"}
        };

        /// <summary>
        /// 显示方式图片字典
        /// </summary>
        public readonly static Dictionary<DisplayType, string> DisplayTypePhotoDict = new Dictionary<DisplayType, string>()
        {
            {DisplayType.Matrix, DynamicImagePath + "mc/74b4263b-cc7c-4b68-af5a-159011390fba_133x1_3_0_0.png"},
            {DisplayType.ImageWord, DynamicImagePath + "mc/fbae277f-a452-474f-94e2-4d312b9256af_248x1_3_0_0.png"},
            {DisplayType.BigImage, DynamicImagePath + "mc/dd4f3aec-bacd-4b68-b8b9-92b3e355406a_248x1_3_0_0.jpg"}
        };

        #endregion 

        #region 商品
        
        /// <summary>
        /// 商品上架状态
        /// </summary>
        public static Dictionary<OnSaleStatus, string> OnSaleStatusDict = new Dictionary<OnSaleStatus, string>()
        {
            {OnSaleStatus.OnSale, "已上架"},
            {OnSaleStatus.ApplyOnSale, "上架待审核"},
            {OnSaleStatus.RejectOnSale,"上架驳回"},
            {OnSaleStatus.Offline, "已下架"}//,
            //{OnSaleStatus.UnAudit, "待审核"},
            //{OnSaleStatus.Audited, "已审核"}
        };

        /// <summary>
        /// 状态字典
        /// </summary>
        public readonly static Dictionary<Status, string> StatusDict = new Dictionary<Status, string>()
        {
            {Status.Normal, "正常"},
            {Status.Freezed,"冻结"},
            {Status.Deleted,"删除"}
        };

        #endregion 

        #region 运送方式类型字典
        /// <summary>
        /// 运送方式类型字典
        /// </summary>
        public readonly static Dictionary<TransportFormType, string> TransportFormDict = new Dictionary<TransportFormType, string>()
        {
            {TransportFormType.Express, "快递"},
            {TransportFormType.EMS,"EMS"},
            {TransportFormType.General, "平邮"}
        };

        /// <summary>
        /// 运送方式类型DeliverType字典
        /// </summary>
        public readonly static Dictionary<DeliverType, string> DeliverTypeDict = new Dictionary<DeliverType, string>()
        {
            //{DeliverType.ExpressDelivery, "快递"},
            {DeliverType.StorePickup,"自提"},
            {DeliverType.Logistics, "物流"}
        };
        #endregion

        #region 单位
        /// <summary>
        /// 单位
        /// </summary>
        public readonly static Dictionary<string, string> UnitDict = new Dictionary<string, string>()
        {
            //{DeliverType.ExpressDelivery, "快递"},
            {"件","件"},
            {"个", "个"},
            {"袋", "袋"},
            {"包", "包"}
        };
        #endregion 

        #region 链接跳转的页面类型（滚动屏、首页模板）

        /// <summary>
        /// 链接跳转的页面类型
        /// </summary>
        public static Dictionary<TargetPageType, string> TargetPageTypeDict = new Dictionary<TargetPageType, string>()
        {
            {TargetPageType.List, "列表"},
            {TargetPageType.Detail, "详情"},
            {TargetPageType.WebView, "WebView"}
        };

        #endregion
        
        #region 推广活动类型

        /// <summary>
        /// 推广活动类型
        /// </summary>
        public static Dictionary<ActivityType, string> ActivityTypeDict = new Dictionary<ActivityType, string>()
        {
            {ActivityType.ShopItem,"商家商品"}
        };

        #endregion

        #region JD商品导入状态
        /// <summary>
        /// 状态字典
        /// </summary>
        public readonly static Dictionary<ImportJDProductStatus, string> ImportJDProductStatusDict = new Dictionary<ImportJDProductStatus, string>()
        {
            {ImportJDProductStatus.Created, "未处理"},
            {ImportJDProductStatus.Processing,"处理中"},
            {ImportJDProductStatus.Failed,"导入失败"},
            {ImportJDProductStatus.Completed,"导入成功"}
        };

        #endregion

    }
}

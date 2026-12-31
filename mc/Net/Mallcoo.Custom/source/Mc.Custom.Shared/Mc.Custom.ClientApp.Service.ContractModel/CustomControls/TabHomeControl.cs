using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.CustomControls
{
    public class TabHomeControlRequest : RequestModel
    {
        public long MallID { get; set; }
    }

    public class TabModelShoppingListRequest : TabHomeControlRequest
    {
        /// <summary>
        /// 分类ID 获取聚合电商分类列表 专用字段
        /// </summary>
        public int SubDataID { get; set; }
    }

    public class TabHomeControlResponse : ResponseModel<List<TabHomeControlModel>>
    { }

    public class TabHomeControlModel
    {
        public string Title { get; set; }
        public string SubTitle { get; set; }
        public int Count { get; set; }
        public int ShowType { get; set; }
        /// <summary>
        /// 分类ID
        /// </summary>
        public int SubDataID { get; set; }
        public Enum.CustomControl.TabControlDataSourceEnum DataSource { get; set; }
        public string DataSourceName { get
            {
                switch (DataSource)
                {
                    case Enum.CustomControl.TabControlDataSourceEnum.Activity:
                        return "活动";
                    case Enum.CustomControl.TabControlDataSourceEnum.BonusGift:
                        return "积分兑换";
                    case Enum.CustomControl.TabControlDataSourceEnum.Live:
                        return "直播";
                    case Enum.CustomControl.TabControlDataSourceEnum.Promotion:
                        return "优惠";
                    case Enum.CustomControl.TabControlDataSourceEnum.Seckill:
                        return "秒杀";
                    case Enum.CustomControl.TabControlDataSourceEnum.Shopping:
                        return "电商";
                    case Enum.CustomControl.TabControlDataSourceEnum.Tuan:
                        return "团购";
                    default:
                        return "";
                }
            } }
        public IEnumerable<TabHomeControlDataItemModel> Items { get; set; }

        /// <summary>
        /// 默认图片
        /// </summary>
        public string DefaultIcon { get; set; }
        /// <summary>
        /// 选中图片
        /// </summary>
        public string HighlightIcon { get; set; }
    }
    public class TabHomeControlDataItemModel
    {
        public long ID { get; set; }
        public string Title { get; set; }
        public string Image { get; set; }
        /// <summary>
        /// 价格
        /// </summary>
        public decimal Price { get; set; }
        /// <summary>
        /// 商城价格
        /// </summary>
        public decimal MarketPrice { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 分类名
        /// </summary>
        public string CategoryName { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public string BeginTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public string EndTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 已售
        /// </summary>
        public int SaleCount { get; set; }
    }



    public class TabHomeControl_Model
    {
        public int m { get; set; }
        public string e { get; set; }
        public TabHomeControlData_Model d { get; set; }
    }

    public class TabHomeControlData_Model
    {
        public List<Chosencategorylist> ChosenCategoryList { get; set; }
        public List<Productcategorylist> ProductCategoryList { get; set; }
        public List<Productlist> ProductList { get; set; }
        public string MallName { get; set; }
    }

    public class Chosencategorylist
    {
        public int CustomerCategoryID { get; set; }
        public string Name { get; set; }
        public object SubName { get; set; }
        public string Photo { get; set; }
        public bool IsSupportJumpOtherUrl { get; set; }
        public string SysfunctionResUrl { get; set; }
    }

    public class Productcategorylist
    {
        public int ID { get; set; }
        public int MallID { get; set; }
        public object ChosenCategoryItemList { get; set; }
        public string Name { get; set; }
        public int ContentType { get; set; }
        public int DisplayType { get; set; }
        public int DisplayOnIndexCount { get; set; }
        public object Photo { get; set; }
        public object Desc { get; set; }
        public int ParentID { get; set; }
        public string Photo_Decorate { get; set; }
        public List<Productchosenlist> ProductChosenList { get; set; }
    }

    public class Productchosenlist
    {
        public int ID { get; set; }
        public int MallID { get; set; }
        public int CategoryID { get; set; }
        public int ItemID { get; set; }
        public string Code { get; set; }
        public object EName { get; set; }
        public string Name { get; set; }
        public object ModelTitle { get; set; }
        public string Title { get; set; }
        public float MarketPrice { get; set; }
        public float Price { get; set; }
        public float Point { get; set; }
        public int ContentType { get; set; }
        public int Type { get; set; }
        public int SysfunctionResID { get; set; }
        public object SysfunctionResUrl { get; set; }
        public string Photo { get; set; }
        public int SaleCount { get; set; }
        public int Rank { get; set; }
    }

    public class Productlist
    {
        public int ID { get; set; }
        public int MallID { get; set; }
        public int CategoryID { get; set; }
        public int ItemID { get; set; }
        public string Code { get; set; }
        public object EName { get; set; }
        public string Name { get; set; }
        public object ModelTitle { get; set; }
        public string Title { get; set; }
        public float MarketPrice { get; set; }
        public float Price { get; set; }
        public float Point { get; set; }
        public int ContentType { get; set; }
        public int Type { get; set; }
        public int SysfunctionResID { get; set; }
        public object SysfunctionResUrl { get; set; }
        public string Photo { get; set; }
        public int SaleCount { get; set; }
    }

    #region 电商列表 
    /// <summary>
    /// 聚合分类 电商列表
    /// </summary>
    public class TabModelShoppingListResponse : ResponseModel<List<TabHomeControlDataItemModel>>
    { }
    #endregion
}

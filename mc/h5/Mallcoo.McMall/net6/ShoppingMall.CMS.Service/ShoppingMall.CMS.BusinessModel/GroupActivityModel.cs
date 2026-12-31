using Mc.Mall.Enum;
using Mc.Mall.Service.ContractModel;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    #region result
    public class GroupActivityModel
    {
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime STime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime ETime { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public long Rank { get; set; }
        /// <summary>
        /// 1普通拼团，2阶梯拼团
        /// </summary>
        public GAType GAType { get; set; }

        /// <summary>
        /// 是否上线
        /// </summary>
        public bool IsOnLine { get; set; }

        #region 统计字段

        /// <summary>
        /// 销售金额
        /// </summary>
        public decimal TotalPrice { get; set; }
        /// <summary>
        /// 消耗积分
        /// </summary>
        public decimal TotalPoints { get; set; }
        /// <summary>
        ///成团总人数
        /// </summary>
        public int GroupPeopleCount { get; set; }
        /// <summary>
        ///成团订单数
        /// </summary>
        public int GroupOrderCount { get; set; }

        #endregion
    }
    #region 获取拼团详情
    //public class GroupActivityDetailModel : GroupActivity
    //{
    //    public List<GroupProductSpec> Items { get; set; }
    //    public List<GroupLadder> LadderItems { get; set; }
    //    public GroupActivityDetailModel()
    //    {
    //        Items = new List<GroupProductSpec>();
    //        LadderItems = new List<GroupLadder>();
    //    }
    //}
    //public class GroupProductSpec
    //{
    //    public long ProductID { get; set; }

    //    /// <summary>
    //    /// 指向ProductSpec表的ID
    //    /// </summary>
    //    public string PropertyValueIds { get; set; }
    //}
    #endregion

    #region 获取商品
    public class GroupItemModel
    {
        #region 商品
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品Code
        /// </summary>
        public string ProductCode { get; set; }

        /// <summary>
        /// 商品Name
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品图片原始url
        /// </summary>
        public string PhotoUrl { get; set; }

        /// <summary>
        /// 商品图片完整url
        /// </summary>
        public string PhotoFullUrl { get; set; }
        #endregion

        public string ShopName { get; set; }

        #region 规格
        /// <summary>
        /// 规格销售价
        /// </summary>
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 规格ID
        /// </summary>
        public long SpecID { get; set; }

        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 规格名称
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 规格库存
        /// </summary>
        public long StoreCount { get; set; }

        /// <summary>
        /// 拼团库存
        /// </summary>
        public long GroupStore { get; set; }
        #endregion

        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 拼团价
        /// </summary>
        public decimal GroupPrice { get; set; }
        public bool IsJoin { get; set; }
    }
    public class GetGroupProductAndSpecRequest : GetProductAndSpecRequest
    {
        public DateTime STime { get; set; }
        public DateTime ETime { get; set; }
    }
    /// <summary>
    /// 获取商品信息及规格、价格
    /// </summary>
    public class GroupProductAndSpecDomain
    {
        public List<Product> Products { get; set; }

        public int ProductCount { get; set; }

        public List<Photo> PhotoUrls { get; set; }

        public List<ProductSaleDesc> ProductSaleDescs { get; set; }

        public List<GroupProSpec> ProductSpecs { get; set; }

        public List<ProductSpecExpenses> ProductSpecExpenses { get; set; }

        /// <summary>
        /// 获取商户信息
        /// </summary>
        public List<ShopInfoModel> Shops { get; set; }

        public GroupProductAndSpecDomain()
        {
            this.ProductCount = 0;
            this.ProductSaleDescs = new List<ProductSaleDesc>();
            this.Products = new List<Product>();
            this.PhotoUrls = new List<Photo>();
            this.Shops = new List<ShopInfoModel>();
            this.ProductSpecs = new List<GroupProSpec>();
            this.ProductSpecExpenses = new List<ProductSpecExpenses>();
        }
    }
    public class GroupProSpec : ProductSpec
    {
        public bool IsJoin { get; set; }
    }
    #endregion
    public class GroupDetailModel : GroupActivity
    {
        public List<GroupItemsDetailModel> GroupItems { get; set; }
        public List<GroupLadder> GroupLadder { get; set; }
        public GroupDetailModel()
        {
            GroupItems = new List<GroupItemsDetailModel>();
            GroupLadder = new List<GroupLadder>();
        }
    }
    public class GroupItemsDetailModel : GroupItems
    {
        public string ShopName { get; set; }
        //商户状态
        public Status ShopStatus { get; set; }
        public long ProductID { get; set; }
        public string ProductName { get; set; }
        public string ProductCode { get; set; }
        public string PhotoUrl { get; set; }
        public string PhotoFullUrl { get; set; }
        public decimal MarketPrice { get; set; }
        public long StoreCount { get; set; }
        public long GroupStock { get; set; }
        public string PropertyValueNames { get; set; }
        public long SpecID { get; set; }

        public List<GroupLadderItems> GroupLadderItems { get; set; }
        public GroupItemsDetailModel()
        {
            GroupLadderItems = new List<GroupLadderItems>();
        }
    }
    #endregion

    #region request
    public class GroupListRequestModel
    {
        public long MallID { get; set; }
        public string Name { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int LineStatus { get; set; }
        public int GAType { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }

        public GroupListRequestModel()
        {
            PageIndex = 1;
            PageSize = 10;
        }
    }
    public class GroupOnlineRequest
    {
        public long ID { get; set; }
        public long MallID { get; set; }
        public bool IsOnline { get; set; }
    }
    public class GroupDeleteRequest
    {
        public long ID { get; set; }
        public long MallID { get; set; }
    }
    public class GroupChangeRankRequest
    {
        public long ID { get; set; }
        public int Rank { get; set; }
        public long MallID { get; set; }
    }
    public class GroupSettingRequest
    {
        public long MallID { get; set; }
    }
    public class GroupGetDetailRequest
    {
        public long MallID { get; set; }
        public long ID { get; set; }
    }
    public class ProductSelectedListRequest<T>
    {
        //public GAType GAType { get; set; }
        //public int GroupCount { get; set; }
        //public List<long> Ids { get; set; }
        public T Data;
    }
    public class GroupActivityRequest : GroupDetailModel
    {
    }
    #endregion
}

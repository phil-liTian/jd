using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Mobile.WebSite.Core
{
    public static class ClientAPIUrlConfig
    {
        #region 评论
        /// <summary>
        /// 获取评论列表
        /// </summary>
        public const string Comment_GetList = "Comment/GetList";
        #endregion

        #region 首页
        /// <summary>
        /// 首页--滚屏
        /// </summary>
        public const string Home_FocusPhotos = "Template/GetFocusPhoto";

        /// <summary>
        /// 根据类别ID获取对应类别名称
        /// </summary>
        public const string GetCateName = "Category/GetCateName";

        /// <summary>
        /// 首页--模板
        /// </summary>
        public const string Home_TemplateList = "Template/GetTemplateList";

        /// <summary>
        /// 首页--精选
        /// </summary>
        public const string Home_ChosenList = "Chosen/GetList";

        /// <summary>
        /// 精选分类更多
        /// </summary>
        public const string Home_ChosenMoreList = "Chosen/GetCategoryList";

        ///// <summary>
        ///// 获取分类精选列表
        ///// </summary>
        //public const string Home_ChosenCategoryList = "Chosen/GetChosenCategoryList";

        ///// <summary>
        ///// 获取首页精选商品分类列表
        ///// </summary>
        //public const string Home_ProductCategoryList = "Chosen/GetProductCategoryList";

        ///// <summary>
        ///// 获取首页精选商品列表
        ///// </summary>
        //public const string Home_ProductList = "Chosen/GetProductList";
        #endregion

        #region 商品
        /// <summary>
        /// 商场 商品类型
        /// </summary>
        public const string Product_CategoryList = "Category/GetCategoryList";

        /// <summary>
        /// 商品列表
        /// </summary>
        public const string Product_List = "Product/GetList";

        /// <summary>
        /// 商品详情
        /// </summary>
        public const string Product_Detail = "Product/GetDetail";

        /// <summary>
        /// 提货券
        /// </summary>
        public const string Product_Coupon = "Coupon/GetCoupon";

        /// <summary>
        /// 商品添加评论
        /// </summary>
        public const string Product_AddComment = "Comment/AddComment";

        /// <summary>
        /// 商品评价列表详情
        /// </summary>
        public const string Product_GetCommentList = "Comment/GetList";
        #endregion

        #region 用户相关
        /// <summary>
        /// 添加收货地址
        /// </summary>
        public const string User_UserAddressAdd = "UserInfo/AddUserAddress";
        /// <summary>
        /// 修改收货地址
        /// </summary>
        public const string User_UserAddressUpdate = "UserInfo/UpdateUserAddress";

        /// <summary>
        /// 获取收货地址列表
        /// </summary>
        public const string User_UserAddressList = "UserInfo/GetUserAddressList";

        /// <summary>
        /// 获取省市区
        /// </summary>
        public const string User_RegionList = "Region/GetList";

        /// <summary>
        /// 开通/绑定会员卡
        /// </summary>
        public const string Url_PostMallCard = "Member/PostMallCard";

        /// <summary>
        /// 查询会员信息
        /// </summary>
        public const string Url_GetMallCard = "Member/GetMallCard";

        /// <summary>
        /// 查询会员卡号
        /// </summary>
        public const string Url_GetUserCardCode = "Member/GetUserCardCode";

        ///// <summary>
        ///// 获取清关信息
        ///// </summary>
        //public const string Url_GetCustomClearanceInfoByUid = "UserInfo/GetCustomClearanceInfoByUid";
        #endregion

        #region 物流

        /// <summary>
        /// 获取当前订单的物流信息
        /// </summary>
        public const string Express_GetList = "Express/GetList";
        #endregion 

        #region 发票
        public const string User_GetInvoice = "UserInfo/Invoice";
        #endregion

        #region 商户
        public const string Shop_GetDefault = "Shop/GetShopDefault";
        public const string Shop_Get = "Shop/GetShop";
        #endregion
    }
}

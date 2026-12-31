using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Mobile.WebSite.Core.APIClient
{
    /// <summary>
    /// 商品
    /// </summary>
    public static class ProductClient
    {
        /// <summary>
        /// 商品大类列表
        /// </summary>
        /// <returns></returns>
        public static ResponseModel<CategoryList> GetCategoryList()
        {
            var data = new Dictionary<string, string>() { };
            return ClientAppAPIClient.GetInstance.Invoke<ResponseModel<CategoryList>>(ClientAPIUrlConfig.Product_CategoryList, data);
        }

        /// <summary>
        /// 商品列表
        /// </summary>
        /// <returns></returns>
        public static ResponseModel<ProductResponse> GetList(int typeID, long? categoryID, long? cateListID, int pi = 1, int ps = 10)
        {
            var data = new Dictionary<string, string>() { 
                {"typeID",typeID.ToString()},
                {"categoryID",categoryID.ToString()},
                {"cateListID",cateListID.ToString()},
                {"pi",pi.ToString()},
                {"ps",ps.ToString()},
            };
            return ClientAppAPIClient.GetInstance.Invoke<ResponseModel<ProductResponse>>(ClientAPIUrlConfig.Product_List, data);
        }

        /// <summary>
        /// 获取提货券
        /// </summary>
        /// <param name="oid"></param>
        /// <returns></returns>
        public static ResponseModel<CouponResponse> GetCoupon(long oid)
        {
            var data = new Dictionary<string, string>();
            data.Add("oid", oid.ToString());
            return ClientAppAPIClient.GetInstance.Invoke<ResponseModel<CouponResponse>>(ClientAPIUrlConfig.Product_Coupon, data);
        }

        /// <summary>
        /// 商品详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static ResponseModel<ProductSModel> GetDetail(long id)
        {
            var data = new Dictionary<string, string>(){
                {"id",id.ToString()}
            };
            return ClientAppAPIClient.GetInstance.Invoke<ResponseModel<ProductSModel>>(ClientAPIUrlConfig.Product_Detail, data);
        }

        /// <summary>
        /// 添加商品评论
        /// </summary>
        /// <param name="model">商品评论实体</param>
        /// <returns></returns>
        public static ResponseModel AddComment(CommentSModel model)
        {
            return ClientAppAPIClient.GetInstance.Invoke<CommentSModel, ResponseModel>(ClientAPIUrlConfig.Product_AddComment, model);
        }

        /// <summary>
        /// 获取评价详情列表
        /// </summary>
        /// <param name="productID">商品Id</param>
        /// <param name="pi">当前页码</param>
        /// <param name="ps">每页显示条数</param>
        /// <returns></returns>
        public static ResponseModel<CommentList> GetCommenList(long productID, int pi = 1, int ps = 10)
        {
            var data = new Dictionary<string, string>();
            data.Add("productID", productID.ToString());
            data.Add("pi", pi.ToString());
            data.Add("ps", ps.ToString());
            return ClientAppAPIClient.GetInstance.Invoke<ResponseModel<CommentList>>(ClientAPIUrlConfig.Product_GetCommentList, data);
        }

    }
}

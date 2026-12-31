using Microsoft.Extensions.Caching.Memory;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Entity;
using ShoppingMall.Web.Util;
using ShoppingMall.Web.Util.Cache.Cache.ExpireTime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service
{
    public class CategoryService
    {
        #region GetInstance

        private static Lazy<CategoryService> _instance = new Lazy<CategoryService>(() => new CategoryService());
        public static CategoryService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion
        private static Lazy<IMemoryCache> memoryCache = new Lazy<IMemoryCache>(() => new MemoryCache(new MemoryCacheOptions()));

        /// <summary>
        /// 商场 商品类型
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public CategoryList GetProductTypeList(long mid)
        {
            List<ProductType> typeList = CategoryBusiness.GetInstance.GetProductTypeList(mid);
            CategoryList data = new CategoryList();
            data.GetProductTypeList = typeList.Select(x => ModelConverter.ConvertObject<ProductType, ProductTypeSModel>(x)).ToList();

            return data;
        }

        /// <summary>
        /// 用户端商品分类
        /// </summary>
        /// <param name="mid">MallID</param>
        /// <param name="sid">ShopID</param>
        /// <returns></returns>
        public CategoryList GetCustomerCategoryList(long mid, long? sid)
        {
            List<CustomerCategory> list = CategoryBusiness.GetInstance.GetCustomerCategoryList(mid, sid);

            CategoryList data = new CategoryList() { GetCustomerCategoryList = list.Select(x => ModelConverter.ConvertObject<CustomerCategory, CustomerCategorySModel>(x)).ToList() };

            #region 推荐位 打开内容处理
            var sysUrlRequest = new Mc.Mall.Service.ContractModel.GetSysfunctionUrlListRequest()
            {
                MallID = mid,
                SysfunctionResIDList = data.GetCustomerCategoryList.Select(x => x.SysfunctionResID).ToList()
            };
            var sysUrlResponse = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrlList(sysUrlRequest);
            if (sysUrlResponse.Code == (int)Code.CodeEnum.Success && sysUrlResponse.Data != null)
            {
                foreach (var category in data.GetCustomerCategoryList)
                {
                    var sysUrl = sysUrlResponse.Data.FirstOrDefault(x => x.SysfunctionResID == category.SysfunctionResID);
                    if (sysUrl == null) { continue; }
                    category.SysfunctionResUrl = sysUrl?.Url;
                }
            }
            #endregion

            return data;
        }

        /// <summary>
        /// 根据类别ID获取类别实体
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public CustomerCategory GetCustomerCategory(long mid, long id)
        {
            return CategoryBusiness.GetInstance.GetCustomerCategory(mid, id);
        }

        #region C端 一二级 商品分类列表
        /// <summary>
        /// 获取此商场下所有的 父级 商品分类
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public ResponseModel<List<CustomerCategorySModel>> GetParentCategoryList(long mallID, Enum.DeliveryChannelType platform)
        {
            ResponseModel<List<CustomerCategorySModel>> response = new ResponseModel<List<CustomerCategorySModel>>();

            #region 基础参数校验
            if (mallID <= 0)
            {
                response.Code = Code.CodeEnum.ParameterError;
                response.Message = "参数错误";
                return response;
            }
            #endregion

            List<CustomerCategory> categoryList = CategoryBusiness.GetInstance.GetParentCategoryList(mallID, platform);
            if (categoryList == null || categoryList.Count == 0) { return response; }

            response.Data = ConvertCategory(mallID, categoryList);
            return response;
        }

        /// <summary>
        /// 获取此商场下指定父级分类下的所有 子级商品分类
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="parentID">父级商品分类ID</param>
        /// <returns></returns>
        public ResponseModel<List<CustomerCategorySModel>> GetChildrenCategoryList(long mallID, long parentID)
        {
            ResponseModel<List<CustomerCategorySModel>> response = new ResponseModel<List<CustomerCategorySModel>>();

            #region 基础参数校验
            if (mallID <= 0 || parentID <= 0)
            {
                response.Code = Code.CodeEnum.ParameterError;
                response.Message = "参数错误";
                return response;
            }
            #endregion

            List<CustomerCategory> categoryList = CategoryBusiness.GetInstance.GetChildrenCategoryList(mallID, parentID).ToList();
            if (categoryList == null || categoryList.Count == 0) { return response; }

            response.Data = ConvertCategory(mallID, categoryList);
            return response;
        }

        /// <summary>
        /// 一二级分类结果集拼接
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="categoryList">商品分类集合</param>
        /// <returns></returns>
        private List<CustomerCategorySModel> ConvertCategory(long mallID, List<CustomerCategory> categoryList)
        {
            List<CustomerCategorySModel> categorySModelList = ModelConverter.ConvertObject<List<CustomerCategory>, List<CustomerCategorySModel>>(categoryList);

            #region 推荐位 打开内容处理
            var sysUrlRequest = new Mc.Mall.Service.ContractModel.GetSysfunctionUrlListRequest()
            {
                MallID = mallID,
                SysfunctionResIDList = categorySModelList.Select(x => x.SysfunctionResID).ToList()
            };
            var sysUrlResponse = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrlList(sysUrlRequest);
            if (sysUrlResponse.Code == (int)Code.CodeEnum.Success && sysUrlResponse.Data != null)
            {
                foreach (var category in categorySModelList)
                {
                    var sysUrl = sysUrlResponse.Data.FirstOrDefault(x => x.SysfunctionResID == category.SysfunctionResID);
                    if (sysUrl == null) { continue; }
                    category.SysfunctionResUrl = sysUrl?.Url;
                }
            }
            #endregion

            return categorySModelList;
        }
        #endregion

        /// <summary>
        /// 获取分类的名称
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<PageCategoryBModel>> GetCategoriesName(PageCategoryRequest request)
        {
            var result = new ResponseModel<List<PageCategoryBModel>>();
            result.Data = new List<PageCategoryBModel>();
            if (request.MallId == 0 || request.CategoryIds == null || request.CategoryIds.Count == 0)
            {
                return result;
            }

            //从缓存中获取数据
            string cacheKey = GetCacheKeyForGetCategoriesName(request);
            bool getCache = memoryCache.Value.TryGetValue(cacheKey, out ResponseModel<List<PageCategoryBModel>> cacheResponse);
            if (getCache)
            {
                return cacheResponse;
            }

            var list = new List<PageCategoryBModel>();
            //聚合分类
            var cates = ChosenBusiness.GetInstance.GetCategoriesName(request.MallId, request.CategoryIds.Where(x => x.CategoryType == Enum.CategoryType.ComposeCategory).Select(x => x.CategoryId).ToList());
            if (cates != null && cates.Count > 0)
            {
                list.AddRange(cates);
            }
            //精选分类
            var _cates = CategoryBusiness.GetInstance.GetCategoriesName(request.MallId, request.CategoryIds.Where(x => x.CategoryType == Enum.CategoryType.ChoseCategory).Select(x => x.CategoryId).ToList());
            if (_cates != null && _cates.Count > 0)
            {
                list.AddRange(_cates);
            }
            result.Data = list;

            DateTime expireTime = ExpireTimeUtil.GetNextExpireTime(20, IntervalType.Second).AddSeconds(7);
            memoryCache.Value.Set(cacheKey, result, expireTime);

            return result;
        }

        /// <summary>
        /// 获取指定方法中需要用到的缓存key
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private string GetCacheKeyForGetCategoriesName(PageCategoryRequest request)
        {
            string cacheKey = $"CategoryService_GetCategoriesName_{request.MallId}";
            foreach (var categoryId in request.CategoryIds)
            {
                cacheKey += $"_{categoryId.CategoryId}_{(int)categoryId.CategoryType}";
            }
            return cacheKey;
        }
    }
}

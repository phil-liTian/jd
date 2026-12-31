using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Enum;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 商场 商品类型
    /// </summary>
    [Route("[controller]/[action]")]
    public class CategoryController : BaseApiController
    {
        private CategoryService cateService;

        public CategoryController()
        {
            cateService = new CategoryService();
        }
        /// <summary>
        /// 用户端商品分类
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<CategoryList> GetCategoryList()
        {
            CategoryList data = cateService.GetCustomerCategoryList(MallID, ShopID);
            ResponseModel<CategoryList> res = new ResponseModel<CategoryList>(data);
            return res;
        }

        /// <summary>
        /// 根据类别ID获取对应的类别名称
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<string> GetCateName(long id)
        {
            ResponseModel<string> response = new ResponseModel<string>();
            var res = cateService.GetCustomerCategory(MallID, id);
            if (res != null)
            {
                response.Data = res.Name;
            }
            return response;
        }

        #region C端 一二级 商品分类列表
        /// <summary>
        /// 获取此商场下所有的 父级 商品分类
        /// </summary>
        /// <param name="platform">请求平台 0|默认 24|抖音</param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<List<CustomerCategorySModel>> GetParentCategoryList([FromQuery] DeliveryChannelType platform = 0)
        {
            return cateService.GetParentCategoryList(MallID, platform);
        }

        /// <summary>
        /// 获取此商场下指定父级分类下的所有 子级商品分类
        /// </summary>
        /// <param name="parentID">父级商品分类ID</param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<List<CustomerCategorySModel>> GetChildrenCategoryList(long parentID)
        {
            return cateService.GetChildrenCategoryList(MallID, parentID);
        }
        #endregion



        #region 页面管理电商首页 接口
        /// <summary>
        /// 获取分类的名称
        /// </summary>
        /// <param name="request"></param>
        [HttpPost]
        public ResponseModel<List<PageCategoryBModel>> GetCategoriesName(PageCategoryRequest request)
        {
            var result = new ResponseModel<List<PageCategoryBModel>>();
            if (request == null)
            {
                return result;
            }
            result = cateService.GetCategoriesName(request);
            return result;
        }
        #endregion
    }
}
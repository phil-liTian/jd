using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Category;
using ShoppingMall.ContractModel.Category.Request;
using ShoppingMall.Service.Category;

namespace ShoppingMall.Service.HostCore.Controllers
{
    [Route("[controller]")]
    public class CategoryController : BaseApiController
    {
        /// <summary>
        /// 获取精选分类
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetCustomerCategory")]
        public ResponseModel<List<CategoryCustomerModel>> GetCustomerCategory(long mallId)
        {
            var result = new ResponseModel<List<CategoryCustomerModel>>();
            result.Data = CategoryService.GetInstance.GetCustomerCategory(mallId);
            return result;
        }

        /// <summary>
        /// 获取第一级分类接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Parent/GetList")]
        public ResponseModel<List<CategoryCustomerDTO>> GetParentCategoryList(GetParentCategoryRequest request)
        {
            return CustomerCategoryService.GetInstance.GetParentCategoryList(request);
        }

        /// <summary>
        /// 获取第二级分类接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Children/GetList")]
        public ResponseModel<List<CategoryCustomerDTO>> GetChildrenCategoryList(GetChildrenCategoryRequest request)
        {
            return CustomerCategoryService.GetInstance.GetChildrenCategoryList(request);
        }

    }
   
}

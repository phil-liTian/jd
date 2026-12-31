using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Category;
using ShoppingMall.ContractModel.Category.Request;
using ShoppingMall.Service.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers
{
    public class CategoryController : BaseApiController
    {
        /// <summary>
        /// 获取精选分类
        /// </summary>
        /// <returns></returns>
        [HttpGet]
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
        [Route("Category/Parent/GetList")]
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
        [Route("Category/Children/GetList")]
        public ResponseModel<List<CategoryCustomerDTO>> GetChildrenCategoryList(GetChildrenCategoryRequest request)
        {
            return CustomerCategoryService.GetInstance.GetChildrenCategoryList(request);
        }

    }
   
}

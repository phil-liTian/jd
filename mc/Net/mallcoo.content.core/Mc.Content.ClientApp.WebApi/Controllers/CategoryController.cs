using Mc.Content.ClientApp.Service;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Entity;
using Mc.Mall.Code;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Content.ClientApp.WebApi.Controllers
{
    public class CategoryController : BaseApiController
    {
        private static CategoryService categoryService = new CategoryService();
        /// <summary>
        /// 文章分类列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<CategoryListResponse> GetList(CategoryListRequest request)
        {
            var result = new CategoryListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await categoryService.GetList(request);
            return result;
        }

        /// <summary>
        /// 文章详情
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<CategoryDetailResponse> GetDetail(CategoryDetailRequest request)
        {
            var result = new CategoryDetailResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await categoryService.GetDetail(request);
            return result;
        }

        /// <summary>
        /// 根分类
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<CategoryDetailResponse> GetRootCategory(CategoryDetailRequest request)
        {
            var result = new CategoryDetailResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await categoryService.GetRootCategory(request);
            return result;
        }

    }
}

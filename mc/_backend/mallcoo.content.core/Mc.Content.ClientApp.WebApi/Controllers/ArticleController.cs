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
    public class ArticleController : BaseApiController
    {
        private static ArticleService articleService = new ArticleService();
        /// <summary>
        /// 文章列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ArticleListResponse> GetList(ArticleListRequest request)
        {
            var result = new ArticleListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await articleService.GetList(request);
            return result;
        }

        /// <summary>
        /// 文章列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ArticleDetailResponse> GetDetail(ArticleDetailRequest request)
        {
            var result = new ArticleDetailResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await articleService.GetDetail(request);
            return result;
        }

        /// <summary>
        /// 点赞
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> Like(ArticleLikeRequest request)
        {
            var result = new ResponseModel();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            await articleService.Like(request);
            result.Code = 1;
            return result;
        }


        /// <summary>
        /// 根据名称模糊查询的文章列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ArticleListResponse> GetListByName(ArticleListRequest request)
        {
            var result = new ArticleListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await articleService.GetListByName(request);
            return result;
        }
    }
}

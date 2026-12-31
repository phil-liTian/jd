using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Content.Entity;
using Mc.Content.Service.Article;
using Mc.Content.Service.Code;
using Mc.Content.Service.ContractModel.Article.Params;
using Mc.Content.Service.Repository;
using Microsoft.AspNetCore.Mvc;
using Mc.Content.MP.Business;
using Mc.Content.Service.ContractModel.Article.Model;
using System.Text;

namespace Mc.Content.Service.HostWeb.Controllers
{
    public class ArticleController : BaseController
    {
        private static ArticleCategoryService articleCategoryService = new ArticleCategoryService();
        
        /// <summary>
        /// 文章分类列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ArticleCategoryResponse> GetArticleCategoryList(ArticleCategoryRequest request)
        {
            ArticleCategoryResponse result = new ArticleCategoryResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await articleCategoryService.GetArticleCategoryList(request);
            return result;
        }

        /// <summary>
        /// 文章列表，用于开放平台，给到第三方使用
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ArticleResponse> GetArticleList(ArticleRequest request)
        {
            var list = await ArticleBusiness.GetListAsync(request.MallID, "", null, null, Enum.ArticleStatus.Published, null, null, "", "", "", request.PageIndex, request.PageSize);
            ArticleResponse res = new ArticleResponse();
            res.Data = new List<ArticleModel>();

            if (list != null && list.Count() > 0)
            {
                foreach (var item in list)
                {
                    ArticleModel model = new ArticleModel();
                    model.Author = item.Author;
                    model.Summary = item.Summary;
                    model.SubCategoryName = item.SubCategoryName;
                    model.CategoryName = item.CategoryName;
                    model.Photo = Mc.Web.Util.ImageUtility.GetPhotoByUrl(item.Photo, 300, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                    model.PublishTime = item.PublishTime;
                    model.Title= item.Title;
                    model.From = "mallcoo";
                    model.ID = item.ID;
                    model.OuterLinkUrl = item.OuterLinkUrl;
                    model.Content = item.Content.Length > 1000 ? Uri.EscapeDataString(item.Content.Substring(0, 1000)) : Uri.EscapeDataString(item.Content);
                    res.Data.Add(model);
                }
            }
            else
            {
                res.Data = new List<ArticleModel>();
            }
            return res;

        }
        /// <summary>
        /// 文章列表--用于消费助手适用
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        [HttpPost]
        public async Task<ArticleV1Response> GetArticleListV1(GetArticleListV1Request request)
        {
            var list = await ArticleBusiness.GetListAsync(mallId: request.MallID, "", null, null,
                status: Enum.ArticleStatus.Published, null, null, "", sortBy: "PublishTime", sortDirection: "desc",
                pageIndex: request.PageIndex, pageSize: request.PageSize,
                includeHidden: request.IncludeHidden == 1,
                categoryIds: request.CategoryIds,
                subCategoryIds: request.SubCategoryIds,
                excludeCategoryIds: request.ExcludeCategoryIds,
                excludeSubCategoryIds: request.ExcludeSubCategoryIds);
            ArticleV1Response res = new ArticleV1Response();
            res.Data = new List<ArticleItem>();

            if (list != null && list.Count() > 0)
            {
                foreach (var item in list)
                {
                    ArticleItem model = new ArticleItem();
                    model.Author = item.Author;
                    model.Photo = Mc.Web.Util.ImageUtility.GetPhotoByUrl(item.Photo, 300, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                    model.PublishTime = item.PublishTime;
                    model.Title = item.Title;
                    model.ID = item.ID;
                    res.Data.Add(model);
                }
            }
            else
            {
                res.Data = new List<ArticleItem>();
            }
            return res;

        }

        /// <summary>
        /// 查询商场二级分类集合
        /// </summary>
        /// <param name="request">入参：MallID（商场ID）、Status（1-正常默认，0-所有）</param>
        /// <returns>二级分类列表，每项包含 ID 与 Name</returns>
        [HttpPost]
        public async Task<SubCategoryResponse> GetSubCategoryList(SubCategoryRequest request)
        {
            SubCategoryResponse result = new SubCategoryResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await articleCategoryService.GetSubCategoryList(request);
            return result;
        }

    }
}

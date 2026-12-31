using EmitMapper;
using Mc.Content.ClientApp.Repository;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Service
{
    public class ArticleService
    {
        private ArticleRepo articleRepo = new ArticleRepo();
        private CategoryRepo categoryRepo = new CategoryRepo();
        public async Task<ArticleListResponse> GetList(ArticleListRequest request)
        {
            var res = new ArticleListResponse();

            //查询分类图片，名称，标题等
            var category = await categoryRepo.GetDetail(request.MallID, request.SCID ?? request.CID, request.showArt);
            if (category == null)
            {
                res.Code = 0;
                res.Message = "该分类当前状态为不可查看";
                return res;
            }

            var mapCategory = ObjectMapperManager.DefaultInstance.GetMapper<ArticleCategory, CategoryContractModel>().Map(category);

            //查询文章列表
            var list = await articleRepo.GetList(request);
            var mapList = ObjectMapperManager.DefaultInstance.GetMapper<List<Article>, List<ArticleModel>>().Map(list);

            var model = new ArticleListModel() { List = mapList, Category = mapCategory };
            res.Data = model;
            return res;
        }

        public async Task<ArticleDetailResponse> GetDetail(ArticleDetailRequest request)
        {
            //获取详情
            var article = await articleRepo.GetDetail(request);
            if (article == null)
            {
                return new ArticleDetailResponse { Code = 0, Message = "文章当前状态为不可查看" };
            }
            //非预览下增加阅读数
            if (request.ispreview != 1 && request.IR == 1)
            {
                article = await articleRepo.ReadCount(request);
            }
            else
            {
                if (article.PublishTime == null)
                    article.PublishTime = article.CreateTime;
            }
            var mapArticle = ObjectMapperManager.DefaultInstance.GetMapper<Article, ArticleModel>().Map(article);
            //分享
            if (string.IsNullOrWhiteSpace(mapArticle.ShareTitle))
                mapArticle.ShareTitle = mapArticle.Title;
            if (string.IsNullOrWhiteSpace(mapArticle.ShareContent))
                mapArticle.ShareContent = string.IsNullOrWhiteSpace(mapArticle.Summary) ? mapArticle.Title : mapArticle.Summary;
            if (string.IsNullOrWhiteSpace(mapArticle.SharePicture))
                mapArticle.SharePicture = mapArticle.Photo;

            var res = new ArticleDetailResponse() { Data = mapArticle };
            return res;
        }

        public async Task<ResponseModel> Like(ArticleLikeRequest request)
        {
            var article = await articleRepo.GetDetail(new ArticleDetailRequest { ID = request.ID, MallID = request.MallID });
            if (article == null)
                return new ContractModel.ResponseModel() { Message = "文章当前状态为不可查看" };

            await articleRepo.Like(request);
            return new ContractModel.ResponseModel() { Code = 1 };
        }

        /// <summary>
        /// 根据名字模糊查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ArticleListResponse> GetListByName(ArticleListRequest request)
        {
            var res = new ArticleListResponse();

            //查询文章列表
            var list = await articleRepo.GetListByName(request);
            var mapList = ObjectMapperManager.DefaultInstance.GetMapper<List<Article>, List<ArticleModel>>().Map(list);

            var model = new ArticleListModel() { List = mapList, Category = null };
            res.Data = model;
            return res;
        }
    }
}

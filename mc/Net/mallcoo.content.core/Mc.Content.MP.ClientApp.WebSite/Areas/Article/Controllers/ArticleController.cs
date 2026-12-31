using Mc.Content.Entity;
using Mc.Content.Enum;
using Mc.Content.MP.Business;
using Mc.Content.MP.Repository;
using Mc.Content.MP.WebSite.Controllers;
using Mc.Content.MP.WebSite.Filters;
using Mc.Content.MP.WebSite.Util;
using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Content.MP.WebSite.Areas.Article.Controllers
{
    [Area("Article")]
    public class ArticleController : BaseController
    {
        private static ArticleRepo ArticleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ArticleRepo>();
            }
        }

        private static ArticleCategoryRepo ArticleCategoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ArticleCategoryRepo>();
            }
        }


        // GET: Article
        [CheckPermission(PermissionList.ArticleList)]
        public async Task<ActionResult> List(long mallID)
        {
            var entity = await ArticleCategoryRepo.GetAsync(x => x.MallID == mallID && x.Status == Status.Normal && x.IsRoot == true);
            if (entity != null)
            {
                var articleCategory = await ArticleCategoryRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal && t.ParentID == entity.ID);
                ViewData["Category"] = articleCategory;
            }

            return View();
        }

        /// <summary>
        /// 获取内容列表
        /// </summary>
        /// <param name="mallID">商场编号</param>
        /// <param name="keyword">关键字</param>
        /// <param name="categoryId">一级分类</param>
        /// <param name="subCategoryId">二级分类（0为未归类）</param>
        /// <param name="status">状态</param>
        /// <param name="publishStartTime">发表开始日期</param>
        /// <param name="publishEndTime">发表结束日期</param>
        /// <param name="creator">上传者</param>
        /// <param name="jsFunc">分页方法</param>
        /// <param name="sortBy">排序列</param>
        /// <param name="sortDirection">排序方向</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">页面大小</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ArticleList)]
        public async Task<PartialViewResult> ListView(long mallID, string keyword, long? categoryId, long? subCategoryId,
            ArticleStatus? status, DateTime? publishStartTime, DateTime? publishEndTime, string creator, string jsFunc, string sortBy, string sortDirection, int pageIndex = 1, int pageSize = 10)
        {
            var list = ArticleBusiness.GetListAsync(mallID, keyword, categoryId, subCategoryId, status, publishStartTime, publishEndTime, creator, sortBy, sortDirection, pageIndex, pageSize);
            var count = ArticleBusiness.GetCountAsync(mallID, keyword, categoryId, subCategoryId, status, publishStartTime, publishEndTime, creator);
            await Task.WhenAll(list, count);

            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count.Result, jsFunc + "({0})");

            ViewBag.SortBy = string.IsNullOrWhiteSpace(sortBy) ? "Rank" : sortBy;
            ViewBag.SortDirection = string.IsNullOrWhiteSpace(sortDirection) ? "desc" : sortDirection;

            return PartialView(list.Result);
        }

        /// <summary>
        /// 冻结内容
        /// </summary>
        /// <param name="articleId">内容编号</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ArticleList)]
        public async Task<JsonResult> FrozenArticle(long articleId)
        {
            try
            {
                await ArticleBusiness.FrozenArticleAsync(articleId, Identity.CMSUser.ID, Identity.CMSUser.Name);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        /// <summary>
        /// 更改文字排序权重
        /// </summary>
        /// <param name="articleId">内容编号</param>
        /// <param name="rank">权重</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ArticleList)]
        public async Task<JsonResult> UpdateRank(long articleId, int rank)
        {
            try
            {
                await ArticleBusiness.UpdateRankAsync(articleId, rank);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        /// <summary>
        /// 新增/编辑内容
        /// </summary>
        /// <param name="articleId">内容编号</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ArticleEdit)]
        public async Task<ActionResult> Edit(long mallID, long? articleId)
        {
            var articleCategoryRoot = await ArticleCategoryRepo.GetAsync(t => t.MallID == mallID && t.Status == Status.Normal && t.ParentID == 0 && t.IsRoot == true);
            if (articleCategoryRoot != null)
            {
                var articleCategory = await ArticleCategoryRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal && t.ParentID == articleCategoryRoot.ID);
                ViewData["Category"] = articleCategory;
            }

            if (articleId.HasValue)
            {
                var result = await ArticleRepo.GetAsync(articleId.Value);
                if (result == null)
                {
                    return View(new Entity.Article() { IsDisplayOnList = true, ViewType = Mc.Content.Enum.Article.ViewType.Article });
                }

                ViewData["SubCategory"] = await ArticleCategoryRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal && t.ParentID == result.CategoryID);

                return View(result);
            }

            return View(new Entity.Article { IsDisplayOnList = true,ViewType=Mc.Content.Enum.Article.ViewType.Article });
        }

        /// <summary>
        /// 保存内容
        /// </summary>
        /// <param name="postData">提交数据</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ArticleEdit)]
        [HttpPost]
        public async Task<JsonResult> SaveArticle(string postData)
        {
            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交的数据为空" });
            try
            {
                var sumbited = JsonConvert.DeserializeObject<Entity.Article>(postData);
                if (sumbited.ID > 0)
                {
                    var article = await ArticleRepo.GetAsync(sumbited.ID);
                    article.CategoryID = sumbited.CategoryID;
                    article.CategoryName = sumbited.CategoryName;
                    article.SubCategoryID = sumbited.SubCategoryID;
                    article.SubCategoryName = sumbited.SubCategoryName;
                    article.Title = sumbited.Title;
                    article.Author = sumbited.Author;
                    article.Summary = sumbited.Summary;
                    article.Photo = sumbited.Photo;
                    article.PhotoSmall = sumbited.PhotoSmall;
                    article.PhotoMiddle = sumbited.PhotoMiddle;
                    article.Content = HttpUtility.UrlDecode(sumbited.Content);
                    article.Rank = sumbited.Rank;
                    article.EnableComment = sumbited.EnableComment;
                    article.IsDisplayOnList = sumbited.IsDisplayOnList;
                    article.Status = sumbited.Status;
                    article.IsNotDisplayBottom = sumbited.IsNotDisplayBottom;
                    article.IsNotDisplayPublishTime = sumbited.IsNotDisplayPublishTime;
                    article.IsNotShare = sumbited.IsNotShare;
                    article.IsFullScreen = sumbited.IsFullScreen;
                    article.OuterLinkUrl = sumbited.OuterLinkUrl;
                    article.IsOuterLink = sumbited.IsOuterLink;
                    article.ViewType = sumbited.ViewType;

                    if (sumbited.Status == ArticleStatus.Published)
                        article.PublishTime = DateTime.Now;
                    else
                        article.PublishTime = null;

                    article.SharePicture = sumbited.SharePicture;
                    article.ShareTitle = sumbited.ShareTitle;
                    article.ShareContent = sumbited.ShareContent;
                    article.Updator = Identity.CMSUser.Name;
                    article.UpdatorID = Identity.CMSUser.ID;
                    article.UpdateTime = DateTime.Now;

                    //await ArticleRepo.UpdateOneAsync(t => t.ID == article.ID, article);
                    await ArticleRepo.UpdateArticleAsync(article.ID, article);
                }
                else
                {
                    sumbited.Content =HttpUtility.UrlDecode(sumbited.Content);
                    sumbited.Creator = Identity.CMSUser.Name;
                    sumbited.CreatorID = Identity.CMSUser.ID;
                    sumbited.CreateTime = DateTime.Now;

                    if (sumbited.Status == ArticleStatus.Published)
                        sumbited.PublishTime = DateTime.Now;

                    await ArticleRepo.InsertAsync(sumbited);
                }

                return Json(new { success = true, aid = sumbited.ID });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }
    }
}
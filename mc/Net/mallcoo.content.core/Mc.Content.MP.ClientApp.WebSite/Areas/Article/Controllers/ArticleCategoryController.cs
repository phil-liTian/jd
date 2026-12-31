using Mc.Content.Entity;
using Mc.Content.Enum;
using Mc.Content.MP.Repository;
using Mc.Content.MP.WebSite.Controllers;
using Mc.Content.MP.WebSite.Filters;
using Mc.Content.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Content.MP.WebSite.Areas.Article.Controllers
{
    [Area("Article")]
    public class ArticleCategoryController : BaseController
    {
        protected ArticleCategoryRepo ArticleCategoryRepository
        {
            get { return RepositoryContainer.Resolve<ArticleCategoryRepo>(); }
        }

        protected ArticleRepo ArticleRepository
        {
            get { return RepositoryContainer.Resolve<ArticleRepo>(); }
        }


        // GET: ArticleCategory
        [CheckPermission(PermissionList.ArticleCateogryList)]
        public async Task<ActionResult> List(long mallID)
        {
            var entity = await ArticleCategoryRepository.GetAsync(x => x.MallID == mallID && x.Status == Mall.Enum.Status.Normal & x.IsRoot == true);
            if (entity == null)
            {
                var model = new ArticleCategory
                {
                    MallID = mallID,
                    IsRoot = true,
                    Title = "内容分类",
                    ParentID = -1,
                    ISDisplayTitle = true,
                };
                await ArticleCategoryRepository.InsertAsync(model);
            }
            return View();
        }

        /// <summary>
        /// 新增内容分类
        /// </summary>
        /// <param name="postData">提交的数据</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ArticleCateogryEdit)]
        public async Task<JsonResult> EditArticleCategory(string postData)
        {
            string oldTitle = string.Empty;

            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交数据为空" });

            try
            {
                var model = JsonConvert.DeserializeObject<ArticleCategory>(postData);
                if (model.CategoryModel != CategoryModelType.BigPhotoTitleOn)
                    model.ISDisplayTitle = false;
                if (model.ID > 0)
                {
                    var category = await ArticleCategoryRepository.GetAsync(model.ID);

                    oldTitle = category.Title;

                    category.Title = model.Title.Trim();
                    category.SubTitle = model.SubTitle;
                    category.Photo = model.Photo;
                    category.ISDisplayTitle = model.ISDisplayTitle;
                    category.IsHide = model.IsHide;
                    category.UpdateTime = DateTime.Now;
                    category.Updator = Identity.CMSUser.Name;
                    category.UpdatorID = Identity.CMSUser.ID;
                    category.PhotoSmall = model.PhotoSmall;
                    category.CategoryModel = model.CategoryModel;
                    category.ContentModel = model.ContentModel;
                    category.Updator = Identity.CMSUser.Name;
                    category.UpdatorID = Identity.CMSUser.ID;
                    category.UpdateTime = DateTime.Now;

                    //await ArticleCategoryRepository.UpdateOneAsync(t => t.ID == category.ID, category);
                    await ArticleCategoryRepository.UpdateArticleCategory(category.ID, category);


                    //级联更新内容一级分类和二级分类
                    await UpdateArticleCategoryName(category, oldTitle);

                }
                else
                {
                    model.Title = model.Title.Trim();
                    model.Creator = Identity.CMSUser.Name;
                    model.CreatorID = Identity.CMSUser.ID;
                    model.SortNum = int.MaxValue;
                    await ArticleCategoryRepository.InsertAsync(model);
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }

        private async Task UpdateArticleCategoryName(ArticleCategory category, string oldTitle)
        {
            if (!oldTitle.Equals(category.Title))
            {
                //一级分类
                if (category.ParentID == 0)
                {
                    await ArticleRepository.UpdateManyAsync(o => o.CategoryID == category.ID, Builders<Mc.Content.Entity.Article>.Update.Set(t => t.CategoryName, category.Title));
                }
                //二级分类
                if (category.ParentID > 0)
                {
                    await ArticleRepository.UpdateManyAsync(o => o.SubCategoryID == category.ID, Builders<Mc.Content.Entity.Article>.Update.Set(t => t.SubCategoryName, category.Title));
                }
            }
        }

        /// <summary>
        /// 删除内容分类
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ArticleCateogryEdit)]
        public async Task<JsonResult> Delete(long id)
        {
            var hasSubCategory = await ArticleCategoryRepository.ExistsAsync(t => t.ParentID == id && t.Status == Mall.Enum.Status.Normal);
            if (hasSubCategory)
                return Json(new { success = false, message = "该分类下子分类，无法删除" });

            var hasArticle = await ArticleRepository.ExistsAsync(t => t.CategoryID == id || t.SubCategoryID == id);
            if (hasArticle)
                return Json(new { success = false, message = "该分类下有内容，无法删除" });

            await ArticleCategoryRepository.RemoveCategoryAsync(id, Identity.CMSUser.ID, Identity.CMSUser.Name);

            return Json(new { success = true });
        }

        /// <summary>
        /// 获取商场内容二级分类
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <param name="parentId">一级分类编号</param>
        /// <returns></returns>
        public async Task<JsonResult> GetSubCategory(long mallId, long parentId)
        {
            if (parentId == 0)
            {
                var articleCategoryRoot = await ArticleCategoryRepository.GetAsync(t => t.MallID == mallId && t.Status == Mall.Enum.Status.Normal && t.ParentID == 0 && t.IsRoot == true);
                parentId = articleCategoryRoot != null ? articleCategoryRoot.ID : 0;
            }

            var result = await ArticleCategoryRepository.GetListAsync(t => t.MallID == mallId && t.Status == Mall.Enum.Status.Normal && t.ParentID == parentId);

            return Json(new { success = true, data = result });
        }

        /// <summary>
        /// 获取内容分类列表
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.ArticleCateogryList)]
        public async Task<JsonResult> GetCategoryList(long mallId)
        {
            try
            {
                var result = (await ArticleCategoryRepository.GetListAsync(t => t.MallID == mallId && t.Status == Mall.Enum.Status.Normal)).OrderBy(x => x.ID).OrderBy(t => t.SortNum).ToList();

                var entity = await ArticleCategoryRepository.GetAsync(x => x.MallID == mallId && x.Status == Mall.Enum.Status.Normal & x.IsRoot == true);
                if (entity == null)
                    return Json(new { success = false, data = new object(), err = "根目录不存在" });

                #region 刷数据
                if (entity.ParentID == -1)
                    await ArticleCategoryRepository.UpdateParentIDAsync(mallId, entity.ID);
                #endregion
                var data = new
                {
                    id = entity.ID,
                    text = entity.Title,
                    icon = "root",
                    url = "null",
                    children = result.Where(t => t.ParentID == entity.ID).Select(t =>
                    new
                    {
                        id = t.ID,
                        text = t.Title,
                        icon = t.IsHide ? "onetree active-icon fa fa-eye-slash" : "onetree",
                        children = result.Where(d => d.ParentID == t.ID).Select(k =>
                        new { id = k.ID, text = k.Title, icon = k.IsHide ? "twotree active-icon fa fa-eye-slash" : "twotree" }).ToList()
                    }).ToList()
                };
                //var data = new
                //{
                //    id = "",
                //    text = "全部分类",
                //    icon = "root",
                //    url = "null",
                //    children = result.Where(t => t.ParentID == 0).Select(t =>
                //    new
                //    {
                //        id = t.ID,
                //        text = t.Title,
                //        icon = t.IsHide ? "onetree active-icon fa fa-eye-slash" : "onetree",
                //        children = result.Where(d => d.ParentID == t.ID).Select(k => new { id = k.ID, text = k.Title, icon = k.IsHide ? "twotree active-icon fa fa-eye-slash" : "twotree" }).ToList()
                //    }).ToList()
                //};

                return Json(new { success = true, data = data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, data = new object(), err = ex.StackTrace });
            }
        }

        /// <summary>
        /// 获取内容分类详情
        /// </summary>
        /// <param name="categoryId">分类编号</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetArticleCategoryById(long categoryId)
        {
            var result = await ArticleCategoryRepository.GetAsync(categoryId);

            return Json(result);
        }

        /// <summary>
        /// 移动内容分类
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ArticleCateogryEdit)]
        public async Task<JsonResult> UpdateSortNum(string postData)
        {
            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交数据为空" });

            try
            {
                var model = JsonConvert.DeserializeObject<List<ArticleCategory>>(postData);

                await ArticleCategoryRepository.UpdateSortNumAsync(model);

                return Json(new { success = true, error = model });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }

    }
}
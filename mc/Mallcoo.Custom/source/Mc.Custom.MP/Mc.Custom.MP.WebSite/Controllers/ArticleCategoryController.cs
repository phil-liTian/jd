using Mc.Custom.MP.Repository;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class ArticleCategoryController : BaseController
    {
        protected ArticleCategoryRepository ArticleCategoryRepository
        {
            get { return RepositoryContainer.Resolve<ArticleCategoryRepository>(); }
        }



        #region 获取商场内容分类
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
        //[CheckPermission(PermissionList.ArticleCateogryList)]
        public async Task<JsonResult> GetCategoryList(long mallId)
        {
            try
            {
                var result = (await ArticleCategoryRepository.GetListAsync(t => t.MallID == mallId && t.Status == Mall.Enum.Status.Normal)).OrderBy(x => x.ID).OrderBy(t => t.SortNum).ToList();

                var entity = await ArticleCategoryRepository.GetAsync(x => x.MallID == mallId && x.Status == Mall.Enum.Status.Normal & x.IsRoot == true);
                if (entity == null)
                    return Json(new { success = false, data = new object(), err = "根目录不存在" });

                //#region 刷数据
                //if (entity.ParentID == -1)
                //    await ArticleCategoryRepository.UpdateParentIDAsync(mallId, entity.ID);
                //#endregion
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
        #endregion


    }
}
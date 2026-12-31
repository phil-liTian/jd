using Mc.Content.MP.Business;
using Mc.Content.MP.WebSite.Controllers;
using Mc.Content.MP.WebSite.Filters;
using Mc.Content.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Content.MP.WebSite.Areas.Article.Controllers
{
    [Area("Article")]
    public class ArticleCommentController : BaseController
    {
        // GET: Article/ArticleComment
        [CheckPermission(PermissionList.ArticleCommentList)]
        public ActionResult List(long mallID, long? articleId)
        {
            ViewBag.ArticleId = articleId;

            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyword"></param>
        /// <param name="userName"></param>
        /// <param name="type"></param>
        /// <param name="publishStartTime"></param>
        /// <param name="publishEndTime"></param>
        /// <param name="jsFunc"></param>
        /// <param name="sortBy"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ArticleCommentList)]
        public async Task<PartialViewResult> ListView(long mallID, string keyword, string userName, int type, DateTime? publishStartTime,
            DateTime? publishEndTime, string jsFunc, string sortBy, long? articleId, int pageIndex = 1, int pageSize = 10)
        {
            var list = ArticleCommentBusiness.GetListAsync(mallID, keyword, userName, type, publishStartTime, publishEndTime, sortBy, articleId, pageIndex, pageSize);
            var count = ArticleCommentBusiness.GetCountAsync(mallID, keyword, userName, type, publishStartTime, publishEndTime, articleId);

            await Task.WhenAll(list, count);

            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count.Result, jsFunc + "({0})");
            ViewBag.type = type;

            if (type == 1)
            {
                ViewBag.SortBy = string.IsNullOrWhiteSpace(sortBy) ? "CreateTime" : sortBy;
            }

            return PartialView(list.Result);
        }

        /// <summary>
        /// 删除单条评论/回复
        /// </summary>
        /// <param name="commentId">评论/回复编号</param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.ArticleCommentList)]
        public async Task<JsonResult> Delete(long commentId,int type)
        {
            try
            {
                await ArticleCommentBusiness.DeleteAsync(commentId,type);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        /// <summary>
        ///置顶评论
        /// </summary>
        /// <param name="commentId">评论编号</param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.ToppingArticleComment)]
        public async Task<JsonResult> ToppingArticleComment(long commentId,bool isTopping=true)
        {
            try
            {
                 await ArticleCommentBusiness.UpdateToppingComment(commentId:commentId,isTopping: isTopping);

                return Json(new { success = true, mess = isTopping?"置顶成功":"取消置顶成功" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mess = ex.Message });
            }
        }

        /// <summary>
        /// 批量上传评论/回复
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ArticleCommentList)]
        [HttpPost]
        public async Task<JsonResult> BatchDelete(string ids,int type)
        {
            try
            {
                var idList = JsonConvert.DeserializeObject<List<long>>(ids);

                if (idList == null || !idList.Any())
                    return Json(new { success = false, message = "未选择要删除的项" });

                await ArticleCommentBusiness.DeleteBatchAsync(idList,type);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        /// <summary>
        /// 加精/取消加精
        /// </summary>
        /// <param name="commentId">评论/回复编号</param>
        /// <param name="isSelection">是否为加精选项</param>
        /// <returns></returns>
        public async Task<JsonResult> UpdateIsSelection(long commentId, bool isSelection)
        {
            try
            {
                await ArticleCommentBusiness.UpdateIsSelectionAsync(commentId, isSelection);
                if (!isSelection)
                {
                    await ArticleCommentBusiness.UpdateToppingComment(commentId: commentId, isTopping: false);
                }
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }
    }
}
using Mc.Custom.Entity.Article;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.Repository;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Enum;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class ArticleController : BaseController
    {

        /// <summary>
        /// 内容列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CustomArticleList)]
        public async Task<ActionResult> List(long mallid = 10232,string editUrl= "Edit")
        {
            ViewBag.editUrl = editUrl;
            ViewBag.MallID = mallid;
            var customMemberRightList = await CustomMemberRightsBusiness.GetList(mallid);
            return View(customMemberRightList);
        }

        /// <summary>
        /// 内容编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CustomArticleEdit)]
        public async Task<ActionResult> Edit(long mallID, long? articleId)
        {

            var articleCategory = await CustomMemberRightsBusiness.GetArticleCategory( mallID);
            if (articleCategory != null)
            {
                ViewData["Category"] = articleCategory;
            }


            var customMemberRights = new CustomMemberRights() { MallID = mallID };
            if (articleId.HasValue && articleId.Value > 0)
            {
                customMemberRights = await CustomMemberRightsBusiness.GetCustomMemberRightsById(articleId.Value);

                ViewData["SubCategory"] = await CustomMemberRightsBusiness.GetArticleSubCategory(mallID ,customMemberRights.CategoryID);
                //customMemberRights.SubCategoryIDs = new List<int> { 359 };

            }
            return View(customMemberRights);

        }

        /// <summary>
        /// 内容编辑
        /// </summary>
        /// <returns></returns>

        public async Task<ActionResult> EditXC(long mallID, long? articleId)
        {
            var articleCategory = await CustomMemberRightsBusiness.GetArticleCategory(mallID);
            if (articleCategory != null)
            {
                ViewData["Category"] = articleCategory;
            }
            var customMemberRights = new CustomMemberRights() { MallID = mallID };
            if (articleId.HasValue && articleId.Value > 0)
            {
                customMemberRights = await CustomMemberRightsBusiness.GetCustomMemberRightsById(articleId.Value);

                ViewData["SubCategory"] = await CustomMemberRightsBusiness.GetArticleSubCategory(mallID, customMemberRights.CategoryID);
                //customMemberRights.SubCategoryIDs = new List<int> { 359 };

            }
            return View(customMemberRights);

        }



        /// <summary>
        /// 保存内容
        /// </summary>
        /// <param name="postData">提交数据</param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CustomArticleEdit)]
        [ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> SaveArticle(string postData)
        {
            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交的数据为空" });
            try
            {
                var sumbited = JsonConvert.DeserializeObject<Mc.Custom.Entity.Article.CustomMemberRights>(postData);
                if (sumbited.ID > 0)
                {
                    var article = await CustomMemberRightsBusiness.GetCustomMemberRightsById(sumbited.ID);
                    article.CategoryID = sumbited.CategoryID;
                    article.CategoryName = sumbited.CategoryName;
                    article.SubCategoryID = sumbited.SubCategoryID;
                    article.SubCategoryIDs = sumbited.SubCategoryIDs;
                    article.SubCategoryName = sumbited.SubCategoryName;
                    article.Title = sumbited.Title;
                    article.LSubTitle = sumbited.LSubTitle;
                    article.LTitleImage = sumbited.LTitleImage;
                    article.SubTitle = sumbited.SubTitle;
                    article.TitleImage = sumbited.TitleImage;
                    article.ContentTitle = sumbited.ContentTitle;
                    article.ContentImage = sumbited.ContentImage;
                    //article.Author = sumbited.Author;
                    //article.Summary = sumbited.Summary;
                    //article.Photo = sumbited.Photo;
                    //article.PhotoSmall = sumbited.PhotoSmall;
                    //article.PhotoMiddle = sumbited.PhotoMiddle;
                    article.Content = Server.UrlDecode(sumbited.Content);
                    article.Rank = sumbited.Rank;
                    //article.EnableComment = sumbited.EnableComment;
                    article.IsDisplayOnList = sumbited.IsDisplayOnList;
                    article.Status = sumbited.Status;
                    //article.IsNotDisplayBottom = sumbited.IsNotDisplayBottom;
                    //article.IsNotDisplayPublishTime = sumbited.IsNotDisplayPublishTime;
                    sumbited.UpdateTime = DateTime.Now;

                    article.OuterLinkUrl = sumbited.OuterLinkUrl;
                    article.IsOuterLink = sumbited.IsOuterLink;
                    article.ViewType = sumbited.ViewType;

                    article.HaveExtButton = sumbited.HaveExtButton;
                    article.ExtButtonTitle = sumbited.ExtButtonTitle;
                    article.ExtButtonUrl = sumbited.ExtButtonUrl;
                    //if (sumbited.Status == ArticleStatus.Published)
                    //    article.PublishTime = DateTime.Now;
                    //else
                    //    article.PublishTime = null;

                    //article.SharePicture = sumbited.SharePicture;
                    //article.ShareTitle = sumbited.ShareTitle;
                    //article.ShareContent = sumbited.ShareContent;

                    await CustomMemberRightsBusiness.Update(article);
                }
                else
                {
                    sumbited.Content = Server.UrlDecode(sumbited.Content);
                    sumbited.Creator = Identity.CMSUser.Name;
                    sumbited.CreatorID = Identity.CMSUser.ID;
                    sumbited.CreateTime = DateTime.Now;

                    //if (sumbited.Status == ArticleStatus.Published)
                    //sumbited.PublishTime = DateTime.Now;

                    await CustomMemberRightsBusiness.Insert(sumbited);
                }

                return Json(new { success = true, aid = sumbited.ID });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        public async Task<JsonResult> UpdateArticleStatus(long id, int status)
        {
            var photo = await CustomMemberRightsBusiness.GetCustomMemberRightsById(id);
            if (photo == null)
            {
                return JsonResult(new { success = false, message = "修改的信息已不存在!" });
            }
            //photo.UpdatorID = Identity.CMSUser.ID;
            //photo.Updator = Identity.CMSUser.Name;
            photo.UpdateTime = DateTime.Now;
            if (status == 1)
            {
                photo.Status = Mall.Enum.Status.Normal;
            }
            else if (status == 0)
            {
                photo.Status = Mall.Enum.Status.Freezed;
            }
            else if (status == -1)
            {
                photo.IsDel = true;
            }
            await CustomMemberRightsBusiness.Update(photo);
            return JsonResult(new { success = true });
        }
    }
}
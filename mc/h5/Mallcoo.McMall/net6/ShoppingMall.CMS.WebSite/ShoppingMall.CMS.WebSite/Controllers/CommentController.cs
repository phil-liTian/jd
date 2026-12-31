using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 评论
    /// </summary>
    public class CommentController : BaseController
    {
        // GET: Comment
        public ActionResult Index()
        {
            var mallConfigGetUrl = string.Format(CMSAPIUrlConfig.MallConfig_Get, MallID);
            var mallConfigResult = CMSAPIClient._client.Get<Result<Entity.MallConfig>>(mallConfigGetUrl);
            ViewBag.MallConfig = mallConfigResult.Data?? new Entity.MallConfig();
            return View();
        }

        /// <summary>
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.CommentList)]
        public ActionResult Comments(CommentSearch model)
        {
            try
            {
                var viewModel = new CommentsModel();
                var result = CMSAPIClient._client.Post<CommentSearch, Result<CommentDomain>>(CMSAPIUrlConfig.Comment_Search, model);
                if (result.Code == CodeEnum.Success)
                {
                    viewModel.Comments = result.Data.Comments;
                    viewModel.DictImg = result.Data.DictImg??new Dictionary<long, IEnumerable<string>>();
                    viewModel.Page = new Pager().GetJumperForAjax(model.PageIndex, model.PageSize, (int)result.Data.Count, "getOrderList({0})");
                    return View(viewModel);
                }
                else
                {
                    throw result.Exception;
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        [CheckPermission(PermissionType.CommentDelete)]
        public ActionResult Delete(string id)
        {
            try
            {
                var data = new Dictionary<string, string>();
                data.Add("id", id);
                data.Add("mallid", MallID.ToString());
                var result = CMSAPIClient._client.Post<Result>(CMSAPIUrlConfig.Comment_Delete, new Dictionary<string, string>(), data);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Exception;
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }


        public ActionResult SetConfig(long mallId, bool isHideCommont) {
            var result=new Result();
            var data = new Dictionary<string, string>();
            data.Add("mallId", mallId+"");
            data.Add("isHideCommont", isHideCommont + "");
            result = CMSAPIClient._client.Post<Result>(CMSAPIUrlConfig.Commont_SetConfig, new Dictionary<string, string>(), data);
            return Json(result);
        }
    }

}

using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using MongoDB.Bson;
using Mc.Mall.MP.Business;

namespace Mc.Mall.MP.WebSite.Controllers
{
    /// <summary>
    /// 公告与通知
    /// </summary>
    public class NewsController : BaseController
    {
        private NewsRepo newsRepo
        {
            get
            {
                return RepositoryContainer.Resolve<NewsRepo>();
            }
        }
        #region 运营平台,商场平台首页 新功能和公告的Tip
        /// <summary>
        /// 运营平台、商场平台首页 新功能和公告的Tip
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult> IndexTip()
        {
            var newFunctionList = await newsRepo.GetList("", 1,false, Status.Normal, 1, 3);
            var announcementnList = await newsRepo.GetList("", 2, false,Status.Normal, 1, 3);
            dynamic viewModel = new System.Dynamic.ExpandoObject();
            viewModel.NewFunctionList = newFunctionList;
            viewModel.AnnouncementnList = announcementnList;
            return View(viewModel);
        }

        public async Task<ActionResult> IndexList()
        {
            return View();
        }

        /// <summary>
        /// 新MP后台首页公告
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> IndexListView(long? mallId,string jsFunc = "", int pageIndex = 1, int pageSize = 10)
        {
            var newFunctionList = await newsRepo.GetNoticeList("", null, false, Enum.Status.Normal, pageIndex, pageSize);
            long count = await newsRepo.GetNoticeCount("", null, false, Enum.Status.Normal);
            var page = new Util.Pager().GetJumperForAjax(pageIndex, pageSize,(int)count, jsFunc + "({0})");
            ViewBag.pager = page;
            ViewBag.mallID = mallId;
            return View(newFunctionList);
        }

        #endregion

        #region 列表
        /// <summary>
        /// 新功能列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.NewsList)]
        public ActionResult NewFunctionList(int categoryID = (int)NewsType.NewFunction)
        {
            ViewBag.CategoryID = categoryID;
            return View("List");
        }

        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.NewsList)]
        public ActionResult List()
        {
            return View();
        }

        [CheckPermission(PermissionList.NewsList)]
        public async Task<ActionResult> ListView(string title, int? categoryID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            ViewBag.list = await newsRepo.GetList(title: title, categoryID: categoryID,isPubDate:true, pageIndex: pageIndex);
            int count = await newsRepo.GetCount(title, categoryID,true);
            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            return View();
        }
        #endregion

        #region 删除
        /// <summary>
        /// 根据id修改状态（删除）
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.NewsEdit)]
        public async Task<JsonResult> UpdateNewsStatus(long id, Status status)
        {
            bool success = false;
            await newsRepo.FindOneAndUpdateAsync(x => x.ID == id, NewsRepo.Update.Set(u => u.Status, status),Identity.MallID,Identity.CMSUser.ID,Identity.CMSUser.Name);
            success = true;
            return Json(new { success = success, err = "错误，操作失败！" });
        }
        #endregion

        #region 新增、编辑
        /// <summary>
        /// 新增、编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.NewsEdit)]
        public async Task<ActionResult> Edit(long? id)
        {
            var news = new News();
            if (id.HasValue)
            {
                news = await newsRepo.GetAsync(id.Value);
            }
            var newType = await BasicDataDict.GetBasicDictOptions(((int)BasicDataType.NewsType).ToString(), selectVal: news.CategoryID.ToString());
            var publishPlatform = await BasicDataDict.GetBasicDictOptions(((int)BasicDataType.PublishPlatform).ToString(), selectVal: news.PlatformID.ToString());
            ViewBag.news = news;
            ViewBag.newType = newType;
            ViewBag.publishPlatform = publishPlatform;
            return View();
        }

        [HttpPost]
        [CheckPermission(PermissionList.NewsEdit)]
        [ValidateInput(false)]
        public async Task<JsonResult> PostNews(string data,string Category,string Platform, string pContent)
        {
            var flag = false;
            try
            {
                var model = Newtonsoft.Json.JsonConvert.DeserializeObject<News>(data);
                if (!string.IsNullOrWhiteSpace(pContent))
                {
                    model.Content = pContent;
                }
                model.Category = Category;
                model.Platform = Platform;

                if (model.ID == 0)
                {//新增
                    model.CreatorID = Identity.CMSUser.ID;
                    model.Creator = Identity.CMSUser.Name;

                    await newsRepo.InsertAsync(model);
                    flag = true;
                }
                else
                {//修改
                    //get
                    var orginModel = await newsRepo.GetAsync(model.ID);
                    var oldomcc = orginModel.ToBsonDocument();

                    //不修改的部分
                    model.Status = orginModel.Status;//此处的修改不变更状态
                    model.Createtime = orginModel.Createtime;
                    model.CreatorID = orginModel.CreatorID;
                    model.Creator = orginModel.Creator;

                    //update
                    model.UpdateTime = DateTime.Now;
                    model.UpdateUserID = Identity.CMSUser.ID;
                    model.UpdateUser = Identity.CMSUser.Name;

                    await newsRepo.UpdateAsync(t => t.ID == model.ID, model, oldomcc);
                    flag = true;
                }

                return Json(new { success = flag, err = "" });
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
        }
        #endregion

        #region 详情
        /// <summary>
        /// 详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActionResult> Detail(long id)
        {
            ViewBag.mallId = Identity.MallID;
            ViewBag.IndexFlag = false;
            var news = new News();
            news = await newsRepo.GetAsync(id);
            ViewBag.UserName = string.IsNullOrEmpty(Identity.CMSUser.NickName) ? Identity.CMSUser.Name : Identity.CMSUser.NickName;
            return View(news);
        }
        #endregion
    }
}
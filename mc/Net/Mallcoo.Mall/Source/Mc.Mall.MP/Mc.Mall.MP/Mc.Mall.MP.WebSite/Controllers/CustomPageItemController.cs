using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Models;
using Mc.Mall.MP.WebSite.Util;
using MongoDB.Bson;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class CustomPageItemController : BaseController
    {
        #region 初始化
        private static MallRepo mallRepo
        {
            get { return RepositoryContainer.Resolve<MallRepo>(); }
        }
        private static CustomPageItemRepo customPageItemRepo
        {
            get { return RepositoryContainer.Resolve<CustomPageItemRepo>(); }
        }
        
        #endregion

        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CustomPageItem)]
        public async Task<ActionResult> CustomPageItemList()
        {
            ViewBag.mallList = await mallRepo.GetListAsync(x => x.Status == Mc.Mall.Enum.Status.Normal, null, t => t.ID, SortType.Ascending);
            return View();
        }

        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CustomPageItem)]
        public async Task<ActionResult> CustomPageItemListView(long? id, long? mallID,string name,Status? status, string sf, string sd, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            ViewBag.usedForTypeDic = new Dictionary<int, string>() {
                { 0,"全部" },
                { 1,"首页" },
                { 2,"个人中心" },
            };
            var list = await customPageItemRepo.GetList(id, mallID, name, status, sf, sd, pageIndex, pageSize);
            long count = await customPageItemRepo.GetCount(id, mallID, name, status);
            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.list = list;
            var mallList = await mallRepo.GetListAsync(x => x.Status != Status.Deleted, null, t => t.ID, SortType.Ascending);
            ViewBag.mallDic = mallList.ToDictionary(k => k.ID, v => v.Name);
            return View();
        }


        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.CustomPageItem)]
        public async Task<JsonResult> ChangeStatus(int ID,Status status)
        {
            bool success = false;
            string err = "错误，操作失败！";

            var obj = await customPageItemRepo.GetAsync(t => t.ID == ID && t.Status != Status.Deleted);

            if (obj != null)
            {
                await customPageItemRepo.FindOneAndUpdateAsync(x => x.ID == ID && x.Status != Status.Deleted, CustomPageItemRepo.Update.Set("Status", status), 0, Identity.CMSUser.ID, Identity.CMSUser.Name);
                success = true;
            }
            return Json(new { success = success, err = err });
        }



        [CheckPermission(PermissionList.CustomPageItem)]
        public async Task<ActionResult> CustomPageItemEdit(long? id)
        {
            if (id.HasValue)
            {
                ViewBag.model = await customPageItemRepo.GetAsync(x => x.ID == id);
            }
            ViewBag.list = await customPageItemRepo.GetListAsync(x => x.Status == Status.Normal, null, t => t.ID, SortType.Descending);
            ViewBag.mallList = await mallRepo.GetListAsync(x => x.Status == Status.Normal, null, t => t.ID, SortType.Ascending);
            return View();
        }

        [HttpPost]
        [CheckPermission(PermissionList.CustomPageItem)]
        [ValidateInput(false)]
        public async Task<JsonResult> DoSave(CustomPageItem model)
        {
            bool success = false;
            string err = string.Empty;

            //var model = JsonConvert.DeserializeObject<CustomPageItem>(data, settings);
            if (model == null)
            {
                return Json(new { success = success, err = "数据发生错误，请重试！" });
            }
            if (model.MallID <= 0)
            {
                return Json(new { success = success, err = "请选择商场！" });
            }
            if (string.IsNullOrEmpty(model.Name))
            {
                return Json(new { success = success, err = "请填写组件名称！" });
            }

            long userID = Identity.CMSUser.ID;
            string userName = Identity.CMSUser.Name;

            if (model.ID ==0)
            {
                await customPageItemRepo.InsertAsync(model, userID, userName);
                success = true;
            }
            else
            {
                var originModel = await customPageItemRepo.GetAsync(x => x.ID == model.ID);
                if (originModel != null)
                {
                    var oldomcc = originModel.ToBsonDocument();

                    //originModel.MallID = model.MallID;
                    originModel.Name = model.Name;
                    originModel.UsedForType = model.UsedForType;
                    originModel.Html = model.Html;
                    originModel.Js = model.Js;
                    originModel.Css = model.Css;
                    await customPageItemRepo.UpdateAsync(x => x.ID == originModel.ID, originModel, oldomcc, userID, userName);
                    success = true;
                }
                else
                {
                    return Json(new { success = success, err = "参数错误，不存在该数据！" });
                }
            }

            success = true;
            return Json(new { success = success, err = err });
        }

        /// <summary>
        /// 批量新增
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> CustomPageItemAdd()
        {
            ViewBag.list = await customPageItemRepo.GetListAsync(x => x.Status == Status.Normal, null, t => t.ID, SortType.Descending);
            ViewBag.mallList = await mallRepo.GetListAsync(x => x.Status == Status.Normal, null, t => t.ID, SortType.Ascending);
            return View();
        }

        [HttpPost]
        [CheckPermission(PermissionList.CustomPageItem)]
        [ValidateInput(false)]
        public async Task<JsonResult> DoSaveList(CustomPageItemRequest request)
        {
            bool success = false;
            string err = string.Empty;

            if (request.CustomPageItem == null)
            {
                return Json(new { success = success, err = "数据发生错误，请重试！" });
            }
            if (request.MallIdList==null || request.MallIdList.Count<1)
            {
                return Json(new { success = success, err = "请选择商场！" });
            }
            if (string.IsNullOrEmpty(request.CustomPageItem.Name))
            {
                return Json(new { success = success, err = "请填写组件名称！" });
            }
            if (request.CustomPageItem.ID>0)
            {
                return Json(new { success = success, err = "仅支持新增操作！" });
            }



            long userID = Identity.CMSUser.ID;
            string userName = Identity.CMSUser.Name;

            var customList = new List<CustomPageItem>();
            var now = DateTime.Now;
            CustomPageItem customeEn;
            foreach (var item in request.MallIdList)
            {
                customeEn = new CustomPageItem();
                customeEn.Css = request.CustomPageItem.Css;
                customeEn.Js = request.CustomPageItem.Js;
                customeEn.Html = request.CustomPageItem.Html;
                customeEn.Name = request.CustomPageItem.Name;
                customeEn.UsedForType = request.CustomPageItem.UsedForType;

                customeEn.CreateTime = now;
                customeEn.CreatorID = userID;
                customeEn.Creator = userName;

                customeEn.UpdateTime = now;
                customeEn.UpdatorID = userID;
                customeEn.Updator = userName;
                customeEn.MallID = item;
                customList.Add(customeEn);
            }

            await customPageItemRepo.InsertBatchAsync(customList);

            success = true;
            return Json(new { success = success, err = err });

        }

        #region 获取商场信息

        public async Task<ActionResult> ShowMallList()
        {
            var mallGroupList = new List<ShowGroupMallModel>();
            var mallList = await mallRepo.GetListMall();
            if(mallList!=null && mallList.Count>0)
            {
                var mallGroup = mallList.GroupBy(x => x.GroupID);
                List<GroupMallModel> mallModelList;
                GroupMallModel groupMallModel ;
                ShowGroupMallModel showGroupMallModel ;
                foreach(var groupItem in mallGroup)
                {
                    showGroupMallModel = new ShowGroupMallModel();
                    mallModelList = new List<GroupMallModel>();
                    showGroupMallModel.GroupID = groupItem.Key.HasValue ? groupItem.Key.Value : 0;
                    foreach(var item in groupItem)
                    {
                        groupMallModel = new GroupMallModel();
                        groupMallModel.MallID = item.ID;
                        groupMallModel.MallName = item.Name;
                        mallModelList.Add(groupMallModel);
                        showGroupMallModel.GroupName = (item.GroupID.HasValue && item.GroupID.Value > 0) ? item.GroupName : "未分组";
                    }
                    showGroupMallModel.GroupMallModelList = mallModelList;
                    mallGroupList.Add(showGroupMallModel);
                }
            }

            ViewBag.MallGroupList = mallGroupList;

            return View();
        }
        #endregion

    }
}
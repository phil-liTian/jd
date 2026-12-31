using Mc.CatCoupon.ContractModel.DTO.MP;
using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Enum;
using Mc.CatCoupon.MP.Service;
using Mc.CatCoupon.MP.WebSite.Core;
using Mc.CatCoupon.MP.WebSite.Filters;
using Mc.Web.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CatCoupon.MP.WebSite.Controllers
{
    public class CatMenuController : BaseController
    {
        private static CatMenuService catMenuService = new CatMenuService();
        private static CatMenuGroupService catMenuGroupService = new CatMenuGroupService();

        [CheckPermission(PermissionList.cv_CatMenuList)]
        public async  Task<ActionResult> List(int searchGroupId = 0)
        {
            ViewBag.SearchGroupId = searchGroupId;
            var groupList = await catMenuGroupService.GetList();
            ViewBag.GroupList = groupList;
            ViewBag.Title = "猫管家菜单管理";
            return View();
        }

        /// <summary>
        /// 导出列表
        /// </summary>
        /// <param name="uet">导出</param>
        /// <param name="createTimeBegin"></param>
        /// <param name="createTimeEnd"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ActionResult> ListView(long groupId, MenuType menuType, string jsFunc, int pageIndex, int pageSize)
        {
            var tupleItem = await catMenuService.GetPageList(groupId, menuType, pageIndex: pageIndex, pageSize: pageSize);
            var groupList = await catMenuGroupService.GetList();
            var dataList = new List<CatMenuModel>();
            foreach(var dataItem in tupleItem.Item1)
            {
                dataList.Add(new CatMenuModel()
                {
                    ID = dataItem.ID,
                    MenuShowName = dataItem.MenuShowName,
                    Icon = dataItem.Icon,
                    IconSrc = ImageUtility.FormatImgUrl(dataItem.Icon, 20, 20, PhotoResizeTypeEnum.WidthBase),
                    MenuUrl = dataItem.MenuUrl,
                    PermissionName = dataItem.PermissionName,
                    PermissionSite = dataItem.PermissionSite,
                    ServiceMarketId = dataItem.ServiceMarketId,
                    MenuGroupId = dataItem.MenuGroupId,
                    MenuType = (int)dataItem.MenuType,
                    MenuTypeName = dataItem.MenuType.Description(),
                    SystemType = (int)dataItem.SystemType,
                    SystemTypeName = dataItem.SystemType.Description(),
                    CmsUserTypeName = dataItem.CmsUserType.Description(),
                    CreateTime = dataItem.CreateTime,
                    UpdateTime = dataItem.UpdateTime,
                    LastUpdator = dataItem.LastUpdator,
                    GroupName = groupList.FirstOrDefault(x => x.ID == dataItem.MenuGroupId)?.GroupName,
                    Weight = dataItem.Weight,
                    MenuChannel = GetChannelContent(dataItem),
                    PmsProductId=dataItem.PmsProductId
                });
            }
            ViewBag.List = dataList;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, tupleItem.Item2, jsFunc + "({0})");
            return View();
        }

        private string GetChannelContent(CatMenu menu)
        {
            var menuConent = "";
            if(menu.IsH5Channel)
            {
                menuConent += MenuChannel.H5.Description() + ",";
            }
            if (menu.IsMiniAppChannel)
            {
                menuConent += MenuChannel.MiniApp.Description() + ",";
            }
            if(!string.IsNullOrEmpty(menuConent))
            {
                menuConent = menuConent.Substring(0, menuConent.Length - 1);
            }
            return menuConent;
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> Add(long menuId = 0, int searchGroupId = 0)
        {
            ViewBag.SearchGroupId = searchGroupId;
            ViewBag.GroupList = await catMenuGroupService.GetList();
            return View(menuId);
        }

        /// <summary>
        /// 修改每人最多领取
        /// </summary>
        /// <param name="id"></param>
        /// <param name="putCount"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> AddMenu(CatMenu entity)
        {
            bool success = false;
            var now = DateTime.Now;
            entity.CreateTime = now;
            entity.LastUpdator = currentUser.Name;
            entity.UpdateTime = now;
            await catMenuService.Add(entity);
            success = true;
            return Json(new { success });
        }

        [HttpPost]
        public async Task<JsonResult> UpdateMenu(CatMenu entity)
        {
            bool success = false;
            entity.LastUpdator = currentUser.Name;
            entity.UpdateTime = DateTime.Now;
            await catMenuService.Update(entity);
            success = true;
            return Json(new { success });
        }

        /// <summary>
        ///删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> Delete(long id)
        {
            bool success = false;
           
            await catMenuService.Delete(id, currentUser.Name);
            success = true;
            return Json(new {success});
        }
        [HttpPost]
        public async Task<JsonResult> GetMenu(long id)
        {
            var success = false;
            var data = await catMenuService.GetMenu(id);
            var dataModel = new CatMenuModel();
            if (data != null)
            {
                dataModel.ID = data.ID;
                dataModel.MenuShowName = data.MenuShowName;
                dataModel.Icon = data.Icon;
                dataModel.IconSrc = ImageUtility.FormatImgUrl(data.Icon, 40, 40, PhotoResizeTypeEnum.WidthBase);
                dataModel.MenuUrl = data.MenuUrl;
                dataModel.PermissionName = data.PermissionName;
                dataModel.PermissionSite = data.PermissionSite;
                dataModel.ServiceMarketId = data.ServiceMarketId;
                dataModel.MenuGroupId = data.MenuGroupId;
                dataModel.MenuType = (int)data.MenuType;
                dataModel.CmsUserType = (int)data.CmsUserType;
                dataModel.SystemType = (int)data.SystemType;
                dataModel.MenuGroupId = data.MenuGroupId;
                dataModel.Desc = data.Desc;
                dataModel.Weight = data.Weight;
                dataModel.IsH5Channel = data.IsH5Channel;
                dataModel.IsMiniAppChannel = data.IsMiniAppChannel;
                dataModel.PmsProductId = data.PmsProductId;

                dataModel.MiniParams = new MiniParamsModel();
                if (data.SystemType == SystemType.GotMini)
                {
                    dataModel.MiniParams.AppId = data?.MiniParams?.AppId;
                    dataModel.MiniParams.ExtraData = data?.MiniParams?.ExtraData;
                    dataModel.MiniParams.Path = data?.MiniParams?.Path;
                }
                success = true;
            }
            return Json(new { success, data = dataModel });
        }
    }
}
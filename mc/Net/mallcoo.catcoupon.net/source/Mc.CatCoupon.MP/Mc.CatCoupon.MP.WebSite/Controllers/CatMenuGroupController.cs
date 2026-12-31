using Mc.CatCoupon.Entity;
using Mc.CatCoupon.MP.Service;
using Mc.CatCoupon.MP.WebSite.Core;
using Mc.CatCoupon.MP.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CatCoupon.MP.WebSite.Controllers
{
    public class CatMenuGroupController : BaseController
    {
        private static CatMenuGroupService catMenuGroupService = new CatMenuGroupService();

        [CheckPermission(PermissionList.cv_CatMenuGroupList)]
        public ActionResult List()
        {
            ViewBag.Title = "猫管家菜单分组管理";
            return View();
        }

        /// <summary>
        /// 分页列表
        /// </summary>
        /// <param name="uet">导出</param>
        /// <param name="createTimeBegin"></param>
        /// <param name="createTimeEnd"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ActionResult> ListView(string jsFunc, int pageIndex, int pageSize)
        {
            var tupleItem = await catMenuGroupService.GetPageList(pageIndex: pageIndex, pageSize: pageSize);
            ViewBag.List = tupleItem.Item1;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, tupleItem.Item2, jsFunc + "({0})");
            return View();
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <returns></returns>
        public ActionResult Add(long menuGroupId = 0)
        {
            return View(menuGroupId);
        }

        /// <summary>
        /// 修改每人最多领取
        /// </summary>
        /// <param name="id"></param>
        /// <param name="putCount"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> AddMenuGroup(CatMenuGroup entity)
        {
            bool success = false;
            var now = DateTime.Now;
            entity.CreateTime = now;
            entity.LastUpdator = currentUser.Name;
            entity.UpdateTime = now;
            await catMenuGroupService.Add(entity);
            success = true;
            return Json(new { success });
        }
        [HttpPost]
        public async Task<JsonResult> UpdateMenuGroup(CatMenuGroup entity)
        {
            bool success = false;
            entity.LastUpdator = currentUser.Name;
            entity.UpdateTime = DateTime.Now;
            await catMenuGroupService.Update(entity);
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
           
            await catMenuGroupService.Delete(id, currentUser.Name);
            success = true;
            return Json(new {success});
        }
        [HttpPost]
        public async Task<JsonResult> GetMenuGroup(long id)
        {
            var success = false;
            var data = await catMenuGroupService.GetMenuGroup(id);
            if (data != null)
            {
                success = true;
            }
            return Json(new { success, data });
        }
    }
}
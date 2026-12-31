using Mc.Mall.Entity;
using Mc.Mall.Enum.Ics;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.Repository.Ics;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using MallCoo.Framework.MongoDB;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class IcsController : BaseController
    {
        #region 实例化
        private AcountRepo icsAcountRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AcountRepo>();
            }
        }
        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        #endregion

        #region 账号列表
        /// <summary>
        /// 账号列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.Ics_AccountList)]
        public async Task<ActionResult> AccountList()
        {
            ViewBag.mallList = await mallRepo.GetListAsync(x => x.Status == Mc.Mall.Enum.Status.Normal, null, t => t.ID, SortType.Ascending);
            return View();
        }

        /// <summary>
        /// 获取账号列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.Ics_AccountList)]
        public async Task<ActionResult> AccountListView(Mc.Mall.Enum.Status? status, long? mallId, Enum.Ics.RobotType? robotType, string jsFunc, int pageIndex = 1, int pageSize = 20)
        {

            var list = await icsAcountRepo.GetList(mallId, status, robotType, pageIndex, pageSize);

            long count = await icsAcountRepo.GetCount(mallId, status, robotType);

            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            return View(list);
        }

        #endregion

        #region 详情
        /// <summary>
        /// 账号详情
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.Ics_AccountEdit)]
        public async Task<ActionResult> AccountEdit(long? id)
        {
            ViewBag.mallList = await mallRepo.GetListAsync(x => x.Status == Mc.Mall.Enum.Status.Normal, null, t => t.ID, SortType.Ascending);
            ViewBag.IcsAccount = new IcsAccount();
            if (id.HasValue && id > 0)
            {
                var icsAccount = await icsAcountRepo.Get(id.Value);
                ViewBag.IcsAccount = icsAccount;
            }
            return View();
        }
        #endregion

        #region 操作
        /// <summary>
        /// 新增/修改
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.Ics_AccountEdit)]
        [HttpPost]
        public async Task<JsonResult> SaveIcsAccount(IcsAccount icsAccount)
        {
            try
            {
                DateTime now = DateTime.Now;
                //IcsAccount icsAccount = JsonConvert.DeserializeObject<IcsAccount>(data, settings);

                if (icsAccount == null)
                {
                    return JsonResult(new { success = false, err = "保存账号失败，提交信息有误！" });
                }
                else
                {
                    var exists = await icsAcountRepo.CheckIcsAccountExists(icsAccount.ID, icsAccount.MallID, icsAccount.AppType);
                    if (exists) {
                        return JsonResult(new { success = false, err = "保存账号失败，已经存在该类型账号！" });
                    }
                    if (icsAccount.ID == 0)
                    {
                        var mall = await mallRepo.GetAsync(x => x.ID == icsAccount.MallID);
                        if (mall != null)
                        {
                            icsAccount.MallName = mall.Name;
                        }
                        //新增
                        icsAccount.IsDel = false;
                        icsAccount.Status = Enum.Status.Normal;
                        icsAccount.CreateTime = now;
                        icsAccount.CreatorID = Identity.CMSUser.ID;
                        icsAccount.Creator = Identity.CMSUser.Name;
                        icsAccount.UpdateTime = now;
                        icsAccount.UpdatorID = Identity.CMSUser.ID;
                        icsAccount.Updator = Identity.CMSUser.Name;
                        bool success = await icsAcountRepo.Insert(icsAccount);
                        if (success)
                        {
                            return JsonResult(new { success = true, err = "" });
                        }
                        else
                        {
                            return JsonResult(new { success = false, err = "新增失败" });
                        }
                    }
                    else
                    {
                        //编辑
                        icsAccount.UpdateTime = now;
                        icsAccount.UpdatorID = Identity.CMSUser.ID;
                        icsAccount.Updator = Identity.CMSUser.Name;
                        bool success = await icsAcountRepo.Modify(icsAccount);
                        if (success)
                        {
                            return JsonResult(new { success = true, err = "" });
                        }
                        else
                        {
                            return JsonResult(new { success = false, err = "修改失败" });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return JsonResult(new { success = false, err = "异常：" + ex.Message });
            }
        }



        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.Ics_AccountEdit)]
        [HttpPost]
        public async Task<JsonResult> DeleteIcsAccount(long id)
        {
            try
            {
                IcsAccount icsAccount =await icsAcountRepo.Get(id);

                if (icsAccount == null)
                {
                    return JsonResult(new { success = false, err = "删除账号失败，帐号不存在！" });
                }
                else
                {
                    //删除
                    bool success = await icsAcountRepo.Delete(id, Identity.CMSUser.ID, Identity.CMSUser.Name);
                    if (success)
                    {
                        return JsonResult(new { success = true, err = "" });
                    }
                    else
                    {
                        return JsonResult(new { success = false, err = "删除失败" });
                    }
                }
            }
            catch (Exception ex)
            {
                return JsonResult(new { success = false, err = "异常：" + ex.Message });
            }
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.Ics_AccountEdit)]
        [HttpPost]
        public async Task<JsonResult> UpdateAccountStatus(long id,Enum.Status status )
        {
            try
            {
                IcsAccount icsAccount = await icsAcountRepo.Get(id);

                if (icsAccount == null)
                {
                    return JsonResult(new { success = false, err = "修改失败，帐号不存在！" });
                }
                else if (status == Enum.Status.Freezed)
                {
                    //禁用
                    bool success = await icsAcountRepo.Freeze(id, Identity.CMSUser.ID, Identity.CMSUser.Name);
                    if (success)
                    {
                        return JsonResult(new { success = true, err = "" });
                    }
                    else
                    {
                        return JsonResult(new { success = false, err = "禁用失败" });
                    }
                }
                else {
                    //启用
                    bool success = await icsAcountRepo.Enable(id, Identity.CMSUser.ID, Identity.CMSUser.Name);
                    if (success)
                    {
                        return JsonResult(new { success = true, err = "" });
                    }
                    else
                    {
                        return JsonResult(new { success = false, err = "启用失败" });
                    }
                }
            }
            catch (Exception ex)
            {
                return JsonResult(new { success = false, err = "异常：" + ex.Message });
            }
        }
        #endregion
    }
}
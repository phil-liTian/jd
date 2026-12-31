using ArxOne.MrAdvice.Advice;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.CustomMiniProgramModule;
using Mc.Custom.Enum.CustomMiniProgramModule;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Models;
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
    public class CustomMiniProgramModuleController : BaseController
    {
        [CheckPermission(PermissionList.CustomMiniProgramModuleList)]
        public ActionResult List()
        {
            return View();
        }
        /// <summary>
        /// 定制模块列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CustomMiniProgramModuleList)]
        public async Task<ActionResult> ListView(long mallId = 0, CustomMiniProgramModuleNameEnum name = CustomMiniProgramModuleNameEnum.CustomMiniProgramModuleItemModel, string page = "", string jsFunc = "", int pageIndex = 1, int pageSize = 10)
        {
            var tuple = await CustomMiniProgramModuleBusiness<CustomMiniProgramModuleItemModel>.GetPageListAsync(mallId: mallId, name: name, page: page, pageIndex: pageIndex, pageSize: pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");

            //ViewBag.MemberTypeUpList = tuple.Item1;
            ViewBag.pager = pager;
            return View(tuple.Item1);
        }

        /// <summary>
        /// 跳转微信客服
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CustomMiniProgramModuleEdit)]
        public async Task<ActionResult> GoToWechatCustomerServiceModuleEdit(long id, long mallId, string page, long itemId)
        {
            if (mallId == 0)
            {
                return HttpNotFound();
            }
            ViewBag.MallID = mallId;
            ViewBag.ItemID = itemId;
            ViewBag.ID = id;
            var entity = await CustomMiniProgramModuleBusiness<GoToWechatCustomerServiceModule>.GetAsync(mallId, id, page, itemId);
            if (entity == null)
            {
                return View(new GoToWechatCustomerServiceModule());
            }
            return View(entity.ModuleData);
        }
        /// <summary>
        /// 跳转微信客服
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CustomMiniProgramModuleEdit)]
        [HttpPost]
        public async Task<ActionResult> GoToWechatCustomerServiceEdit(long id, long mallId, string page, long itemId, GoToWechatCustomerServiceModule model)
        {
            var result = new ResponseModel() { };
            if (model == null || mallId == 0 || string.IsNullOrEmpty(page))
            {
                result = new ResponseModel() { Code = 0, Message = "参数错误" };
                return Json(result);
            }
            var entity = new CustomMiniProgramModuleSetting<GoToWechatCustomerServiceModule>()
            {
                ID = id,
                MallID = mallId,
                Page = page,
                ItemID = itemId,
                UpdatorID = Identity.CMSUser.ID,
                Updator = Identity.CMSUser.Name,
                ModuleData = model,
            };
            if (CheckLoginUtil.IsHasPermission(PermissionList.CustomMiniProgramModuleEditDevelop))
            {
                await CustomMiniProgramModuleBusiness<GoToWechatCustomerServiceModule>.Save(entity);
            }
            else
            {
                await CustomMiniProgramModuleBusiness<GoToWechatCustomerServiceModule>.SaveWithSet(entity, new System.Linq.Expressions.Expression<Func<GoToWechatCustomerServiceModule, object>>[] { o => o.Title, o => o.SubTitle, o => o.ModalContent, o => o.ModalContentImage });
            }
            return Json(result);
        }

        /// <summary>
        /// 跳转微信客服
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CustomMiniProgramModuleEdit)]
        [HttpPost]
        public async Task<ActionResult> CustomMiniProgramModuleEnable(long id, long mallId, bool flag)
        {
            var result = new ResponseModel() { };
            if (mallId == 0)
            {
                result = new ResponseModel() { Code = 0, Message = "参数错误" };
                return Json(result);
            }
            await CustomMiniProgramModuleBusiness<GoToWechatCustomerServiceModule>.ChangeEnable(new CustomMiniProgramModuleSetting<GoToWechatCustomerServiceModule>()
            {
                ID = id,
                MallID = mallId,
                IsEnable = flag,
                Updator = Identity.CMSUser.Name,
                UpdatorID = Identity.CMSUser.ID,
            });

            result.Code = 1;
            return Json(result);
        }
    }
}
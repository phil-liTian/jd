using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Mc.Content.Entity;
using Mc.Content.Entity.Sales;
using Mc.Content.MP.Business.Sales;
using Mc.Content.MP.Repository.Sales;
using Mc.Content.MP.WebSite.Controllers;
using Mc.Content.MP.WebSite.Filters;
using Mc.Content.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mc.Content.MP.WebSite.Areas.Sales.Controllers
{
    [Area("Sales")]
    [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
    public class SalesShopGroupController : BaseController
    {
        #region 实例化
        /// <summary>
        /// 商户组别配置
        /// </summary>
        private static SalesShopGroupRepo salesShopGroupRepo {
            get
            {
                return RepositoryContainer.Resolve<SalesShopGroupRepo>();
            }
        }
        #endregion

        /// <summary>
        /// 商户组别列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.SalesShopGroupList)]
        public ActionResult List(long mallID)
        {
            ViewBag.mallID = mallID;

            return View();
        }

        /// <summary>
        /// 商户组别列表视图
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.SalesShopGroupList)]
        public async Task<ActionResult> ListView(long mallID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var list = await SalesShopGroupBusiness.GetListAsync(mallID, pageIndex, pageSize);
            var count = await SalesShopGroupBusiness.GetCountAsync(mallID);
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.List = list;

            return View();
        }

        /// <summary>
        /// 新增/编辑  保存
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.SalesShopGroupEdit)]
        public async Task<JsonResult> DoEdit(string formData)
        {
            var flag = true;
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<SalesShopGroup>(formData, settings);
                    var shopNameLists = await SalesShopGroupBusiness.GetShopNameListAsync(model.MallID, model.ShopIDLists);

                    if (model.ID > 0)//编辑
                    {
                        var entity = await salesShopGroupRepo.GetAsync(model.ID);
                        entity.Name = model.Name;
                        entity.ShopIDLists = model.ShopIDLists;
                        entity.ShopNameLists = shopNameLists;
                        entity.UpdatorID = Identity.CMSUser.ID;
                        entity.Updator = Identity.CMSUser.Name;
                        entity.UpdateTime = DateTime.Now;

                        await SalesShopGroupBusiness.UpdateAsync(entity);
                    }
                    else//新增
                    {
                        model.CreatorID = Identity.CMSUser.ID;
                        model.Creator = Identity.CMSUser.Name;
                        model.ShopNameLists = shopNameLists;
                        await SalesShopGroupBusiness.InsertAsync(model);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = !flag,
                    err = ex.Message
                });
            }

            return Json(new { success = flag });
        }
        /// <summary>
        /// 编辑获取数据展示
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.SalesShopGroupEdit)]
        public async Task<ActionResult> GetData(long id)
        {
            var entity = await SalesShopGroupBusiness.GetByIDAsync(id);

            return JsonResult(new { data = entity });
        }

        /// <summary>
        /// 获取已选择的商户
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActionResult> GetSelectedShopList(long mallID, List<long> selectedShopID)
        {
            var selectedShopList = await SalesShopGroupBusiness.GetSelectedShopListAsync(mallID, selectedShopID);

            return JsonResult(new { data = selectedShopList });
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActionResult> Delete(long id)
        {
            var flag = false;
            flag =  await SalesShopGroupBusiness.DeleteAsync(id);

            return Json(new { success = flag });
        }

    }
}
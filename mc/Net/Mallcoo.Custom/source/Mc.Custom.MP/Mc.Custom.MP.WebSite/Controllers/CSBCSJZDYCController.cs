using Mc.Custom.Entity.CSBCSJZDYC;
using Mc.Custom.Entity.Discount;
using Mc.Custom.Entity.HJ;
using Mc.Custom.Entity.XC;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.Repository.CSBCSJZDYC;
using Mc.Custom.MP.Repository.HJ;
using Mc.Custom.MP.WebSite.Filters;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    /// <summary>
    /// 【长沙北辰三角洲大悦城】
    /// </summary>
    public class CSBCSJZDYCController : BaseController
    {
        private static CSBCSJZDYCTabBarRepository _ComponentsRepository => RepositoryContainer.Resolve<CSBCSJZDYCTabBarRepository>();

        public async Task<ActionResult> ComponentsConfig(long mallid = 10232)
        {
            ViewBag.MallID = mallid;
            var entity = await _ComponentsRepository.GetAsync(x => x.MallID == mallid);
            if (entity == null)
            {
                entity = new CSBCSJZDYCTabBar();
                entity.MallID = mallid;
            }
            return View(entity);
        }
        #region 保存组件内容
        [ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> SaveComponentConfig(CSBCSJZDYCTabBar sumbited)
        {
            var result = await SaveComponentConfigEntity(sumbited);
            return Json(new { success = result.Item1, err = result.Item2 });
        }
        public async Task<Tuple<bool, string>> SaveComponentConfigEntity(CSBCSJZDYCTabBar entity)
        {
            try
            {
                if (entity.ID > 0)
                {
                    var fiter = CSBCSJZDYCTabBarRepository.Filter.Where(d => d.ID == entity.ID);
                    var updateFilter = CSBCSJZDYCTabBarRepository.Update
                        .Set(d => d.UpdateTime, DateTime.Now)
                        .Set(d => d.UpdatorID, Identity.CMSUser.ID)
                        .Set(d => d.Updator, Identity.CMSUser.Name)
                        .Set(d => d.OutsideList, entity.OutsideList)
                        .Set(d => d.InsideList, entity.InsideList);
                    await _ComponentsRepository.UpdateOneAsync(filter: fiter, update: updateFilter);
                }
                else
                {
                    entity.CreateTime = DateTime.Now;
                    entity.CreatorID = Identity.CMSUser.ID;
                    entity.Creator = Identity.CMSUser.Name;
                    await _ComponentsRepository.InsertAsync(entity);
                }
                return new Tuple<bool, string>(true, string.Empty);
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, ex.Message);
            }
        }
        #endregion

    }
}
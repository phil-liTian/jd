
using Mc.Mall.Entity;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class MapController : BaseController
    {

        private MapFacilityRepo mapFacilityRep
        {
            get
            {
                return RepositoryContainer.Resolve<MapFacilityRepo>();
            }
        }



        #region 商场页面

        [CheckPermission(PermissionList.MapFacilityConfig)]
        public ActionResult FacilityIndex(long? mallId) 
        {
            if (mallId.HasValue)
            {
                ViewBag.mallId = mallId;
            }
            else
            {
                ViewBag.mallId = Identity.MallID;
            }
            
              return View();
        }
        [CheckPermission(PermissionList.MapFacilityConfig)]
        public async Task<ActionResult> GetFacilityIndexData(long _mallId=0)
        {

            var list = new List<MapFacility>();
            var  d= await mapFacilityRep.GetByMallId(_mallId);
            if (d != null && d.Count > 0)
            {
                list = d;
            }
            else
            {
                list = await mapFacilityRep.GetListAsync (x=>x.MallID==0 && x.IsDefault==true);
            }
            var result = list.Select(x => new FacilityModelDTO() {
                id = x.ID,
                img1 = x.IconForSearch,
                img2 = x.IconForMap,
                name = x.Name,
                sort = x.SortNum,
                 classId=x.ClassID,
            }).ToList();
            return Json(result);
        }
        [CheckPermission(PermissionList.MapFacilityConfig)]
        public async Task<ActionResult> SetFacilityData(List<FacilityModelDTO> model,long mallId)
        {

            #region 数据校验
          
            long id = 0;
            if (mallId <= 0 || mallId != Identity.MallID)
            {
                id = Identity.MallID;
            }
            else
            {
                id = mallId;
            }
            #endregion

            //老的数据
            var d = await mapFacilityRep.GetByMallId(id);

            List<FacilityModelDTO> list = new List<FacilityModelDTO>();
            if (model!=null &&  model.Count > 0)
            {
                list.AddRange(model);
            }
            foreach (var item in d)
            {
                var m1 = list.Where(x => x.id == item.ID).FirstOrDefault();
                if (m1 != null)  //编辑
                {
                    item.IconForMap = m1.img2;
                    item.IconForSearch = m1.img1;
                    item.MallID = Identity.MallID;
                    item.MallName = Identity.MallName;
                    item.Name = m1.name;
                    item.SortNum = m1.sort;
                    item.ClassID = m1.classId;
                    item.UpdateTime = DateTime.Now;
                    item.Updator = Identity.CMSUser.Name;
                    item.UpdatorID = Identity.CMSUser.ID;
                  
                    //  执行修改
                    await mapFacilityRep.UpdateOneAsync(x=>x.ID==m1.id, item);
                    //移除处理完的
                    list.Remove(m1);
                }
                else
                {
                    //删除操作
                    await mapFacilityRep.DeleteOneAsync(x => x.ID == item.ID);
                }
            }

            if (list.Count > 0)
            {
                foreach (var item in list)
                {
                    //执行添加操作
                    var m = new MapFacility();
                    m.ClassID = item.classId;
                    m.CreateTime = DateTime.Now;
                    m.Creator = Identity.CMSUser.Name;
                    m.CreatorID = Identity.CMSUser.ID;
                    m.IconForMap = item.img2;
                    m.IconForSearch = item.img1;
                    m.IsDefault = false;
                    m.MallID = Identity.MallID;
                    m.MallName = Identity.MallName;
                    m.Name = item.name;
                    m.SortNum = item.sort;
                    m.Status = 1;
                    await mapFacilityRep.InsertAsync(m);
                }
            }

            return Json(new {Code=1,Msg="操作成功" });
        }

        #endregion


        #region 研发管理页面

        [CheckPermission(PermissionList.AdminMapFacilityConfig)]
        public async Task<ActionResult> FacilityConfig()
        {
            List<MapFacility> list = await mapFacilityRep.GetByMallId();
            if (list == null || list.Count <= 0)
            {
                list = new List<MapFacility>();
            }
            return View(list);
        }
        [CheckPermission(PermissionList.AdminMapFacilityConfig)]
        public async Task<ActionResult> FacilityConfigEdit(long Id = -999)
        {
            var model = new MapFacility();
            model.IsDefault = true;
            if (Id > 0)
            {
                model = await mapFacilityRep.GetAsync(Id);
            }
            return PartialView(model);
        }
        [CheckPermission(PermissionList.AdminMapFacilityConfig)]
        public async Task<ActionResult> FacilityConfigEditSave(MapFacility model)
        {
            if (model.ID > 0)
            {
                MapFacility d = await mapFacilityRep.GetAsync(model.ID);
                d.UpdateTime = DateTime.Now;
                d.Updator = Identity.CMSUser.Name;
                d.UpdatorID = Identity.CMSUser.ID;

                d.ClassID = model.ClassID;
                d.IconForMap = model.IconForMap;
                d.IconForSearch = model.IconForSearch;
                d.IsDefault = model.IsDefault;

                await mapFacilityRep.UpdateOneAsync(x => x.ID == model.ID, d);
                return Json(new { Code = 1, Msg = "操作成功" });
            }
            else
            {
                model.CreateTime = DateTime.Now;
                model.Creator = Identity.CMSUser.Name;
                model.CreatorID = Identity.CMSUser.ID;
                model.MallID = 0;
                model.MallName = "";
                model.SortNum = (await mapFacilityRep.GetMaxSort()) + 1;
                model.Status = 1;
                await mapFacilityRep.InsertAsync(model);
                if (model.ID > 0)
                {
                    return Json(new { Code = 1, Msg = "操作成功" });
                }
            }

            return Json(new { Code = -1, Msg = "操作失败" });
        }
        [CheckPermission(PermissionList.AdminMapFacilityConfig)]
        public async Task<ActionResult> SetFacilityConfigState(long id, int state)
        {
            if (id <= 0 || state < 0)
            {
                return Json(new { Code = -1, Msg = "参数错误！" });
            }

            var model = await mapFacilityRep.GetAsync(id);
            if (model == null)
            {
                return Json(new { Code = -1, Msg = "数据不存在！" });
            }
            model.Status = state;
            await mapFacilityRep.UpdateOneAsync(x => x.ID == model.ID, model);

            return Json(new { Code = 1, Msg = "操作成功！" });
        }
        [CheckPermission(PermissionList.AdminMapFacilityConfig)]
        public async Task<ActionResult> FacilitySort(List<FacilitySort> listSort)
        {
            if (listSort == null)
            {
                return Json(new { Code = -1, Msg = "参数错误" });
            }

            foreach (var item in listSort)
            {
                var model = await mapFacilityRep.GetAsync(item.sid);
                model.SortNum = item.sort;
                await mapFacilityRep.UpdateOneAsync(x => x.ID == item.sid, model);
            }

            return Json(new { Code = 1, Msg = "操作成功" });

        }


        #endregion


    }

    public class FacilitySort
    { 
        public long sid { get; set; }

        public int sort { get; set; }

    }


    public class FacilityModelDTO
    {
        public long id { get; set; }
        public string classId { get; set; } 
        public string name { get; set; }
        public int sort { get; set; }
        public string img1 { get; set; }
        public string img2 { get; set; }
    }


}
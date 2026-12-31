using Mc.Custom.Entity;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Service.ContractModel;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    /// <summary>
    /// 商户映射关系
    /// </summary>
    public class MallRelationShipController : BaseController<MallRelationShipBusiness>
    {
        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> List(long mallid=0)
        {
            var currMids = await CommonCacheUtil.GetMallList(new List<long>());
            if(mallid>0)
                currMids = currMids.Where(e=>e.ID == mallid).ToList();
            ViewBag.MallList = currMids;
            return View();
        }
        /// <summary>
        ///编辑
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public async Task<ActionResult> Edit(long? mallid) 
        {
            var developers = new List<OpenPlatformClient.ContractModel.DeveloperInfo>();
            var mallids = new List<long>();
            if (mallid>0)
            {
                mallids.Add(mallid.Value);
            }
            ViewBag.MallList = await CommonCacheUtil.GetMallList(mallids);

            if (!mallid.HasValue) {
                ViewBag.Developers = developers;
                return View(new MallRelationShip());
            }
            var ship =await baseBusiness.GetMallRelationShipByMallID(mallid.Value);
            if (ship==null)
            {
                ship = new MallRelationShip();
            }
            // 开发者查询
            var developer_res = await Mc.Custom.OpenPlatformClient.APIClient.GetInstance.GetDeveloperInfoList(new OpenPlatformClient.ContractModel.GetDeveloperInfoListRequest { 
                MallID = mallid.Value,
            });
            
            if (developer_res.Data!=null)
            {
                developers = developer_res.Data;
            }
            ViewBag.Developers = developers;
            return View(ship);
        }
        /// <summary>
        /// 保存
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> Save(MallRelationShip postData) 
        {
            var result = new Tuple<bool, string>(false, "操作失败");
            if (postData.ID > 0)
            {
                result =await baseBusiness.UpdateMallRelationShip(postData);
            }
            else {

                result =await baseBusiness.InsertMallRelationShip(postData);
            }
            return JsonResult(new { success = result.Item1, message = result .Item2});
        }
        /// <summary>
        ///列表视图
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> ListView(long? mallID, string crmMallID, string jsFunc = "List.getList", int pageSize = 10, int pageIndex = 1) 
        {
            if (mallID.HasValue && mallID.Value > 0)
            {
                if (!CheckMallPermission(mallID))
                    CommonBLL.GotoError();
            }
            var tuple = await baseBusiness.GetList(mallID, crmMallID, pageSize, pageIndex);
            ViewBag.Pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            return PartialView(tuple.Item1);
        }
        /// <summary>
        /// 删除配置
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public async Task<ActionResult> DeleteConfig(long ID)
        {
            var result = await baseBusiness.RmoveConfig(ID);
            return JsonResult(new { success = result.Item1, message = result.Item2 });
        }

        /// <summary>
        /// 查询业态
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="CommercialTypeID"></param>
        /// <returns></returns>
        public async Task<JsonResult> LoadCommericals(long mallid,int? CommercialTypeID)
        {
           var result =  await Mc.Mall.Client.APIClient.GetInstance.GetMallCategoryListV2Async(new Mall.Service.ContractModel.GetMallCateListV2Request { 
                MallID = mallid,
                Level = CommercialTypeID.HasValue?2:1,
                PageSize = 100,
                ParentID = CommercialTypeID
            });
            return JsonResult(new { d = result.Data.Select(e=>new { 
                ID = e.ID,
                Name = e.Name
            }) });
        }

        #region 格式化初始时间
        public async Task<JsonResult> ReSyncData(long mallId) {
            var ship = await baseBusiness.GetMallRelationShipByMallID(mallId);
            if (ship==null) {
                return JsonResult(new { success = false, message = "数据不存在" });
            }
            if (ship.Month<=0) {
                return JsonResult(new { success = false, message = "首次同步时间为0，不支持初始化操作" });
            }
            await baseBusiness.ReSyncData(ship.MallID, ship.Month);
            return JsonResult(new { success = true});
        }
        #endregion
    }
}
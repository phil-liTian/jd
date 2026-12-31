using Mc.Custom.Entity;
using Mc.Custom.Entity.LD;
using Mc.Custom.Enum;
using Mc.Custom.Enum.LD;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.Repository;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Enum;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    /// <summary>
    /// 绿地同步历史记录
    /// </summary>
    public class LDController : BaseController
    {
        /// <summary>
        /// 商户同步记录
        /// </summary>
        /// <returns></returns>
        public ActionResult List(long mallid = 11245)
        {
            return View();
        }

        /// <summary>
        /// partial页面
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="status"></param>
        /// <param name="keyword"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ActionResult> ListView(long mallId, string keyword,DateTime? startTime, DateTime? endTime,int? status, SyncType? syncType,
            string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await CrmDataSyncLogBusiness.GetSyncLogList(mallId, keyword, startTime,endTime, status,pageIndex, pageSize, syncType);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item2);
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<JsonResult> ReSyncData(long id = 0,long mallid = 0)
        {
            await CrmDataSyncLogBusiness.ReSyncData(id, mallid);
            return JsonResult(new { success = true });
        }
        
        /// <summary>
        /// 全部重新同步
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> ReAllSyncData(long mallid)
        {
            // 首次执行,自定义执行的时间
            var month_mallid_res = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = mallid,
                ConfigKey = "Sync_Shop_First_Time_Month"
            });
            var month = 6;
            if (month_mallid_res.Code == 1 || month_mallid_res.Data != null)
            {
                month = Convert.ToInt32(month_mallid_res.Data.ConfigValue);
            }
            await CrmDataSyncLogBusiness.ReAllSyncData(mallid, month);
            return JsonResult(new { success = true });
        }

        /// <summary>
        /// 数据导入
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="type">1 业态 2楼层</param>
        /// <returns></returns>
        public  async Task<ActionResult> ExtImport(long mallId,int type = 1)
        {
            ViewBag.mallID = mallId;
            ViewBag.OT = type;

            var categoryList = await Mc.Mall.Client.APIClient.GetInstance.GetMallCategoryListV2Async(new Mall.Service.ContractModel.GetMallCateListV2Request
            {
                MallID = mallId,
                PageSize = 2000
            });

            ViewBag.ParentCategorys = categoryList.Data.Where(e => e.ParentID == 0).OrderByDescending(e => e.Order).ToList();
            ViewBag.ChildCategorys =  categoryList.Data.Where(e => e.ParentID > 0).OrderByDescending(e => e.Order).ToList();
            
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> DoExtImport(long mallId,int type, HttpPostedFileBase file)
        {
            var err = "上传文件有误";
            if (file != null)
            {
                var fileName = file.FileName.ToLower();
                var fileExtensionName = fileName.Substring(fileName.LastIndexOf('.'));
                var sheet = ExportUtil.ExcelToSheet(file.InputStream, fileExtensionName,out err);
                if(sheet == null)
                {
                    return JsonResult(new { success = false, message = "上传的文件不正确，"+ err });
                }
                var flg = true;
                if (type == 1)
                {
                    // 商户业态
                    try{
                        flg = await ShopCommImport(mallId, sheet);
                    }
                    catch(Exception ex){
                        return JsonResult(new { success = false, message = ex.ToString() });
                    }
                }
                else if (type == 2)
                {
                    // 商户楼层
                    flg =  await ShopFloorImport(mallId, sheet);
                }
                return JsonResult(new { success = flg, message = flg ? "" : "上传的文件不正确2" });
            }
            return JsonResult(new { success = false, message = "上传的文件不正确3" });
        }

        private async Task<bool> ShopFloorImport(long mallId, ISheet sheet)
        {
            //商户楼层结构 科传楼层ID|科传名称|猫酷|猫酷楼层ID
            for (int i = 1; i < sheet.PhysicalNumberOfRows; i++)
            {
                var row = sheet.GetRow(i);
                try
                {
                    var crm_second_com = row.GetCell(0).ToString();
                    var crm_temp_first_com = row.GetCell(1).ToString();
                    var floorShip = new Entity.LD.ShopFloorShip
                    {
                        CreateTime = DateTime.Now,
                        Crm_Floor_ID = row.GetCell(0).ToString(),
                        Crm_Floor_Name = row.GetCell(1).ToString(),
                        Mallcoo_Floor_Name = row.GetCell(2).ToString(),
                        Mallcoo_Floor_ID = row.GetCell(3).ToString(),
                        MallID = mallId
                    };
                    if (row.Cells.Count > 4)
                    {
                        floorShip.Mallcoo_Block_ID = row.GetCell(4).ToString();
                        floorShip.Mallcoo_Block_Name = row.GetCell(5).ToString();
                    }
                    await CrmDataSyncLogBusiness.InsertAddShopFloor(floorShip);
                }
                catch
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 兼容两套业态模板，请优先使用新模板
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="sheet"></param>
        /// <returns></returns>
        public async Task<bool> ShopCommImport(long mallid,ISheet sheet)
        {
            if (sheet.PhysicalNumberOfRows >= 2 && sheet.GetRow(1).GetCell(0).ToString() == "一级编号")
            {
                return await ShopCommNewImport(mallid,sheet);
            }
            var crm_first_com = "";
            var mc_first_com_id = "";
            //商户业态结构 二级编号|一级编号|业态名称|品牌分类||猫酷业态ID|业态代码
            for (int i = 1; i < sheet.PhysicalNumberOfRows; i++)
            {
                var row = sheet.GetRow(i);
                
                    var crm_second_com = row.GetCell(0).ToString();
                    var crm_temp_first_com = "";
                    if (row.GetCell(1) != null)
                    {
                        crm_temp_first_com = row.GetCell(1).ToString();
                    }
                    if (string.IsNullOrEmpty(crm_temp_first_com))
                    {
                        crm_first_com = crm_second_com;
                    }
                    var crm_com_name = row.GetCell(2).ToString();
                    var crm_com_brand = row.GetCell(3).ToString();

                    var mc_second_com_id = row.GetCell(6).ToString();
                    if (string.IsNullOrEmpty(crm_temp_first_com))
                    {
                        mc_first_com_id = mc_second_com_id;
                    }
                    if (!string.IsNullOrEmpty(crm_temp_first_com) && !string.IsNullOrEmpty(crm_first_com))
                    {
                       await CrmDataSyncLogBusiness.InsertAddComm(new Mc.Custom.Entity.LD.CommercialTypeShip
                        {
                            CreateTime = DateTime.Now,
                            Crm_Brand_Type = crm_com_brand,
                            Crm_First_Code = crm_first_com,
                            Crm_Second_Code = crm_second_com,
                            Crm_Name = crm_com_name,
                            Mallcoo_First_Code = mc_first_com_id,
                            Mallcoo_Second_Code = mc_second_com_id,
                            MallID = mallid,
                        });
                    }
                
            }
            return true;
        }

        /// <summary>
        /// 兼容两套业态模板，请优先使用新模板
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="sheet"></param>
        /// <returns></returns>
        public async Task<bool> ShopCommNewImport(long mallid, ISheet sheet)
        {
            //商户业态结构 二级编号|一级编号|业态名称|品牌分类||猫酷业态ID|业态代码
            for (int i = 2; i < sheet.PhysicalNumberOfRows; i++)
            {
                var row = sheet.GetRow(i);
                var crm_first_com = row.GetCell(0).ToString();
                var crm_second_com = row.GetCell(1).ToString();
                var crm_com_name = row.GetCell(2).ToString();
                var crm_com_brand = "";

                var mc_first_com_id = row.GetCell(3).ToString();
                var mc_second_com_id = row.GetCell(4).ToString();
                if (!string.IsNullOrEmpty(crm_first_com) && !string.IsNullOrEmpty(mc_first_com_id))
                {
                    await CrmDataSyncLogBusiness.InsertAddComm(new Mc.Custom.Entity.LD.CommercialTypeShip
                    {
                        CreateTime = DateTime.Now,
                        Crm_Brand_Type = crm_com_brand,
                        Crm_First_Code = crm_first_com,
                        Crm_Second_Code = crm_second_com,
                        Crm_Name = crm_com_name,
                        Mallcoo_First_Code = mc_first_com_id,
                        Mallcoo_Second_Code = mc_second_com_id,
                        MallID = mallid,
                    });
                }
            }
            return true;
        }

        #region 映射记录
        public async Task<ActionResult> ExtImportListView(long mallId,  string keyword,string jsFunc, int type=1, int pageIndex = 1, int pageSize = 10) {
            ViewBag.Type = type;
            if (type == 1)
            {
                var listRet = await CrmDataSyncLogBusiness.getCommercialTypeShipList(mallId, keyword, pageIndex, pageSize);
                var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item2, jsFunc + "({0})");
                ViewBag.pager = pager;
                ViewBag.list = listRet.Item1;
                return View();
            }
            else
            {
                // 商户楼层
                var listRet = await CrmDataSyncLogBusiness.getShopFloorShipList(mallId, keyword, pageIndex, pageSize);
                var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item2, jsFunc + "({0})");
                ViewBag.pager = pager;
                ViewBag.list = listRet.Item1;
                return View();
            }
        }
        #endregion


        #region 楼层及业态映射手动调整
        [HttpPost]
        public async Task<JsonResult> EditFloorShip(ShopFloorShip request)
        {
            if(request == null)
            {
                return Json(new { success = false, message = "参数有误" });
            }
            if (request.ID == 0)
            {
                request.Creator = Identity.CMSUser.Name;
                request.CreatorID = Identity.CMSUser.ID;
                request.CreateTime = DateTime.Now;
            }
            request.Updator = Identity.CMSUser.Name;
            request.UpdatorID = Identity.CMSUser.ID;
            request.UpdateTime = DateTime.Now;
            await CrmDataSyncLogBusiness.EditFloorShip(request);
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<JsonResult> EditCategoryShip(CommercialTypeShip request)
        {
            if (request == null)
            {
                return Json(new { success = false, message = "参数有误" });
            }
            if (request.ID == 0)
            {
                request.Creator = Identity.CMSUser.Name;
                request.CreatorID = Identity.CMSUser.ID;
                request.CreateTime = DateTime.Now;
            }
            request.Updator = Identity.CMSUser.Name;
            request.UpdatorID = Identity.CMSUser.ID;
            request.UpdateTime = DateTime.Now;
            await CrmDataSyncLogBusiness.EditCategoryShip(request);
            return Json(new { success = true });
        }

        

        /// <summary>
        /// 删除映射
        /// </summary>
        /// <param name="id"></param>
        /// <param name="ot">1：业态 2:楼层</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> DelRelationShip(long id,int ot = 1)
        {
            await CrmDataSyncLogBusiness.DelRelationShip(id, ot);
            return Json(new { success = true });
        }
        #endregion

    }
}
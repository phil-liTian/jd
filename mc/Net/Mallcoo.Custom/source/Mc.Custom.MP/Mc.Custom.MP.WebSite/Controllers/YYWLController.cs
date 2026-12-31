using Mc.Custom.Entity;
using Mc.Custom.Entity.Apply;
using Mc.Custom.Entity.MallExtentionConfig;
using Mc.Custom.Entity.YYWL;
using Mc.Custom.Enum;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.Business.WeBank;
using Mc.Custom.MP.Business.YYWL;
using Mc.Custom.MP.WebSite.Models.Common;
using Mc.Custom.MP.WebSite.Models.YYWL;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Enum;
using Mc.Mall.Service.ContractModel;
using Mc.MallCardHelper;
using Newtonsoft.Json;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    /// <summary>
    /// 远洋未来定制
    /// </summary>
    public class YYWLController : BaseController<YYWLBusiness>
    {
        public async Task<ActionResult> EditShopMapping(long mallID,long? id)
        {
            var entity = new ShopMappingForESalesDataSync { MallID = mallID };
            if (id.HasValue)
            {
                entity = await baseBusiness.GetEntity(id.Value);
            }

            return View(entity);
        }

        [HttpPost]
        public async Task<ActionResult> SaveShopMapping(ShopMappingForESalesDataSync entity)
        {
            var mall = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new GetMallInfoRequest
            {
                MallID = entity.MallID
            });
            entity.MallName = mall.Data?.MallName;
            var result = await baseBusiness.UpdateOrInsertShopMapping(entity);
            if(!string.IsNullOrEmpty(result))
                return JsonResult(new { resultMsg = false,message = result });
            return JsonResult(new { resultMsg = true });
        }


        /// <summary>
        /// 商户映射配置
        /// </summary>
        /// <returns></returns>
        public ActionResult ShopMappingList(long mallID = 0)
        {
            return View();
        }

        /// <summary>
        /// 商户映射配置列表视图
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> ShopMappingListView(string jsFunc,long mallid, long? shopID, string storeCode, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await baseBusiness.GetShopMappingList(mallid, shopID, storeCode, pageIndex, pageSize);
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item2, jsFunc + "({0})");
            return View(listRet.Item1);
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<JsonResult> UpdateMappingStatus(long id, int status)
        {
            var entity = await baseBusiness.GetEntity(id);
            if (entity == null)
            {
                return JsonResult(new { success = false, message = "修改的信息已不存在!" });
            }
            entity.UpdatorID = Identity.CMSUser.ID;
            entity.Updator = Identity.CMSUser.Name;
            entity.UpdateTime = DateTime.Now;
            if (status == 1)
            {
                entity.Status = Mall.Enum.Status.Normal;
            }
            else if (status == 0)
            {
                entity.Status = Mall.Enum.Status.Freezed;
            }
            else if (status == -1)
            {
                entity.IsDel = true;
            }
            await baseBusiness.UpdateShopMappingStatus(entity);
            return JsonResult(new { success = true });
        }


        /// <summary> 
        /// 导入
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="file"></param>
        /// <param name="sheetIndex"></param>
        /// <param name="startRow"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> ImportShopMapping(HttpPostedFileBase file)
        {
            var mallid = long.Parse(Request.Params["mallid"] ?? "0");
            if (file != null)
            {
                var mall = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new GetMallInfoRequest { 
                    MallID = mallid
                });
                XSSFWorkbook wookbook = new XSSFWorkbook(file.InputStream);
                ISheet sheet = wookbook.GetSheetAt(0);
                for (int i = 1; i < sheet.PhysicalNumberOfRows; i++)
                {
                    var row = sheet.GetRow(i);
                    try
                    {
                        
                        var entity = new ShopMappingForESalesDataSync()
                        {
                            ShopID = long.Parse(CellFormatString(row.GetCell(0))),
                            StoreCode = CellFormatString(row.GetCell(1)),
                            IsDel = false,
                            TillId = CellFormatString(row.GetCell(2)),
                            Cashier = CellFormatString(row.GetCell(3)),
                            ItemCode = CellFormatString(row.GetCell(4)),
                            ItemOrgId = CellFormatString(row.GetCell(5)),
                            //TenderCode = CellFormatString(row.GetCell(6)),
                            BaseCurrencyCode = CellFormatString(row.GetCell(6)),
                            MallID = mallid,
                            MallName = mall.Data?.MallName,
                            CreateTime = DateTime.Now,
                            Creator = Identity.CMSUser.Name,
                            CreatorID = Identity.CMSUser.ID,
                            Status = Status.Normal,
                            UpdateTime = DateTime.Now,
                            Updator = Identity.CMSUser.Name,
                            UpdatorID = Identity.CMSUser.ID,
                        };
                        var shop = Mc.Mall.Client.APIClient.GetInstance.GetShopInfo(new GetShopInfoRequest
                        {
                            MallID = mallid,
                            ShopID = entity.ShopID
                        });
                        entity.ShopName = shop.Data?.ShopName;
                        await baseBusiness.UpdateOrInsertShopMapping(entity);
                    }
                    catch (Exception ex)
                    {
                        return JsonResult(new { success = false, message = ex.Message });
                    }
                }
                return Json(new { success = true });
            }
            return JsonResult(new { success = false, message = "上传的文件不正确" });
        }

        private string CellFormatString(ICell cell)
        {
            if (cell == null)
                return "";
            return cell.ToString().Trim();
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="Mobile"></param>
        /// <param name="CardNo"></param>
        /// <param name="RefID"></param>
        /// <param name="Bonus"></param>
        /// <param name="ExchangeTimeStart"></param>
        /// <param name="ExchangeTimeEnd"></param>
        /// <param name="ExchangeResult"></param>
        /// <returns></returns>
        public async Task<ActionResult> ShopMappingExport(long mallid, long? shopID, string storeCode)
        {
            #region 直接下载
            try
            {
                var listRet = await baseBusiness.GetShopMappingList(mallid, shopID, storeCode);
                var exportDatas = Mc.Util.ModelConverter.ConvertObject<List<ShopMappingForESalesDataSync>, List<ShopMappingForESalesDataSyncExportModel>>(listRet);
                using (var stream = ExportUtil.Export(exportDatas))
                {
                    var fileName = string.Format("{0}商户信息映射{1}.xlsx", Identity.MallName, DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion


        }
    }

}
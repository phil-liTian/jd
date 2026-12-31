using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Mc.Custom.MP.WebSite.Util;
using Mc.Custom.MP.Business;
using Mc.Custom.Entity.MallExtentionConfig;
using System.Threading.Tasks;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.Entity.BI;
using Mc.Custom.BIAPIClient.ContractModel;
using Mc.Custom.MP.Business.BI;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class BIController : BaseController
    {
        Lazy<BICommercialTypeBusiness> BICommercialTypeBusiness => new Lazy<BICommercialTypeBusiness>();
        Lazy<BISyncCommercialTypeBusiness> BISyncCommercialTypeBusiness => new Lazy<BISyncCommercialTypeBusiness>();
        /// <summary>
        /// 同步业态
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> SyncCommercialTypeList(long mallId)
        {
            //获取MP业态
            var commercialTypeRes = await Mc.Mall.Client.APIClient.GetInstance.GetMallCategoryListV2Async(new Mall.Service.ContractModel.GetMallCateListV2Request()
            {
                MallID = mallId,
                PageSize = 100,
            });
            ViewBag.CommType = commercialTypeRes.Data;

            //获取MP二级业态
            var subCommercialTypeRes = await Mc.Mall.Client.APIClient.GetInstance.GetMallCategoryListV2Async(new Mall.Service.ContractModel.GetMallCateListV2Request()
            {
                MallID = mallId,
                Level = 2,
                PageSize = 100,
            });
            ViewBag.SubCommType = subCommercialTypeRes.Data;

            //获取已配置的商户ID列表
            var list = await BISyncCommercialTypeBusiness.Value.GetAllBISyncShopIds(mallId);
            ViewBag.AllBISyncShopIds = Newtonsoft.Json.JsonConvert.SerializeObject(list);
            return View();
        }

        public async Task<ActionResult> SyncCommercialTypeListView(long mallId, int pageIndex, int pageSize, string jsFunc, string shopName, long? shopId, int? shopStatus, string mpCommType, string mpSubCommType, int? syncStatus, string biShopName, string BICommercialType, string BISubCommercialType, string BIThirdCommercialType)
        {
            var tuple = await BISyncCommercialTypeBusiness.Value.GetPageListAsync(mallId, pageIndex, pageSize, shopName, shopId, shopStatus, mpCommType, mpSubCommType, syncStatus, biShopName, BICommercialType, BISubCommercialType, BIThirdCommercialType);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");

            ViewBag.DataList = tuple.Item1;
            ViewBag.pager = pager;
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> AddSyncCommercialTypeItem(BISyncCommercialType request)
        {
            var res = await BISyncCommercialTypeBusiness.Value.AddAsync(request);
            return JsonByJSONNET(new Models.ResponseModel<BISyncCommercialType>() { Data = res });
        }

        [HttpPost]
        public async Task<ActionResult> SyncCommercialTypeItem(BISyncCommercialType request, long shop_Id)
        {
            //return JsonByJSONNET(new Models.ResponseModel<BISyncCommercialType>() { Data = request });
            //绕过公共商户ID检查
            request.ShopId = shop_Id;
            request.ID = request.ShopId;
            request.Updator = Identity.CMSUser.Name;
            request.UpdatorID = Identity.CMSUser.ID;
            var res = await BISyncCommercialTypeBusiness.Value.UpdateAsync(request, true);
            return JsonByJSONNET(new Models.ResponseModel<BISyncCommercialType>() { Data = res.Item1, Success = res.Item2, Message = res.Item3 });
        }

        [HttpPost]
        public async Task<ActionResult> AddSyncCommercialTypeByShopIds(long mallId, List<long> shopIds)
        {
            //return JsonByJSONNET(shopIds);
            await BISyncCommercialTypeBusiness.Value.AddAsync(mallId, shopIds, Identity.CMSUser.ID, Identity.CMSUser.Name);
            return JsonByJSONNET(new Models.ResponseModel());
        }
        public async Task<ActionResult> BICommercialTypeList(long mallId)
        {
            return View();
        }
        public async Task<ActionResult> BICommercialTypeListView(long mallId, int pageIndex, int pageSize, string jsFunc, string name, string level)
        {
            var tuple = await BICommercialTypeBusiness.Value.GetBICommercialTypeTupleListAsync(mallId, pageIndex, pageSize, name, level);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");

            ViewBag.DataList = tuple.Item1;
            ViewBag.pager = pager;
            return View();
        }

        public async Task<ActionResult> BICommercialTypeEdit(long mallId, long id)
        {
            ViewBag.CommTypes = await BICommercialTypeBusiness.Value.GetBICommercialTypeListWithAllParentsAsync(mallId, id);
            if (id > 0)
            {
                var entity = await BICommercialTypeBusiness.Value.GetBICommercialTypeAsync(mallId, id);
                return View(entity);
            }
            return View(new BICommercialType());
        }

        [HttpPost]
        public async Task<ActionResult> BICommercialTypeEdit(BICommercialType entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Name))
            {
                return Json(Models.ResponseModel.FailResponse("业态名称必须填写"));
            }
            entity.Creator = Identity.CMSUser.Name;
            entity.CreatorID = Identity.CMSUser.ID;
            entity.Updator = Identity.CMSUser.Name;
            entity.UpdatorID = Identity.CMSUser.ID;
            await BICommercialTypeBusiness.Value.SaveBICommercialTypeAsync(entity);
            //return Json(entity);
            return Json(Models.ResponseModel.SuccessResponse);
        }

        [HttpPost]
        public async Task<ActionResult> GetBICommercialTypeList(long mallId, long parentId)
        {
            var list = await BICommercialTypeBusiness.Value.GetBICommercialTypeListAsync(mallId, parentId);
            return JsonByJSONNET(new Models.ResponseModel<List<BICommercialType>> { Data = list });
        }

        [HttpPost]
        public async Task<ActionResult> GetAllBICommercialTypeList(long mallId)
        {
            var list = await BICommercialTypeBusiness.Value.GetBICommercialTypeListAsync(mallId);
            return JsonByJSONNET(new Models.ResponseModel<List<BICommercialType>> { Data = list });
        }


        public async Task<ActionResult> GetSyncCommercialTypeTemplate()
        {
            //导出Excel
            using (var memoryStream = new System.IO.MemoryStream())
            {
                var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                var sheet = workbook.CreateSheet();

                var headerRow = sheet.CreateRow(0);

                //表头格式
                var _cell = headerRow.CreateCell(0);
                _cell.SetCellValue("ShopID");
                _cell = headerRow.CreateCell(1);
                _cell.SetCellValue("Name");
                _cell = headerRow.CreateCell(2);
                _cell.SetCellValue("CommercialTypeName");
                _cell = headerRow.CreateCell(3);
                _cell.SetCellValue("SubCommercialTypeName");
                _cell = headerRow.CreateCell(4);
                _cell.SetCellValue("BIShopName");
                _cell = headerRow.CreateCell(5);
                _cell.SetCellValue("BICommercialTypeName");
                _cell = headerRow.CreateCell(6);
                _cell.SetCellValue("BISubCommercialTypeName");
                _cell = headerRow.CreateCell(7);
                _cell.SetCellValue("BIThirdCommercialTypeName");

                var eRow = sheet.CreateRow(1);
                var cell = eRow.CreateCell(0);
                cell.SetCellValue("100001");
                cell = eRow.CreateCell(1);
                cell.SetCellValue("MP的商户名称");
                cell = eRow.CreateCell(2);
                cell.SetCellValue("MP的一级业态");
                cell = eRow.CreateCell(3);
                cell.SetCellValue("MP的二级业态");
                cell = eRow.CreateCell(4);
                cell.SetCellValue("BI的商户名称");
                cell = eRow.CreateCell(5);
                cell.SetCellValue("BI的一级业态");
                cell = eRow.CreateCell(6);
                cell.SetCellValue("BI的二级业态");
                cell = eRow.CreateCell(7);
                cell.SetCellValue("BI的三级业态");

                workbook.Write(memoryStream);
                var fileName = "BI业态同步模板.xlsx";
                //var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                //return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }

        [HttpPost]
        public async Task<ActionResult> ImportSyncCommercialTypeData(long mallId)
        {
            if (Request.Files.Count == 1)
            {
                var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook(Request.Files[0].InputStream);
                var sheet = workbook.GetSheetAt(0);
                for (int i = 0; i < sheet.LastRowNum; i++)
                {
                    var row = sheet.GetRow(i + 1);
                    var entity = new BISyncCommercialType()
                    {
                        MallID = mallId,
                        ShopId = (long)row.GetCell(0).NumericCellValue,
                        BIShopName = row.GetCell(4).StringCellValue,
                        //BICommercialType = row.GetCell(5).StringCellValue,
                        //BISubCommercialType = row.GetCell(6).StringCellValue,
                        //BIThirdCommercialType = row.GetCell(7).StringCellValue,   
                    };
                    if (row.Cells.Count > 5)
                    {
                        entity.BICommercialType = row.GetCell(5).StringCellValue;
                    }
                    if (row.Cells.Count > 6)
                    {
                        entity.BISubCommercialType = row.GetCell(6).StringCellValue;
                    }
                    if (row.Cells.Count > 7)
                    {
                        entity.BIThirdCommercialType = row.GetCell(7).StringCellValue;
                    }
                    //无BI业态信息时，不同步到BI
                    if (string.IsNullOrWhiteSpace(entity.BICommercialType))
                    {
                        await BISyncCommercialTypeBusiness.Value.AddAsync(entity, isSync: false, isGetShopInfo: true);
                    }
                    else
                    {
                        await BISyncCommercialTypeBusiness.Value.AddAsync(entity, isSync: true, isGetShopInfo: true);
                    }
                }
            }
            return Json(new Models.ResponseModel() { Code = 1 });
        }

        public async Task<ActionResult> ExportSyncCommercialTypeData(long mallId)
        {
            //导出Excel
            using (var memoryStream = new System.IO.MemoryStream())
            {
                var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                var sheet = workbook.CreateSheet();

                var headerRow = sheet.CreateRow(0);

                //表头格式
                var _cell = headerRow.CreateCell(0);
                _cell.SetCellValue("ShopID");
                _cell = headerRow.CreateCell(1);
                _cell.SetCellValue("Name");
                _cell = headerRow.CreateCell(2);
                _cell.SetCellValue("CommercialTypeName");
                _cell = headerRow.CreateCell(3);
                _cell.SetCellValue("SubCommercialTypeName");
                _cell = headerRow.CreateCell(4);
                _cell.SetCellValue("BIShopName");
                _cell = headerRow.CreateCell(5);
                _cell.SetCellValue("BICommercialTypeName");
                _cell = headerRow.CreateCell(6);
                _cell.SetCellValue("BISubCommercialTypeName");
                _cell = headerRow.CreateCell(7);
                _cell.SetCellValue("BIThirdCommercialTypeName");
                _cell = headerRow.CreateCell(8);
                _cell.SetCellValue("SyncStatus");
                _cell = headerRow.CreateCell(9);
                _cell.SetCellValue("ShopStatus");


                var list = await BISyncCommercialTypeBusiness.Value.GetPageListAsync(mallId);
                for (int i = 0; i < list.Count; i++)
                {
                    var row = sheet.CreateRow(i + 1);
                    var cell = row.CreateCell(0);
                    cell.SetCellValue(list[i].ShopId);
                    cell = row.CreateCell(1);
                    cell.SetCellValue(list[i].ShopName);
                    cell = row.CreateCell(2);
                    cell.SetCellValue(list[i].CommercialType);
                    cell = row.CreateCell(3);
                    cell.SetCellValue(list[i].SubCommercialType);
                    cell = row.CreateCell(4);
                    cell.SetCellValue(list[i].BIShopName);
                    cell = row.CreateCell(5);
                    cell.SetCellValue(list[i].BICommercialType);
                    cell = row.CreateCell(6);
                    cell.SetCellValue(list[i].BISubCommercialType);
                    cell = row.CreateCell(7);
                    cell.SetCellValue(list[i].BIThirdCommercialType);
                    cell = row.CreateCell(8);
                    cell.SetCellValue(list[i].SyncStatus == 1 ? "已同步" : "未同步");
                    cell = row.CreateCell(9);
                    cell.SetCellValue(list[i].ShopStatus == 1 ? "正常" : "冻结");
                }

                workbook.Write(memoryStream);
                var fileName = $"BI业态同步数据-{DateTime.Now.ToString("yyyyMMddHHmmss")}.xlsx";
                //var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                //return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }
    }
}
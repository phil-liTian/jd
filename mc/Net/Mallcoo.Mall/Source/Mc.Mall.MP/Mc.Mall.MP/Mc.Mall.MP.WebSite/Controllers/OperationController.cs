using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Mc.Mall.Enum;
using Mc.Mall.MP.Business;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.Repository.Index;
using MongoDB.Repository;
using Mc.Mall.MP.WebSite.Models;
using Mc.Mall.ViewModel;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using Mc.MPUserIdentity.AuthService.Client.Mvc;
using Mc.Mall.Entity;
using System.Data;
using MongoDB.Driver;

namespace Mc.Mall.MP.WebSite.Controllers
{
    /// <summary>
    /// 运营管理
    /// </summary>
    public class OperationController : BaseController
    {
        #region service

        /// <summary>
        /// 维保
        /// </summary>
        private MaintenanceBusiness maintenanceBiz = new MaintenanceBusiness();
        private OperationBusiness operationBusiness = new OperationBusiness();
        private static MaintenanceHistoryRepo maintenanceHistoryRepo = new MaintenanceHistoryRepo();
        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private BasicDataRepo basicDataRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BasicDataRepo>();
            }
        }
        private MaintenanceRepo maintenanceRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MaintenanceRepo>();
            }
        }
        private ExportExcelRepo exportExcelRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ExportExcelRepo>();
            }
        }

        #endregion
        public async Task<ActionResult> List()
        {
            List<string> listCity = ServiceConfig.cityList;
            ViewBag.MallIDList = await mallRepo.GetMallIDList();
            //进入列表需要查询 区域列表数据
            ViewBag.AreaList = await basicDataRepo.GetBasicDataList("1");
            ViewBag.CityAreaList = await basicDataRepo.GetBasicDataList("12");
            ViewBag.ProjectTypeList = await basicDataRepo.GetBasicDataList("13");
            ViewBag.ProjectLevelList = await basicDataRepo.GetBasicDataList("14");
            ViewBag.ProductList = await basicDataRepo.GetBasicDataList("16");
            ViewBag.listCity = listCity;

            return View();
        }

        [HttpPost]
        [CheckPermission(PermissionList.OperationList)]
        [IgnoreCheckMall]
        public async Task<ActionResult> ListView(OperationRequest param)
        {
            var result = await operationBusiness.GetMallList(param.MallID, param.Product, param.SignAreaID, param.AreaID, param.ProjectTypeID, param.ProjectLevelID, param.Loss, param.StopStartTime, param.StopEndTime, param.PageIndex, param.PageSize);
            var page = new Util.Pager().GetJumperForAjax(param.PageIndex, param.PageSize, (int)result.Item2, param.StrFunc + "({0})");
            ViewBag.pager = page;
            ViewBag.ProductList = await basicDataRepo.GetBasicDataList("16");

            return View(result.Item1);
        }

        [HttpPost]
        [CheckPermission(PermissionList.OperationList)]
        [IgnoreCheckMall]
        public async Task<ActionResult> ListSeniorView(OperationSeniorRequest param)
        {
            var result = await operationBusiness.GetSeniorMallList(param.MallID, param.City, param.IsOnline, param.MallStatus, param.keywords, param.MaintenanceStatus, param.MaintenanceIsEmergencyDelay, param.MaintenanceAreaID,
                param.MaintenanceRenewal, param.MaintenanceStartTime, param.MaintenanceEndTime, param.MaintenanceOnlineStartTime, param.MaintenanceOnlineEndTime, param.Product, param.AreaID, param.CityAreaID, param.ProjectTypeID, param.ProjectLevelID, param.Loss, param.StopStartTime, param.StopEndTime, param.PageIndex, param.PageSize);
            var page = new Util.Pager().GetJumperForAjax(param.PageIndex, param.PageSize, (int)result.Item2, param.StrFunc + "({0})");
            ViewBag.pager = page;
            ViewBag.ProductList = await basicDataRepo.GetBasicDataList("16");

            return View("ListView", result.Item1);
        }

        #region 编辑展示
        /// <summary>
        /// 编辑展示
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns></returns>

        public async Task<ActionResult> Edit(long id)
        {
            var mall = await mallRepo.GetAsync(t => t.ID == id);
            if (!string.IsNullOrWhiteSpace(mall.LossType))
            {
                mall.LossTypeID = 0;
            }
            ViewBag.AreaList = await basicDataRepo.GetBasicDataList("1");
            ViewBag.CityAreaList = await basicDataRepo.GetBasicDataList("12");
            ViewBag.ProjectTypeList = await basicDataRepo.GetBasicDataList("13");
            ViewBag.ProjectLevelList = await basicDataRepo.GetBasicDataList("14");
            ViewBag.ProductList = await basicDataRepo.GetBasicDataList("16");

            return View(mall);
        }
        #endregion

        /// <summary>
        /// 修改保存
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> ModifyOperation(ModifyOperation param)
        {
            var entity = Mc.Util.ModelConverter.ConvertObject<ModifyOperation, Entity.Mall>(param);
            await mallRepo.ModifyOperation(entity);

            return Json(new { success = true, mess = "保存成功" });
        }

        /// <summary>
        /// 更新流失情况
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.UpdateLoss)]
        public async Task<JsonResult> UpdateLoss()
        {
            var mallList = await mallRepo.GetListAsync(t => t.Status != Status.Deleted && t.MallType == 1);
            foreach (var item in mallList)
            {
                if (item.MaintenanceEndTime.ToString() != "0001/1/1 0:00:00" && item.MaintenanceEndTime < DateTime.Now.AddDays(-60) && item.Loss != 3) //维保到期60天以上 已流失
                {

                    await mallRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, x => x.Set(t => t.Loss, 2));

                }
                else
                {
                    if (item.Status == Status.Normal && item.Loss != 3)
                    {
                        await mallRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, x => x.Set(t => t.Loss, 1));
                    }
                    else if (item.Status == Status.Freezed) //商场冻结 已流失
                    {
                        await mallRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, x => x.Set(t => t.Loss, 2));
                    }

                }
            }

            return Json(new { success = true, mess = "更新成功" });
        }

        /// <summary>
        /// 运营管理导出
        /// </summary>
        /// <param name="queryType"></param>
        /// <param name="param1"></param>
        /// <param name="param2"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.ExportOperation)]
        public async Task<JsonResult> DownOperation(int queryType, OperationRequest param1, OperationSeniorRequest param2)
        {
            var productList = await basicDataRepo.GetBasicDataList("16");
            var list = new List<OperationViewModel>();
            if (queryType == 1)
            {
                var result1 = await operationBusiness.GetMallList(param1.MallID, param1.Product, param1.SignAreaID, param1.AreaID, param1.ProjectTypeID, param1.ProjectLevelID, param1.Loss, param1.StopStartTime, param1.StopEndTime, 1, 9999999);
                list = result1.Item1;
            }
            else if (queryType == 2)
            {
                var result2 = await operationBusiness.GetSeniorMallList(param2.MallID, param2.City, param2.IsOnline, param2.MallStatus, param2.keywords, param2.MaintenanceStatus, param2.MaintenanceIsEmergencyDelay, param2.MaintenanceAreaID,
                param2.MaintenanceRenewal, param2.MaintenanceStartTime, param2.MaintenanceEndTime, param2.MaintenanceOnlineStartTime, param2.MaintenanceOnlineEndTime, param2.Product, param2.AreaID, param2.CityAreaID, param2.ProjectTypeID, param2.ProjectLevelID, param2.Loss, param2.StopStartTime, param2.StopEndTime, 1, 9999999);
                list = result2.Item1;
            }
            if (list == null || list.Count <= 0)
            {
                return JsonResult(new { success = false, mess = "没有可以导出的数据" });
            }
            #region 插入下载表中
            ExportExcel exportexcel = new ExportExcel();
            exportexcel.UID = Identity.CMSUser.ID;
            exportexcel.MallID = 0;
            exportexcel.ExportExcelType = ExportExcelType.OperationList;
            exportexcel.FilterExp = "";
            exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
            exportexcel.ExportInTime = DateTime.Now;
            await exportExcelRepo.InsertAsync(exportexcel);
            #endregion
            try
            {
                var title = "运营管理列表";
                DateTime dt = DateTime.Now;
                string filePath = Server.MapPath("~/Temp/Operation/" + title + dt.ToString("yyyyMMddHHmmss") + "/");
                string _fileName = dt.ToString("yyyyMMddHHmmss") + "运营管理列表.xls";
                Mc.Web.Util.ExcelHelper.ExportExcel(GetOperationExcelDataTable(list, productList), filePath, _fileName);
                #region 压缩删除操作
                if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xls").Length > 0)
                {
                    string errStr = "";
                    bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Server.MapPath("~/Temp/Operation/") + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
                    if (!issure)
                    {
                        var itemDesc = "压缩文件出错";
                        await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                        return JsonResult(new { success = false, mess = "导出失败，请重试" });
                    }
                    //删除临时导出目录
                    if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
                    {
                        System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
                    }
                    var path = Server.MapPath("~/Temp/Operation/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
                    var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                    var uploadUrl = WebConfig.Site_Upload;
                    var uploadResult = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(uploadUrl, "PQRCode", path);

                    if (System.IO.File.Exists(path))
                    {
                        System.IO.File.Delete(path);
                    }
                    if (string.IsNullOrEmpty(uploadResult.Item1))
                    {
                        //修改下载地址以及状态
                        await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t
                        .Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess)
                        .Set(x => x.DownloadUrl, uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(ossFileName)));
                        return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                    }
                    else
                    {
                        //修改下载地址以及状态
                        await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t
                        .Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure)
                        .Set(x => x.Desc, "文件上传OSS失败"));
                        return JsonResult(new { success = false, mess = "导出失败，请重试" });
                    }
                }
                else
                {
                    var itemDesc = "生成失败，异常原因：【服务器异常】";
                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                    return JsonResult(new { success = false, mess = "导出失败，请重试" });
                }
                #endregion

            }
            catch (Exception ex)
            {
            }


            return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
        }

        /// <summary>
        /// 数据转换
        /// </summary>
        /// <param name="list"></param>
        /// <param name="productList"></param>
        /// <returns></returns>
        public static DataTable GetOperationExcelDataTable(List<OperationViewModel> list, List<BasicData> productList)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("商场ID", typeof(string));
            dt.Columns.Add("商场名称", typeof(string));
            dt.Columns.Add("省市", typeof(string));
            dt.Columns.Add("城市", typeof(string));
            dt.Columns.Add("城市等级", typeof(string));
            dt.Columns.Add("区县", typeof(string));
            dt.Columns.Add("商场地址", typeof(string));
            dt.Columns.Add("签约区域", typeof(string));
            dt.Columns.Add("签约片区", typeof(string));
            dt.Columns.Add("运营区域", typeof(string));
            dt.Columns.Add("运营片区", typeof(string));
            dt.Columns.Add("项目分级", typeof(string));
            dt.Columns.Add("项目能级", typeof(string));
            dt.Columns.Add("购买产品线", typeof(string));
            dt.Columns.Add("续费情况", typeof(string));
            dt.Columns.Add("系统上线时间", typeof(string));
            dt.Columns.Add("服务到期时间", typeof(string));
            dt.Columns.Add("商务经理", typeof(string));
            dt.Columns.Add("项目经理", typeof(string));
            dt.Columns.Add("客户经理", typeof(string));
            dt.Columns.Add("客户负责人", typeof(string));
            dt.Columns.Add("负责人职位", typeof(string));
            dt.Columns.Add("负责人电话", typeof(string));
            dt.Columns.Add("负责人邮箱", typeof(string));
            dt.Columns.Add("客户对接人", typeof(string));
            dt.Columns.Add("对接人职位", typeof(string));
            dt.Columns.Add("对接人电话", typeof(string));
            dt.Columns.Add("对接人邮箱", typeof(string));
            dt.Columns.Add("商场面积", typeof(string));
            dt.Columns.Add("开业时间", typeof(string));
            dt.Columns.Add("流失情况", typeof(string));
            dt.Columns.Add("流失时间", typeof(string));
            dt.Columns.Add("流失原因", typeof(string));
            dt.Columns.Add("流失原因分类", typeof(string));
            dt.Columns.Add("第三方供应商", typeof(string));


            try
            {
                if (list != null && list.Count() > 0)
                {
                    foreach (var item in list)
                    {
                        DataRow dr = dt.NewRow();
                        dr["商场ID"] = item.CreateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                        dr["商场ID"] = item.ID;
                        dr["商场名称"] = item.Name;
                        dr["省市"] = item.Province;
                        dr["城市"] = item.City;
                        var cityLevel = "";
                        if (item.CityLevel.HasValue)
                        {
                            switch (item.CityLevel)
                            {
                                case 1:
                                    cityLevel = "一线城市";
                                    break;
                                case 2:
                                    cityLevel = "二线城市";
                                    break;
                                case 3:
                                    cityLevel = "三线城市";
                                    break;
                                case 4:
                                    cityLevel = "四线城市";
                                    break;
                                case 5:
                                    cityLevel = "五线城市";
                                    break;
                                default:
                                    break;
                            }
                        }
                        dr["城市等级"] = cityLevel;
                        dr["区县"] = item.District;
                        dr["商场地址"] = item.Address;
                        dr["签约区域"] = item.SignAreaName;
                        dr["签约片区"] = item.SignCityAreaName;
                        dr["运营区域"] = item.AreaName;
                        dr["运营片区"] = item.CityAreaName;
                        dr["项目分级"] = item.ProjectTypeName;
                        dr["项目能级"] = item.ProjectLevelName;
                        var product = "";
                        if (productList != null && productList.Count > 0)
                        {

                            foreach (var item1 in productList)
                            {
                                var productID = (item.Products != null && item.Products.Count > 0) ? item.Products.FirstOrDefault(t => t == Convert.ToInt64(item1.Code)) : 0;
                                if (productID > 0)
                                {
                                    product += item1.Name + ",";
                                }

                            }
                            product = product.Length > 0 ? product.Substring(0, product.LastIndexOf(",")) : product;
                        }
                        dr["购买产品线"] = product;
                        dr["续费情况"] = item.MaintenanceRenewal;
                        dr["系统上线时间"] = (int)item.MaintenanceStatus == 1 || (int)item.MaintenanceStatus == 0 ? "" : item.MaintenanceOnlineTime.ToString();
                        dr["服务到期时间"] = item.ServiceEndTime;
                        dr["商务经理"] = item.BusinessManager;
                        dr["项目经理"] = item.ProjectManager;
                        dr["客户经理"] = item.CustomerManager;
                        dr["客户负责人"] = item.Manager;
                        dr["负责人职位"] = item.ManagerPosition;
                        dr["负责人电话"] = item.ManagerMobile;
                        dr["负责人邮箱"] = item.ManagerEmail;
                        dr["客户对接人"] = item.Contacts;
                        dr["对接人职位"] = item.ContactsPosition;
                        dr["对接人电话"] = item.ContactsMobile;
                        dr["对接人邮箱"] = item.ContactsEmail;
                        dr["商场面积"] = item.MallArea;
                        dr["开业时间"] = item.OpenTime;
                        var loss = "";
                        switch (item.Loss)
                        {
                            case 1:
                                loss = "未流失";
                                break;
                            case 2:
                                loss = "已流失";
                                break;
                            case 3:
                                loss = "潜在流失";
                                break;
                            default:
                                break;
                        }
                        dr["流失情况"] = loss;
                        dr["流失时间"] = item.LossTime;
                        dr["流失原因"] = item.LossReason;
                        dr["流失原因分类"] = item.LossType;
                        dr["第三方供应商"] = item.ThirdSupplier;

                        dt.Rows.Add(dr);
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return dt;
        }

    }
}
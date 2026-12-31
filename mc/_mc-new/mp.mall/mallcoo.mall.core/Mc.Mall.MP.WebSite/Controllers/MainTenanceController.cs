using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.MP.Business;
using Mc.Mall.MP.Repository.Index;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Models;
using Mc.Mall.MP.WebSite.Util;
using Mc.Mall.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Mc.MPUserIdentity.AuthService.Client.Mvc;
using Mc.Mall.MP.Repository;


namespace Mc.Mall.MP.WebSite.Controllers
{
    /// <summary>
    /// 维保
    /// </summary>
    public class MainTenanceController : BaseController
    {
        #region service

        /// <summary>
        /// 维保
        /// </summary>
        private MaintenanceBusiness maintenanceBiz = new MaintenanceBusiness();
        private static MaintenanceHistoryRepo maintenanceHistoryRepo = new MaintenanceHistoryRepo();
        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        #endregion

        #region 列表数据
        /// <summary>
        /// 维保列表
        /// </summary>
        /// <returns></returns>
        [IgnoreCheckMall]
        [CheckPermission(PermissionList.MaintenanceList)]
        public async Task<ActionResult> List()
        {
            ViewBag.MallIDList = await mallRepo.GetMallIDList();
            //进入列表需要查询 区域列表数据
            ViewBag.AreaList = await BasicDataDict.GetBasicDictOptions(code: ((int)BasicDataType.Area).ToString(),isHead:false);

            return View();
        }

        /// <summary>
        /// 维保列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [IgnoreCheckMall]
        [CheckPermission(PermissionList.MaintenanceList)]
        public async Task<ActionResult> ListView(Models.MaintenRequest param)
        {
            var result = await maintenanceBiz.GetMaintenceList(areaid: param.AreaCode, isEmergencyDelay: param.IsEmergencyDelay, status: param.Status, stopStartTime: param.StopStartTime, stopEndTime:param.StopEndTime,mallType:param.MallType, mallId: param.MallID,
                 pageIndex: param.PageIndex, pageSize: param.PageSize);
            var page = new Util.Pager().GetJumperForAjax(param.PageIndex, param.PageSize, (int)result.Item2, param.StrFunc + "({0})");
            ViewBag.pager = page;
            return View(result.Item1);
        }

        /// <summary>
        /// 维保历史列表
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> HistoryList()
        {
            ViewBag.MallIDList = await mallRepo.GetMallIDList();
            return View();
        }

        /// <summary>
        /// 获取维保历史列表
        /// </summary>
        /// <param name="status">审核状态</param>
        /// <param name="CreateTime">开始时间</param>
        /// <param name="EndTime">结束时间</param>
        /// <param name="jsFunc">回调方法</param>
        /// <param name="pageIndex">页数</param>
        /// <param name="pageSize">数量</param>
        /// <returns></returns>
        public async Task<ActionResult> HistoryListView(string status, DateTime? beginTime, DateTime? endTime,long? mid, string jsFunc = "", int pageIndex = 1, int pageSize = 10)
        {
            var result = await maintenanceHistoryRepo.GetList(mid, status, beginTime, endTime, pageIndex, pageSize);
            var page = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)result.Item2, jsFunc + "({0})");
            ViewBag.MaintenanceHistoryList = result.Item1;
            ViewBag.pager = page;

            return View(result);
        }


        #endregion

        #region 维保信息导入

        #region 导入数据
        /// <summary>
        /// 维保信息导入
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MaintenanceImport)]
        public async Task<ActionResult> ImportMaintenance()
        {
            string filePath = "";
            try
            {
                #region 获取上传文件
                var upLoadFile = Request.Form.Files[0];
                if (upLoadFile == null)
                    return Json(new { success = false, err = "未找到要导入的文件" });
                #endregion

                #region 保存上传文件
                filePath = Server.MapPath(string.Format("/Temp/{0}{1}{2}{3}", Identity.CMSUser.ID, DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), upLoadFile.FileName));
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await upLoadFile.CopyToAsync(stream);
                }
                #endregion

                #region excel转dataTable

                #region 判断模版是否正确
                var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(filePath, "Sheet1", true);
                if (dt == null)
                {
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                    return JsonError("表格数据格式有误，无法读取到相关的数据,请查看表的格式或者修改下面的表名再上传");
                }
                var columns = new List<string> { "MallID", "MallName", "Area", "City", "Address", "StartTime", "EndTime", "OnlineTime", "Period", "LinkMan", "Mobile", "Email", "Grade", "Maintenancer", "Operator", "Amount" };
                for (var i = 0; i < columns.Count; i++)
                {
                    if (!columns.Contains(dt.Columns[i].ColumnName))
                    {
                        return JsonError(("列" + dt.Columns[i].ColumnName.Replace("#", ".") + "不存在，请下载最新模板\n"));
                    }
                }
                #endregion

                #region 循环取数据非空判断
                var sb = new StringBuilder();
                var list = new List<MaintenanceRequestModel>();

                int n = 3;
                for (int i = 1; i < dt.Rows.Count; i++)
                {
                    var model = new MaintenanceRequestModel();

                    var row = dt.Rows[i];

                    #region 非空判断
                    #region mallID
                    if (string.IsNullOrEmpty(row["MallID"].ToString()))
                    {
                        sb.AppendFormat("第{0}行的MallID没填写\n", n);
                    }
                    else
                    {
                        model.MallID = Convert.ToInt64(row["MallID"]);
                    }
                    #endregion

                    #region mallName
                    if (string.IsNullOrEmpty(row["MallName"].ToString()))
                    {
                        sb.AppendFormat("第{0}行MallName没填写\n", n);
                    }
                    else
                    {
                        model.MallName = Convert.ToString(row["MallName"]);
                    }
                    #endregion

                    #region Area
                    if (string.IsNullOrEmpty(row["Area"].ToString()))
                    {
                        sb.AppendFormat("第{0}行的Area没填写\n", n);
                    }
                    else
                    {
                        model.Area = Convert.ToString(row["Area"]);
                        //需对应关系取到ID值
                    }
                    #endregion

                    #region City
                    if (string.IsNullOrEmpty(row["City"].ToString()))
                    {
                        sb.AppendFormat("第{0}行的City没填写\n", n);
                    }
                    else
                    {
                        model.City = Convert.ToString(row["City"]);
                    }
                    #endregion

                    #region Address
                    if (string.IsNullOrEmpty(row["Address"].ToString()))
                    {
                        sb.AppendFormat("第{0}行的Address没填写\n", n);
                    }
                    else
                    {
                        model.Address = Convert.ToString(row["Address"]);
                    }
                    #endregion

                    #region EndTime
                    if (string.IsNullOrEmpty(row["EndTime"].ToString()))
                    {
                        sb.AppendFormat("第{0}行的EndTime没填写\n", n);
                    }
                    else
                    {
                        try
                        {
                            model.EndTime = Convert.ToDateTime(row["EndTime"]).AddHours(24).AddSeconds(-1);
                            if (model.EndTime < DateTime.Now)
                            {
                                sb.AppendFormat("第{0}行的EndTime小于当前时间\n", n);
                            }
                        }
                        catch
                        {
                            sb.AppendFormat("第{0}行的EndTime时间格式不正确\n", n);
                        }
                    }
                    #endregion

                    #region StartTime
                    if (string.IsNullOrEmpty(row["StartTime"].ToString()))
                    {
                        sb.AppendFormat("第{0}行的StartTime没填写\n", n);
                    }
                    else
                    {
                        try
                        {
                            model.StartTime = Convert.ToDateTime(row["StartTime"]);
                            if (model.StartTime > model.EndTime)
                            {
                                sb.AppendFormat("第{0}行的StartTime大于EndTime\n", n);
                            }
                        }
                        catch
                        {
                            sb.AppendFormat("第{0}行的StartTime时间格式不正确\n", n);
                        }
                    }
                    #endregion

                    #region OnlineTime
                    if (string.IsNullOrEmpty(row["OnlineTime"].ToString()))
                    {
                        sb.AppendFormat("第{0}行的OnlineTime没填写\n", n);
                    }
                    else
                    {
                        try
                        {
                            model.OnlineTime = Convert.ToDateTime(row["OnlineTime"]);
                            if (model.OnlineTime > DateTime.Now)
                            {
                                sb.AppendFormat("第{0}行的OnlineTime大于当前时间\n", n);
                            }
                        }
                        catch
                        {
                            sb.AppendFormat("第{0}行的OnlineTime时间格式不正确\n", n);
                        }
                    }
                    #endregion

                    #region 非必填字段
                    try
                    {
                        if (!string.IsNullOrEmpty(row["Period"].ToString())) {
                            model.Period = Convert.ToInt64(row["Period"]);
                        }
                        if (!string.IsNullOrEmpty(row["LinkMan"].ToString())) {
                            model.LinkMan = Convert.ToString(row["LinkMan"]);
                        }
                        if (!string.IsNullOrEmpty(row["Mobile"].ToString()))
                        {
                            model.Mobile = Convert.ToString(row["Mobile"]);
                        }
                        if (!string.IsNullOrEmpty(row["Email"].ToString()))
                        {
                            model.Email = Convert.ToString(row["Email"]);
                        }
                        if (!string.IsNullOrEmpty(row["Grade"].ToString()))
                        {
                            model.Grade = Convert.ToString(row["Grade"]);
                        }
                        if (!string.IsNullOrEmpty(row["Maintenancer"].ToString()))
                        {
                            model.Maintenancer = Convert.ToString(row["Maintenancer"]);
                        }
                        if (!string.IsNullOrEmpty(row["Operator"].ToString()))
                        {
                            model.Operator = Convert.ToString(row["Operator"]);
                        }
                        if (!string.IsNullOrEmpty(row["Amount"].ToString()))
                        {
                            model.Amount = Convert.ToInt64(row["Amount"]);
                        }
                    }
                    catch (Exception e) {
                        sb.AppendFormat("第{0}行的非必填字段格式不正确\n", n);
                    }
                    #endregion

                    #endregion

                    n++;

                    if (sb.Length == 0)
                    {
                        list.Add(model);
                    }
                }

                #endregion

                #region 如果有不符合条件的数据则直接返回并提示
                if (sb.ToString() != "")
                {
                    return JsonError(sb.ToString());
                }
                #endregion

                #region 对正确已转的数据做重复验证
                if (list.Count > 0)
                {
                    #region 判断是否有重复数据
                    var surplusList = list.Where((x, f) => list.FindIndex(z => z.MallID == x.MallID) == f).ToList();
                    if (list.Count - surplusList.Count > 0)
                    {
                        #region 存在重复数据则取出重复数据并返回给用户
                        var repeatList = list.Except(surplusList);
                        var mallIdList = repeatList.Select(o => o.MallID).ToList();
                        if(mallIdList!=null && mallIdList.Count > 0)
                        {
                            sb.AppendFormat("存在重复的MallID[{0}]\n", string.Join(",", mallIdList));
                            return JsonError(sb.ToString());
                        }
                        #endregion
                    }
                    #endregion
                }
                #endregion

                #endregion

                var importMallIdList = list.Select(o => o.MallID).ToList();

                #region 判断商场是否存在
                var mallList = await MallBusiness.GetMallListByIDList(idList: importMallIdList);
                if(mallList==null || mallList.Count<1)
                {
                    sb.Append("导入的商场ID不存在,请导入有效的正式商场数据");
                    return JsonError(sb.ToString());
                }
                if(mallList.Count!=importMallIdList.Count)
                {
                    #region 导入的商场存在错误的MallID
                    var selMallIDList = mallList.Select(o => o.ID).ToList();
                    //取差集
                    var chajiList = importMallIdList.Except(selMallIDList).ToList();
                    if(chajiList.Count>0)
                    {
                        sb.AppendFormat("MallID[{0}]在库中不存在,请导入有效的正式商场数据\n", string.Join(",", chajiList));
                        return JsonError(sb.ToString());
                    }
                    #endregion
                }
                #endregion

                #region 判断商场数据是否已经导入,如果已经导入则不让再次导入
                var tupleMallIDList = await maintenanceBiz.GetListByMallIDList(mallIdList: importMallIdList);
                if(tupleMallIDList != null && tupleMallIDList.Item1!=null && tupleMallIDList.Item1.Count > 0)
                {
                    sb.AppendFormat("MallID[{0}]在维保中已存在,去掉之后再导入\n", string.Join(",", tupleMallIDList.Item1));
                    return JsonError(sb.ToString());
                }
                #endregion

                #region 查询区域数据
                var aeraList = await BasicDataDict.GetBasicDataList(code: ((int)BasicDataType.Area).ToString());
                if(aeraList==null || aeraList.Count < 1)
                {
                    return JsonError("区域基础信息不存在");
                }
                #endregion

                #region 得到list数据并转换为数据库数据
                var maintenanceList = await ExchagneData(maintenanceModelList: list, basicDataList: aeraList,modifyMallIDList:tupleMallIDList.Item2);
                if (!string.IsNullOrEmpty(maintenanceList.Item2))
                {
                    sb.Append(maintenanceList.Item2);
                    return JsonError(sb.ToString());
                }
                #endregion

                #region 新增数据
                var isSuccess = await maintenanceBiz.ImportMaintenance(entitys: maintenanceList.Item1, modifyEntitys: maintenanceList.Item3);
                #endregion

                #region 删除文件
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
                #endregion

                #region 判断结果并返回
                if (isSuccess)
                {
                    return JsonSuccess();
                }
                else
                {
                    sb.Append("mallID已存在,找到并剔除之后再导入");
                    return JsonError(sb.ToString());
                }
                #endregion
            }
            catch(Exception ex)
            {
                //删除文件
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
                var sbStr=string.Format("导入转换错误【{0}】", ex.Message);
                return JsonError(sbStr);
            }
        }

        #endregion

        #region 转换数据
        /// <summary>
        /// 导入数据转换为需要的数据
        /// </summary>
        /// <param name="maintenanceModelList">导入的数据</param>
        /// <param name="basicDataList">区域数据</param>
        /// <param name="modifyMallIDList">空缺状态的需要修改的MallIDList</param>
        /// <returns>新增的数据,区域填写问题，需要修改的数据</returns>
        private async Task<Tuple<List<Maintenance>,string, List<Maintenance>>> ExchagneData(List<MaintenanceRequestModel> maintenanceModelList, List<BasicData> basicDataList,List<long> modifyMallIDList)
        {
            var list = new List<Maintenance>();
            var modifyList= new List<Maintenance>();
            var sbStr = string.Empty;
            Maintenance maintenance;
            foreach (var item in maintenanceModelList)
            {
                var mall = await  mallRepo.GetAsync(t=>t.ID == item.MallID);
                maintenance = new Maintenance();
                if (mall != null && mall.ID > 0)
                {
                    maintenance.MallStatus = mall.Status;

                }
                maintenance.MallID = item.MallID;
                maintenance.MallName = item.MallName;
                var basicData = basicDataList.Find(x => x.Name == item.Area);
                if (basicData == null)
                {
                    sbStr = "区域填写不正确,请用模版填写";
                    break;
                }
                else
                {
                    maintenance.AreaID =Convert.ToInt64(basicData.Code);
                }
                maintenance.City = item.City;
                maintenance.Address = item.Address;
                maintenance.StartTime = item.StartTime.HasValue ? item.StartTime.Value : DateTime.MinValue;
                maintenance.EndTime = item.EndTime.HasValue ? item.EndTime.Value : DateTime.MinValue;
                maintenance.NextActualEndTime = item.EndTime.HasValue ? item.EndTime.Value : DateTime.MinValue;
                maintenance.NextActualStartTime = item.EndTime.HasValue ? item.EndTime.Value : DateTime.MinValue;
                maintenance.ActualEndTime= item.EndTime.HasValue ? item.EndTime.Value : DateTime.MinValue;
                maintenance.OnlineTime = item.OnlineTime.HasValue ? item.OnlineTime.Value : DateTime.MinValue;
                maintenance.Period = item.Period;
                maintenance.LinkMan = item.LinkMan;
                maintenance.Mobile = item.Mobile;
                maintenance.Email = item.Email;
                maintenance.Grade = item.Grade;
                maintenance.Maintenancer = item.Maintenancer;
                maintenance.Operator = item.Operator;
                maintenance.Amount = item.Amount;
                maintenance.IsEmergencyDelay = false;
                #region 维保状态判断
                //导入的维保状态肯定是正常的
                maintenance.Status = MaintenanceStatus.Normal;
                maintenance.CreaterID = Identity.CMSUser.ID;
                maintenance.Creater = Identity.CMSUser.Name;
                maintenance.CreateTime = DateTime.Now;
                maintenance.UpdateTime = DateTime.Now;
                maintenance.Updator = Identity.CMSUser.Name;
                maintenance.UpdatorID = Identity.CMSUser.ID;
                #endregion
                if (modifyMallIDList != null && modifyMallIDList.Count > 0 && modifyMallIDList.Contains(item.MallID))
                {
                    modifyList.Add(maintenance);
                }
                else
                {
                    list.Add(maintenance);
                }
            }
            return new Tuple<List<Maintenance>, string, List<Maintenance>>(list, sbStr, modifyList);
        }

        #endregion

        #endregion

        #region 维保历史导出
        /// <summary>
        /// 导出维保历史(按条件导出)
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task ExportMaintenanceHistory(long? mid,String status, DateTime? beginTime, DateTime? endTime)
        {
            int pageIndex = 1;
            int pageSize = 99999;
            var list = await maintenanceHistoryRepo.GetList(mid, status, beginTime, endTime, pageIndex, pageSize);

            if (list.Item1 != null && list.Item1.Count() > 0)
            {
                var title = "维保历史";
                //导出Excel文件
                string fileName = string.Format("{0}({1}).xls", title, DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                System.Data.DataTable dt = GetPromotionSignDataTable(list.Item1);
                //ExcelUtil.ExportDownload(dt, fileName);
                NpoiHelper.RenderToBrowser(dt, Request.HttpContext, fileName);
            }
            else
            {
                await Response.WriteAsync("<script>alert('没有可以导出的数据')</script>");
            }

        }

        /// <summary>
        /// 转换数据
        /// </summary>
        /// <returns></returns>
        private System.Data.DataTable GetPromotionSignDataTable(List<Mc.Mall.Entity.MaintenanceHistory> list)
        {
            var table = new System.Data.DataTable();
            table.Columns.Add("ID", typeof(string));
            table.Columns.Add("商场名称", typeof(string));
            table.Columns.Add("申请时间", typeof(string));
            table.Columns.Add("维保到期时间", typeof(string));
            table.Columns.Add("续保/延期", typeof(string));
            table.Columns.Add("申请续保年限", typeof(string));
            table.Columns.Add("申请延期年限", typeof(string));
            table.Columns.Add("联系人", typeof(string));
            table.Columns.Add("联系人手机号", typeof(string));
            table.Columns.Add("审核人", typeof(string));
            table.Columns.Add("审核时间", typeof(string));
            table.Columns.Add("审核状态", typeof(string));
            table.Columns.Add("审核意见", typeof(string));

            foreach (var model in list)
            {
                System.Data.DataRow row = table.NewRow();
                row["ID"] = model.ID;
                row["商场名称"] = model.MallName;
                row["申请时间"] = model.CreateTime;
                row["维保到期时间"] = model.EndTime;
                row["续保/延期"] = model.OperationType == 1 ? "续保" : "延期";
                row["申请续保年限"] = model.OperationType.ToString() == "1" ? model.UnitCount.ToString() + "年" : "—";
                row["申请延期年限"] = model.OperationType.ToString() == "2" ? model.UnitCount.ToString() + "天" : "—";
                row["联系人"] = model.LinkMan;
                row["联系人手机号"] = model.Mobile;
                row["审核人"] = model.Auditor;
                row["审核时间"] = model.AuditTime;
                row["审核意见"] = model.Opinion;
                string st = "";
                switch (model.AuditStatus)
                {
                    case Mc.Mall.Enum.AuditStatus.NotAudit:
                        st = "未审核";
                        break;
                    case Mc.Mall.Enum.AuditStatus.AuditYes:
                        st = "审核通过";
                        break;
                    case Mc.Mall.Enum.AuditStatus.AuditNo:
                        st = "审核不通过";
                        break;
                    default:
                        break;
                }
                row["审核状态"] = st;
                table.Rows.Add(row);
            }
            return table;
        }
        #endregion

        #region 维保管理导出
        /// <summary>
        /// 导出维保管理数据(按条件导出)
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task ExportMaintenance(long? txt_MallID, MaintenanceStatus? sel_Status, bool? isEmergencyDelay, String sel_AreaCode, DateTime? stopStartTime, DateTime? stopEndTime,int? mallType)
        {
            int pageIndex = 1;
            int pageSize = 99999;
            var list =  await maintenanceBiz.GetMaintenceList(sel_AreaCode, isEmergencyDelay, sel_Status, txt_MallID,  stopStartTime, stopEndTime, mallType, pageIndex, pageSize);

            if (list.Item1 != null && list.Item1.Count() > 0)
            {
                var title = "维保管理";
                //导出Excel文件
                string fileName = string.Format("{0}({1}).xls", title, DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                System.Data.DataTable dt = GetMaintenceListDataTable(list.Item1);
                //ExcelUtil.ExportDownload(dt, fileName);
                NpoiHelper.RenderToBrowser(dt, Request.HttpContext, fileName);
            }
            else
            {
                await Response.WriteAsync("<script>alert('没有可以导出的数据')</script>");
            }

        }

        /// <summary>
        /// 转换数据
        /// </summary>
        /// <returns></returns>
        private System.Data.DataTable GetMaintenceListDataTable(List<Mc.Mall.ViewModel.MaintenanceViewModel> list)
        {
            var table = new System.Data.DataTable();
            table.Columns.Add("商场id", typeof(string));
            table.Columns.Add("区域", typeof(string));
            table.Columns.Add("商场名称", typeof(string));
            table.Columns.Add("商场状态", typeof(string));
            table.Columns.Add("商场类型", typeof(string));
            table.Columns.Add("城市", typeof(string));
            table.Columns.Add("地址", typeof(string));
            table.Columns.Add("续费情况", typeof(string));
            table.Columns.Add("维保生效时段", typeof(string));
            table.Columns.Add("系统停用时间", typeof(string));
            table.Columns.Add("上线时间", typeof(string));
            table.Columns.Add("维保周期", typeof(string));
            table.Columns.Add("联系人", typeof(string));
            table.Columns.Add("联系人手机号", typeof(string));
            table.Columns.Add("联系人邮箱", typeof(string));
            table.Columns.Add("项目等级", typeof(string));
            table.Columns.Add("运维人员", typeof(string));
            table.Columns.Add("运营人员", typeof(string));
            table.Columns.Add("维保金额", typeof(string));
            table.Columns.Add("商场总用户数", typeof(string));
            table.Columns.Add("维保状态", typeof(string));
            table.Columns.Add("是否开启紧急延期", typeof(string));

            foreach (var model in list)
            {
                System.Data.DataRow row = table.NewRow();
                row["商场id"] = model.MallID;
                row["区域"] = model.AreaID;
                row["商场名称"] = model.MallName;
                var mallStatus = "";
                switch (model.MallStatus)
                {
                    case Mc.Mall.Enum.Status.Normal:
                        mallStatus = "正常";
                        break;
                    case Mc.Mall.Enum.Status.Freezed:
                        mallStatus = "冻结";
                        break;
                    case Mc.Mall.Enum.Status.Deleted:
                        mallStatus = "删除";
                        break;
                    default:
                        break;
                }
                row["商场状态"] = mallStatus;
                var mallType = "";
                switch (model.MallType)
                {
                    case 1:
                        mallType = "正式";
                        break;
                    case 2:
                        mallType = "测试";
                        break;
                    default:
                        break;
                }
                row["商场类型"] = mallType;
                row["城市"] = model.City;
                row["地址"] = model.Address;
                row["续费情况"] = model.Renewal;
                row["维保生效时段"] = model.Status == MaintenanceStatus.None ? "--" : model.MaintenanceTime;
                row["系统停用时间"] = model.Status == MaintenanceStatus.None ? "--" : model.EndTime;
                row["上线时间"] = model.Status == MaintenanceStatus.None ? "--" : model.OnlineTime;
                row["维保周期"] = model.Period+"年";
                row["联系人"] = model.LinkMan;
                row["联系人手机号"] = model.Mobile;
                row["联系人邮箱"] = model.Email;
                row["项目等级"] = model.Grade;
                    
                row["运维人员"] = model.Maintenancer;
                row["运营人员"] = model.Operator;
                row["维保金额"] = model.Amount;
                row["商场总用户数"] = model.TotalUsers;
                var stateDesc = "";
                //如果是强制停用的 不管在什么状态都展示已停用
                if (!model.IsForcedDisuse)
                {
                    if (((int)model.Status & (int)MaintenanceStatus.WaitAudit) == ((int)MaintenanceStatus.WaitAudit))
                    {
                        stateDesc = "待审核";
                    }
                    else
                    {
                        stateDesc = Mc.Mall.MP.Business.DataDict.MaintenanceStatusDict[model.Status];
                    }
                }
                else
                {
                    stateDesc = "已停用";
                }
                row["维保状态"] = stateDesc;
                row["是否开启紧急延期"] = model.IsEmergencyDelay?"是":"否";
                table.Rows.Add(row);
            }
            return table;
        }
        #endregion

        #region 操作

        #region 紧急延期
        /// <summary>
        /// 紧急延期
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <returns></returns>
        public async Task<JsonResult> ApplyUrgentForDelay(long mid)
        {
            var maintenanceEn = await maintenanceBiz.GetByMallID(mallId: mid);
            if(maintenanceEn==null || maintenanceEn.ID < 1)
            {
                return Json(new {success=false,mess="商场维保信息不存在,请联系管理员" });
            }
            //紧急延期结束时间为当前时间之后48小时
            var result = await maintenanceBiz.UrgentExpired(id: maintenanceEn.ID, endTime: DateTime.Now.AddHours(48));
            if(result)
            {
                return Json(new { success = true, mess = "" });
            }
            else
            {
                return Json(new { success = false, mess = "紧急延期失败,请联系管理员" });
            }
        }

        #endregion

        #region 强制停用
        /// <summary>
        /// 强制停用
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MaintenanceForcedDisuse)]
        public async Task<JsonResult> ForcedDisuse(long id,string remark)
        {
            #region 首先查询
            var maintenanceEn = await maintenanceBiz.GetByID(id: id);
            if (maintenanceEn != null)
            {
                if(maintenanceEn.Status!= MaintenanceStatus.Normal)
                {
                    return Json(new {success=false,mess="非正常状态不能强制停用" });
                }
                var isSussess = await maintenanceBiz.ForcedDisuse(id: maintenanceEn.ID);
                if (isSussess)
                {
                    var maintenanceHistory = new MaintenanceHistory() {
                        MaintenanceID = maintenanceEn.ID,
                        MallID = maintenanceEn.MallID,
                        MallName = maintenanceEn.MallName,
                        EndTime = maintenanceEn.EndTime,
                        LinkMan = maintenanceEn.LinkMan,
                        Mobile = maintenanceEn.Mobile,
                        OperationType = 4,
                        AuditStatus = AuditStatus.NoNeedAudit,
                        CreaterID = Identity.CMSUser.ID,
                        Creater = Identity.CMSUser.Name,
                        CreateTime = DateTime.Now,
                        Remark = remark,
                    };
                    await maintenanceBiz.HistoryInsert(entity: maintenanceHistory);
                    return Json(new { success = true, mess = "" });
                }
                else
                {
                    return Json(new { success = false, mess = "条件不满足,强制停用失败！" });
                }
            }
            #endregion

            return Json(new { success = false, mess = "传入参数不正确！" });
        }
        #endregion

        #region 强制开启
        /// <summary>
        /// 强制开启
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MaintenanceForcedDisuse)]
        public async Task<JsonResult> ForcedOpening(long id, string remark)
        {
            #region 首先查询
            var maintenanceEn = await maintenanceBiz.GetByID(id: id);
            if (maintenanceEn != null)
            {
                //停用、已过期的启用不了，这里改成让启用
                //if (maintenanceEn.Status != MaintenanceStatus.Normal)
                //{
                //    return Json(new { success = false, mess = "非正常状态不能强制开启" });
                //}
                var isSussess = await maintenanceBiz.ForcedOpening(id: maintenanceEn.ID);
                if (isSussess)
                {
                    var maintenanceHistory = new MaintenanceHistory()
                    {
                        MaintenanceID = maintenanceEn.ID,
                        MallID = maintenanceEn.MallID,
                        MallName = maintenanceEn.MallName,
                        EndTime = maintenanceEn.EndTime,
                        LinkMan = maintenanceEn.LinkMan,
                        Mobile = maintenanceEn.Mobile,
                        OperationType = 5,
                        AuditStatus = AuditStatus.NoNeedAudit,
                        CreaterID = Identity.CMSUser.ID,
                        Creater = Identity.CMSUser.Name,
                        CreateTime = DateTime.Now,
                        Remark = remark,
                    };
                    await maintenanceBiz.HistoryInsert(entity: maintenanceHistory);
                    return Json(new { success = true, mess = "" });
                }
                else
                {
                    return Json(new { success = false, mess = "条件不满足,强制开启失败！" });
                }
            }
            #endregion

            return Json(new { success = false, mess = "传入参数不正确！" });
        }

        #endregion

        #region 编辑展示
        /// <summary>
        /// 编辑展示
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> EditMaintenance(long id)
        {
            var maintenanceEn = await maintenanceBiz.GetByID(id: id);
            if (maintenanceEn != null)
            {
                return Json(new {success=true, data = maintenanceEn });
            }
            else
            {
                return Json(new { success = false,mess="传入参数错误,找不到对应的维保信息" });
            }
        }
        #endregion

        #region 编辑保存
        /// <summary>
        /// 编辑保存
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> EditSave(EditMaintenanceRequest request)
        {
            #region 参数判断
            if(request.ID<1 || request.AreaCode<1 || request.Period<1)
            {
                return Json(new { success = false, mess = "传入参数错误" });
            }
            request.EndTime = request.EndTime.AddHours(24).AddSeconds(-1);
            //空缺状态下才去判断
            if (request.Status == MaintenanceStatus.None) {
                if (request.EndTime < DateTime.Now)
                {
                    return Json(new { success = false, mess = "维保到期时间不能小于当前时间" });
                }
            }
            var maintenanceEn = await maintenanceBiz.GetByID(id: request.ID);
            if(maintenanceEn==null || maintenanceEn.ID < 1)
            {
                return Json(new { success = false, mess = "传入参数错误[维保ID不存在]" });
            }
            //if(maintenanceEn.Status!= MaintenanceStatus.None)
            //{
            //    return Json(new { success = false, mess = "只有在空缺的情况下能编辑" });
            //}
            #endregion

            #region 更改数据
            maintenanceEn.AreaID = request.AreaCode;
            maintenanceEn.StartTime = request.StartTime;
            maintenanceEn.EndTime = request.EndTime;
            maintenanceEn.OnlineTime = request.OnlineTime;
            maintenanceEn.ActualEndTime = request.EndTime;
            maintenanceEn.NextActualEndTime = request.EndTime;
            maintenanceEn.Period = request.Period;
            maintenanceEn.LinkMan = request.LinkMan;
            maintenanceEn.Mobile = request.Mobile;
            maintenanceEn.Email = request.Email;
            maintenanceEn.Grade = request.Grade;
            maintenanceEn.Renewal = request.Renewal;
            maintenanceEn.Maintenancer = request.Maintenancer;
            maintenanceEn.Operator = request.Operator;
            maintenanceEn.Amount = request.Amount;
            maintenanceEn.UpdateTime = DateTime.Now;
            maintenanceEn.Updator = Identity.CMSUser.Name;
            maintenanceEn.UpdatorID = Identity.CMSUser.ID;
            maintenanceEn.Status = request.Status;
            #endregion

            #region 修改数据
            var isSuccess = await maintenanceBiz.MaintenanceModify(entity: maintenanceEn);

            #endregion
            return Json(new { success = isSuccess, mess = isSuccess ? "" : "修改缺省数据失败" });
        }
        #endregion

        #region 编辑保存
        /// <summary>
        /// 编辑保存
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> EditNormalSave(EditMaintenanceRequest request)
        {

            var maintenanceEn = await maintenanceBiz.GetByID(id: request.ID);

            #region 更改数据
            maintenanceEn.LinkMan = request.LinkMan;
            maintenanceEn.Mobile = request.Mobile;
            maintenanceEn.Email = request.Email;
            maintenanceEn.Grade = request.Grade;
            maintenanceEn.Maintenancer = request.Maintenancer;
            maintenanceEn.Operator = request.Operator;
            maintenanceEn.Amount = request.Amount;
            maintenanceEn.AreaID = request.AreaCode;
            maintenanceEn.UpdateTime = DateTime.Now;
            maintenanceEn.Updator = Identity.CMSUser.Name;
            maintenanceEn.UpdatorID = Identity.CMSUser.ID;
            #endregion

            #region 修改数据
            var isSuccess = await maintenanceBiz.MaintenanceModify(entity: maintenanceEn);

            #endregion
            return Json(new { success = isSuccess, mess = isSuccess ? "" : "修改缺省数据失败" });
        }
        #endregion

        #region 申请续保
        /// <summary>
        /// 申请续保
        /// </summary>
        /// <param name="param">入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> ApplyForRenewal(ApplyForRenewalRequest param)
        {
            #region 参数判断
            if (param.ID < 1 || param.UnitCount < 1 || param.Money<=0)
            {
                return Json(new { success = false, mess = "参数错误" });
            }
            param.EndTime = param.EndTime.Value.AddHours(24).AddSeconds(-1);
            if (param.EndTime < DateTime.Now)
            {
                return Json(new { success = false, mess = "维保到期时间不能小于当前时间" });
            }
            #endregion

            #region 申请成功则保持历史记录数据
            var historyEn = GetHistory(request: param, type: 1);
            //如果续保申请成功则把历史数据插入到库中 否则提示
            var tupleItem = await maintenanceBiz.ApplyRenewal(historyEn: historyEn, desc: param.Desc,contractNumber:param.ContractNumber);
            if (string.IsNullOrEmpty(tupleItem.Item2))
            {
                await maintenanceBiz.HistoryInsert(entity: tupleItem.Item1);
                return Json(new { success = true });
            }
            else
            {
                return Json(new { success = false, mess = tupleItem.Item2 });
            }
            #endregion
        }
        #endregion

        #region 续保审核
        /// <summary>
        /// 续保审核
        /// </summary>
        /// <param name="id"></param>
        /// <param name="isAudit"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> RenewalAudit(MaintenanceAuditRequest request)
        {
            #region 参数判断
            if(request.ID<1)
            {
                return Json(new { success = false, mess = "传入参数错误" });
            }
            #endregion

            #region 通过ID查询
            var maintenanceEn = await maintenanceBiz.GetByID(id: request.ID);
            if (maintenanceEn == null)
            {
                return Json(new { success = false, mess = "传入参数错误,找不到对应的维保信息" });
            }
            maintenanceEn.UpdateTime = DateTime.Now;
            maintenanceEn.Updator = Identity.CMSUser.Name;
            maintenanceEn.UpdatorID = Identity.CMSUser.ID;
            #endregion

            #region 通过维保数据查询

            #endregion

            #region 审核
            var auditResult = await maintenanceBiz.MaintenanceAudit(entity: maintenanceEn, auditResult: request.AuditResult, desc: request.Desc,historyId:request.HistoryID);
            if (auditResult.Item1)
            {
                return Json(new { success = true, mess = "" });
            }
            else
            {
                return Json(new { success = false, mess = auditResult.Item2 });
            }
            #endregion

        }
        #endregion

        #region 申请延期
        /// <summary>
        /// 申请延期
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> ApplyForDelay(ApplyForRenewalRequest param)
        {
            #region 参数判断
            if (param.ID < 1 || param.UnitCount < 1)
            {
                return Json(new { success = false, mess = "参数错误" });
            }
            #endregion

            #region 申请成功则保持历史记录数据
            var historyEn = GetHistory(request: param, type: 2);
            //如果是延期那么延期的开始时间为当前日期 结束时间为当前时间+延期天数
            historyEn.StartTime = DateTime.Now;
            historyEn.EndTime = DateTime.Now.AddDays(param.UnitCount);
            //如果续保申请成功则把历史数据插入到库中 否则提示
            var tupleItem = await maintenanceBiz.ApplyRenewal(historyEn: historyEn, desc: param.Desc, contractNumber: param.ContractNumber);
            if (string.IsNullOrEmpty(tupleItem.Item2))
            {
                await maintenanceBiz.HistoryInsert(entity: tupleItem.Item1);
                return Json(new { success = true });
            }
            else
            {
                return Json(new { success = false, mess = tupleItem.Item2 });
            }
            #endregion
        }
        #endregion

        #region 延期审核
        /// <summary>
        /// 延期审核
        /// </summary>
        /// <param name="id"></param>
        /// <param name="isAudit"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> ExpiredAudit(MaintenanceAuditRequest request)
        {
            #region 参数判断
            if (request.ID < 1)
            {
                return Json(new { success = false, mess = "传入参数错误" });
            }
            #endregion

            #region 通过ID查询
            var maintenanceEn = await maintenanceBiz.GetByID(id: request.ID);
            if (maintenanceEn == null)
            {
                return Json(new { success = false, mess = "传入参数错误,找不到对应的维保信息" });
            }
            maintenanceEn.UpdateTime = DateTime.Now;
            maintenanceEn.Updator = Identity.CMSUser.Name;
            maintenanceEn.UpdatorID = Identity.CMSUser.ID;
            #endregion

            #region 审核
            var auditResult = await maintenanceBiz.ExpiredAudit(entity: maintenanceEn, auditResult: request.AuditResult, desc: request.Desc, historyId: request.HistoryID);
            if (auditResult.Item1)
            {
                return Json(new { success = true, mess = "" });
            }
            else
            {
                return Json(new { success = false, mess = auditResult.Item2 });
            }
            #endregion

        }
        #endregion

        #region 查看维保历史

        #endregion

        #region 根据维保ID查询数据
        /// <summary>
        /// 根据维保ID查询数据[审核专用]
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns></returns>
        public async Task<JsonResult> GetByID(long id)
        {
            if (id < 1)
            {
                return Json(new { success = false, mess = "参数错误" });
            }
            else
            {
                var maintenanceEn = await maintenanceBiz.GetByID(id: id);
                if (maintenanceEn != null)
                {
                    var responseModel = new AuditMaintenModel();
                    responseModel.ID = maintenanceEn.ID;
                    responseModel.StarTime = maintenanceEn.NextActualStartTime.ToString("yyyy年MM月dd日") ;
                    responseModel.EndTime=maintenanceEn.NextActualEndTime.ToString("yyyy年MM月dd日");
                    #region 判断是审核延期的还是审核续保的
                    var historyEn = await maintenanceBiz.GetHistoryByMainID(id: id);
                    if (historyEn != null)
                    {
                        if (historyEn.OperationType == 2)
                        {
                            #region 延期
                            responseModel.UnitCountStr = historyEn.UnitCount + "天";
                            #endregion
                        }
                        else if (historyEn.OperationType == 1)
                        {
                            #region 续保
                            responseModel.UnitCountStr = historyEn.UnitCount + "年";
                            responseModel.Money = historyEn.PayCost + "元";
                            #endregion
                        }
                        else
                        {
                            return Json(new { success = false, mess = string.Format("商场{0}不能被审核", maintenanceEn.MallID) });
                        }
                    }
                    else
                    {
                        return Json(new { success = false, mess = string.Format("商场{0}不能被审核", maintenanceEn.MallID) });
                    }

                    responseModel.Desc = maintenanceEn.Desc;

                    #endregion

                    return Json(new { success = true, data= responseModel });
                    
                }
                else
                {
                    return Json(new { success = false, mess = "维保信息不存在" });
                }
            }
        }

        #endregion

        #region 维保历史新增
        /// <summary>
        /// 新增维保历史
        /// </summary>
        /// <param name="entity">维保</param>
        /// <param name="request">入参</param>
        /// <param name="type">维保类型【1、续保；2、延期】</param>
        /// <returns></returns>
        private MaintenanceHistory GetHistory(/*Maintenance entity,*/ ApplyForRenewalRequest request,int type)
        {
            var result = new MaintenanceHistory();
            result.MaintenanceID = request.ID;
            //result.MallID = entity.MallID;
            //result.MallName = entity.MallName;
            result.StartTime = request.StartTime.HasValue? request.StartTime.Value:DateTime.MinValue;
            result.EndTime = request.EndTime.HasValue ? request.EndTime.Value : DateTime.MinValue;
            result.OperationType = type;
            result.UnitCount = request.UnitCount;
            result.PayCost = type == 1 ? request.Money : 0;
            //result.LinkMan = entity.LinkMan;
            //result.Mobile = entity.Mobile;
            result.AuditStatus = AuditStatus.NotAudit;
            result.Remark = request.Desc;
            result.Creater = Identity.CMSUser.Name;
            result.CreaterID = Identity.CMSUser.ID;
            result.CreateTime = DateTime.Now;

            return result;
        }
        #endregion

        #region 是否需要判断维保开始时间
        /// <summary>
        /// 是否需要判断维保开始时间
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public async Task<JsonResult> ModifyRelationStartTime(RelationStartTimeRequest request)
        {
            var result = await maintenanceBiz.ModifyRelationStartTime(mallID: request.MID, isRelationStartTime: request.IsNotRelationStartTime);
            return Json(new { success = result });
        }
        #endregion

        #endregion

        #region 同步商场信息
        /// <summary>
        /// 同步商场信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.SyncMallStatus)]
        public async Task<JsonResult> UpdateMallStatus()
        {
            var res = await maintenanceBiz.UpdateMallStatus(Identity.CMSUser.ID, Identity.CMSUser.Name);

            return Json(new { success = res.Item1, mess = res.Item2 });
        }
        #endregion

        #region 修改维保时间
        /// <summary>
        /// 修改维保时间
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.ModifyMaintenance)]
        public async Task<JsonResult> ModifyMaintenance(long id, DateTime startTime, DateTime endTime, DateTime onlineTime,string remark)
        {
            var res = await maintenanceBiz.ModifyMaintenance(id, startTime, endTime, onlineTime, remark,Identity.CMSUser.ID, Identity.CMSUser.Name);

            return Json(new { success = res});
        }
        #endregion
    }
}
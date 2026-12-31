using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Mc.ClientUser.Service.ContractModel;
using Mc.Content.Entity;
using Mc.Content.Entity.CM;
using Mc.Content.Enum.CM;
using Mc.Content.Enum.Common;
using Mc.Content.MP.Business.CM;
using Mc.Content.MP.ClientApp.WebSite.Util;
using Mc.Content.MP.Repository.CM;
using Mc.Content.MP.WebSite.Controllers;
using Mc.Content.MP.WebSite.Filters;
using Mc.Content.MP.WebSite.Util;
using Mc.Content.ViewModel.CM;
using Mc.Mall.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mc.Content.MP.WebSite.Areas.CM.Controllers
{
    [Area("CM")]
    public class CustomerController : BaseController
    {

        private static CMCustomerRepo cmCustomerRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CMCustomerRepo>();
            }
        }
        private static CMChangeRecordRepo cmChangeRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CMChangeRecordRepo>();
            }
        }
        private static CMManagerRepo cmManagerRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CMManagerRepo>();
            }
        }

        // GET: CM/Customer
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 列表数据初始化
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMCustomerList)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCCustomermanager")]
        public async Task<ActionResult> List(long mallID)
        {
            var Managerlist = await ManagerBusiness.GetListAsync(mallID, 1, 99999);
            ViewBag.ManagerList = Managerlist;
            return View();
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMCustomerList)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCCustomermanager")]
        public async Task<ActionResult> ListView(long mallID, string jsFunc,long? CmsUserID, string Mobile,long? UserID,long? MallCardNo, AssignStatus? Status,
            DateTime? StartTime, DateTime? EndTime,int pageIndex = 1, int pageSize = 10)
        {
            var list = await CustomerBusiness.GetListAsync(Identity.CMSUser.ID,mallID, CmsUserID, Mobile, UserID, MallCardNo, Status, StartTime, EndTime, pageIndex, pageSize);
            var count = await CustomerBusiness.GetCountAsync(Identity.CMSUser.ID,mallID, CmsUserID, Mobile, UserID, MallCardNo, Status, StartTime, EndTime);
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.CMCustomerList = list;
            return View(list);
        }


        /// <summary>
        /// 新增/编辑 保存
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMCustomerList)]
        public async Task<JsonResult> CMManagerSave(string postData,long mallID)
        {
            var flag = false;
            var message = "";
            var updateID = Identity.CMSUser.ID;
            var updateName = Identity.CMSUser.Name;

            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<CMCustomer>(postData, settings);
                    if (model.ID > 0)//编辑
                    {
                        if (model.ManagerID.HasValue)
                        {
                            model.AssignStatus = AssignStatus.Assigned;
                            model.AssignTime = DateTime.Now;
                            var manager = await cmManagerRepo.GetAsync(t => t.ID == model.ManagerID);
                            if (manager != null)
                            {
                                model.CmsUserID = manager.CmsUserID;
                                model.CmsUserName = manager.CmsUserName;
                                model.ManagerRealName = manager.RealName;
                                model.ManagerNickName = manager.NickName;
                            }
                        }
                        else {
                            model.AssignStatus = AssignStatus.NoAssign;
                            model.AssignTime = null;
                        }
                        model.UpdatorID = updateID;
                        model.Updator = updateName;
                        model.UpdateTime = DateTime.Now;
                        #region 记录 变更记录
                        CMChangeRecord recordModel = new CMChangeRecord();
                        recordModel.CustomerID = model.ID;
                        recordModel.UserID = model.UserID;
                        recordModel.UserRealName = model.UserRealName;
                        var result = await cmCustomerRepo.GetAsync(x => x.ID == model.ID && x.MallID == mallID);
                        recordModel.ManagerIDBefore = result.ManagerID;
                        recordModel.CmsUserNameBefore = result.CmsUserName;
                        recordModel.ManagerRealNameBefore = result.ManagerRealName;

                        recordModel.ManagerIDAfter = model.ManagerID;
                        recordModel.CmsUserNameAfter = model.CmsUserName;
                        recordModel.ManagerRealNameAfter = model.ManagerRealName;
                        recordModel.MallID = mallID;
                        recordModel.MallName = "";
                        recordModel.CreatorID = updateID;
                        recordModel.Creator = updateName;
                        recordModel.CreateTime = DateTime.Now;

                        recordModel.Remark = model.Remark;
                        await cmChangeRecordRepo.InsertCMChangeRecordAsync(recordModel);

                        #endregion
                        flag = await CustomerBusiness.UpdateCMCustomerAsync(model);

                    }
                    else//新增
                    {
                        var result = await cmCustomerRepo.GetAsync(x => x.UserID == model.UserID && x.MallID == mallID);
                        if (result!=null) {
                            flag = false;
                            message = "用户已存在，不能重复添加！";
                            return Json(new { success = flag,message = message });
                        }
                        if (model.ManagerID.HasValue) {
                            model.AssignStatus = AssignStatus.Assigned;
                            model.AssignTime = DateTime.Now;
                            var manager = await cmManagerRepo.GetAsync(t => t.ID == model.ManagerID && t.MallID == mallID);
                            if (manager != null)
                            {
                                model.CmsUserID = manager.CmsUserID;
                                model.CmsUserName = manager.CmsUserName;
                                model.ManagerRealName = manager.RealName;
                                model.ManagerNickName = manager.NickName;
                            }
                        }
                        model.MallID = mallID;
                        model.CreatorID = updateID;
                        model.Creator = updateName;
                        model.CreateTime = DateTime.Now;
                        var id = await CustomerBusiness.InsertCMCustomerAsync(model);
                        if (model.ManagerID.HasValue) {
                            #region 记录 变更记录
                            CMChangeRecord recordModel = new CMChangeRecord();
                            recordModel.CustomerID = model.ID;
                            recordModel.UserID = model.UserID;
                            recordModel.UserRealName = model.UserRealName;

                            recordModel.ManagerIDBefore = null;
                            recordModel.CmsUserNameBefore = "";
                            recordModel.ManagerRealNameBefore = "";

                            recordModel.ManagerIDAfter = model.ManagerID;
                            recordModel.CmsUserNameAfter = model.CmsUserName;
                            recordModel.ManagerRealNameAfter = model.ManagerRealName;
                            recordModel.MallID = mallID;
                            recordModel.MallName = "";
                            recordModel.CreatorID = updateID;
                            recordModel.Creator = updateName;
                            recordModel.CreateTime = DateTime.Now;

                            recordModel.Remark = model.Remark;
                            await cmChangeRecordRepo.InsertCMChangeRecordAsync(recordModel);

                            #endregion
                        }

                        if (id>0) {
                            flag = true;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMCustomerList)]
        public async Task<JsonResult> UpdateStatus(long id,long status, int type=1)
        {
            var updateID = Identity.CMSUser.ID;
            var updateName = Identity.CMSUser.Name;
            var result = await ManagerBusiness.UpdateStatusAsync(id, status, type, updateID, updateName);
            return Json(result);

        }

        /// <summary>
        /// 获取用户信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.CMCustomerList)]
        public async Task<JsonResult> GetUser(long mallID, string mobile)
        {
            var code = 1;
            var mes = "";
            var resUser = new GetUserForOpenResponse();
            try
            {
                resUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest() { MallID = mallID, Mobile=mobile });
                code = resUser.Code;
                mes = resUser.Message;
            }
            catch (Exception e)
            {
                code = 2;
                mes = "接口调用失败！";
            }
            return Json(new { result = resUser,Code= code, Message = mes });

        }

        #region 客户管理导出
        /// <summary>
        /// 导出客户管理管理数据(按条件导出)
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task ExportCustomerData(long mallID, DateTime? StartTime, DateTime? EndTime, long? CmsUserID, string Mobile,long? UserID, long? MallCardNo, long? Status)
        {
            int pageIndex = 1;
            int pageSize = 99999;
            AssignStatus? assignStatus =null;
            if (Status.HasValue && Status == 1) {
                assignStatus = AssignStatus.Assigned;
            } else if (Status.HasValue && Status == 0) {
                assignStatus = AssignStatus.NoAssign;
            }
            var list = await CustomerBusiness.GetListAsync(Identity.CMSUser.ID, mallID, CmsUserID, Mobile, UserID, MallCardNo, assignStatus, StartTime, EndTime, pageIndex, pageSize);
           

            if (list != null && list.Count() > 0)
            {
                var title = "客户管理";
                //导出Excel文件
                string fileName = string.Format("{0}({1}).xls", title, DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                System.Data.DataTable dt = GetCustomerListDataTable(list);
                //ExcelUtil.ExportDownload(dt, fileName);
                NpoiHelper.RenderToBrowser(dt, HttpContext, fileName);
            }
            else
            {
                string script = "<script>alert('没有可以导出的数据'); window.location.href='/';</script>";
                Response.ContentType = "text/html";
                await Response.WriteAsync(script);
            }

        }

        /// <summary>
        /// 转换数据
        /// </summary>
        /// <returns></returns>
        private System.Data.DataTable GetCustomerListDataTable(IEnumerable<CMCustomer> list)
        {
            var table = new System.Data.DataTable();
            table.Columns.Add("用户ID", typeof(string));
            table.Columns.Add("会员卡号", typeof(string));
            table.Columns.Add("手机号", typeof(string));
            table.Columns.Add("客户经理", typeof(string));
            table.Columns.Add("客户经理账号", typeof(string));
            table.Columns.Add("客户经理姓名", typeof(string));
            table.Columns.Add("分配状态", typeof(string));
            table.Columns.Add("分配时间", typeof(string));

            foreach (var model in list)
            {
                System.Data.DataRow row = table.NewRow();
                row["用户ID"] = model.UserID;
                row["会员卡号"] = model.MallCardNo;
                row["手机号"] = model.UserMobile;
                row["客户经理"] = model.CmsUserID;
                row["客户经理账号"] = model.CmsUserName;
                row["客户经理姓名"] = model.ManagerRealName;
                var status = "";
                if (model.AssignStatus == AssignStatus.Assigned) {
                    status = "已分配";
                } else if (model.AssignStatus == AssignStatus.NoAssign) {
                    status = "未分配";
                }
                row["分配状态"] = status;
                row["分配时间"] = model.AssignTime.HasValue? model.AssignTime.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"):"" ;
                table.Rows.Add(row);
            }
            return table;
        }
        #endregion

        #region 客户管理导入

        #region 导入数据
        /// <summary>
        /// 客户管理数据导入
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> ImportCustomer(long mallID)
        {
            string filePath = "";
            try
            {
                #region 获取上传文件
                var  upLoadFile = Request.Form.Files[0];
                if (upLoadFile == null)
                    return Json(new { success = false, err = "未找到要导入的文件" });
                #endregion

                #region 保存上传文件
                filePath = Server.MapPath(string.Format("Temp/{0}{1}{2}{3}", Identity.CMSUser.ID, DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), upLoadFile.FileName));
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
                var columns = new List<string> { "UserID",  "UserMobile", "CmsUserID" };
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
                var list = new List<CustomerRequestModel>();

                int n = 3;
                for (int i = 1; i < dt.Rows.Count; i++)
                {
                    var model = new CustomerRequestModel();

                    var row = dt.Rows[i];

                    #region 非空判断

                    if (string.IsNullOrEmpty(row["UserID"].ToString()) && string.IsNullOrEmpty(row["UserMobile"].ToString()))
                    {
                        sb.AppendFormat("第{0}行的UserID、UserMobile没填写\n", n);
                    }

                    #region UserID
                    if (!string.IsNullOrEmpty(row["UserID"].ToString()))
                    {
                        model.UserID = Convert.ToInt64(row["UserID"]);
                    }
                    #endregion


                    #region UserMobile
                    if (!string.IsNullOrEmpty(row["UserMobile"].ToString()))
                    {
                        model.UserMobile = Convert.ToString(row["UserMobile"]);
                    }

                    #endregion

                    
                    #region 非必填字段
                    try
                    {
                        if (!string.IsNullOrEmpty(row["CmsUserID"].ToString()))
                        {
                            model.CmsUserID = Convert.ToInt64(row["CmsUserID"]);
                        }
                    }
                    catch (Exception e)
                    {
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

                #endregion


                #region 转换数据并更新值
                CMCustomer customer = new CMCustomer();
                int a = 0;
                foreach (var item in list)
                {
                    a++;
                    GetUserForOpenResponse resUser = new GetUserForOpenResponse();
                    if (item.UserMobile != null)
                    {
                        resUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest() { MallID = mallID, Mobile = item.UserMobile });
                    }
                    else if (item.UserID.HasValue)
                    {
                        resUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest() { MallID = mallID, UID = item.UserID.Value });
                    }
                    else
                    {
                        return JsonError("请传手机号或者用户ID");
                    }

                    if (resUser.Code==1)
                    {
                        customer.UserID = resUser.Data.UID;
                        customer.MallCardNo = resUser.Data.CardNo;
                        customer.UserMobile = resUser.Data.Mobile;
                        if (item.CmsUserID.HasValue)
                        {

                            var manager = await cmManagerRepo.GetAsync(t => t.CmsUserID == item.CmsUserID && t.MallID == mallID);
                            if (manager != null)
                            {
                                customer.ManagerID = manager.ID;
                                customer.CmsUserID = manager.CmsUserID;
                                customer.CmsUserName = manager.CmsUserName;
                                customer.ManagerRealName = manager.RealName;
                                customer.AssignTime = DateTime.Now;
                                customer.AssignStatus = AssignStatus.Assigned;
                            }
                            else
                            {
                                return JsonError("第" + a + "行的CmsUserID不存在");
                            }
                        }else {
                            customer.CmsUserID = null;
                            customer.CmsUserName = "";
                            customer.ManagerRealName = "";
                            customer.AssignTime = null;
                            customer.AssignStatus = AssignStatus.NoAssign;
                        }
                        //导入的客户状态肯定是正常的
                        customer.Status = Status.Normal;
                    }
                    else
                    {
                        return JsonError("第" + a + "行的用户不存在");
                    }

                    //判断是新增还是更新
                    CMCustomer result = null;
                    if (item.UserMobile != null)
                    {
                        result = await cmCustomerRepo.GetAsync(x => x.UserMobile == item.UserMobile && x.MallID == mallID);
                    }
                    else if (item.UserID.HasValue)
                    {
                        result = await cmCustomerRepo.GetAsync(x => x.UserID == item.UserID && x.MallID == mallID);
                    }
                    if (result != null)
                    {
                        customer.ID = result.ID;
                        customer.UpdateTime = DateTime.Now;
                        customer.Updator = Identity.CMSUser.Name;
                        customer.UpdatorID = Identity.CMSUser.ID;
                        await CustomerBusiness.UpdateCMCustomerAsync(customer);

                        #region 记录 变更记录
                        if (item.CmsUserID.HasValue)
                        {
                            CMChangeRecord recordModel = new CMChangeRecord();
                            recordModel.CustomerID = customer.ID;
                            recordModel.UserID = customer.UserID;
                            recordModel.UserRealName = customer.UserRealName;
                            var res = await cmCustomerRepo.GetAsync(x => x.ID == customer.ID && x.MallID == mallID);
                            recordModel.ManagerIDBefore = res.ManagerID;
                            recordModel.CmsUserNameBefore = res.CmsUserName;
                            recordModel.ManagerRealNameBefore = res.ManagerRealName;

                            recordModel.ManagerIDAfter = customer.ManagerID;
                            recordModel.CmsUserNameAfter = customer.CmsUserName;
                            recordModel.ManagerRealNameAfter = customer.ManagerRealName;
                            recordModel.MallID = mallID;
                            recordModel.MallName = "";
                            recordModel.CreatorID = Identity.CMSUser.ID;
                            recordModel.Creator = Identity.CMSUser.Name;
                            recordModel.CreateTime = DateTime.Now;

                            recordModel.Remark = customer.Remark;
                            await cmChangeRecordRepo.InsertCMChangeRecordAsync(recordModel);
                        }
                        #endregion
                    }
                    else
                    {
                        customer.MallID = mallID;
                        customer.CreatorID = Identity.CMSUser.ID;
                        customer.Creator = Identity.CMSUser.Name;
                        customer.CreateTime = DateTime.Now;
                        await CustomerBusiness.InsertCMCustomerAsync(customer);
                    }
                }
                #endregion


                #region 删除文件
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
                #endregion
                return JsonSuccess();

            }
            catch (Exception ex)
            {
                //删除文件
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
                var sbStr = string.Format("导入转换错误【{0}】", ex.Message);
                return JsonError(sbStr);
            }
        }

        #endregion
        #endregion

    }
}
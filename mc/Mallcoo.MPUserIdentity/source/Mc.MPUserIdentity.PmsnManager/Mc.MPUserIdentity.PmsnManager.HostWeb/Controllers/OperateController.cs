using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Mc.MPUserIdentity.Business;
using Mc.MPUserIdentity.ContractModel;
using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Enum;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Filters;
using Mc.MPUserIdentity.Repository;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Controllers
{
    [TracingLog]
    public class OperateController : BaseController
    {
        #region 仓储信息
        /// <summary>
        /// 用户信息仓储
        /// </summary>
        MPUserRepo mpuserRep = new MPUserRepo();
        /// <summary>
        /// 临时商场仓储
        /// </summary>
        MallTempRepo mallTempRepo = new MallTempRepo();
        /// <summary>
        /// 库数据
        /// </summary>
        SPMallBiz spMallBiz = new SPMallBiz();
        /// <summary>
        /// 用户业务仓储
        /// </summary>
        UserBiz userBiz = new UserBiz();
        #endregion

        //批量添加商场列表
        [CheckPermission(PermissionList.MallListAdd)]
        public ActionResult List()
        {
            ViewBag.MallList = mallTempRepo.GetAllMallList();
            return View();
        }

        //商场数据展示
        [CheckPermission(PermissionList.MallListAdd)]
        public ActionResult ListView(string keywords,bool btn =false, bool del=false,string jsFunc = "", int pageIndex = 1, int pageSize = 10)
        {
            if (btn ||string.IsNullOrWhiteSpace(keywords)) {
                mallTempRepo.DelAllMallTemp();
            }

            var mallList = new List<Mall.GeneralEntity.Mall>();
            var userInfo = mpuserRep.GetUserByName(keywords);
            if (userInfo != null && userInfo.IdentityType == CMSUserType.OperatingUser && userInfo.MallIDList.Count > 0)
            {
                //userInfo.MallName里面无值，从新取值
                mallList = spMallBiz.GetMallListByIDList(userInfo.MallIDList);
                //查询原数据是否已保存到临时表
                var tupleMallIDList = mallTempRepo.GetListByIds(userInfo.MallIDList);
                if (tupleMallIDList.Count<1 && !del) {
                    foreach (var item in mallList)
                    {
                        MallTemp entity = new MallTemp();
                        entity.MallID = item.ID;
                        entity.MallName = item.Name;
                        mallTempRepo.MallTempAdd(entity);
                    }
                }
                HangMoment();
                var result = mallTempRepo.GetList(pageIndex);
                var page = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)result.Item2, jsFunc + "({0})");

                ViewBag.list = result.Item1;
                ViewBag.pager = page;
            }

            return View();
        }

        #region 校验用户是否存在
        /// <summary>
        /// 校验用户是否存在
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MallListAdd)]
        public JsonResult CheckUserByName(string name)
        {
            var success = true;
            var msg = "";
            if (!string.IsNullOrWhiteSpace(name)) {
                var userInfo = mpuserRep.GetUserByName(name);
                if (userInfo == null) {
                    mallTempRepo.DelAllMallTemp();
                    success = false;
                    msg = "不存在此用户，请重新输入!";
                } else if (userInfo.IdentityType != CMSUserType.OperatingUser) {
                    mallTempRepo.DelAllMallTemp();
                    success = false;
                    msg = "该用户不是运营用户，请重新输入!";
                }
            }
            return Json(new { success = success, msg = msg });
        }
        #endregion

        #region 单个删除
        /// <summary>
        /// 校验用户是否存在
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MallListAdd)]
        public JsonResult DeleteMall(string id)
        {
            var success = true;
            var msg = "";
            var result=mallTempRepo.DelMallTemp(id);
            if (!result) {
                success = false; msg = "删除失败";
            }
            return Json(new { success = success, msg = msg });
        }
        #endregion

        #region 点击新增
        /// <summary>
        /// 点击新增
        /// </summary>
        /// <param name="malls"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MallListAdd)]
        public JsonResult AddMalls(string malls)
        {
            var success = true;
            var msg = string.Empty;

            var idList = malls.Split(',').Select<string, long>(t => Convert.ToInt64(t)).ToList();
            var mallList = spMallBiz.GetMallListByIDList(idList);
            var sb = new StringBuilder();
            var tupleMallIDList = mallTempRepo.GetListByIds(idList);
            if (tupleMallIDList.Count>0) {
                sb.AppendFormat("MallID[{0}]已新增，请勿重复添加\n", string.Join(",", tupleMallIDList));
                return Json(new { success = false, msg = sb.ToString() });
            }
            var result = true;
            foreach (var item in mallList)
            {
                MallTemp entity = new MallTemp();
                entity.MallID = item.ID;
                entity.MallName = item.Name;
                var resultAdd=mallTempRepo.MallTempAdd(entity);
                if (!resultAdd) {
                    result = false;
                }
            }
           
            if (!result)
            {
                success = false; msg = "新增失败";
            }

            return Json(new { success = success, msg = msg });
        }
        #endregion

        #region 保存
        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MallListAdd)]
        public JsonResult SaveMalls(string name)
        {
            var success = true;
            var msg = "保存成功";

            var userInfo = mpuserRep.GetUserByName(name);
            var mallList = mallTempRepo.GetListByIds();
            var result = userBiz.ModifyMallAndGroup(userInfo.ID, currentUser.ID, currentUser.Name, mallList);
            if (!result)
            {
                success = false; msg = "保存失败";
            }
            //保存成功之后清临时表数据
            mallTempRepo.DelAllMallTemp();

            return Json(new { success = success, msg = msg });
        }
        #endregion

        #region 导入数据
        /// <summary>
        /// 商场数据导入
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallListAdd)]
        public ActionResult ImportMallTemp()
        {
            string filePath = "";
            try
            {
                #region 获取上传文件
                HttpPostedFileBase upLoadFile = Request.Files[0];
                if (upLoadFile == null)
                    return Json(new { success = false, err = "未找到要导出的文件" });
                #endregion

                #region 保存上传文件
                filePath = Server.MapPath(string.Format("~/Temp/{0}{1}{2}{3}", Identity.CMSUser.ID, DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), upLoadFile.FileName));
                upLoadFile.SaveAs(filePath);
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
                    return Json(new { success = false, mess = "表格数据格式有误，无法读取到相关的数据,请查看表的格式或者修改下面的表名再上传" });
                }
                var columns = new List<string> { "MallID", "MallName"};
                for (var i = 0; i < columns.Count; i++)
                {
                    if (!columns.Contains(dt.Columns[i].ColumnName))
                    {
                        return Json(new { success = false, mess = "列" + dt.Columns[i].ColumnName.Replace("#", ".") + "不存在，请下载最新模板\n" });
                    }
                }
                #endregion

                #region 循环取数据非空判断
                var sb = new StringBuilder();
                var list = new List<OperateModel>();

                int n = 3;
                for (int i = 1; i < dt.Rows.Count; i++)
                {
                    var model = new OperateModel();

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
                    return Json(new { success = false, mess = sb.ToString() });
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
                        if (mallIdList != null && mallIdList.Count > 0)
                        {
                            sb.AppendFormat("存在重复的MallID[{0}]\n", string.Join(",", mallIdList));
                            return Json(new { success = false, mess = sb.ToString() });
                        }
                        #endregion
                    }
                    #endregion
                }
                #endregion

                #endregion

                var importMallIdList = list.Select(o => o.MallID).ToList();

                #region 判断商场是否存在
                 var mallList =  spMallBiz.GetMallListByIDList(idList: importMallIdList);
                if (mallList == null || mallList.Count < 1)
                {
                    sb.Append("导入的商场ID不存在,请导入有效的商场数据");
                    return Json(new { success = false, mess = sb.ToString() });
                }
                if (mallList.Count != importMallIdList.Count)
                {
                    #region 导入的商场存在错误的MallID
                    var selMallIDList = mallList.Select(o => o.ID).ToList();
                    //取差集
                    var chajiList = importMallIdList.Except(selMallIDList).ToList();
                    if (chajiList.Count > 0)
                    {
                        sb.AppendFormat("MallID[{0}]在库中不存在,请导入有效的商场数据\n", string.Join(",", chajiList));
                        return Json(new { success = false, mess = sb.ToString() });
                    }
                    #endregion
                }
                #endregion

                #region 判断商场数据是否已经导入,如果已经导入则不让再次导入
                var tupleMallIDList = mallTempRepo.GetListByIds(importMallIdList);
                if (tupleMallIDList != null && tupleMallIDList.Count > 0)
                {
                    sb.AppendFormat("MallID[{0}]在库中已存在,去掉之后再导入\n", string.Join(",", tupleMallIDList));
                    return Json(new { success = false, mess = sb.ToString() });
                }
                #endregion


                #region 得到list数据并转换为数据库数据
                var operateList = ExchagneData(operateModelList: list);
                #endregion

                #region 新增数据
                var isSuccess = mallTempRepo.MallTempListAdd(operateList);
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
                    return Json(new { success = true });
                }
                else
                {
                    sb.Append("mallID已存在,找到并剔除之后再导入");
                    return Json(new { success = false, mess = sb.ToString() });
                }
                #endregion
            }
            catch (Exception ex)
            {
                //删除文件
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
                var sbStr = string.Format("导入转换错误【{0}】", ex.Message);
                return Json(new { success = false,mess = sbStr });
            }
        }

        #endregion

        #region 转换数据
        /// <summary>
        /// 导入数据转换为需要的数据
        /// </summary>
        /// <param name="operateModelList">导入的数据</param>
        [CheckPermission(PermissionList.MallListAdd)]
        private List<MallTemp> ExchagneData(List<OperateModel> operateModelList)
        {
            var list = new List<MallTemp>();
            var modifyList = new List<MallTemp>();
            var sbStr = string.Empty;
            MallTemp mallTemp;
            foreach (var item in operateModelList)
            {
                mallTemp = new MallTemp();
                mallTemp.MallID = item.MallID;
                mallTemp.MallName = item.MallName;
                list.Add(mallTemp);

            }

            return new List<MallTemp>(list);
        }

        #endregion
    }


}
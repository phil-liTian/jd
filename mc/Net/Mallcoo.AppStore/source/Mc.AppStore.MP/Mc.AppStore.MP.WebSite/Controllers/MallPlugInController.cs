using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Mc.AppStore.Code;
using Mc.AppStore.Entity;
using Mc.AppStore.MP.Business;
using Mc.AppStore.MP.WebSite.Filters;
using Mc.AppStore.MP.WebSite.Util;
using Mc.Mall.MP.Business;
using Mc.AppStore.Enum;
using Mc.Mall.Code;
using System.Text.RegularExpressions;
using System.Data;
using Newtonsoft.Json;
using Mc.AppStore.MP.WebSite.Util.Model;
using Mc.AppStore.MP.Repository;

namespace Mc.AppStore.MP.WebSite.Controllers
{
    public class MallPlugInController : BaseController
    {
        private static PlugInRepository plugInRepo = MongoDB.Repository.RepositoryContainer.Resolve<PlugInRepository>();

        #region 商场已选择应用列表
        /// <summary>
        /// 商场插件列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallPlugInList)]
        public async Task<ViewResult> MallPlugInList(long? mallID, long? pId)
        {
            // 异步刷新
            new Task(async () =>
            {
                await MallPlugInBusiness.UpdateExpiredPlugInBaseInfo();
            }).Start();

            ViewBag.MallID = mallID.HasValue ? mallID.Value : 0;
            ViewBag.PID = pId;
            ViewBag.MallList = MallBusiness.GetSPMallList(0);

            ViewBag.PlugIn = new Plugin();
            if (pId.HasValue && pId.Value > 0)
            {
                ViewBag.PlugIn = await PlugInBusiness.GetModelByID(pId.Value);
                ViewBag.pId = pId.Value;
            }
            var config = await BasicConfigBusiness.GetFirst();
            if (config.PluginTypeList != null)
            {
                var d = config.PluginTypeList.Where(x => x.ParentID == null || x.ParentID == "");

                ViewBag.PluginTypeList = d.ToList(); ;
            }
            else
            {
                ViewBag.PluginTypeList = new List<PluginType>();
            }
            ViewBag.PluginList = await plugInRepo.GetListAsync();

            return View();
        }

        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="name"></param>
        /// <param name="status"></param>
        /// <param name="isFree"></param>
        /// <param name="sortBy"></param>
        /// <param name="sortDir"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [ValidateInput(false)]
        public async Task<PartialViewResult> MallPlugInListView(long? mallID, long? pID, string name, MallPlugInStatus? status, DateTime? beginEndTime, DateTime? endEndTime, bool? isFree, bool? isExpired, string pluginTypeID, string sortBy, string sortDir, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {

            // 修改成查询商场插件基础信息
            var listResult = await MallPlugInBusiness.GetList(mallID, pID, name, status, isFree, isExpired, beginEndTime, endEndTime, pluginTypeID, sortBy, sortDir, pageIndex, pageSize);

            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listResult.Item1, jsFunc + "({0})");

            return PartialView(listResult.Item2);
        }

        public async Task MallPluginExport(long? mallID, long? pID, string name, MallPlugInStatus? status, DateTime? beginEndTime, DateTime? endEndTime, bool? isFree, bool? isExpired, string pluginTypeID)
        {
            var listResult = await MallPlugInBusiness.GetList(mallID, pID, name, status, isFree, isExpired, beginEndTime, endEndTime, pluginTypeID);
            if (listResult != null && listResult.Count() > 0)
            {
                var title = "应用使用列表";

                //    //导出Excel文件
                string fileName = string.Format("{0}({1})", title, DateTime.Now.ToString("yyyyMMddHHmmss"));
                DataTable dt = GetMallPluginDataTable(listResult);
                ExportUtil.Export(fileName, dt);
            }
            else
            {
                Response.Write("<script>alert('没有可以导出的数据')</script>");
                Response.End();
            }
        }

        private DataTable GetMallPluginDataTable(List<MallPlugin> list)
        {
            var table = new DataTable();
            table.Columns.Add("第三方开发者", typeof(string));
            table.Columns.Add("应用id", typeof(string));
            table.Columns.Add("应用名称", typeof(string));
            table.Columns.Add("应用分类", typeof(string));
            table.Columns.Add("应用编号", typeof(string));
            table.Columns.Add("商场id", typeof(string));
            table.Columns.Add("商场名称", typeof(string));
            table.Columns.Add("试用", typeof(string));
            table.Columns.Add("状态", typeof(string));
            table.Columns.Add("开始日期", typeof(string));
            table.Columns.Add("结束日期", typeof(string));
            table.Columns.Add("开通者", typeof(string));
            foreach (var model in list)
            {
                DataRow row = table.NewRow();
                row["第三方开发者"] = model.DeveloperName;
                row["应用id"] = model.PID;
                row["应用名称"] = model.PName;
                row["应用分类"] = model.PPlugInTypeName;
                row["应用编号"] = model.PSerialNo;
                row["商场id"] = model.MallID;
                row["商场名称"] = model.MallName;
                row["试用"] = model.IsFree ? "是" : "否";
                row["状态"] = model.Status.GetDesc();

                row["开始日期"] = model.StartTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["结束日期"] = model.EndTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["开通者"] = model.Creator;
                table.Rows.Add(row);
            }

            return table;
        }
        #endregion

        #region 商场插件添加管理
        /// <summary>
        /// 插件订购
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> BuyPlugin()
        {
            var mallList = MallBusiness.GetSPMallList(0);
            ViewBag.MallList = mallList;
            var pluginList = await PlugInBusiness.GetList();
            //// 该商场已订购插件
            //var buyedList = await MallPlugInBusiness.GetMallPlugInListByMallID(mallList.FirstOrDefault().ID);
            //if (buyedList != null && buyedList.Count > 0)
            //{
            //    pluginList = pluginList.Where(e=> !buyedList.Select(f => f.PID).Contains(e.ID)).ToList();
            //}
            ViewBag.PluginList = pluginList;
            return View();
        }

        public async Task<JsonResult> LoadPlugIn()
        {
            var pluginList = await PlugInBusiness.GetList();
            // 该商场已订购插件
            //var buyedList = await MallPlugInBusiness.GetMallPlugInListByMallID(mallID);
            //if (buyedList != null && buyedList.Count > 0)
            //{
            //    pluginList = pluginList.Where(e => !buyedList.Select(f => f.PID).Contains(e.ID)).ToList();
            //}
            return JsonResult(new { c = pluginList.Count, d = pluginList });
        }


        /// <summary>
        /// 商场插件添加管理
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallPlugInManage)]
        public ViewResult MallPlugInManage(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }

        /// <summary>
        /// 所有插件列表
        /// </summary>
        /// <param name="name"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<PartialViewResult> MallPlugInManageView(string name, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var resut = await PlugInBusiness.GetPluginList("", name, PlugInStatus.Normal, "", "", "", pageIndex, pageSize);

            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)resut.Item1, jsFunc + "({0})");
            return PartialView(resut.Item2);
        }
        #endregion

        #region 商场插件关联操作
        /// <summary>
        /// 商场插件删除
        /// </summary>
        /// <param name="id"></param>
        /// <param name="remark"></param>
        /// <returns></returns>
        [ValidateInput(false)]
        public async Task<JsonResult> RemoveMallPlugIn(long id, MallPlugInStatus status, string remark)
        {
            if (status == MallPlugInStatus.Normal)
            {
                status = MallPlugInStatus.Freezed;
            }
            else if (status == MallPlugInStatus.Freezed)
            {
                status = MallPlugInStatus.Normal;
            }
            else if (status == MallPlugInStatus.NotStarted)
            {
                status = MallPlugInStatus.Delete;
            }
            var updateResult = await MallPlugInBusiness.UpdateStatus(id, status, remark);
            return Json(new { success = true });
        }

        /// <summary>
        /// 商场插件新增或编辑Partial视图
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<PartialViewResult> MallPlugInEdit(long pid, long id)
        {
            var plugIn = await PlugInBusiness.GetModelByID(pid);
            if (plugIn == null)
            {
                CommonBLL.GotoError(2, "选择的应用不存在！");
            }

            // 计算插件开始时间()
            var lastOne = await PluginOrderBusiness.GetLastPlugIn(pid, id);
            if (lastOne == null)
            {
                // 是否过期
                CommonBLL.GotoError(2, "应用订单信息有误！");
            }
            // 判断是否连续续订
            //lastOne.StartTime = DateTime.Now;
            lastOne.StartTime = lastOne.EndTime.AddSeconds(1);
            ViewBag.IsExpired = true;
            if (lastOne.EndTime >= DateTime.Now)
            {
                lastOne.IsContinue = true;
            }
            lastOne.EndTime = lastOne.StartTime;
            return PartialView(lastOne);
        }

        /// <summary>
        /// 第三方应用24好玩跳转
        /// </summary>
        /// <returns></returns>
        public RedirectResult ThirdJumpPage24()
        {
            bool hasPermission = CheckLoginUtil.IsHasPermission(PermissionList.ThirdPage24);
            if (!hasPermission)
            {
                return Redirect(WebConfig.SiteDomain_NoAuth);
            }
            else
            {
                return Redirect(WebConfig.SiteDomain_ThirdPage24);
            }
        }
        /// <summary>
        /// 批量订购
        /// </summary>
        /// <param name="model"></param>
        /// <param name="risFree"></param>
        /// <returns></returns>
        public async Task<JsonResult> AddMallPlugIn(PluginModel model, List<long> mallIDList, List<long> pIDList)
        {
            if (mallIDList.Count <= 0 || pIDList.Count <= 0)
            {
                return Json(new { success = false, message = "请选择至少一个商场和应用" });
            }
            if (model.IsSys)
            {
                model.IsFree = false;
                model.EndTime = model.EndTime.AddYears(100);
            }
            var mes = "";
            int num = 0;
            foreach (var mallID in mallIDList)
            {
                // 校验商场
                var mall = MallBusiness.GetMall(mallID);
                if (mall == null)
                {
                    //return Json(new { success = false, message = "选择的商场不存在!" });
                }
                foreach (var pid in pIDList)
                {
                    var res = await DoSaveMallPlugIn(new PluginOrder
                    {
                        MallID = mallID,
                        MallName = mall.Name,
                        PID = pid,
                        StartTime = model.StartTime,
                        IsFree = model.IsFree,
                        IsSys = model.IsSys,
                        IsReNew = false,
                        ContractNo = model.ContractNo,
                        Remark = model.Remark,
                        EndTime = model.EndTime
                    }
                    );
                    //var result = JsonConvert.DeserializeObject<ResultModel>(res.Data.ToString());

                    var result = JsonConvert.DeserializeObject<ResultModel>(JsonConvert.SerializeObject(res.Data));

                    if (!result.success)
                    {
                        mes += result.message;
                        num += 1;
                    }


                }
            }
            if (mes != "" || num > 0)
            {
                if (num == mallIDList.Count * pIDList.Count)
                {
                    return Json(new { success = false, message = "添加失败" + mes });
                }
                else
                {
                    return Json(new { success = false, message = "添加部分失败" + mes });
                }
            }
            return Json(new { success = true, message = "添加完成，请通知相关人员配置应用" });

        }

        /// <summary>
        /// 商场插件新增或编辑
        /// </summary>
        /// <param name="model"></param>
        /// <param name="isReNew">是否是续订</param>
        /// <returns></returns>
        [ValidateInput(false)]
        public async Task<JsonResult> DoSaveMallPlugIn(PluginOrder model, bool risFree = false)
        {
            try
            {
                #region 基础校验
                if (!CheckMallPermission(model.MallID))
                {
                    return Json(new { success = false, message = "你无权该操作！" });
                }
                // 校验商场
                var mall = MallBusiness.GetMall(model.MallID);
                if (mall == null)
                {
                    return Json(new { success = false, message = "选择的商场不存在!" });
                }

                var plugIn = await PlugInBusiness.GetModelByID(model.PID);
                if (plugIn == null)
                {
                    return Json(new { success = false, message = "选择的应用不存在!" });
                }
                if (plugIn.Status != PlugInStatus.Normal)
                {
                    return Json(new { success = false, message = "选择的应用已禁用或已删除、已下架!" });
                }
                //if(plugIn.FreeDays <= 0)
                //{
                //    model.IsFree = false;
                //}
                // 刷数据
                if (risFree)
                {
                    model.IsFree = true;
                }
                #endregion
                if (model.StartTime > model.EndTime)
                {
                    return Json(new { success = false, message = "开始日期应小于结束日期!" });
                }

                //续订价格
                model.Price = plugIn.RenewalPrice;

                #region 该应用已续订，请勿重复续订
                var orderList = await PluginOrderBusiness.GetMallPlugInListByMallID(model.MallID, model.MallPluginID);
                //if (orderList.Where(e => e.Status != OrderStatus.Cancel && DateTime.Now < e.EndTime).Count() > 0)
                //{
                //    return Json(new { success = false, message = "该应用已续订，请勿重复续订!" });
                //}
                #endregion
                if (orderList.Where(e => !e.IsFree).Count() == 0)
                {
                    model.Price = plugIn.Price;//首年价格
                }

                model.EndTime = model.EndTime.AddDays(1).AddSeconds(-1);

                // 判断商场是否已添加此插件
                var mallPlugInBaseInfo = await MallPlugInBusiness.GetPlugInBaseInfo(model.MallID, model.PID);
                if (!model.IsReNew)//新增
                {
                    model.Price = plugIn.Price;

                    var isExist = await PluginOrderBusiness.IsExistPluginOrder(model.MallID, model.PID);
                    if (mallPlugInBaseInfo != null || isExist)
                    {
                        return Json(new { success = false, message = "mallID:" + model.MallID + "添加【" + mallPlugInBaseInfo.PName + "】失败，商场已添加此应用，请勿重复添加!" });
                    }
                }
                if (model.IsFree)
                {
                    model.Price = 0;
                }

                model.MallName = mall.Name;

                // 插件名称
                model.PName = plugIn.Name;
                // 插件编号
                model.PSerialNo = plugIn.SerialNo;

                model.PPlugInTypeID = plugIn.PluginTypeID;

                model.PPlugInTypeName = plugIn.PluginTypeName;

                model.Status = OrderStatus.NoPayed;

                #region 生成商场插件基础信息
                if (mallPlugInBaseInfo != null)
                {
                    mallPlugInBaseInfo.PUrl = plugIn.Url.Replace("{mallid}", model.MallID.ToString());
                    mallPlugInBaseInfo.DeveloperID = plugIn.PluginDeveloper.ID;
                    mallPlugInBaseInfo.DeveloperName = plugIn.PluginDeveloper.Name;
                    mallPlugInBaseInfo.Updator = Identity.CMSUser.Name;
                    mallPlugInBaseInfo.UpdatorID = Identity.CMSUser.ID;
                    mallPlugInBaseInfo.UpdateTime = DateTime.Now;
                    mallPlugInBaseInfo.IsFree = false;
                    if (!model.IsContinue)
                    {
                        mallPlugInBaseInfo.StartTime = model.StartTime;
                    }
                    mallPlugInBaseInfo.EndTime = model.EndTime;
                    mallPlugInBaseInfo.PPlugInTypeID = plugIn.PluginTypeID;
                    mallPlugInBaseInfo.PPlugInTypeName = plugIn.PluginTypeName;
                    mallPlugInBaseInfo.PSerialNo = plugIn.SerialNo;
                    mallPlugInBaseInfo.PName = plugIn.Name;
                    mallPlugInBaseInfo.PPhoto = plugIn.Photo;
                    mallPlugInBaseInfo.Rank = plugIn.Rank;
                    mallPlugInBaseInfo.PIntroduction = plugIn.Introduction;
                    mallPlugInBaseInfo.ManualTitle = plugIn.ManualTitle;
                    mallPlugInBaseInfo.ManualVersionTime = plugIn.ManualVersionTime;
                    mallPlugInBaseInfo.ManualContent = plugIn.ManualContent;
                }
                else
                {
                    mallPlugInBaseInfo = new MallPlugin
                    {
                        Creator = Identity.CMSUser.Name,
                        CreatorID = Identity.CMSUser.ID,
                        CreateTime = DateTime.Now,
                        DeveloperName = plugIn.PluginDeveloper.Name,
                        IsFree = model.IsFree,
                        IsSys = model.IsSys,
                        MallID = model.MallID,
                        MallName = model.MallName,
                        Status = MallPlugInStatus.Normal,
                        PID = model.PID,
                        PName = plugIn.Name,
                        PPhoto = plugIn.Photo,
                        PUrl = plugIn.Url.Replace("{mallid}", model.MallID.ToString()),
                        Rank = plugIn.Rank,
                        Remark = model.Remark,
                        PIntroduction = plugIn.Introduction,
                        StartTime = model.StartTime,
                        EndTime = model.EndTime,
                        DeveloperID = plugIn.PluginDeveloper.ID,
                        Updator = Identity.CMSUser.Name,
                        UpdatorID = Identity.CMSUser.ID,
                        UpdateTime = DateTime.Now,
                        PPlugInTypeID = plugIn.PluginTypeID,
                        PPlugInTypeName = plugIn.PluginTypeName,
                        PSerialNo = plugIn.SerialNo
                    };
                }
                // 获取当前插件的状态
                if (DateTime.Now <= mallPlugInBaseInfo.StartTime)
                {
                    mallPlugInBaseInfo.Status = MallPlugInStatus.NotStarted;
                }
                else if (DateTime.Now >= mallPlugInBaseInfo.EndTime)
                {
                    mallPlugInBaseInfo.Status = MallPlugInStatus.Expired;
                }
                else
                {
                    mallPlugInBaseInfo.Status = MallPlugInStatus.Normal;
                }

                if (mallPlugInBaseInfo.ID > 0)// 编辑
                {
                    if (!await MallPlugInBusiness.UpdateModel(mallPlugInBaseInfo))
                    {
                        return Json(new { success = false, message = "操作失败,应用基础信息修改失败" });
                    }
                }
                else
                {
                    await MallPlugInBusiness.AddModel(mallPlugInBaseInfo);
                }
                #endregion


                if (model.ID > 0) // 续订
                {
                    model.ID = 0;
                    model.IsFree = false;
                }
                // 生成订单编号
                model.OrderNo = await AutoIncrementedBusiness.GetOrderNo(model.MallID);

                model.MallPluginID = mallPlugInBaseInfo.ID;
                model.Status = OrderStatus.NoPayed;
                model.Creator = Identity.CMSUser.Name;
                model.CreatorID = Identity.CMSUser.ID;
                model.CreateTime = DateTime.Now;
                model.UpdatorID = Identity.CMSUser.ID;
                model.Updator = Identity.CMSUser.Name;
                model.UpdateTime = DateTime.Now;
                await PluginOrderBusiness.AddMallPluginOrder(model);
                return Json(new { success = true, message = "添加完成，请通知相关人员配置应用" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.ToString() });
            }
        }
        #endregion

        #region 商场--我的插件
        /// <summary>
        /// 商场--我的插件
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.MyMallPlugIn)]
        public ViewResult MyMallPlugIn(long mallID)
        {
            //var pluginList = await MallPlugInBusiness.GetMallPlugInListByMallID(mallID);
            return View();
        }

        /// <summary>
        /// 获取商场我的应用
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="status"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.MyMallPlugIn)]
        public async Task<JsonResult> GetMyMallPluginList(long mallID, Code.MallPlugInStatus? status, int pageIndex = 1, int pageSize = 10, string name = "")
        {
            var result = await MallPlugInBusiness.GetMallPluginList(mallID, status, pageIndex, pageSize, name);

            return Json(new { result = result.Item2, count = result.Item1, Code = 1, Message = "" });

        }
        #endregion


        /// <summary>
        /// 商场插件详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallPlugInDetailEdit)]
        public async Task<ViewResult> MallPluginDetail(long oid)
        {
            // 查询订购订单
            var order = await PluginOrderBusiness.GetModel(oid);
            // 合同编号的最后更新信息
            ViewBag.ContractNoOpLog = await AppStoreOpLogBusiness.GetLastOne(AppStoreOperatorModule.PluginOrder, oid, "ContractNo");

            return View(order);
        }


        /// <summary>
        /// 插件状态变更
        /// </summary>
        /// <param name="mpid"></param>
        /// <param name="status"></param>
        /// <param name="remark"></param>
        /// <returns></returns>
        public async Task<JsonResult> UpdateMallPluginStatus(long mpid, MallPlugInStatus status, string remark = "")
        {
            // 查询对应的商场插件
            var mallPlugin = await MallPlugInBusiness.GetModel(mpid);
            if (mallPlugin == null)
            {
                return JsonResult(new { success = false, message = "商场未购置该应用！" });
            }
            // 修改商场插件状态
            var updateFlag = await MallPlugInBusiness.UpdateStatus(mpid, status, remark);

            #region 添加修改日志
            var apLogs = new List<AppStoreOpLog>();
            apLogs.Add(new AppStoreOpLog
            {
                Field = nameof(mallPlugin.Status),
                FieldName = AppStoreOperatorField.MallPlugInStatus.GetDesc(),
                NewValue = status.GetDesc(),
                OldValue = mallPlugin.Status.GetDesc(),
                OperateTime = DateTime.Now,
                Operator = Identity.CMSUser.Name,
                OperatorID = Identity.CMSUser.ID,
                RefID = mpid,
                Module = AppStoreOperatorModule.MallPlugin
            });
            if (remark != mallPlugin.Remark)
            {
                apLogs.Add(new AppStoreOpLog
                {
                    Field = nameof(mallPlugin.Remark),
                    FieldName = AppStoreOperatorField.Remark.GetDesc(),
                    NewValue = remark,
                    OldValue = mallPlugin.Remark,
                    OperateTime = DateTime.Now,
                    Operator = Identity.CMSUser.Name,
                    OperatorID = Identity.CMSUser.ID,
                    RefID = mpid,
                    Module = AppStoreOperatorModule.MallPlugin
                });
            }

            await AppStoreOpLogBusiness.AddBatchAsync(apLogs);
            #endregion

            return JsonResult(new { success = updateFlag, message = "应用状态修改失败！" });
        }

        /// <summary>
        /// 订单金额修改
        /// </summary>
        /// <param name="oid"></param>
        /// <param name="amount"></param>
        /// <param name="remark"></param>
        /// <returns></returns>
        public async Task<JsonResult> UpdateOrderAmount(long oid, double amount, string remark = "")
        {
            // 查询对应的订单
            var pluginOrder = await PluginOrderBusiness.GetModel(oid);
            if (pluginOrder == null)
            {
                return JsonResult(new { success = false, message = "操作的订单不存在！" });
            }
            // 修改商场插件状态
            var updateFlag = await PluginOrderBusiness.UpdateAmount(oid, amount, remark);

            #region 添加修改日志
            var apLogs = new List<AppStoreOpLog>();
            apLogs.Add(new AppStoreOpLog
            {
                Field = nameof(pluginOrder.Price),
                FieldName = AppStoreOperatorField.ServicePrice.GetDesc(),
                NewValue = amount.ToString("F2"),
                OldValue = pluginOrder.Price.ToString("F2"),
                OperateTime = DateTime.Now,
                Operator = Identity.CMSUser.Name,
                OperatorID = Identity.CMSUser.ID,
                RefID = oid,
                Module = AppStoreOperatorModule.PluginOrder
            });
            if (remark != pluginOrder.Remark)
            {
                apLogs.Add(new AppStoreOpLog
                {
                    Field = nameof(pluginOrder.PriceRemark),
                    FieldName = AppStoreOperatorField.ServicePriceRemark.GetDesc(),
                    NewValue = remark,
                    OldValue = pluginOrder.PriceRemark,
                    OperateTime = DateTime.Now,
                    Operator = Identity.CMSUser.Name,
                    OperatorID = Identity.CMSUser.ID,
                    RefID = oid,
                    Module = AppStoreOperatorModule.PluginOrder
                });
            }

            await AppStoreOpLogBusiness.AddBatchAsync(apLogs);
            #endregion

            return JsonResult(new { success = updateFlag, message = "服务金额修改失败！" });
        }

        /// <summary>
        /// 订单状态修改
        /// </summary>
        /// <param name="oid"></param>
        /// <param name="status"></param>
        /// <param name="remark"></param>
        /// <returns></returns>
        public async Task<JsonResult> UpdateOrderStatus(long oid, OrderStatus status, string remark = "")
        {
            // 查询对应的订单
            var pluginOrder = await PluginOrderBusiness.GetModel(oid);
            if (pluginOrder == null)
            {
                return JsonResult(new { success = false, message = "操作的订单不存在！" });
            }
            // 修改插件订单状态
            await PluginOrderBusiness.UpdateStatus(oid, status, remark);

            #region 添加修改日志
            var apLogs = new List<AppStoreOpLog>();
            apLogs.Add(new AppStoreOpLog
            {
                Field = nameof(pluginOrder.Status),
                FieldName = AppStoreOperatorField.OrderStatus.GetDesc(),
                NewValue = status.GetDesc(),
                OldValue = pluginOrder.Status.GetDesc(),
                OperateTime = DateTime.Now,
                Operator = Identity.CMSUser.Name,
                OperatorID = Identity.CMSUser.ID,
                RefID = oid,
                Module = AppStoreOperatorModule.PluginOrder
            });
            if (remark != pluginOrder.OrderStatusRemark)
            {
                apLogs.Add(new AppStoreOpLog
                {
                    Field = nameof(pluginOrder.OrderStatusRemark),
                    FieldName = AppStoreOperatorField.OrderStatusRemark.GetDesc(),
                    NewValue = remark,
                    OldValue = pluginOrder.OrderStatusRemark,
                    OperateTime = DateTime.Now,
                    Operator = Identity.CMSUser.Name,
                    OperatorID = Identity.CMSUser.ID,
                    RefID = oid,
                    Module = AppStoreOperatorModule.PluginOrder
                });
            }

            await AppStoreOpLogBusiness.AddBatchAsync(apLogs);
            #endregion
            // 更新商场插件的服务周期
            if (status == OrderStatus.Cancel)
            {
                var mallPlugin = await MallPlugInBusiness.GetPlugInBaseInfo(pluginOrder.MallID, pluginOrder.PID);

                var mallPlugOrderLists = await PluginOrderBusiness.GetListByMallPluginID(pluginOrder.MallID, mallPlugin.ID);
                if (mallPlugOrderLists.Count == 0)
                {
                    mallPlugin.Status = MallPlugInStatus.Canceled;
                }
                else
                {
                    var lastOne = mallPlugOrderLists.FirstOrDefault();
                    // 修改插件的时间()
                    mallPlugin.StartTime = lastOne.StartTime;
                    mallPlugin.EndTime = lastOne.EndTime;
                    mallPlugin.IsFree = lastOne.IsFree;
                    if (mallPlugin.StartTime > DateTime.Now)
                    {
                        mallPlugin.Status = MallPlugInStatus.NotStarted;
                    }
                    else if (DateTime.Now > mallPlugin.EndTime)
                    {
                        mallPlugin.Status = MallPlugInStatus.Expired;
                    }
                    else
                    {
                        mallPlugin.Status = MallPlugInStatus.Normal;
                    }
                }

                await MallPlugInBusiness.UpdateModel(mallPlugin);
            }

            return JsonResult(new { success = true, message = "订单状态修改失败！" });
        }


        /// <summary>
        /// 结算状态变更
        /// </summary>
        /// <param name="oid"></param>
        /// <returns></returns>
        public async Task<JsonResult> UpdateSettleStatus(long oid)
        {
            // 查询对应的订单
            var pluginOrder = await PluginOrderBusiness.GetModel(oid);
            if (pluginOrder == null)
            {
                return JsonResult(new { success = false, message = "操作的订单不存在！" });
            }
            // 修改插件订单状态
            var updateFlag = await PluginOrderBusiness.UpdateSettleStatus(oid);

            #region 添加修改日志
            var apLogs = new List<AppStoreOpLog>();
            apLogs.Add(new AppStoreOpLog
            {
                Field = nameof(pluginOrder.SettlementStatus),
                FieldName = AppStoreOperatorField.SettlementStatus.GetDesc(),
                NewValue = SettlementStatus.Settled.GetDesc(),
                OldValue = pluginOrder.SettlementStatus.GetDesc(),
                OperateTime = DateTime.Now,
                Operator = Identity.CMSUser.Name,
                OperatorID = Identity.CMSUser.ID,
                RefID = oid,
                Module = AppStoreOperatorModule.PluginOrder
            });
            await AppStoreOpLogBusiness.AddBatchAsync(apLogs);
            #endregion

            return JsonResult(new { success = updateFlag, message = "计算状态修改失败！" });
        }

        /// <summary>
        /// 添加流水
        /// </summary>
        /// <param name="oid"></param>
        /// <param name="opType">1:付款流水，2:结算流水</param>
        /// <param name="serialNo"></param>
        /// <param name="amount"></param>
        /// <param name="remark"></param>
        /// <returns></returns>
        public async Task<JsonResult> AddSettleStruct(long oid, int opType, string serialNo, double amount, string remark)
        {
            // 查询对应的订单
            var pluginOrder = await PluginOrderBusiness.GetModel(oid);
            if (pluginOrder == null)
            {
                return JsonResult(new { success = false, message = "操作的订单不存在！" });
            }
            // 判断流水号重复(暂无)
            var settleStruct = new SettlementStruct
            {
                ID = Guid.NewGuid().ToString().Replace("-", ""),
                Amount = amount,
                Remark = remark,
                SerialNo = serialNo,
                CreateTime = DateTime.Now,
                Creator = Identity.CMSUser.Creator,
                CreatorID = Identity.CMSUser.CreatorID,
            };
            #region 封装数据
            if (opType == 1)
            {
                var paymentList = pluginOrder.PaymentList;
                if (paymentList == null)
                {
                    paymentList = new List<SettlementStruct> { settleStruct };
                }
                else
                {
                    paymentList.Add(settleStruct);
                }
                pluginOrder.PaymentList = paymentList;
            }
            else
            {
                var settlementList = pluginOrder.SettlementList;
                if (settlementList == null)
                {
                    settlementList = new List<SettlementStruct> { settleStruct };
                }
                else
                {
                    settlementList.Add(settleStruct);
                }
                pluginOrder.SettlementList = settlementList;
            }
            #endregion

            var updateFlag = await PluginOrderBusiness.UpdateSettleStruct(pluginOrder);

            return JsonResult(new { success = updateFlag, sid = settleStruct.ID, message = "添加失败！" });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="oid"></param>
        /// <param name="sid">流水ID</param>
        /// <param name="opType">1:付款流水，2:结算流水</param>
        /// <returns></returns>
        public async Task<JsonResult> RemoveSettleStruct(long oid, string sid, int opType)
        {
            // 查询对应的订单
            var pluginOrder = await PluginOrderBusiness.GetModel(oid);
            if (pluginOrder == null)
            {
                return JsonResult(new { success = false, message = "操作的订单不存在！" });
            }
            if (opType == 1)
            {
                pluginOrder.PaymentList.RemoveAll(e => e.ID == sid);
            }
            else
            {
                pluginOrder.SettlementList.RemoveAll(e => e.ID == sid);
            }
            var updateFlag = await PluginOrderBusiness.UpdateSettleStruct(pluginOrder);

            return JsonResult(new { success = updateFlag, message = "删除失败！" });
        }

        /// <summary>
        /// 应用订单
        /// </summary>
        /// <param name="mallPluginId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PluginOrderList)]
        public async Task<ActionResult> POrderList(long mallPluginId)
        {
            var mallPlugin = await MallPlugInBusiness.GetModel(mallPluginId);

            return View(mallPlugin);
        }

        public async Task<ActionResult> POrderListView(long mallPluginId, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listResult = await PluginOrderBusiness.GetOrderList(mallPluginId, pageIndex, pageSize);

            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listResult.Item2, jsFunc + "({0})");
            return View(listResult.Item1);
        }


        /// <summary>
        /// 更新合同编号
        /// </summary>
        /// <param name="oid"></param>
        /// <param name="contractNo"></param>
        /// <param name="remark"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PlugInEdit)]
        public async Task<JsonResult> UpdateOrderContractNo(long oid, string contractNo, string remark = "")
        {
            // 查询对应的订单
            var pluginOrder = await PluginOrderBusiness.GetModel(oid);
            if (pluginOrder == null)
            {
                return JsonResult(new { success = false, message = "操作的订单不存在！" });
            }
            // 修改订单合同编号
            var updateFlag = await PluginOrderBusiness.UpdateContractNo(oid, contractNo, remark);

            #region 添加修改日志
            var apLogs = new List<AppStoreOpLog>();
            apLogs.Add(new AppStoreOpLog
            {
                Field = nameof(pluginOrder.ContractNo),
                FieldName = AppStoreOperatorField.ContractNo.GetDesc(),
                NewValue = contractNo,
                OldValue = pluginOrder.ContractNo,
                OperateTime = DateTime.Now,
                Operator = Identity.CMSUser.Name,
                OperatorID = Identity.CMSUser.ID,
                RefID = oid,
                Module = AppStoreOperatorModule.PluginOrder
            });
            if (remark != pluginOrder.Remark)
            {
                apLogs.Add(new AppStoreOpLog
                {
                    Field = nameof(pluginOrder.ContractNoRemark),
                    FieldName = AppStoreOperatorField.ContractNoRemark.GetDesc(),
                    NewValue = remark,
                    OldValue = pluginOrder.ContractNoRemark,
                    OperateTime = DateTime.Now,
                    Operator = Identity.CMSUser.Name,
                    OperatorID = Identity.CMSUser.ID,
                    RefID = oid,
                    Module = AppStoreOperatorModule.PluginOrder
                });
            }

            await AppStoreOpLogBusiness.AddBatchAsync(apLogs);
            #endregion

            return JsonResult(new { success = updateFlag, message = "服务金额修改失败！" });
        }

        /// <summary>
        /// 订单导出
        /// </summary>
        /// <param name="mallPluginID"></param>
        /// <param name="mallID"></param>
        /// <param name="pluginID"></param>
        /// <param name="keyWord"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ExportMallPlugin)]
        public async Task PluginOrderExport(long? mallPluginID, long? mallID, long? pluginID, string keyWord, OrderStatus? status, string pluginTypeID, SettlementStatus? settlementStatus)
        {
            var orderList = await PluginOrderBusiness.GetOrderList(mallPluginID, mallID, pluginID, keyWord, status, pluginTypeID, settlementStatus);
            if (orderList != null && orderList.Count() > 0)
            {
                var title = "订单列表";
                //导出Excel文件
                string fileName = string.Format("{0}({1})", title, DateTime.Now.ToString("yyyyMMddHHmmss"));
                DataTable dt = GetOrderDataTable(orderList);
                ExportUtil.Export(fileName, dt);
            }
            else
            {
                Response.Write("<script>alert('没有可以导出的数据')</script>");
                Response.End();
            }
        }

        private DataTable GetOrderDataTable(List<PluginOrder> list)
        {
            var table = new DataTable();
            table.Columns.Add("订单号", typeof(string));
            table.Columns.Add("应用id", typeof(string));
            table.Columns.Add("应用名称", typeof(string));
            table.Columns.Add("应用分类", typeof(string));
            table.Columns.Add("应用编码", typeof(string));
            table.Columns.Add("商场id", typeof(string));
            table.Columns.Add("商场名称", typeof(string));
            table.Columns.Add("订单金额", typeof(string));
            table.Columns.Add("订单创建时间", typeof(string));
            table.Columns.Add("开始日期", typeof(string));
            table.Columns.Add("结束日期", typeof(string));
            table.Columns.Add("订单状态", typeof(string));
            table.Columns.Add("付款流水号", typeof(string));
            table.Columns.Add("合同编号", typeof(string));
            table.Columns.Add("结算状态", typeof(string));
            table.Columns.Add("结算流水号", typeof(string));
            table.Columns.Add("创建者", typeof(string));
            foreach (var model in list)
            {
                DataRow row = table.NewRow();
                row["订单号"] = model.OrderNo;
                row["应用id"] = model.PID;
                row["应用名称"] = model.PName;
                row["应用分类"] = model.PPlugInTypeName;
                row["应用编码"] = model.PSerialNo;
                row["商场id"] = model.MallID;
                row["商场名称"] = model.MallName;
                row["订单金额"] = model.Price.ToString("F2");
                row["订单创建时间"] = model.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["开始日期"] = model.StartTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["结束日期"] = model.EndTime.ToString("yyyy-MM-dd HH:mm:ss");

                row["订单状态"] = model.Status.GetDesc();
                row["付款流水号"] = model.PaymentList != null ? string.Join("/", model.PaymentList.Select(e => e.SerialNo)) : "";
                row["合同编号"] = model.ContractNo;
                row["结算状态"] = model.SettlementStatus.GetDesc();
                row["结算流水号"] = model.SettlementList != null ? string.Join("/", model.SettlementList.Select(e => e.SerialNo)) : "";
                row["创建者"] = model.Creator;
                table.Rows.Add(row);
            }

            return table;
        }

        /// <summary>
        /// 以购买订单列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PluginOrderList)]
        public async Task<ActionResult> OrderList()
        {
            ViewBag.MallList = MallBusiness.GetSPMallList(0);
            ViewBag.PluginList = await PlugInBusiness.GetList();
            var config = await BasicConfigBusiness.GetFirst();
            ViewBag.PluginTypeList = config.PluginTypeList ?? new List<PluginType>();
            return View();
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pluginID"></param>
        /// <param name="keyWord"></param>
        /// <param name="status"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>+
        public async Task<ActionResult> OrderListView(long? mallID, long? pluginID, string keyWord, OrderStatus? status, string pluginTypeID, SettlementStatus? settlementStatus, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listResult = await PluginOrderBusiness.GetOrderList(mallID, pluginID, keyWord, status, pluginTypeID, settlementStatus, pageIndex, pageSize);

            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listResult.Item2, jsFunc + "({0})");
            return View(listResult.Item1);
        }


        public async Task<ActionResult> BatchProMallPlugin(long pid = 37, int year = 2)
        {
            var result = new Dictionary<string, JsonResult>();
            // 查询所有商场
            var malllist = MallBusiness.GetSPMallList(0);

            // 所有商场都刷2年
            foreach (var e in malllist)
            {
                var res = await DoSaveMallPlugIn(new PluginOrder
                {
                    MallID = e.ID,
                    MallName = e.Name,
                    PID = pid,
                    StartTime = DateTime.Today,
                    IsFree = true,
                    EndTime = DateTime.Today.AddYears(year)
                }, true);
                result.Add($"问卷[{e.ID}]-{e.Name}-{pid}", res);
            }
            return JsonResult(result);
        }

        public async Task<ActionResult> MyOrderList()
        {
            ViewBag.PluginList = await PlugInBusiness.GetList();
            return View();
        }

        /// <summary>
        /// 获取订单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderNo"></param>
        /// <param name="pluginName"></param>
        /// <param name="orderStatus"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ActionResult> MyOrderListView(long mallID, string orderNo, long? pID, OrderStatus? orderStatus, SettlementStatus? settlementStatus, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listResult = await PluginOrderBusiness.GetPluginOrderList(mallID, orderNo, pID, orderStatus, settlementStatus, pageIndex, pageSize);

            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listResult.Item2, jsFunc + "({0})");
            return View(listResult.Item1);
        }
    }
}
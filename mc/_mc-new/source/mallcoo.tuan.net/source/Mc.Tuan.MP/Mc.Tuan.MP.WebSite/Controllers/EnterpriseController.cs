using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.Tuan.Config;
using Mc.Tuan.Entity;
using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Entity.ViewModels;
using Mc.Tuan.Enum;
using Mc.Tuan.MP.Business;
using Mc.Tuan.MP.WebSite.Filter;
using Mc.Tuan.MP.WebSite.Models.Model;
using Mc.Tuan.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net;

namespace Mc.Tuan.MP.WebSite.Controllers
{
    public class EnterpriseController : BaseController
    {
        /// <summary>
        /// 企微列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.enterprise_Edit)]
        public async Task<ActionResult> List()
        {
            var checkResult = await EnterpriseBusiness.CheckMallAuthorize(MallID);
            if (!checkResult)
            {
                return Redirect(string.Format("/Home/Error?msg={0}", "抱歉，您尚未开通此功能，详情请咨询平台服务商"));
            }
            return View();
        }

        /// <summary>
        /// 营销活动列表视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.enterprise_Edit)]
        public async Task<ActionResult> ListView(string name, string status, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var tuple = await EnterpriseBusiness.GetConfigList(MallID, name, status, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            ViewBag.ConfigList = tuple.Item1;
            ViewBag.pager = pager;
            return View();
        }



        /// <summary>
        /// 企微新增
        /// </summary>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.enterprise_Edit)]
        public async Task<ActionResult> Edit(long? id)
        {
            var checkResult = await EnterpriseBusiness.CheckMallAuthorize(MallID);
            if (!checkResult)
            {
                return Redirect(string.Format("/Home/Error?msg={0}", "抱歉，您尚未开通此功能，详情请咨询平台服务商"));
            }

            if (id.HasValue && id > 0)//编辑
            {
                var tuple = await EnterpriseBusiness.GetConcreteConfigByID(Identity.MallID, id.Value);
                ViewBag.Config = tuple.Item1;
            }
            return View();
        }


        /// <summary>
        /// 活动修改
        /// </summary>
        /// <param name="formData"></param>
        /// <param name="tuanData"></param>
        /// <param name="initVersion"></param>
        /// <returns></returns>
        //[CheckPermission(TuanPermissionList.activity_Edit)]
        [HttpPost]
        public async Task<JsonResult> DoEnterpriseEdit(string formData, string tuanData, int initVersion,long mallID)
        {
            var flag = true;
            try
            {
                if (!IsCanOperate(mallID))
                {
                    return Json(new { success = false, err = "用户没有操作商场的权限" });
                }
                if (!string.IsNullOrEmpty(formData))
                {
                    formData = WebUtility.UrlDecode(formData);
                    var config = JsonConvert.DeserializeObject<EnterpriseConfig>(formData);
                    if(config.MallId != mallID)
                    {
                        return Json(new { success = false, err = "商场与数据不匹配" });
                    }
                    var aiList = JsonConvert.DeserializeObject<List<TuanGoodsStateSubmitModel>>(tuanData, settings);

                    if(aiList.Count > 0)
                    {
                        var tuanIdList = aiList.Select(o => o.TuanID).Distinct().ToList();
                        var tuanList = await TuanBusiness.GetTuanListByIds(mallId:mallID,tuanIds:tuanIdList);
                        if(tuanList == null || tuanList.Count != tuanIdList.Count)
                        {
                            return Json(new { success = false, err = "商场与数据不匹配" });
                        }
                    }

                    DateTime now = DateTime.Now;
                    config.UpdateID = Identity.CMSUser.ID;
                    config.Updator = Identity.CMSUser.Name;//创建人 
                    config.UpdateTime = now;
                    config.Channel = EnterpriseChannel.WeChat;
                    if (config.Extended == null)
                    {
                        config.Extended = new DynamicDictionary();
                    }
                    config.Extended.InitVersion = initVersion;
                    config.Status = Mall.Enum.Status.Freezed;
                    config.BusinessCode =int.Parse(ConfigContainer.Enterprise_BusinessCode);
                    List<int> allowState = new List<int> { 1, 2 };
                    //校验是否存在相同规则
                    var tupleResult = await EnterpriseBusiness.IsExistSameConfigRule(config, aiList.Where(p => allowState.Contains(p.State)).Select(p => p.TuanID).ToList());
                    if (tupleResult.Item1)
                    {
                        return Json(new { success = !flag, err = tupleResult.Item2 });
                    }

                    if (config.ID > 0)//编辑
                    {
                        //调用猫酷企微微信接口
                        var originalConfig = await EnterpriseBusiness.GetConfigByID(config.ID);
                        if (originalConfig.BusinessConfigId != config.BusinessConfigId)
                        {
                            var ruleList = await EnterpriseBusiness.GetRuleListByID(Identity.MallID, config.ID);
                            var channelIdlist = new List<long>();
                            if (ruleList != null && ruleList.Count > 0)
                            {
                                channelIdlist = ruleList.Select(p => p.TuanId).Distinct().ToList();
                            }
                            //冻结企微状态
                            await EnterpriseBusiness.BusinessConfigUpdateStatus(originalConfig.BusinessConfigId, channelIdlist,
                                Identity.CMSUser.ID, Identity.CMSUser.Name, (int)EnterpriseBusinessConfigStatus.NotActive);
                        }

                        List<long> tuanIds = new List<long>();

                        if (config.Type == GoodsJoinType.SpecifyJoined)
                        {
                            tuanIds = aiList.Where(o => o.State != 3).Select(u => u.TuanID).Distinct().ToList();
                        }

                        //激活企微状态
                        await EnterpriseBusiness.BusinessConfigUpdateStatus(config.BusinessConfigId, tuanIds,
                             Identity.CMSUser.ID, Identity.CMSUser.Name, (int)EnterpriseBusinessConfigStatus.Actived);

                        //更新企微配置
                        await EnterpriseBusiness.UpdateConfig(config, aiList);
                    }
                    else//新增
                    {

                        if (config.Type == GoodsJoinType.SpecifyJoined && (aiList == null || aiList.Count <= 0))
                        {
                            return Json(new { success = !flag, err = "请添加商品信息" });
                        }

                        List<long> tuanIds = new List<long>();

                        if (config.Type == GoodsJoinType.SpecifyJoined)
                        {
                            tuanIds = aiList.Where(o => o.State != 3).Select(u => u.TuanID).Distinct().ToList();
                        }
                        //激活企微状态
                        await EnterpriseBusiness.BusinessConfigUpdateStatus(config.BusinessConfigId, tuanIds, Identity.CMSUser.ID,
                            Identity.CMSUser.Name, (int)EnterpriseBusinessConfigStatus.Actived);

                        config.CreateTime = now;
                        config.Status = Mall.Enum.Status.Freezed;
                        var tupleInsert = await EnterpriseBusiness.InsertConfig(config, aiList);
                        if (!tupleInsert.Item1)
                        {
                            return Json(new { success = !flag, err = tupleInsert.Item2 });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = !flag,
                    err = "企微配置：" + ConfigContainer.Enterprise_Service + "," + Newtonsoft.Json.JsonConvert.SerializeObject(ex)
                });
            }
            return Json(new { success = flag });
        }


        /// <summary>
        /// 改变企微配置状态
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.enterprise_Edit)]
        public async Task<ActionResult> ChangeStatus(long id, long mallId, Status status)
        {
            var flag = false;
            try
            {
                flag = await EnterpriseBusiness.ChangeConfigStatus(id, Identity.CMSUser.ID, Identity.CMSUser.Name, mallId, status);
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }



        /// <summary>
        /// 根据企微配置id获取商品
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.enterprise_Edit)]
        public async Task<ActionResult> TuanListView(long mallId, long? id)
        {
            long mallIdReq = Identity.MallID > 0 ? Identity.MallID : mallId;

            if (id.HasValue && id > 0)
            {
                var tuple = await EnterpriseBusiness.GetConcreteConfigByID(Identity.MallID, id.Value);
                ViewBag.TuanList = tuple.Item2;
                ViewBag.CategoryList = tuple.Item3;
            }

            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="type"></param>
        /// <param name="id"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<JsonResult> GetTuanGoodsList(string name, string type, long id, string jsFunc = "", int pageIndex = 1, int pageSize = 10)
        {
            GetTuanGoosListResponse response = new GetTuanGoosListResponse();
            response.Data = new List<TuanActivityGoodsModel>();
            var tuanListInfo = new List<TuanActivityGoodsModel>();
            var tuple = await EnterpriseBusiness.GetCanSelectTuanList(Identity.MallID, type, id, name, pageIndex, pageSize);
            var tuanList = tuple.Item1;
            var categoryList = tuple.Item3;
            TuanActivityGoodsModel tuanGoodsModel;
            foreach (var item in tuanList)
            {
                tuanGoodsModel = new TuanActivityGoodsModel();
                tuanGoodsModel.TuanID = item.ID;
                tuanGoodsModel.TuanName = item.Name;
                tuanGoodsModel.TuanStock = item.Stock;
                tuanGoodsModel.TuanTime = item.BeginTime.ToString("yyyy-MM-dd HH:mm") + "<br />" + item.EndTime.ToString("yyyy-MM-dd HH:mm");
                tuanGoodsModel.ShelfStatusDesc = item.ShelfStatus == ShelfStatusType.ShelfOn ? "已上架" : "已下架";
                tuanGoodsModel.TuanTypeName = item.Type.GetDesc();
                tuanGoodsModel.TuanPrice = item.Type == TuanType.Group ? item.GroupPrice : item.Price;
                tuanGoodsModel.CategoryName = categoryList.FirstOrDefault(x => x.ID == item.CategoryId) != null ? categoryList.FirstOrDefault(x => x.ID == item.CategoryId).Name : "";
                tuanGoodsModel.TuanStatusDesc = item.Status.GetDesc();
                tuanGoodsModel.TuanStatus = item.Status;
                tuanGoodsModel.ShelfStatus = item.ShelfStatus;
                tuanGoodsModel.TuanStartTime = item.BeginTime.ToString("yyyy-MM-dd HH:mm");
                tuanGoodsModel.TuanEndTime = item.EndTime.ToString("yyyy-MM-dd HH:mm");
                tuanListInfo.Add(tuanGoodsModel);
            }
            response.Data = tuanListInfo;
            response.Count = tuple.Item2;
            return Json(response);
        }


        /// <summary>
        /// 企微导出
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.enterprise_Edit)]
        public async Task<JsonResult> Export(EnterpriseConfigQueryModel model)
        {
            try
            {
                var task = new ExportTask
                {
                    Creator = Identity.CMSUser.NickName,
                    ExportType = ExportEnum.EnterpriseConfig,
                    Status = TaskState.Watting,
                    QueryModel = JsonConvert.SerializeObject(model),
                    CreateTime = DateTime.Now,
                    NextExeTime = DateTime.Now,
                    MallId = model.MallID,
                    CreatorId = Identity.CMSUser.ID
                };
                await OrderBusiness.SaveTask(task);
                return Json(new { code = 1, Message = "ok" });

            }
            catch (Exception ex)
            {
                return Json(new { code = 500, ex.Message });
            }
        }
    }
}
using System.Data;
using System.Text;
using Mc.CardVoucher.ContractModel;
using NPOI.SS.UserModel;
using NPOI.HSSF.UserModel;
using NPOI.XSSF.UserModel;
using Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo;
using Mc.CardVoucher.ContractModel.DTO.MP.MPPutInCoupon;
using Mc.CardVoucher.ContractModel.DTO.MP.Rule;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Service;
using Mc.CardVoucher.MP.Service.Common;
using Mc.CardVoucher.MP.Service.Use;
using Mc.CardVoucher.MP.WebSite.ControllerPublic;
using Mc.CardVoucher.MP.WebSite.Core;
using Mc.CardVoucher.MP.WebSite.Filters;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MongoDB.Bson;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using mallServiceModel = Mc.Mall.Service.ContractModel;

namespace Mc.CardVoucher.MP.WebSite.Controllers
{
    /// <summary>
    /// 券及券模板controller
    /// </summary>
    public class CardVoucherController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 卡券模板信息服务
        /// </summary>
        private static CardVoucherRuleService cvrService = new CardVoucherRuleService();

        /// <summary>
        /// 投放渠道业务
        /// </summary>
        private static PutInChannelService dcService = new PutInChannelService();

        /// <summary>
        /// 投放券管理服务
        /// </summary>
        private static PutInCouponManageService picmService = new PutInCouponManageService();

        /// <summary>
        /// 第三方券业务
        /// </summary>
        private static ThirdPartyVCodeService tdvService = new ThirdPartyVCodeService();

        /// <summary>
        /// 卡券详细信息服务
        /// </summary>
        private CardVoucherInfoService cviService = new CardVoucherInfoService();

        /// <summary>
        /// CMS相关服务
        /// </summary>
        private static CMSService cmsService = new CMSService();

        /// <summary>
        /// 任务服务
        /// </summary>
        private static UserExportTaskService uetService = new UserExportTaskService();

        /// <summary>
        /// 卡券系统配置服务
        /// </summary>
        private static CouponConfigService ccService = new CouponConfigService();

        /// <summary>
        /// 券明细Controller公用能力
        /// </summary>
        private static CouponInfoPublic couponInfoPublic = new CouponInfoPublic();


        /// <summary>
        /// 券模板批量导入
        /// </summary>
        private static CVRBatchImportService cvrBatchImportService = new CVRBatchImportService();

        #endregion

        /// <summary>
        /// Home C端站点
        /// </summary>
        static Raven.Rpc.HttpProtocol.RpcHttpClient couponClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Site_MP_Coupon);

        #region 券投放渠道相关
        /// <summary>
        /// 券投放渠道
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_PutInChannelList)]
        public ActionResult PutInChannelList()
        {
            return View();
        }

        /// <summary>
        /// 投放渠道页面分页查询
        /// </summary>      
        /// <param name="PageIndex">页数</param>
        /// <param name="PageSize">数量</param>       
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_PutInChannelList)]
        public async Task<ActionResult> PutInChannelListView(PutInChannel pic, long mallId = 0, int pageIndex = 1, int pageSize = 10)
        {
            ViewBag.mallID = mallId;
            var data = await dcService.GetPageList(pic, pageSize, pageIndex);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, data.Count, "PIC.getList({0})");
            ViewBag.List = data.Data;
            ViewBag.pager = pager;
            return View();
        }


        /// <summary>
        /// 投放渠道管理
        /// </summary>
        /// <param name="picid">投放渠道ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_PutInChannelEdit)]
        public async Task<JsonResult> PutInChannelDisable(long picid, State state)
        {
            Result result;
            if (picid > 0)
            {
                result = await dcService.DisablePic(picid, state, currentUser.ID, currentUser.Name);
            }
            else
            {
                result = new Result() { Code = Code.ParameterError, Message = Code.ParameterError.Description() };
            }
            return Json(result);
        }


        /// <summary>
        /// 投放渠道管理
        /// </summary>
        /// <param name="picid">投放渠道ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_PutInChannelEdit)]
        public async Task<ActionResult> PutInChannelEdit(long picid)
        {
            ViewBag.Title = "新增";

            if (picid > 0)
            {
                ViewBag.picModel = await dcService.GetChannelByID(picid);
                ViewBag.Title = "编辑";
            }
            return View();
        }

        #region 投放渠道编辑
        /// <summary>
        /// 投放渠道编辑
        /// </summary>
        /// <param name="picformInfo">页面数据</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_PutInChannelEdit)]
        [HttpPost]
        public async Task<JsonResult> PostPutInChannelEdit(string picformInfo)
        {
            PutInChannel picModel = JsonConvert.DeserializeObject<PutInChannel>(picformInfo);
            Result result;
            if (picModel.ID > 0)
            {
                if (await dcService.IsNameExists(picModel.ID, picModel.Name))
                {
                    return Json(new { Code = Enum.Code.ParameterError, Message = "渠道名称重复" });
                }
                result = await dcService.PicModify(id: picModel.ID, channelNo: picModel.ChannelNo, name: picModel.Name, channel: picModel.ChannelEnumValue
                    , desc: picModel.Desc, channelType: picModel.ChannelType, mallIDList: picModel.MallIDList
                    , updateID: currentUser.ID, updatorName: currentUser.Name, state: picModel.State);
            }
            else
            {
                if (await dcService.IsNameExists(0, picModel.Name))
                {
                    return Json(new { Code = Enum.Code.ParameterError, Message = "渠道名称重复" });
                }
                picModel.State = State.Normal;
                picModel.CreateID = currentUser.ID;
                picModel.CreateName = currentUser.Name;
                picModel.CreateTime = DateTime.Now;

                result = await dcService.Add(picModel);
            }

            return Json(result);
        }
        #endregion

        #endregion


        #region 券明细列表

        /// <summary>
        /// 券明细列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_VoucherDetailsList)]
        public async Task<ActionResult> VoucherDetailsList()
        {
            ViewBag.PICList = await dcService.GetListBySendBusiness(MallID);
            ViewBag.UICList = await UseChannelService.GetInstance.GetListByUseBusiness(MallID);
            long mgroupID = ViewBag.mgroupID = await cmsService.GetGroupIDByMall(MallID);

            ViewBag.MallListJson = Newtonsoft.Json.JsonConvert.SerializeObject(await cmsService.GetMallBaseInfoList(mgroupID, 0));

            ViewBag.ptShowList = new SelectList(await PlatformService.GetInstance.GetPTObjShowByMall(MallID), "ID", "Name");

            return View();
        }

        /// <summary>
        /// 券明细列表
        /// </summary>
        /// <param name="param">查询实体</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_VoucherDetailsList)]
        public async Task<ActionResult> VoucherDetailsListView(VoucherDetailsListViewNoNumber param)
        {
            await couponInfoPublic.HandleSearchWhere(param);
            var data = await cviService.GetPageWithOutPageNumber(param);

            long prevPageID = 0;
            long nextPageID = 0;
            if (data.Code == Code.Success && data.Data.Count > 0)
            {
                #region 敏感数据处理
                foreach (CardVoucherInfo coupon in data.Data)
                {
                    if (string.IsNullOrEmpty(coupon.Mobile))
                    {
                        coupon.Mobile = "---";
                        continue;
                    }

                    coupon.Mobile = PrivacyDataBusiness.ReplaceMobile(Identity.CMSUser, coupon.Mobile, DataPermissionType.Query);
                }
                #endregion

                prevPageID = data.Data.Max(x => x.ID);
                nextPageID = data.Data.Min(x => x.ID);

                List<long> cav2IDs = data.Data.Select(x => x.CAV2ID).Distinct().ToList();
                ViewBag.CVRuleList = await cvrService.GetPageAffiliateList(cav2IDs);
                ViewBag.PutInChannelList = await dcService.GetAllPutInChannel();
                ViewBag.UseChannelList = await UseChannelService.GetInstance.GetAll();
                ViewBag.VerifiRuleList = await cvrService.GetVerifiRuleListByVersionIDs(data.Data.Select(x => x.VerifiRuleVersionID).Distinct());
            }

            var pager = new Pager().GetJumperForAjaxNoNumber(param.PageIndex, param.PageSize, data.Count
                , prevPageID.ToString(), nextPageID.ToString(), "VDL.getList({0},{1},{2})");

            ViewBag.VCodeShow = couponInfoPublic.GetVCodeShow(param.VCode);
            //是否需要脱敏（不需要脱敏就要展示券码，否则还是以前的券码展示逻辑）
            if (!PrivacyDataBusiness.CheckCouponVCode(Identity.CMSUser, DataPermissionType.Query))
            {
                ViewBag.VCodeShow = false;
            }
            ViewBag.List = data.Data;
            ViewBag.pager = pager;
            return View();
        }

        /// <summary>
        /// 券明细列表导出Excel
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_VoucherDetailsExport)]
        public async Task<JsonResult> VoucherDetailExport(VoucherDetailsListViewNoNumber param)
        {
            dynamic result = await couponInfoPublic.VoucherDetailExport(param, currentUser.ID);
            return Json(result);
        }


        #endregion


        #region 第三方券列表

        /// <summary>
        /// 第三方券列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_ThirdPartyVCodeList)]
        public ActionResult ThirdPartyVCodeList()
        {
            ViewBag.State = Request.Query["state"];
            ViewBag.RuleNO = Request.Query["ruleNo"];
            return View();
        }


        /// <summary>
        /// 第三方券列表
        /// </summary>
        /// <param name="tpv"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_ThirdPartyVCodeList)]
        public async Task<ActionResult> ThirdPartyVCodeListView(ThirdPartyVCode tpv, int pageIndex, int pageSize)
        {
            tpv.MallID = MallID;

            tpv = await TPVCodeSearch(tpv);
            var data = await tdvService.GetThirdpVCList(tpv, null, null, pageSize, pageIndex);
            var thirdVcodeList = data.Data;
            var list = new List<ThirdPartyVCode>();
            if (data.Code == Code.Success && data.Data != null && data.Data.Count > 0)
            {
                var cviIDList = data.Data.Select(x => x.CardVoucherInfoID).ToList();
                if (cviIDList != null && cviIDList.Count > 0)
                {
                    ViewBag.CVIList = await cviService.GetCVInfoList(cviIDList);
                }
                var cvrIDList = data.Data.Select(x => x.CardVoucherRuleID).ToList();
                if (cvrIDList != null && cvrIDList.Count > 0)
                {
                    ViewBag.CVRList = await cvrService.GetListByIDList(cvrIDList);
                }
                //券码模糊
                foreach (var item in thirdVcodeList)
                {
                    if (item.UseState != UseCouponState.Used)
                    {
                        if (item.VCode.Length > 1)
                        {
                            if (tpv.VCode == null || tpv.VCode.Trim().Length == 0)
                            {
                                var str1 = item.VCode.Substring(0, 1);
                                var str2 = item.VCode.Substring(item.VCode.Length - 1, 1);
                                item.VCode = str1 + "*******" + str2;
                            }

                        }
                    }
                    list.Add(item);
                }


            }
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, data.Count, "TPVCL.getList({0})");
            ViewBag.List = list;
            ViewBag.pager = pager;
            return View();
        }

        /// <summary>
        /// 第三方券导出
        /// </summary>
        /// <param name="tpv">第三方券VCode</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_ThirdPartyVCodeList)]
        public async Task<JsonResult> ThirdPartyVCodeExport(ThirdPartyVCode tpv)
        {
            tpv.MallID = MallID;
            tpv = await TPVCodeSearch(tpv);
            if (currentUser != null && currentUser.ID > 0 && MallID > 0)
            {
                var minute = WebConfig.Search_Minute;
                if (IsInt(minute))
                {
                    var _minute = Convert.ToInt32(minute);
                    var conditions = new BsonDocument();

                    #region 拼接条件
                    conditions.Add(nameof(ThirdPartyVCode.MallID), MallID);
                    if (!string.IsNullOrEmpty(tpv.VCode))
                    {
                        conditions.Add(nameof(ThirdPartyVCode.VCode), tpv.VCode);
                    }
                    if ((int)tpv.Type > 0)
                    {
                        conditions.Add(nameof(ThirdPartyVCode.Type), tpv.Type);
                    }
                    if ((int)tpv.UseState > 0)
                    {
                        conditions.Add(nameof(ThirdPartyVCode.UseState), tpv.UseState);
                    }
                    if (tpv.CardVoucherRuleID > 0)
                    {
                        conditions.Add("CVRID", tpv.CardVoucherRuleID);
                    }
                    if (!string.IsNullOrEmpty(tpv.RuleNo))
                    {
                        conditions.Add(nameof(ThirdPartyVCode.RuleNo), tpv.RuleNo);
                    }
                    if ((int)tpv.State > 0)
                    {
                        conditions.Add(nameof(ThirdPartyVCode.State), tpv.State);

                    }
                    #endregion

                    #region 查询条件是否在限定时间内再次查询
                    bool flag = await uetService.GetByTimeSlot(currentUser.ID, conditions.ToJson(), _minute, Enum.ExportTaskType.ThirdPartyVCode);
                    if (flag)
                    {
                        return Json(new { success = true, mess = _minute + "分钟内已下载过" });
                    }
                    else
                    {
                        UserExportTask entity = new UserExportTask();
                        entity.QueryString = conditions.ToJson();
                        entity.MallID = MallID;
                        entity.UID = currentUser.ID;
                        entity.ExportTaskType = ExportTaskType.ThirdPartyVCode;
                        entity.Status = ExportTaskStatus.Queue;
                        //插入数据
                        await uetService.TaskInsert(entity);
                        return Json(new { success = true, mess = "请等待一段时间后去下载页面下载" });

                    }
                    #endregion 
                }
                else
                {
                    return Json(new { success = false, mess = "配置文件分钟设置错误,请联系管理员" });
                }
            }
            else
            {
                return Json(new { success = false, mess = "查询条件错误" });
            }
        }

        /// <summary>
        /// 第三方券列表查询条件处理
        /// </summary>
        /// <param name="tpv"></param>
        /// <returns></returns>
        private async Task<ThirdPartyVCode> TPVCodeSearch(ThirdPartyVCode tpv)
        {
            if (tpv == null)
            {
                return tpv;
            }

            if (!string.IsNullOrWhiteSpace(tpv.RuleNo))
            {
                tpv.CardVoucherRuleID = await cvrService.GetIDByRuleNo(tpv.MallID, tpv.RuleNo);
            }

            return tpv;
        }
        #endregion

        #region 券模板

        #region 券模板列表

        /// <summary>
        /// 券模板列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CouponList)]
        public async Task<ActionResult> CardVoucherList()
        {
            ViewBag.Title = "券模板管理";
            ViewBag.cvTypeID = Request.Query["cvTypeID"];

            ViewBag.mgroupID = await cmsService.GetGroupIDByMall(MallID);

            //商场是否被分配过集团券
            ViewBag.IsDistrib = await cvrService.IsDistribByMallID(MallID);

            return View();
        }


        #endregion

        #region 券模板管理

        /// <summary>
        /// 券模板管理
        /// </summary>
        /// <param name="cvrid">券模板ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CouponEdit)]
        public async Task<ActionResult> CardVoucherEdit(long cvrid, int cvTypeID)
        {
            ViewBag.Title = "券管理";
            var mallConfig = await ccService.GetMallConfig(MallID);
            var couponConfig = await ccService.GetByMallID(MallID);
            ViewBag.KLHX = false;
            if (mallConfig != null && couponConfig != null && mallConfig.HasPasswordForVerify && couponConfig.TypeList.Contains(cvTypeID))
            {
                ViewBag.KLHX = true;
            }
            ViewBag.Type = cvTypeID;

            ViewBag.BSList = null;
            var mallList = await cmsService.GetMallBaseInfoList(0, MallID);
            ViewBag.Mall = mallList.First();
            ViewBag.MallList = JsonConvert.SerializeObject(mallList);
            var shopList = await cmsService.GetShopVerifyAndHasPwd(0, MallID);
            ViewBag.ShopList = JsonConvert.SerializeObject(shopList);
            ViewBag.Data = null;
            //判断是新增还是修改
            if (cvrid > 0)
            {
                var rs = await cvrService.GetByCVRIDAndMallID(cvrid, MallID);
                ViewBag.isPutIn = RuleHandle.IsPutIn(rs.Data);//此处判断是否进行投放过
                ViewBag.CVRModel = rs.Data;
                ViewBag.Data = JsonConvert.SerializeObject(rs);
            }

            return View();
        }

        #region 卡券预览
        /// <summary>
        /// 卡券预览
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CouponEdit)]
        [HttpPost]
        public async Task<string> CouponPreview(ContractModel.DTO.CouponPreviewModel model)
        {
            #region 实体特殊字段处理
            model.TypeName = CouponBusiness.GetTypeDesc((CardVoucherType)model.TypeID);
            model.Desc = CouponBusiness.GenerateCouponDesc((CardVoucherType)model.TypeID, model.DiscountAmount, model.InsteadMoney, model.InsteadTime, model.Deductible, model.ReduceMoney, model.ExchangeInfo, model.YouHuiInfo, model.Desc);
            model.IndateType = model.TypeID == (int)CardVoucherType.EntranceVoucher ? IndateType.Empty : model.IndateType;
            model.ExpDate = CouponBusiness.GetUseSpanDsc(model.IndateType, model.FixedDateBegin, model.FixedDateEnd, model.DelayEffectiveDays, model.DelayEffectiveTime, model.EffectiveDays, model.EffectiveTime, model.DateCycleType);
            if (string.IsNullOrWhiteSpace(model.OverdueTime))
            {
                model.OverdueTime = DateTime.MinValue.ToString("yyyy-MM-dd HH:mm:ss");
            }
            #endregion

            var requestStr = Request.QueryString.ToString(); // TODO: 测试Request.QueryString是否可以替代 Request.Params.ToString(); 
            System.Net.Http.HttpContent content = new System.Net.Http.StringContent(requestStr);
            //var result = await homeClient.PostAsync<ContractModel.DTO.CouponPreviewModel, string>("Template/" + MallID + "/Coupon/Details", model);
            var result = await couponClient.PostAsync<ContractModel.DTO.CouponPreviewModel, string>(MallID + "/Template/Details", model);

            //string json = JsonConvert.SerializeObject(model);
            //couponClient.BaseAddress = new Uri(WebConfig.Site_MP_Coupon);
            //HttpContent content2 = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");
            //var result = await couponClient.PostAsync(MallID + "/Template/Details", content2);
            //var result = await couponClient.PostAsJsonAsync<ContractModel.DTO.CouponPreviewModel>(MallID + "/Template/Details", model);


            return result;
        }
        #endregion

        #endregion

        #region 操作券模板库存

        /// <summary>
        /// 操作券模板库存
        /// </summary>
        /// <param name="id">券模板ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="storeCount">库存</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CouponEdit)]
        [HttpPost]
        public async Task<JsonResult> OperatingCouponRuleStoreCount(long id, long mallID, int storeCount)
        {
            var cvr = await cvrService.OperatingStoreCount(id, storeCount, mallID, 0, currentUser.ID, currentUser.Name);
            Result result = new Result();
            result.Code = cvr == null ? Code.Failure : Code.Success;
            result.Message = result.Code.Description();

            #region 调用微信接口操作库存

            //if (result.Code == Code.Success)
            //{
            //    var bsspr = new BeSameStockPostRequest();
            //    bsspr.cardId = cvr.WXCardID;
            //    bsspr.MallID = mallID;
            //    bsspr.cardRuleNo = cvr.RuleNo;
            //    //bsspr.stock_value = cvr.StoreOverCount;
            //    bsspr.stock_value = cvr.StoreCount;
            //    var returnData = Mc.OPService.Client.APIClient.GetInstance.BeSameStock(bsspr);

            //    var couponconfig = await ccService.GetByMallID(mallID);


            //    if (returnData.Code != OPCodeEnum.Success && couponconfig.IsWXCoupon)
            //    {
            //        await cvrService.UpdateWXCheckState(mallID, cvr.WXCardID, CheckState.InventoryWXSyncFailure);
            //        result.Code = Code.WXCardUpdateFailed;
            //        result.Message = result.Code.Description() + "；" + returnData.Message;
            //    }
            //}

            #endregion

            return Json(result);
        }

        #endregion

        #region 减少库存[减少第三方VCode的库存专用方法]

        /// <summary>
        /// 减少库存[减少第三方VCode的库存专用方法]
        /// </summary>
        /// <param name="id">券模板ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="count">减少的数量</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CouponEdit)]
        [HttpPost]
        public async Task<JsonResult> LessenStoreCount(long id, long mallID, int count)
        {
            count = Math.Abs(count);
            return Json(await cvrService.LessenStoreCount(id, count, mallID, currentUser.ID, currentUser.Name));
        }

        #endregion

        #region 券模板新增

        /// <summary>
        /// 券模板新增
        /// </summary>
        /// <param name="cvr">卡券模板信息实体</param>
        /// <param name="isJoinShopApply">核销方应用配置</param>
        /// <param name="sysResInfo">跳转按钮的系统配置</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CouponEdit)]
        [ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> CardVoucherAdd(CardVoucherRule cvr, bool isJoinShopApply, mallServiceModel.SysfunctionResModel sysResInfo)
        {
            //越权
            if (MallID != cvr.MallID)
            {
                return Json(new Result() { Code = Code.Failure, Message = "商场ID异常，无法新增" });
            }
            #region XSS验证
            if (!RuleHandle.XSSValidate(cvr))
            {
                return Json(new Result() { Code = Code.Failure, Message = "提交失败，请勿输入html标签或JS脚本！" });
            }
            #endregion

            cvr.LevelType = LevelType.Mall;
            cvr.CreateLevelType = CreateLevelType.OneSelf;
            Result result = await cvrService.Add(cvr, 1, currentUser.ID, currentUser.Name, sysResInfo);

            return Json(result);
        }
        #endregion

        #region 券模板复制
        /// <summary>
        /// 券模板新增
        /// </summary>
        /// <param name="id">卡券模板ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CouponEdit)]
        [HttpPost]
        public async Task<JsonResult> CardVoucherCopy(long id)
        {
            //获取选择的券模板数据
            Result<CardVoucherRule> cvrResult = await cvrService.GetByCVRIDAndMallID(id, MallID);
            if (cvrResult.Code != Code.Success) { return Json(cvrResult); }

            CardVoucherRule cvr = cvrResult.Data;

            cvr.LevelType = LevelType.Mall;
            cvr.CreateLevelType = CreateLevelType.OneSelf;
            Result result = await cvrService.Add(cvr, 1, currentUser.ID, currentUser.Name);

            return Json(result);
        }
        #endregion

        #region 券模板确认时的数据转换
        /// <summary>
        /// 券模板确认时的数据转换
        /// </summary>
        /// <param name="cvr">新增/编辑 的券模板信息</param>
        /// <returns></returns>
        [ValidateInput(false)]
        [HttpPost]
        public JsonResult RuleEditVerifyMapper(CardVoucherRule cvr)
        {
            RuleEditVerifyModel reVerifyModel = RuleHandle.RuleInfoToShow(cvr);

            return Json(reVerifyModel);
        }
        #endregion

        #region 券模板修改

        /// <summary>
        /// 券模板修改
        /// </summary>
        /// <param name="cvr">卡券模板信息实体</param>
        /// <param name="isJoinShopApply">核销方应用配置</param>
        /// <param name="sysResList">跳转按钮的系统配置</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CouponEdit)]
        [ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> CardVoucherModify(CardVoucherRule cvr, bool isJoinShopApply, mallServiceModel.SysfunctionResModel sysResInfo)
        {
            //越权
            if (MallID != cvr.MallID)
            {
                return Json(new Result() { Code = Code.Failure, Message = "商场ID异常，无法修改" });
            }
            #region XSS验证

            if (!RuleHandle.XSSValidate(cvr))
            {
                return Json(new Result() { Code = Code.Failure, Message = "提交失败，请勿输入html标签或JS脚本！" });
            }
            #endregion

            var result = await cvrService.Modify(cvr, isJoinShopApply, currentUser.ID, currentUser.Name, sysResInfo);

            return Json(result);
        }


        #region 券模板删除

        /// <summary>
        /// 券模板删除
        /// </summary>
        /// <param name="id">券模板ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CouponEdit)]
        [HttpPost]
        public async Task<JsonResult> CardVoucherDelete(long id)
        {
            var result = await cvrService.DeleteCouponRule(id, currentUser.ID, currentUser.Name, MallID);
            return Json(result);
        }

        #endregion

        #endregion

        #region 模板分页查询

        /// <summary>
        /// 模板分页查询
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CouponList)]
        [HttpPost]
        public async Task<JsonResult> CardVoucherPage(CardVoucherRule cvr, int pageIndex, int pageSize, bool isPWDVer = false, bool isThirdVCode = false
            , BlevelType blevelType = BlevelType.Mall, bool isStock = false, DateTime? createTimeBegin = null, DateTime? createTimeEnd = null
            , DateTime? updateTimeBegin = null, DateTime? updateTimeEnd = null)
        {
            cvr.MallID = MallID;
            cvr.State = State.Normal;
            if (createTimeEnd != null)
            {
                //给结束时间加上23:59:59
                createTimeEnd = createTimeEnd.Value.Date.AddDays(1).AddSeconds(-1);
            }
            if (updateTimeEnd != null)
            {
                //给结束时间加上23:59:59
                updateTimeEnd = updateTimeEnd.Value.Date.AddDays(1).AddSeconds(-1);
            }
            var data = await cvrService.GetPageList3(cvr, createTimeBegin ?? DateTime.MinValue, createTimeEnd ?? DateTime.MinValue, pageSize: pageSize, pageIndex: pageIndex, isPWDVer: isPWDVer
                , isThirdVCode: isThirdVCode, isStock: isStock, blevelType: blevelType, updateTimeBegin: updateTimeBegin ?? DateTime.MinValue, updateTimeEnd: updateTimeEnd ?? DateTime.MinValue);
            data.Page = new Pager().GetJumperForAjax(pageIndex, pageSize, data.Count, "CVL.PageSelect({0})");
            return Json(data);
        }

        #endregion

        #endregion

        #region 券核销

        /// <summary>
        /// 券核销页面
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CardVoucherVerification)]
        public async Task<ActionResult> CardVoucherVerification()
        {
            ViewBag.ShopID = ShopID;

            ViewBag.mgroupID = await cmsService.GetGroupIDByMall(MallID);

            return View();
        }

        /// <summary>
        /// 校验VCode
        /// </summary>
        /// <param name="vcode"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CardVoucherVerification)]
        [HttpPost]
        public async Task<JsonResult> CheckVCode(string vcode)
        {
            var param = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CheckVCodeParam();
            param.MallID = MallID;
            param.VCode = vcode;
            var responseM = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CheckVCode(param);

            if (responseM.Code == Coupon.API.ClientCode.APIClientCode.Success)
            {
                if (ShopID > 0 && responseM.Data.Verification == Mc.CouponCenter.Enum.VerificationType.MallVerification)
                {
                    return Json(new { code = false, mess = "此券只能在商场核销" });
                }

                if (ShopID > 0 && responseM.Data.Verification == Mc.CouponCenter.Enum.VerificationType.ShopVerification && !responseM.Data.ShopInfo.Select(o => o.ShopID).Contains(ShopID))
                {
                    return Json(new { code = false, mess = "此券不能在本商户核销" });
                }

                return Json(new { code = true, data = responseM.Data });
            }
            else
            {
                return Json(new { code = false, mess = responseM.Message });
            }
        }

        /// <summary>
        /// 商户核销
        /// </summary>
        /// <param name="operatorShopID">核销商户ID</param>
        /// <param name="vcodeList">要核销的券码集合</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CardVoucherVerification)]
        public async Task<JsonResult> ShopVerification(long operatorShopID, List<string> vcodeList)
        {
            if (ShopID > 0 && operatorShopID != ShopID)
            {
                return Json(new { code = false, mess = "此券不能在本商户核销" });
            }

            var response = await UseCouponService.GetInstance.ShopVerification(MallID, operatorShopID, vcodeList, Identity.CMSUser.ID, Identity.CMSUser.Name);
            return Json(new { code = response.Code == Code.Success ? true : false, data = response.Data, mess = response.Message });
        }

        /// <summary>
        /// 商场核销
        /// </summary>
        /// <param name="operatorMallID">核销商场ID</param>
        /// <param name="vcodeList">要核销的券码集合</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CardVoucherVerification)]
        public async Task<JsonResult> MallVerification(long operatorMallID, List<string> vcodeList)
        {
            if (ShopID > 0)
            {
                return Json(new { code = false, mess = "此券只能在商场核销" });
            }
            //越权
            if (operatorMallID != MallID)
            {
                return Json(new { code = false, mess = "传入商场异常" });
            }

            var response = await UseCouponService.GetInstance.ShopVerification(operatorMallID, 0, vcodeList, Identity.CMSUser.ID, Identity.CMSUser.Name);
            return Json(new { code = response.Code == Code.Success ? true : false, data = response.Data, mess = response.Message });
        }

        #endregion

        #region 下载导出错误数据

        /// <summary>
        /// 下载导入错误数据
        /// </summary>
        /// <param name="vclist"></param>
        [CheckPermission(PermissionList.cv_CouponList)]
        public async Task ErrListExport(string vclist)
        {
            if (vclist != null && !string.IsNullOrEmpty(vclist))// vclist.Count > 0)
            {
                List<Mc.Coupon.API.ContractModel.DTO.V1.Rule.FailVCode> list = JsonConvert.DeserializeObject<List<Mc.Coupon.API.ContractModel.DTO.V1.Rule.FailVCode>>(vclist);
                //List<VCode> list = JsonConvert.DeserializeObject<List<VCode>>(vclist);
                var title = "导入错误列表";
                //导出Excel文件
                string fileName = string.Format("{0}({1})", title, DateTime.Now.ToString("yyyyMMddHHmmss")) + ".xls";
                //获取当前目录地址

                //ExcelUtil.ExportDownload(ErrListExportDataTable(list), fileName);

                string folder = DateTime.Now.ToString("yyyyMMdd");

                var fileAddres = "~/ExportErrorList/" + folder + "/";

                Mc.Web.Util.FileHelper.CreateAFolder(System.Web.HttpContext.Current.Server.MapPath(fileAddres));

                Mc.Web.Util.ExcelHelper.ExportExcel(ErrListExportDataTable(list), System.Web.HttpContext.Current.Server.MapPath(fileAddres), fileName);

                //Response.Write(Server.MapPath(fileAddres) + fileName);

                await Response.WriteAsync(Mc.CardVoucher.MP.WebSite.Core.WebConfig.SiteDomain + "/ExportErrorList/" + folder + "/" + fileName);
            }
            else
            {
                await Response.WriteAsync("<script>alert('没有可以导出的数据')</script>");
            }
        }

        /// <summary>
        /// 返回DataTable
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public DataTable ErrListExportDataTable(List<Mc.Coupon.API.ContractModel.DTO.V1.Rule.FailVCode> list)
        {
            var table = new DataTable();
            table.Columns.Add("导入券码", typeof(string));
            table.Columns.Add("错误原因", typeof(string));
            foreach (var item in list)
            {
                DataRow row = table.NewRow();
                row["导入券码"] = item.VCode.Code;
                row["错误原因"] = item.Message;

                table.Rows.Add(row);
            }
            return table;
        }


        #endregion 

        #region 判断是否Int类型

        /// <summary>
        /// 判断是否Int类型
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private bool IsInt(string value)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(value, @"^[+-]?\d*$");
        }

        #endregion

        #region 卡券投放情况

        /// <summary>
        /// 卡券投放情况展示页面
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CouponList)]
        public async Task<ActionResult> CardVoucherPutInChannel()
        {
            var putinChannel = await dcService.GetListBySendBusiness(MallID);
            putinChannel.Insert(0, new PutInChannel() { ID = 0, Name = "全部" });
            ViewBag.slPutInChannel = new SelectList(putinChannel, "ID", "Name");

            ViewBag.ptShowList = new SelectList(await PlatformService.GetInstance.GetPTObjShowByMall(MallID), "ID", "Name");

            ViewBag.mgroupID = await cmsService.GetGroupIDByMall(MallID);

            ViewBag.Title = "券库存投放渠道";
            return View();
        }

        /// <summary>
        /// 获取卡券投放情况的分页信息
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CouponList)]
        public async Task<JsonResult> CardVoucherPutInPage(PutInCouponManageParam putinCM)
        {
            var data = await picmService.GetPageList(putinCM);
            data.Page = new Pager().GetJumperForAjax(putinCM.PageIndex, 10, data.Count, "CVP.PageSelect({0})");
            return Json(data);
        }

        /// <summary>
        /// 库存投放渠道数据导出
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CouponList)]
        public async Task<JsonResult> CardVoucherPutInChannelExport(PutInCouponManageParam putinCM)
        {
            putinCM.MallID = MallID;
            Result result = await picmService.CardVoucherPutInChannelExport(putinCM, int.Parse(WebConfig.Search_Minute), currentUser.ID);
            return Json(new { success = result.Code == Code.Success, mess = result.Message });
        }

        #endregion



        /// <summary>
        /// 券适用商户导出Excel
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_JoinShop_Export)]
        public async Task<JsonResult> JoinShopExport([FromBody] JoinShopExportRequest param)
        {
            Result result = await couponInfoPublic.JoinShopExport(param, currentUser.ID);
            return Json(result);
        }

        #region 券模板批量导入

        /// <summary>
        /// 券模板批量导入
        /// </summary>
        /// <param name="file">Excel文件</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CouponBatchAdd)]
        [HttpPost]
        public async Task<JsonResult> BatchImportCVRule()
        {
            Result result =await cvrBatchImportService.BatchImport(Request,currentUser);
            return Json(result);
        }

        #endregion
    }
}

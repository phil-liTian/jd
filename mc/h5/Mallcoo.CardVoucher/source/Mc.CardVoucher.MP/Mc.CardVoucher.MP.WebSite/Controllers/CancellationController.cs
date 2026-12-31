using Mc.CardVoucher.ContractModel.DTO.MP;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Service;
using Mc.CardVoucher.MP.WebSite.Core;
using Mc.CardVoucher.MP.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;

namespace Mc.CardVoucher.MP.WebSite.Controllers
{
    /// <summary>
    /// 撤销核销
    /// </summary>
    public class CancellationController : BaseController
    {
        ///// <summary>
        ///// 卡券状态变更信息Service
        ///// </summary>
        //private static Service.CouponOperatingService copSer = new Service.CouponOperatingService();

        /// <summary>
        /// 卡券模板Service
        /// </summary>
        private static CardVoucherRuleService cvrRuleSer = new CardVoucherRuleService();

        /// <summary>
        /// 卡券信息Service
        /// </summary>
        private static CardVoucherInfoService cvrInfoSer = new CardVoucherInfoService();

        /// <summary>
        /// 撤销核销列表
        /// </summary>
        //private static VerCancelRecordService cancelRecordSer = new VerCancelRecordService();

        ///// <summary>
        ///// 券状态变更服务
        ///// </summary>
        //private static CouponsStateChangeService cscService = new CouponsStateChangeService();

        /// <summary>
        /// 任务服务
        /// </summary>
        private static UserExportTaskService uetService = new UserExportTaskService();

        #region 状态变更记录

        /// <summary>
        /// 卡券状态变更信息列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public ActionResult List(long mallId)
        {
            ViewBag.mallID = mallId;
            return View();
        }

        /// <summary>
        /// 卡券状态变更信息列表详细
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="jsFunc">方法</param>
        /// <param name="param">查询实体</param>
        /// <returns></returns>

        [CheckPermission(PermissionList.cv_StateChangeList)]
        public async Task<ActionResult> ListView(long mallId, string jsFunc, SelCouponOpParam param)
        {
            //long cviid = 0;
            //if (!string.IsNullOrEmpty(param.VCode))
            //{
            //    var findInfoEn = await cvrInfoSer.GetCVIIDByVCode(mallId, param.VCode);
            //    if (findInfoEn != null)
            //    {
            //        cviid = findInfoEn.ID;
            //    }
            //}
            //var itemTuple = await copSer.GetList_Async(mallId: mallId, cvrName: param.Name, vcode: param.VCode, cviid: cviid, changeType: param.ChangType, startDate: param.StartTime, endDate: param.EndTime, pageIndex: param.PageIndex, pageSize: param.PageSize);

            //if (itemTuple.Item1.Count > 0)
            //{
            //    var ruleIDList = itemTuple.Item1.Where(x => x.CardVoucherRuleID != 0).Select(x => x.CardVoucherRuleID).ToList();
            //    if (ruleIDList.Count > 0)
            //    {
            //        ViewBag.CouponRuleList = await cvrRuleSer.GetListByIDList(idList: ruleIDList);
            //    }
            //    var couponIDlist = itemTuple.Item1.Select(x => x.CardVoucherInfoID).ToList();
            //    if (couponIDlist.Count > 0)
            //    {
            //        ViewBag.CouponInfoList = await cvrInfoSer.GetByIDList(idList: couponIDlist);
            //    }
            //}

            //ViewBag.List = itemTuple.Item1;
            //ViewBag.pager = new Pager().GetJumperForAjax(param.PageIndex, param.PageSize, itemTuple.Item2, jsFunc + "({0})");

            return View();
        }

        #endregion

        #region 撤销核销
        /// <summary>
        /// 撤销核销列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public ActionResult CancelList(long mallId)
        {
            ViewBag.mallID = mallId;

            return View();
        }
        /// <summary>
        /// 撤销核销列表
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="jsFunc">方法</param>
        /// <param name="param">查询参数</param>
        /// <returns></returns>

        [CheckPermission(PermissionList.cv_CancelList)]
        public async Task<ActionResult> CancelListView(long mallId, string jsFunc, SelCancelRecordParam param)
        {
            //var itemTuple = await cancelRecordSer.GetList_Async(mallId: mallId, name: param.Name, vcode: param.VCode, userPhone: param.Mobile, nickName: param.NickName, operatorName: param.OperatorName, startTime: param.StartTime, endTime: param.EndTime, pageIndex: param.PageIndex, pageSize: param.PageSize);
            //ViewBag.List = itemTuple.Item1;
            //ViewBag.pager = new Pager().GetJumperForAjax(param.PageIndex, param.PageSize, itemTuple.Item2, jsFunc + "({0})");
            return View();
        }

        /// <summary>
        /// 判断券码是否已经被使用
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="vcode">券码</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CancelWriteOff)]
        public async Task<JsonResult> CheckCoupon(long mallId, string vcode)
        {
            var findInfoEn = await cvrInfoSer.GetCVIIDByVCode(mallId, vcode);
            if (findInfoEn == null)
            {
                return Json(new { Code = Enum.Code.Failure, Message = "卡券和商场不匹配" });
            }
            var param = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelVerifiParam();
            param.ChangeChannel =Mc.CouponCenter.Enum.CouponChangeChannelV2.MP;
            param.ChangePeople = Identity.CMSUser.Name;
            param.ChangePeopleID = Identity.CMSUser.ID;
            param.ChangePlatform = Mc.CouponCenter.Enum.CouponChangePlatformV2.Web;
            param.IsAllowCouponConfig = true;
            var couponInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam>();
            var couponInfoParam = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam();
            couponInfoParam.CancelDesc = "";
            couponInfoParam.MallID = mallId;
            couponInfoParam.ShopID = ShopID;
            //couponInfoParam.UserID = findInfoEn.UserID;
            couponInfoParam.VCode = vcode;
            couponInfoList.Add(couponInfoParam);
            param.CouponInfoList = couponInfoList;
            var cancelVer=await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelVerifiCheck(param);
            if(cancelVer.Code== Coupon.API.ClientCode.APIClientCode.Success && cancelVer.Data!=null && cancelVer.Data.CouponInfoList != null)
            {
                var cancelResult = cancelVer.Data.CouponInfoList.FirstOrDefault();
                if (cancelResult.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    return Json(new { Code = Enum.Code.Success, Data = findInfoEn, optime = findInfoEn.OperatorTime.ToString("yyyy-MM-dd HH:mm:ss") });
                }
                else
                {
                    return Json(new { Code = Enum.Code.Failure, Message = cancelResult.Msg });
                }
            }
            else
            {
                return Json(new { Code = Enum.Code.Failure, Message = cancelVer.Message });
            }
            //var responseCheck = await cvrInfoSer.CheckVCode(vcode: vcode, mallID: mallId);
            ////查询该券的状态变更记录
            ////var list = await copSer.GetListByVCode(mallId: mallId, vcode: vcode,pageIndex:1,pageSize:Int32.MaxValue);

            //if (responseCheck.Code == Enum.Code.Success)
            //{
            //    return Json(new { Code = Enum.Code.Failure, Message = "该券尚未核销，可直接使用！" });
            //}
            //else if (responseCheck.Code == Enum.Code.DataEmpty)
            //{
            //    return Json(new { Code = Enum.Code.Failure, Message = "券码不存在！" });
            //}
            //else if (responseCheck.Code == Enum.Code.Used)
            //{
            //    return Json(new { Code = Enum.Code.Success, Data = findInfoEn, optime = findInfoEn.OperatorTime.ToString("yyyy-MM-dd HH:mm:ss") });
            //}
            //else
            //{
            //    return Json(new { Code = Enum.Code.Failure, Message = responseCheck.Code.Description() });
            //}
        }

        /// <summary>
        /// 分页
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="vcode"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ActionResult> CheckCouponListView(long mallId, string vcode, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            ////查询该券的状态变更记录
            //var tupleItem = await copSer.GetListByVCode(mallId: mallId, vcode: vcode, pageIndex: pageIndex, pageSize: pageSize);

            //ViewBag.List = tupleItem.Item1;
            //ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, tupleItem.Item2, jsFunc + "({0})");

            return View();
        }

        /// <summary>
        /// 撤销核销
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CancelWriteOff)]
        public async Task<JsonResult> ResetCoupon(CancelRecordParam param)
        {
            var cancelParam = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelVerifiParam();
            cancelParam.ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.MP;
            cancelParam.ChangePeople = Identity.CMSUser.Name;
            cancelParam.ChangePeopleID = Identity.CMSUser.ID;
            cancelParam.ChangePlatform = Mc.CouponCenter.Enum.CouponChangePlatformV2.Web;
            cancelParam.IsAllowCouponConfig = true;
            var couponInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam>();
            var couponInfoParam = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam();
            couponInfoParam.CancelDesc = param.CancelDesc;
            couponInfoParam.CancelTypeList = param.CancelTypeList.Select<CancelType, Mc.CouponCenter.Enum.CancelType>(x => (Mc.CouponCenter.Enum.CancelType)x).ToList(); ;
            couponInfoParam.MallID = param.MallID;
            couponInfoParam.ShopID = ShopID;
            couponInfoParam.UserID=param.UserID;
            couponInfoParam.VCode = param.VCode ;
            couponInfoList.Add(couponInfoParam);
            cancelParam.CouponInfoList = couponInfoList;

            var cancelResult=await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelVerifi(cancelParam);
            if(cancelResult.Code== Coupon.API.ClientCode.APIClientCode.Success)
            {
                if(cancelResult.Data!= null && cancelResult.Data.CouponInfoList != null && cancelResult.Data.CouponInfoList.Count>0)
                {
                    var cancelItemResult = cancelResult.Data.CouponInfoList.FirstOrDefault();
                    if(cancelItemResult.Code== Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        return Json(new { Code = Enum.Code.Success });
                    }
                    else
                    {
                        return Json(new { Code = Enum.Code.Failure, Message = cancelItemResult.Msg });
                    }
                }
                else
                {
                    return Json(new { Code = Enum.Code.Failure, Message = "撤销核销失败" });
                }
            }
            else
            {
                return Json(new { Code = Enum.Code.Failure, Message = cancelResult.Message });
            }

            #region  之前调用

            //#region 拼接撤销核销参数
            //CancelVerificationParam cparam = new CancelVerificationParam();
            //cparam.ChangeChannel = CouponChangeChannel.MP;
            //cparam.ChangePeopleID = Identity.CMSUser.ID;
            //cparam.ChangePeople = Identity.CMSUser.Name;
            //cparam.ChangePlatform = CouponChangePlatform.MP;
            //cparam.IsAllowCouponConfig = true;//使用商场配置

            //CouponInfo_CancelVerification_Param cancelVer = new CouponInfo_CancelVerification_Param();
            //cancelVer.MallID = param.MallID;
            //cancelVer.CancelDesc = param.CancelDesc;
            //cancelVer.CancelTypeList = param.CancelTypeList;
            //cancelVer.UserID = param.UserID;
            //cancelVer.VCode = param.VCode;

            //List<CouponInfo_CancelVerification_Param> couponInfoList = new List<CouponInfo_CancelVerification_Param>();
            //couponInfoList.Add(cancelVer);
            //cparam.CouponInfoList = couponInfoList;
            //#endregion
            //var cancelResponse = await cscService.CancelVerification(cparam, 50);
            //if (cancelResponse.Code == Code.Success)
            //{
            //    if (cancelResponse.Data != null && cancelResponse.Data.CouponInfoList.Count > 0)
            //    {
            //        var result = cancelResponse.Data.CouponInfoList[0];
            //        if (result.Code == Code.Success)
            //        {
            //            return Json(new { Code = Enum.Code.Success });
            //        }
            //        else
            //        {
            //            return Json(new { Code = Enum.Code.Failure, Message = result.Msg });
            //        }
            //    }
            //    else
            //    {
            //        return Json(new { Code = Enum.Code.Failure, Message = "调用接口错误" });
            //    }

            //    //return Json(new { Code = Enum.Code.Success });
            //}
            //else
            //{
            //    return Json(new { Code = Enum.Code.Failure, Message = cancelResponse.Message });
            //}
            #endregion 
        }

        #endregion

        #region 撤销核销列表导出

        public async Task<JsonResult> CancelListExport(SelCancelRecordParam param)
        {
            if (currentUser != null && currentUser.ID > 0 && MallID > 0)
            {
                var minute = WebConfig.Search_Minute;
                if (IsInt(minute))
                {
                    var _minute = Convert.ToInt32(minute);
                    var conditions = new BsonDocument();

                    #region 拼接条件

                    conditions.Add(nameof(VerCancelRecord.MallID), MallID);

                    if (!string.IsNullOrEmpty(param.Name))
                    {
                        conditions.Add(nameof(VerCancelRecord.Name), param.Name);
                    }
                    if (!string.IsNullOrEmpty(param.VCode))
                    {
                        conditions.Add(nameof(VerCancelRecord.VCode), param.VCode);
                    }
                    if (!string.IsNullOrEmpty(param.Mobile))
                    {
                        conditions.Add(nameof(VerCancelRecord.Mobile), param.Mobile);
                    }
                    if (!string.IsNullOrEmpty(param.NickName))
                    {
                        conditions.Add(nameof(VerCancelRecord.Name), param.NickName);
                    }
                    if (!string.IsNullOrEmpty(param.OperatorName))
                    {
                        conditions.Add(nameof(VerCancelRecord.Name), param.OperatorName);
                    }
                    if (param.StartTime.HasValue && param.EndTime.HasValue)
                    {
                        var bson = BsonDocument.Parse("{ \"$gte\" : new Date(\"" + param.StartTime.Value.Date + "\"), \"$lt\" : new Date(\"" + param.EndTime.Value.Add(new TimeSpan(23, 59, 59)) + "\") }");
                        conditions.Add(nameof(VerCancelRecord.CreateTime), bson);
                    }
                    #endregion

                    #region 查询条件是否在限定时间内再次查询

                    bool flag = await uetService.GetByTimeSlot(currentUser.ID, conditions.ToJson(), _minute, Enum.ExportTaskType.CancelList);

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
                        entity.ExportTaskType = ExportTaskType.CancelList;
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
    }
}
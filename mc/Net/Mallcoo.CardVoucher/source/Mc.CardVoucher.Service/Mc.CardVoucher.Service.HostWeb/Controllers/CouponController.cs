using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.Service.HostCore.Controllers
{
    /// <summary>
    /// 券控制器
    /// </summary>
    public class CouponController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 卡券模板信息服务
        /// </summary>
        private static CardVoucherRuleService cvrService = new CardVoucherRuleService();

        /// <summary>
        /// 卡券信息服务
        /// </summary>
        private static CardVoucherInfoService cviService = new CardVoucherInfoService();

        ///// <summary>
        ///// 核销统计服务
        ///// </summary>
        //private static VerifyStatisticsService vsService = new VerifyStatisticsService();

        /// <summary>
        /// 卡券系统配置服务
        /// </summary>
        private static CouponConfigService ccService = new CouponConfigService();

        ///// <summary>
        ///// 短信服务
        ///// </summary>
        //private static SMSService smsService = new SMSService();

        ///// <summary>
        ///// 修改微信审核状态任务服务
        ///// </summary>
        //private static WXUpdateCheckStateTaskService wxucstService = new WXUpdateCheckStateTaskService();

        /// <summary>
        /// 投放管理服务
        /// </summary>
        private static PutInCouponManageService picmService = new PutInCouponManageService();


        #endregion

        //#region 校验VCode

        ///// <summary>
        ///// 校验VCode
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Obsolete("废弃，改到卡券2.0")]
        //public Task<Response<CheckVCodeModel>> CheckVCode(CheckVCodeParam param)
        //{
        //    return cviService.CheckVCode(param.vcode, param.mallID, param.shopID);
        //}

        //#endregion

        //#region 券核销

        ///// <summary>
        ///// 券核销
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Obsolete("废弃，改到卡券2.0")]
        //public async Task<Response> Verification(VerificationParam param)
        //{
        //    var data = await cviService.Verification(param.operatorShopID, param.operatorShopName, param.operatorMallID, param.operatorMallName, param.operatorID, param.operatorName, param.mallID, param.vcode, param.mobile, param.verificationSource);
        //    return data.Item1;
        //}

        //#endregion

        //#region 获取用户在商场的核销统计数据

        ///// <summary>
        ///// 获取用户在商场的核销统计数据
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="userID">用户ID</param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<Response<VerifyStatisticsModels>> GetUserToMallVerifyStatistics(GetUserToMallVerifyStatisticsParam param)
        //{
        //    return new Response<VerifyStatisticsModels>() { Code = Code.Success, Message = Code.Success.Description(), Data = await vsService.GetUserToMallVerifyStatistics(param.mallID, param.userID) };
        //}

        //#endregion

        //#region 查询用户在商户的每日核销统计数据

        ///// <summary>
        ///// 查询用户在商户的每日核销统计数据
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<Response<VerifyStatisticsModels>> GetDailyUserToShopVerifyStatistics(GetDailyUserToShopVerifyStatisticsParam param)
        //{
        //    return new Response<VerifyStatisticsModels>() { Code = Code.Success, Message = Code.Success.Description(), Data = await vsService.GetDailyUserToShopVerifyStatistics(param.mallID, param.userID, param.shopID) };
        //}

        //#endregion

        //#region 修改微信审核状态

        ///// <summary>
        ///// 修改微信审核状态
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<Response> UpdateWXCheckState(UpdateWXCheckStateParam param)
        //{
        //    Response response = new Response();
        //    try
        //    {
        //        if (param.mallID < 1 || string.IsNullOrWhiteSpace(param.wxCardID))
        //        {
        //            response.Code = Code.ParameterError;
        //            response.Message = Code.Success.Description();
        //            return response;
        //        }
        //        var cvr = await cvrService.GetByWXCardID(param.mallID, param.wxCardID);
        //        //if (cvr == null)
        //        //{



        //        await wxucstService.Add(new WXUpdateCheckStateTask()
        //        {
        //            WXCardID = param.wxCardID,
        //            MallID = param.mallID,
        //            WXCheckState = param.wxCheckState,
        //            CreateTime = DateTime.Now,
        //            State = CompletionStatus.NotCompletion
        //        });
        //        //}

        //        await cvrService.UpdateWXCheckState(param.mallID, param.wxCardID, param.wxCheckState);
        //        response.Code = Code.Success;
        //        response.Message = Code.Success.Description();
        //        return response;
        //    }
        //    catch (Exception)
        //    {
        //        response.Code = Code.ServiceError;
        //        response.Message = Code.ServiceError.Description();
        //        return response;
        //        throw;
        //    }
        //}

        //#endregion

        //#region 微信修改领取状态

        ///// <summary>
        ///// 微信修改领取状态
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public Task<Response> WXUpdateReceiveState(WXUpdateReceiveStateParam param)
        //{
        //    return cviService.WXUpdateReceiveState(param.vcode, param.wxCardID, param.mallID);
        //}

        //#endregion

        //#region 修改领取状态

        ///// <summary>
        ///// 修改领取状态
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //public Task<Response> UpdateReceiveState(UpdateReceiveStateParam param)
        //{
        //    return cviService.UpdateReceiveState(param.vcode, param.cvrID, param.mallID);
        //}

        //#endregion

        //#region 微信删除券

        ///// <summary>
        ///// 微信删除券
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public Task<Response> WXDeleteCoupon(WXDeleteCouponParam param)
        //{
        //    return cviService.Delete(param.vcode, param.wxCardID, param.mallID);
        //}

        //#endregion

        #region 删除券

        ///// <summary>
        ///// 删除券
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public Task<Response> DeleteCoupon(DeleteCouponParam param)
        //{
        //    return cviService.Delete(param.vcode, param.cvrID, param.mallID);
        //}

        #endregion

        //#region 操作卡券系统配置

        ///// <summary>
        ///// 操作卡券系统配置
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public Task<Response> OperatingCouponConfig(OperatingCouponConfigParam param)
        //{
        //    CouponConfig cc = new CouponConfig();
        //    cc.IsVerifyPhone = param.isVerifyPhone;
        //    cc.IsWXAPN = param.isWXAPN;
        //    cc.IsWXCoupon = false;
        //    cc.MallID = param.mallID;
        //    cc.TypeList = param.typeList;
        //    cc.IsAllowCancelRecord = param.IsAllowCancelRecord;
        //    cc.AllowRevokeCount = param.AllowRevokeCount;
        //    cc.AllowRevokeHours = param.AllowRevokeHours;
        //    return ccService.Operating(cc);
        //}

        //#endregion

        //#region 获取商场关于卡券系统的配置信息
        ///// <summary>
        ///// 获取商场关于卡券系统的配置信息
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public Task<Response<CouponConfigModel>> GetCouponConfig(GetCouponConfigParam param)
        //{
        //    return ccService.Get(param.mallID);
        //}

        //#endregion

        #region 猫管家已核销列表查询

        ///// <summary>
        ///// 猫管家已核销列表查询
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public Task<Response<Tuple<List<ContractModel.CouponInfoModel>, long>>> GetVerifyList(GetVerifyListParam param)
        //{
        //    return cviService.GetVerifyList(param.mallID, param.userID, param.pageSize, param.pageIndex);
        //}

        #endregion

        #region 验证短信验证码正确性【已删除】

        ///// <summary>
        ///// 验证短信验证码正确性
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="mobile">手机号码</param>
        ///// <param name="vcode">验证码</param>
        ///// <param name="smsType">验证码类型</param>
        ///// <returns></returns>
        //[HttpPost]
        //public Task<Response> CheckSMSCode(long mallID, string mobile, string vcode, SMSType smsType)
        //{
        //    return smsService.CheckSMSCode(mallID, mobile, vcode, smsType);
        //}

        #endregion

        #region 发送短信验证码【已删除】

        ///// <summary>
        ///// 发送短信验证码
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="mobile">手机号码</param>
        ///// <param name="smsType">验证码类型</param>
        ///// <returns></returns>
        //[HttpPost]
        //public Task<Response> SendSMSCode(long mallID, string mobile, SMSType smsType)
        //{
        //    return smsService.SendSMSCode(mallID, mobile, smsType);
        //}

        #endregion

        //#region 初始化投放券

        ///// <summary>
        ///// 初始化投放券
        ///// </summary>
        ///// <param name="picList"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Obsolete]
        //public async Task<Response<Dictionary<long, Response<long>>>> InitPutIn(List<PutInCoupon> picList)
        //{
        //    var apiResult = await cviService.InitPutIn(picList);
        //    var result = new Response<Dictionary<long, Response<long>>>();
        //    var dic = new Dictionary<long, Response<long>>();
        //    foreach (var item in apiResult.Data)
        //    {
        //        var respose = new Response<long>();
        //        respose.Code = item.Value.Code;
        //        respose.Message = item.Value.Message;
        //        respose.Data = Convert.ToInt64(item.Value.Data);
        //        dic.Add(Convert.ToInt64(item.Key), respose);
        //    }
        //    result.Code = apiResult.Code;
        //    result.Message = apiResult.Message;
        //    result.Data = dic;
        //    return result;
        //}

        //#endregion

        //#region 初始化投放券V2

        ///// <summary>
        ///// 初始化投放券
        ///// </summary>
        ///// <param name="picList"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Obsolete("废弃，改到卡券2.0")]
        //public Task<Response<Dictionary<string, Response<long>>>> InitPutInV2(List<PutInCoupon> picList)
        //{
        //    return cviService.InitPutIn(picList);
        //}

        //#endregion

        //#region 操作投放库存

        ///// <summary>
        ///// 操作投放库存 [必填字段：券模板ID、投放ID、商场ID、库存、每人最多领取多少、每日至多领取多少、是否开启每人无限领取、是否开启每日无限领取、操作人ID、操作人名称]
        ///// </summary>
        ///// <param name="picList">投放集合</param>
        ///// <returns></returns>
        //[HttpPost]
        //[Obsolete("废弃，改到卡券2.0")]
        //public Task<Response<Dictionary<long, Response>>> OperatingPutInStoreCount(List<PutInCoupon> picList)
        //{
        //    return cviService.OperatingPutInStoreCount(picList);
        //}

        //#endregion

        //#region 获取券模板集合

        ///// <summary>
        ///// 获取券模板集合【券模板ID必须有值，投放ID为选填如果没有投放ID着不查询对应的投放库存信息】
        ///// </summary>
        ///// <param name="crimList">券模板集合</param>
        ///// <returns></returns>
        //[HttpPost]
        //public Task<Response<List<ContractModel.CouponRuleInfoModel>>> GetCouponRuleList(List<ContractModel.CouponRuleInfoModel> crimList)
        //{
        //    return cvrService.GetCouponRuleList(crimList, WebConfig.Site_i1);
        //}

        //#endregion

        //#region 重置投放的库存

        ///// <summary>
        ///// 重置投放的库存
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Obsolete("废弃，改到卡券2.0")]
        //public Task<Response> ResettingPutInStock(ResettingPutInStockParam param)
        //{
        //    return cvrService.ResettingPutInStock(param.id, param.mallID, param.userID, param.userName);
        //}

        //#endregion

        //#region 获取可以显示在前台的卡券模板集合【C端接口】

        ///// <summary>
        ///// 获取可以显示在前台的卡券模板集合【C端接口】
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public Task<Response<List<ContractModel.DTO.Lapp.CouponRuleInfoModel>>> GetCouponRuleList_Lapp(GetCouponRuleList_LappParam param)
        //{
        //    return picmService.GetCouponRuleList(param.mallID, param.userID, param.idList);
        //}

        //#endregion

        //#region 获取当前用户和对应商场下的某个票券【C端接口】

        ///// <summary>
        ///// 获取当前用户和对应商场下的某个票券【C端接口】
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public Task<Response<ContractModel.DTO.Lapp.CouponInfoModel>> GetMallByUser_Lapp(GetMallByUser_LappParam param)
        //{
        //    return cviService.GetMallByUser(param.mallID, param.userID, param.cviID);
        //}

        //#endregion

        #region 商户口令核销【C端接口】【已删除】

        ///// <summary>
        ///// 商户口令核销【C端接口】
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="mallName">商场名称</param>
        ///// <param name="shopID">商户ID</param>
        ///// <param name="shopName">商户名称</param>
        ///// <param name="vcode">验证码</param>
        ///// <param name="password">口令</param>
        ///// <returns></returns>
        //[HttpPost]
        //public Task<Response> ShopPasswordVerification_Lapp(long mallID, string mallName, long shopID, string shopName, string vcode, string password)
        //{
        //    return cviService.ShopPasswordVerification(mallID, mallName, shopID, shopName, vcode, password);
        //}

        #endregion

        #region 获取用户卡券集合【C端接口】

        /// <summary>
        /// 获取用户卡券集合【C端接口】
        /// </summary>
        /// <param name="cscm">券收索条件</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Response<Tuple<List<ContractModel.DTO.Lapp.CouponInfoModel>, long>>> GetUserCouponByMallList_Lapp(ContractModel.DTO.Lapp.CouponSearchCriteriaRequest cscm)
        {
            //return await cviService.GetUserCouponByMallList(cscm);
            return new Response<Tuple<List<ContractModel.DTO.Lapp.CouponInfoModel>, long>>() { Code = Code.Success, Message = Code.Success.Description() };
        }

        #endregion

        //#region 领券【C端接口】

        ///// <summary>
        ///// 领券【C端接口】
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Obsolete("废弃，改到卡券2.0")]
        //public Task<Response<ContractModel.DTO.Lapp.CouponInfoModel>> GetCoupon_Lapp(GetCouponParam param)
        //{
        //    return cviService.GetCoupon(param.mallID, param.picmID, param.userID, param.userName, param.nickName, param.cardNo, param.mobile, param.getType, param.receiveState, param.traceID, param.bussinessID);
        //}

        //#endregion

        //#region 多券领取接口【C端接口】

        ///// <summary>
        ///// 多券领取接口【C端接口】
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Obsolete("废弃，改到卡券2.0")]
        //public async Task<Response<List<Response<ContractModel.DTO.Lapp.CouponInfoModel>>>> GetMultiCoupon_Lapp(GetMultiCoupon_LappParam param)
        //{
        //    var response = new Response<List<Response<ContractModel.DTO.Lapp.CouponInfoModel>>>();

        //    response.Code = Code.Success;
        //    response.Message = response.Code.Description();
        //    response.Data = new List<Response<ContractModel.DTO.Lapp.CouponInfoModel>>();
        //    if (param.IsTraceID)
        //    {
        //        foreach (var item in param.PicmIDAndTraceID)
        //        {
        //            response.Data.Add(await cviService.GetCoupon(param.mallID, item.Value, param.userID, param.userName, param.nickName, param.cardNo, param.mobile, param.getType, param.receiveState, item.Key, param.bussinessID));
        //        }
        //    }
        //    else
        //    {
        //        if (param.picmIDList.GroupBy(g => g).Any(g => g.Count() > 1))
        //        {
        //            response.Code = Code.ParameterError;
        //            response.Message = response.Code.Description();
        //            response.Data = new List<Response<ContractModel.DTO.Lapp.CouponInfoModel>>();
        //        }
        //        foreach (var item in param.picmIDList)
        //        {
        //            response.Data.Add(await cviService.GetCoupon(param.mallID, item, param.userID, param.userName, param.nickName, param.cardNo, param.mobile, param.getType, param.receiveState, Guid.NewGuid().ToString(), param.bussinessID));
        //        }
        //    }

        //    return response;
        //}

        //#endregion

        //#region 获取商场下用户历史券数据【C端接口】

        ///// <summary>
        ///// 获取商场下用户历史券数据【C端接口】
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public Task<Response<Tuple<List<ContractModel.DTO.Lapp.CouponInfoModel>, long>>> GetUserHistoryCoupon_Lapp(GetUserHistoryCoupon_LappParam param)
        //{
        //    return cviService.GetUserHistoryCoupon(param.mallID, param.uid, param.Type, param.pageSize, param.minID);
        //}

        //#endregion

        //#region 轻应用删除券【C端接口】

        ///// <summary>
        ///// 轻应用删除券【C端接口】
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public Task<Response> DeleteCoupon_Lapp(DeleteCoupon_LappParam param)
        //{
        //    return cviService.Delete(param.cviID, param.uid);
        //}

        //#endregion

        //#region 获取某商场下用户指定的券【C端接口】

        ///// <summary>
        ///// 获取某商场下用户指定的券【C端接口】
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public Task<Response<List<ContractModel.DTO.Lapp.CouponInfoModel>>> GetUserAppointCouponList_Lapp(GetUserAppointCouponList_LappParam param)
        //{
        //    var listOfStrings = param.idList.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries).ToList();
        //    List<long> listOfInts = listOfStrings.Select<string, long>(x => Convert.ToInt64(x)).ToList();
        //    return cviService.GetUserAppointCouponList(listOfInts, param.mallID, param.uid);
        //}

        //#endregion

        //#region 获取业态与商户信息【C端接口】

        ///// <summary>
        ///// 获取业态与商户信息【C端接口】
        ///// </summary>
        ///// <param name="cvrID">券模板ID</param>
        ///// <returns></returns>
        //[HttpPost]
        //public Task<Response<List<ContractModel.DTO.Lapp.ShopAndCommercialTypeModel>>> GetShopAndCommercialType_Lapp(GetShopAndCommercialType_LappParam param)
        //{
        //    return cviService.GetShopAndCommercialType(param.cvrID);
        //}

        //#endregion

        //#region C端口令核销【C端接口】

        ///// <summary>
        ///// C端口令核销【C端接口】
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public Task<Response> PasswordVerification_Lapp(PasswordVerification_LappParam param)
        //{
        //    return cviService.PasswordVerification(param.mallID, param.mallName, param.vcode, param.password, param.uid, param.verificationSource);
        //}

        //#endregion

        #region 通过商场ID+商户ID集合查询券模板接口

        /// <summary>
        /// 通过商场ID+商户ID集合查询券模板接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<Response<List<CouponCardVoucherRuleModel>>> GetCVRByMallIDAndShopIDList(CouponCardVoucherRuleSearchParam param)
        {
            return cvrService.GetCVRByMallIDAndShopIDList(param);

        }

        #endregion

        //#region 券合并接口[券合并操作(把某个人的券全部给另外一个人)]

        ///// <summary>
        ///// 券合并接口[券合并操作(把某个人的券全部给另外一个人)]
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public Task<Response> CouponMerge(CouponMergeSearchParam param)
        //{
        //    return cviService.CouponMerge(param);
        //}

        //#endregion

        //#region 事务ID查券接口

        ///// <summary>
        ///// 事务ID查券接口
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public Task<Response<List<CouponInfoBuyModel>>> GetCouponListByBussinessID_Lapp(GetCouponListByBussinessID_LappParam param)
        //{
        //    return cviService.GetMallAndBussinessID(param.MallID, param.UID, param.BussinessID);
        //}

        //#endregion

        //#region 通过商场ID+券模板ID查询券模板接口

        ///// <summary>
        ///// 通过商场ID+券模板ID查询券模板接口
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public Task<Response<CouponCVRModel>> GetCVRByMallIDAndID(CouponCVRSearchParam param)
        //{
        //    return cvrService.GetCVRByMallIDAndID(param);
        //}

        //#endregion

        //#region 通过(商场ID+券模板ID)集合查询券模板接口

        ///// <summary>
        ///// 通过商场ID+券模板ID查询券模板接口
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<Response<List<Response<CouponCVRModel>>>> GetCVRByMallIDAndIDList(List<CouponCVRSearchParam> param)
        //{
        //    var response = new Response<List<Response<CouponCVRModel>>>();

        //    response.Code = Code.Success;
        //    response.Message = response.Code.Description();
        //    response.Data = new List<Response<CouponCVRModel>>();
        //    foreach (var item in param)
        //    {
        //        response.Data.Add(await cvrService.GetCVRByMallIDAndID(item));

        //    }
        //    return response;
        //}

        //#endregion

        //#region 卡券领取撤销接口

        ///// <summary>
        ///// 卡券领取撤销接口
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Obsolete("废弃，改到卡券2.0")]
        //public Task<Response> CouponGetCancelByBussinessID(CouponGetCancelByBussinessIDParam param)
        //{
        //    return cviService.CouponGetCancelByBussinessID(param.MallID, param.UID, param.BussinessID, param.ChangeChannel, param.ChangePeopleID, param.ChangePeople, param.ChangePlatform);
        //}

        //#endregion

        //#region 检查是否可以团购撤销

        ///// <summary>
        ///// 检查是否可以团购撤销
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Obsolete("废弃，改到卡券2.0")]
        //public Task<Response> CheckGroupbuyCancel(CheckGroupbuyCancelParam param)
        //{
        //    return cviService.CheckGroupbuyCancel(param.MallID, param.UID, param.BussinessID);
        //}

        //#endregion

        //#region 更新券状态接口

        ///// <summary>
        ///// 更新券状态接口
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Obsolete("废弃，改到卡券2.0")]
        //public Task<Response> UpdateCouponState(UpdateCouponStateParam param)
        //{
        //    return cviService.UpdateCouponState(param.MallID, param.UID, param.BussinessID, param.State, param.ChangeChannel, param.ChangePeopleID, param.ChangePeople, param.ChangePlatform);
        //}

        //#endregion

        //#region 通过投放ID集合查询券投放接口[接口]

        ///// <summary>
        ///// 通过投放ID集合查询券投放接口
        ///// </summary>
        ///// <param name="picmlst"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public Task<Response<List<PutInCouponManage>>> GetPutInCouponManage(List<long> picmlst)
        //{
        //    return picmService.GetPutInCouponManage(picmlst);
        //}

        //#endregion

    }
}

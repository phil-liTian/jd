using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1;
using Mc.Coupon.API.ContractModel.DTO.V1.LifeCycle;
using Mc.Coupon.API.ContractModel.DTO.V1.MPPut;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCVR;
using Mc.Coupon.API.ContractModel.DTO.V1.Rule;
using Mc.Coupon.API.ContractModel.DTO.V1.Statistics;
using Mc.Coupon.API.ContractModel.DTO.V2.OperatingCoupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Client.V1
{
    /// <summary>
    /// 券接口客户端
    /// </summary>
    public partial class CouponAPIClient
    {
        #region 接口测试
        /// <summary>
        /// 接口测试
        /// </summary>
        /// <returns></returns>
        public string TestInvoke()
        {
            return _client.Get<string>(APIUrl.TestInvoke);
        }
        #endregion

        #region 发券

        /// <summary>
        /// 发券【异步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns>可能会返回的Code有：1、3、7、625、638、670、671、70001</returns>
        public Task<APIResponse<List<SendCouponModel>>> SendCoupon(SendCouponParam param)
        {
            return _client.PostAsync<object, APIResponse<List<SendCouponModel>>>(APIUrl.SendCoupon, param);
        }

        /// <summary>
        /// 发券【同步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns>可能会返回的Code有：1、3、7、625、638、670、671、70001</returns>
        public APIResponse<List<SendCouponModel>> SendCouponSync(SendCouponParam param)
        {
            return _client.Post<object, APIResponse<List<SendCouponModel>>>(APIUrl.SendCoupon, param);
        }

        #endregion

        #region 券核销

        /// <summary>
        /// 券核销【异步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns>可能会返回的Code有：1、3、7、615、616、617、626、641、7002、7003、7004</returns>
        public Task<APIResponse<UseCouponModel>> Use(UseCouponParam param)
        {
            return _client.PostAsync<object, APIResponse<UseCouponModel>>(APIUrl.UseCoupon, param);
        }

        /// <summary>
        /// 券核销【同步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns>可能会返回的Code有：1、3、7、615、616、617、626、641、7002、7003、7004</returns>
        public APIResponse<UseCouponModel> UseSync(UseCouponParam param)
        {
            return _client.Post<object, APIResponse<UseCouponModel>>(APIUrl.UseCoupon, param);
        }

        #endregion

        #region 校验VCode

        /// <summary>
        /// 校验VCode【同步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns>可能会返回的Code有：1、3、7、616、617、626、642、7500、7501、7503、7502</returns>
        public APIResponse<CheckVCodeModel> CheckVCodeSync(CheckVCodeParam param)
        {
            return _client.Post<object, APIResponse<CheckVCodeModel>>(APIUrl.CheckVCode, param);
        }

        /// <summary>
        /// 校验VCode【异步方法】
        /// </summary>
        /// <param name="param"></param>
        /// <returns>可能会返回的Code有：1、3、7、616、617、626、642、7500、7501、7503、7502</returns>
        public Task<APIResponse<CheckVCodeModel>> CheckVCode(CheckVCodeParam param)
        {
            return _client.PostAsync<object, APIResponse<CheckVCodeModel>>(APIUrl.CheckVCode, param);
        }

        #endregion

        #region 券合并

        /// <summary>
        /// 券合并【同步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns>可能会返回的Code有：1、3</returns>
        public APIResponse<int> Merge(MergeParam param)
        {
            return _client.Post<object, APIResponse<int>>(APIUrl.Merge, param);
        }

        /// <summary>
        /// 券合并【同步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns>可能会返回的Code有：1、3</returns>
        [Obsolete("废弃，换成MergeAsync")]
        public Task<APIResponse<int>> MergeSync(MergeParam param)
        {
            return _client.PostAsync<object, APIResponse<int>>(APIUrl.Merge, param);
        }

        /// <summary>
        /// 券合并【异步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns>可能会返回的Code有：1、3</returns>
        public async Task<APIResponse<int>> MergeAsync(MergeParam param)
        {
            return await _client.PostAsync<object, APIResponse<int>>(APIUrl.Merge, param);
        }

        #endregion

        #region 口令核销

        /// <summary>
        /// 口令核销【同步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns>可能会返回的Code有：1、2、3、7、615、616、617、626、633、634、641、7002、7004、7005、7006</returns>
        public APIResponse PasswordUse(PasswordUseParam param)
        {
            return _client.Post<object, APIResponse>(APIUrl.PasswordUse, param);
        }

        /// <summary>
        /// 口令核销【异步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns>可能会返回的Code有：1、2、3、7、615、616、617、626、633、634、641、7002、7004、7005、7006</returns>
        public Task<APIResponse> PasswordUseAsync(PasswordUseParam param)
        {
            return _client.PostAsync<object, APIResponse>(APIUrl.PasswordUse, param);
        }

        #endregion

        #region 删除券

        /// <summary>
        /// 删除券【逻辑删除】(目前只能删除已过期或者已经使用的，且删除之后C端不会展示出来)【同步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns>可能会返回的Code有：1、2、3</returns>
        public APIResponse Delete(DeleteParam param)
        {
            return _client.Post<object, APIResponse>(APIUrl.Delete, param);
        }

        /// <summary>
        /// 删除券【逻辑删除】(目前只能删除已过期或者已经使用的，且删除之后C端不会展示出来)【同步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns>可能会返回的Code有：1、2、3</returns>
        public Task<APIResponse> DeleteAsync(DeleteParam param)
        {
            return _client.PostAsync<object, APIResponse>(APIUrl.Delete, param);
        }

        #endregion

        #region 券冻结与解冻(恢复正常)

        /// <summary>
        /// 券冻结与解冻(恢复正常)【此接口执行的结果要么成功要么失败，不会存在部分成功的情况】【同步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns>可能会返回的Code有：1、2、3、6、649</returns>
        public APIResponse FreezeAndThaw(FreezeAndThawParam param)
        {
            return _client.Post<object, APIResponse>(APIUrl.FreezeAndThawAllSuccess, param);
        }

        /// <summary>
        /// 券冻结与解冻(恢复正常)【此接口执行的结果要么成功要么失败，不会存在部分成功的情况】【异步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns>可能会返回的Code有：1、2、3、6、649</returns>
        [Obsolete("废弃，换成FreezeAndThawAsync")]
        public Task<APIResponse> FreezeAndThawSync(FreezeAndThawParam param)
        {
            return _client.PostAsync<object, APIResponse>(APIUrl.FreezeAndThawAllSuccess, param);
        }

        /// <summary>
        /// 券冻结与解冻(恢复正常)【此接口执行的结果要么成功要么失败，不会存在部分成功的情况】【异步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns>可能会返回的Code有：1、2、3、6、649</returns>
        public async Task<APIResponse> FreezeAndThawAsync(FreezeAndThawParam param)
        {
            return await _client.PostAsync<object, APIResponse>(APIUrl.FreezeAndThawAllSuccess, param);
        }

        #endregion

        #region 券冻结与解冻(恢复正常)【V2】
        /// <summary>
        /// 券冻结与解冻(恢复正常)【V2】【支持部分成功或全部成功】【同步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns>可能会返回的Code有：1、2、3、6、649、677</returns>
        public APIResponse<FreezeAndThawV2Model> FreezeAndThawV2(FreezeAndThawV2Param param)
        {
            return _client.Post<object, APIResponse<FreezeAndThawV2Model>>(APIUrl.FreezeAndThaw, param);
        }

        /// <summary>
        /// 券冻结与解冻(恢复正常)【V2】【此接口执行的结果要么成功要么失败，不会存在部分成功的情况】【异步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns>可能会返回的Code有：1、2、3、6、649、677</returns>
        public async Task<APIResponse<FreezeAndThawV2Model>> FreezeAndThawV2Async(FreezeAndThawV2Param param)
        {
            return await _client.PostAsync<object, APIResponse<FreezeAndThawV2Model>>(APIUrl.FreezeAndThaw, param);
        }
        #endregion

        #region 领取指定券（将券从“未领取”状态，变更为“领取”状态）
        /// <summary>
        /// 领取指定券（将券从“未领取”状态，变更为“领取”状态）【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse ReceiveByVCode(ReceiveByVCodeParam request)
        {
            return _client.Post<object, APIResponse>(APIUrl.ReceiveByVCode, request);
        }

        /// <summary>
        /// 领取指定券（将券从“未领取”状态，变更为“领取”状态）【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse> ReceiveByVCodeAsync(ReceiveByVCodeParam request)
        {
            return await _client.PostAsync<object, APIResponse>(APIUrl.ReceiveByVCode, request);
        }
        #endregion

        #region 券撤销核销接口
        /// <summary>
        /// 券撤销核销【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<CancelVerifiModel>> CancelVerifi(CancelVerifiParam request)
        {
            return await _client.PostAsync<object, APIResponse<CancelVerifiModel>>(APIUrl.CancelVerifi, request);
        }

        /// <summary>
        /// 券撤销核销【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<CancelVerifiModel> CancelVerifiSync(CancelVerifiParam request)
        {
            return _client.Post<object, APIResponse<CancelVerifiModel>>(APIUrl.CancelVerifi, request);
        }

        /// <summary>
        /// 券撤销核销Check【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<CancelVerifiCheckModel>> CancelVerifiCheck(CancelVerifiParam request)
        {
            return await _client.PostAsync<object, APIResponse<CancelVerifiCheckModel>>(APIUrl.CancelVerifiCheck, request);
        }

        /// <summary>
        /// 券撤销核销Check【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<CancelVerifiCheckModel> CancelVerifiCheckSync(CancelVerifiParam request)
        {
            return _client.Post<object, APIResponse<CancelVerifiCheckModel>>(APIUrl.CancelVerifiCheck, request);
        }
        #endregion

        #region 券领取撤销接口（券作废）
        /// <summary>
        /// 券领取撤销【异步】
        /// 注：有主操作结果（本次的整体流程结果），每张券也有自己的操作结果（每张券实际的操作结果）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<CancelByBusinessIDModel>>> CancelByBusinessID(CancelByBusinessIDParam request)
        {
            return await _client.PostAsync<object, APIResponse<List<CancelByBusinessIDModel>>>(APIUrl.CancelByBusinessID, request);
        }

        /// <summary>
        /// 券领取撤销【同步】
        /// 注：有主操作结果（本次的整体流程结果），每张券也有自己的操作结果（每张券实际的操作结果）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<List<CancelByBusinessIDModel>> CancelByBusinessIDSync(CancelByBusinessIDParam request)
        {
            return _client.Post<object, APIResponse<List<CancelByBusinessIDModel>>>(APIUrl.CancelByBusinessID, request);
        }

        #endregion

        #region 券领取撤销接口（券作废）Check
        /// <summary>
        /// 券领取撤销（券作废）Check【单BusinessID】【异步】
        /// 注：有主操作结果（本次的整体流程结果），每张券也有自己的操作结果（每张券实际的操作结果）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<CancelByBusinessIDModel>>> CheckCancelByBusinessIDAsync(CheckCancelByBusinessIDParam request)
        {
            return await _client.PostAsync<object, APIResponse<List<CancelByBusinessIDModel>>>(APIUrl.CheckCancelByBusinessID, request);
        }

        /// <summary>
        /// 券领取撤销（券作废）Check【单BusinessID】【同步】
        /// 注：有主操作结果（本次的整体流程结果），每张券也有自己的操作结果（每张券实际的操作结果）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<List<CancelByBusinessIDModel>> CheckCancelByBusinessID(CheckCancelByBusinessIDParam request)
        {
            return _client.Post<object, APIResponse<List<CancelByBusinessIDModel>>>(APIUrl.CheckCancelByBusinessID, request);
        }


        /// <summary>
        /// 券领取撤销（券作废）Check【多BusinessID】【异步】
        /// 注：有主操作结果（本次的整体流程结果），每张券也有自己的操作结果（每张券实际的操作结果）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<CancelByBusinessIDModel>>> CheckCancelByBusinessIDsAsync(CheckCancelByBusinessIDsParam request)
        {
            return await _client.PostAsync<object, APIResponse<List<CancelByBusinessIDModel>>>(APIUrl.CheckCancelByBusinessIDs, request);
        }

        /// <summary>
        /// 券领取撤销（券作废）Check【多BusinessID】【同步】
        /// 注：有主操作结果（本次的整体流程结果），每张券也有自己的操作结果（每张券实际的操作结果）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<List<CancelByBusinessIDModel>> CheckCancelByBusinessIDs(CheckCancelByBusinessIDsParam request)
        {
            return _client.Post<object, APIResponse<List<CancelByBusinessIDModel>>>(APIUrl.CheckCancelByBusinessIDs, request);
        }

        #endregion

        #region 查询当前用户当前时间点可以使用的优惠券列表【废弃】

        ///// <summary>
        ///// 查询当前用户当前时间点可以使用的优惠券列表【同步】
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //public APIResponse<QueryCurrentCouponModel> QueryCurrentUsableCouponListSync(QueryCurrentCouponParam param)
        //{
        //    return _client.Post<object, APIResponse<QueryCurrentCouponModel>>(APIUrl.QueryCurrentUsableCouponList, param);
        //}

        ///// <summary>
        ///// 查询当前用户当前时间点可以使用的优惠券列表【异步方法】
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //public Task<APIResponse<QueryCurrentCouponModel>> QueryCurrentUsableCouponList(QueryCurrentCouponParam param)
        //{
        //    return _client.PostAsync<object, APIResponse<QueryCurrentCouponModel>>(APIUrl.QueryCurrentUsableCouponList, param);
        //}

        #endregion

        #region 查询当前商场已被核销的券列表

        /// <summary>
        /// 查询当前商场已被核销的券列表【同步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<QueryShopVerifyCouponMode> QueryShopVerifyCouponListSync(QueryShopVerifyCouponParam param)
        {
            return _client.Post<object, APIResponse<QueryShopVerifyCouponMode>>(APIUrl.QueryShopVerifyCouponList, param);
        }

        /// <summary>
        /// 查询当前商场已被核销的券列表【异步方法】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<APIResponse<QueryCurrentCouponModel>> QueryShopVerifyCouponList(QueryShopVerifyCouponParam param)
        {
            return _client.PostAsync<object, APIResponse<QueryCurrentCouponModel>>(APIUrl.QueryShopVerifyCouponList, param);
        }

        #endregion

        #region 查询单张券的基本信息

        /// <summary>
        /// 查询单张券的基本信息【同步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public APIResponse<QuerySingleCouponModel> QuerySingleCouponBasicMessageSync(QuerySingleCouponParam param)
        {
            return _client.Post<object, APIResponse<QuerySingleCouponModel>>(APIUrl.QuerySingleCouponBasicMessage, param);
        }

        /// <summary>
        /// 查询单张券的基本信息【异步方法】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<APIResponse<QuerySingleCouponModel>> QuerySingleCouponBasicMessage(QuerySingleCouponParam param)
        {
            return _client.PostAsync<object, APIResponse<QuerySingleCouponModel>>(APIUrl.QuerySingleCouponBasicMessage, param);
        }

        #endregion

        #region 投放批量接口，支持新增投放，修改投放，删除投放

        /// <summary>
        /// 投放批量接口，支持新增投放，修改投放，删除投放【同步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns>data表示失败的卡券ID</returns>
        public APIResponse<PutInCouponBatchModel> PutInCouponBatchSync(PutInCouponsParam param)
        {
            return _client.Post<object, APIResponse<PutInCouponBatchModel>>(APIUrl.PutInCouponBatch, param);
        }

        /// <summary>
        /// 投放批量接口，支持新增投放，修改投放，删除投放【异步方法】
        /// </summary>
        /// <param name="param">data表示失败的卡券ID</param>
        /// <returns></returns>
        public Task<APIResponse<PutInCouponBatchModel>> PutInCouponBatch(PutInCouponsParam param)
        {
            return _client.PostAsync<object, APIResponse<PutInCouponBatchModel>>(APIUrl.PutInCouponBatch, param);
        }

        #endregion

        #region 通过商场ID+券模板ID批量查询券模板接口

        /// <summary>
        /// 通过商场ID+券模板ID批量查询券模板接口【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<CVRByMallIDAndIDsModel> CVRByMallIDAndIDs(CVRByMallIDAndIDsParam request)
        {
            return _client.Post<object, APIResponse<CVRByMallIDAndIDsModel>>(APIUrl.CVRByMallIDAndIDs, request);
        }

        /// <summary>
        /// 通过商场ID+券模板ID批量查询券模板接口【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<CVRByMallIDAndIDsModel>> CVRByMallIDAndIDsAsync(CVRByMallIDAndIDsParam request)
        {
            return await _client.PostAsync<object, APIResponse<CVRByMallIDAndIDsModel>>(APIUrl.CVRByMallIDAndIDs, request);
        }

        #endregion

        #region 根据UID查询该用户所有指定的券（分页）
        /// <summary>
        /// 根据UID查询该用户所有指定的券（分页）【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<CouponPageByUIDModel> CouponPageByUID(CouponPageByUIDParam request)
        {
            return _client.Post<object, APIResponse<CouponPageByUIDModel>>(APIUrl.CouponPageByUID, request);
        }

        /// <summary>
        /// 根据UID查询该用户所有指定的券（分页）【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<CouponPageByUIDModel>> CouponPageByUIDAsync(CouponPageByUIDParam request)
        {
            return await _client.PostAsync<object, APIResponse<CouponPageByUIDModel>>(APIUrl.CouponPageByUID, request);
        }
        #endregion

        #region 根据CouponID或VCode获取指定券的明细
        /// <summary>
        /// 根据CouponID或VCode获取指定券的明细（同步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<CouponByIDOrVCodeModel> CouponByIDOrVCode(CouponByIDOrVCodeParam request)
        {
            return _client.Post<object, APIResponse<CouponByIDOrVCodeModel>>(APIUrl.CouponByIDOrVCode, request);
        }

        /// <summary>
        /// 根据CouponID或VCode获取指定券的明细（异步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<CouponByIDOrVCodeModel>> CouponByIDOrVCodeAsync(CouponByIDOrVCodeParam request)
        {
            return await _client.PostAsync<object, APIResponse<CouponByIDOrVCodeModel>>(APIUrl.CouponByIDOrVCode, request);
        }
        #endregion

        #region 根据渠道枚举值查询渠道数据
        /// <summary>
        /// 根据渠道枚举值查询渠道数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<QueryPutInChannelModel>>> GetPutInChannelList(QueryPutInChannelParam request)
        {
            return await _client.PostAsync<object, APIResponse<List<QueryPutInChannelModel>>>(APIUrl.GetPutInChannelList, request);
        }

        #endregion

        #region 猫管家接口集合

        #region 获取当前用户的猫管家发券列表

        /// <summary>
        /// 获取当前用户的猫管家发券列表（同步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<GetCouponListModel> GetCatCouponList(GetCouponListParam request)
        {
            return _client.Post<object, APIResponse<GetCouponListModel>>(APIUrl.CatManager_GetCouponRuleList, request);
        }

        /// <summary>
        /// 获取当前用户的猫管家发券列表（异步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetCouponListModel>> GetCatCouponListAsync(GetCouponListParam request)
        {
            return await _client.PostAsync<object, APIResponse<GetCouponListModel>>(APIUrl.CatManager_GetCouponRuleList, request);
        }

        #endregion

        #region 生成发券二维码

        /// <summary>
        /// 生成发券二维码（同步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<GenerateCouponQRModel> GenerateCouponQR(GenerateCouponQRParam request)
        {
            return _client.Post<object, APIResponse<GenerateCouponQRModel>>(APIUrl.CatManager_GenerateCouponQR, request);
        }

        /// <summary>
        /// 生成发券二维码（异步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<GenerateCouponQRModel>> GenerateCouponQRAsync(GenerateCouponQRParam request)
        {
            return await _client.PostAsync<object, APIResponse<GenerateCouponQRModel>>(APIUrl.CatManager_GenerateCouponQR, request);
        }

        #endregion

        #region 显示发券二维码中券的详情

        /// <summary>
        /// 显示发券二维码中券的详情（同步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<GetQRCouponListModel> GetQRCouponList(GetQRCouponListParam request)
        {
            return _client.Post<object, APIResponse<GetQRCouponListModel>>(APIUrl.CatManager_GetQRCouponList, request);
        }

        /// <summary>
        /// 显示发券二维码中券的详情（异步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetQRCouponListModel>> GetQRCouponListAsync(GetQRCouponListParam request)
        {
            return await _client.PostAsync<object, APIResponse<GetQRCouponListModel>>(APIUrl.CatManager_GetQRCouponList, request);
        }

        #endregion

        #region 通过手机号码或者会员卡号查询用户信息

        /// <summary>
        /// 通过手机号码或者会员卡号查询用户信息（同步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<QueryUserInfoModel> QueryUserInfo(QueryUserInfoParam request)
        {
            return _client.Post<object, APIResponse<QueryUserInfoModel>>(APIUrl.CatManager_QueryUserInfo, request);
        }

        /// <summary>
        /// 通过手机号码或者会员卡号查询用户信息（异步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<QueryUserInfoModel>> QueryUserInfoAsync(QueryUserInfoParam request)
        {
            return await _client.PostAsync<object, APIResponse<QueryUserInfoModel>>(APIUrl.CatManager_QueryUserInfo, request);
        }

        #endregion

        #region 确认发券

        /// <summary>
        /// 确认发券（同步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<SendCatCouponModel> SendCatCoupon(SendCatCouponParam request)
        {
            return _client.Post<object, APIResponse<SendCatCouponModel>>(APIUrl.CatManager_SendCatCoupon, request);
        }

        /// <summary>
        /// 确认发券（异步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<SendCatCouponModel>> SendCatCouponAsync(SendCatCouponParam request)
        {
            return await _client.PostAsync<object, APIResponse<SendCatCouponModel>>(APIUrl.CatManager_SendCatCoupon, request);
        }

        #endregion

        #region 提供给微信的回调接口

        /// <summary>
        /// 提供给微信的回调接口（同步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<WXCallbackToSendCouponModel> WXCallbackToCatManager(WXCallbackToCatManagerParam request)
        {
            return _client.Post<object, APIResponse<WXCallbackToSendCouponModel>>(APIUrl.CatManager_WXCallbackToCatManager, request);
        }

        /// <summary>
        /// 提供给微信的回调接口（异步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<WXCallbackToSendCouponModel>> WXCallbackToCatManagerAsync(WXCallbackToCatManagerParam request)
        {
            return await _client.PostAsync<object, APIResponse<WXCallbackToSendCouponModel>>(APIUrl.CatManager_WXCallbackToCatManager, request);
        }

        #endregion

        #region 释放冻结

        /// <summary>
        /// 释放冻结（同步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse ReleaseCouponQR(ReleaseCouponQRParam request)
        {
            return _client.Post<object, APIResponse>(APIUrl.CatManager_ReleaseCouponQR, request);
        }

        /// <summary>
        /// 释放冻结（异步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse> ReleaseCouponQRAsync(ReleaseCouponQRParam request)
        {
            return await _client.PostAsync<object, APIResponse>(APIUrl.CatManager_ReleaseCouponQR, request);
        }

        #endregion

        #region 轻应用端的用户领取的券列表

        /// <summary>
        /// 轻应用端的用户领取的券列表（同步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<WXReceiveListModel> GetRecieveCatCouponList(GetRecieveCatCouponListParam request)
        {
            return _client.Post<object, APIResponse<WXReceiveListModel>>(APIUrl.CatManager_GetRecieveCatCouponList, request);
        }

        /// <summary>
        /// 轻应用端的用户领取的券列表（异步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<WXReceiveListModel>> GetRecieveCatCouponListAsync(GetRecieveCatCouponListParam request)
        {
            return await _client.PostAsync<object, APIResponse<WXReceiveListModel>>(APIUrl.CatManager_GetRecieveCatCouponList, request);
        }

        #endregion

        #region 轻应用端的领取全部券

        /// <summary>
        /// 轻应用端的领取全部券（同步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<SendCatCouponModel> RecieveALLCatCoupon(SendCatCouponParam request)
        {
            return _client.Post<object, APIResponse<SendCatCouponModel>>(APIUrl.CatManager_RecieveALLCatCoupon, request);
        }

        /// <summary>
        /// 轻应用端的领取全部券（异步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<SendCatCouponModel>> RecieveALLCatCouponAsyn(SendCatCouponParam request)
        {
            return await _client.PostAsync<object, APIResponse<SendCatCouponModel>>(APIUrl.CatManager_RecieveALLCatCoupon, request);
        }

        #endregion


        #endregion

        #region 券统计相关接口

        #region 获取券发放统计列表（分页，支持按照券名称查询）
        /// <summary>
        /// 获取券发放统计列表（分页，支持按照券名称查询）【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<GetSendStatisticsListModel> GetSendStatisticsList(GetSendStatisticsListParam request)
        {
            return _client.Post<object, APIResponse<GetSendStatisticsListModel>>(APIUrl.GetSendStatisticsList, request);
        }

        /// <summary>
        /// 获取券发放统计列表（分页，支持按照券名称查询）【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetSendStatisticsListModel>> GetSendStatisticsListAsync(GetSendStatisticsListParam request)
        {
            return await _client.PostAsync<object, APIResponse<GetSendStatisticsListModel>>(APIUrl.GetSendStatisticsList, request);
        }
        #endregion

        #region 券发放统计明细（分页，每日发放明细）
        /// <summary>
        /// 券发放统计明细（分页，每日发放明细）【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<GetDetailSendStatisticsListModel> GetDetailSendStatisticsList(GetDetailSendStatisticsListParam request)
        {
            return _client.Post<object, APIResponse<GetDetailSendStatisticsListModel>>(APIUrl.GetDetailSendStatisticsList, request);
        }

        /// <summary>
        /// 券发放统计明细（分页，每日发放明细）【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetDetailSendStatisticsListModel>> GetDetailSendStatisticsListAsync(GetDetailSendStatisticsListParam request)
        {
            return await _client.PostAsync<object, APIResponse<GetDetailSendStatisticsListModel>>(APIUrl.GetDetailSendStatisticsList, request);
        }
        #endregion

        #region 券发放数量统计（分页，每日/每月发放数量）
        /// <summary>
        /// 券发放统计数量（分页，每日/每月 数量统计）【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<GetCountSendStatisticsListModel> GetCountSendStatisticsList(GetCountSendStatisticsListParam request)
        {
            return _client.Post<object, APIResponse<GetCountSendStatisticsListModel>>(APIUrl.GetCountSendStatisticsList, request);
        }

        /// <summary>
        /// 券发放统计数量（分页，每日/每月 数量统计）【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetCountSendStatisticsListModel>> GetCountSendStatisticsListAsync(GetCountSendStatisticsListParam request)
        {
            return await _client.PostAsync<object, APIResponse<GetCountSendStatisticsListModel>>(APIUrl.GetCountSendStatisticsList, request);
        }
        #endregion

        #region 根据券ID或VCode获取其对应的所有生命周期的列表
        /// <summary>
        /// 根据券ID或VCode获取其对应的所有生命周期的列表【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetListByIDOrVCodeModel>> GetListByIDOrVCodeAsync(GetListByIDOrVCodeParam request)
        {
            return await _client.PostAsync<object, APIResponse<GetListByIDOrVCodeModel>>(APIUrl.GetListByIDOrVCode, request);
        }
        /// <summary>
        /// 根据券ID或VCode获取其对应的所有生命周期的列表【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<GetListByIDOrVCodeModel> GetListByIDOrVCode(GetListByIDOrVCodeParam request)
        {
            return _client.Post<object, APIResponse<GetListByIDOrVCodeModel>>(APIUrl.GetListByIDOrVCode, request);
        }
        #endregion 根据券ID或VCode获取其对应的所有生命周期的列表


        #region 券核销统计数量（分页，每日/每月 数量统计）

        /// <summary>
        /// 券核销统计数量（分页，每日/每月 数量统计）【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetCountUseStatisticsListModel>> GetCountUseStatisticsListAsync(GetCountUseStatisticsListParam request)
        {
            return await _client.PostAsync<object, APIResponse<GetCountUseStatisticsListModel>>(APIUrl.GetCountUseStatisticsList, request);
        }
        /// <summary>
        /// 券核销统计数量（分页，每日/每月 数量统计）【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<GetCountUseStatisticsListModel> GetCountUseStatisticsList(GetCountUseStatisticsListParam request)
        {
            return _client.Post<object, APIResponse<GetCountUseStatisticsListModel>>(APIUrl.GetCountUseStatisticsList, request);
        }


        #endregion

        #region 获取券核销统计列表（分页，支持按照券名称来查询）
        /// <summary>
        /// 获取券核销统计列表（分页，支持按照券名称来查询）【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<GetUseStatisticsListModel> GetUseStatisticsList(GetUseStatisticsListParam request)
        {
            return _client.Post<object, APIResponse<GetUseStatisticsListModel>>(APIUrl.GetUseStatisticsList, request);
        }

        /// <summary>
        /// 获取券核销统计列表（分页，支持按照券名称来查询）【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetUseStatisticsListModel>> GetUseStatisticsListAsync(GetUseStatisticsListParam request)
        {
            return await _client.PostAsync<object, APIResponse<GetUseStatisticsListModel>>(APIUrl.GetUseStatisticsList, request);
        }
        #endregion

        #region 撤销核销记录列表（分页）
        /// <summary>
        /// 撤销核销记录列表（分页）【异步】
        /// 核销方为此商户or商场的券的撤销记录（按操作时间倒叙排列）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetCancelUseListModel>> GetCancelUseListAsync(GetCancelUseListParam request)
        {
            return await _client.PostAsync<object, APIResponse<GetCancelUseListModel>>(APIUrl.GetCancelUseList, request);
        }

        /// <summary>
        /// 撤销核销记录列表（分页）【同步】
        /// 核销方为此商户or商场的券的撤销记录（按操作时间倒叙排列）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<GetCancelUseListModel> GetCancelUseList(GetCancelUseListParam request)
        {
            return _client.Post<object, APIResponse<GetCancelUseListModel>>(APIUrl.GetCancelUseList, request);
        }
        #endregion 撤销核销记录列表（分页）

        #region 核销明细列表
        /// <summary>
        /// 核销明细列表 分页，按核销时间倒叙排列【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetUseDetailListModel>> GetUseDetailListAsync(GetUseDetailListParam request)
        {
            return await _client.PostAsync<object, APIResponse<GetUseDetailListModel>>(APIUrl.GetUseDetailList, request);
        }

        /// <summary>
        /// 核销明细列表 分页，按核销时间倒叙排列【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<GetUseDetailListModel> GetUseDetailList(GetUseDetailListParam request)
        {
            return _client.Post<object, APIResponse<GetUseDetailListModel>>(APIUrl.GetUseDetailList, request);
        }
        #endregion 核销明细列表

        #endregion


        #region 开放平台接口

        #region 获取券模板与对应投放库存信息接口【第三方平台专用】
        /// <summary>
        /// 获取券模板与对应投放库存信息接口【第三方平台专用】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<ContractModel.DTO.V1.OpenAPI.GetPutInCouponRuleManageModel>>> GetPutInCouponRuleManage_OP(ContractModel.DTO.V1.OpenAPI.GetPutInCouponRuleManageParam param)
        {
            return await _client.PostAsync<object, APIResponse<List<ContractModel.DTO.V1.OpenAPI.GetPutInCouponRuleManageModel>>>(APIUrl.Open_GetPutInManage, param);
        }
        #endregion

        #region 多券领取接口【第三方平台专用】
        /// <summary>
        /// 多券领取接口【第三方平台专用】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<ContractModel.DTO.V1.OpenAPI.GetCouponModel>>> GetMultiCoupon_OP(ContractModel.DTO.V1.OpenAPI.GetMultiCouponParam param)
        {
            return await _client.PostAsync<object, APIResponse<List<ContractModel.DTO.V1.OpenAPI.GetCouponModel>>>(APIUrl.Open_GetMultiCoupon, param);
        }
        #endregion

        #region 券核销接口【第三方平台专用】
        /// <summary>
        /// 券核销接口【第三方平台专用】
        /// 注：支持“停车券”核销
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<ContractModel.DTO.V1.OpenAPI.UseCouponModel>> UseCoupon_OP(ContractModel.DTO.V1.OpenAPI.UseCouponParam param)
        {
            return await _client.PostAsync<object, APIResponse<ContractModel.DTO.V1.OpenAPI.UseCouponModel>>(APIUrl.Open_UseCoupon, param);
        }

        /// <summary>
        /// 券核销接口【第三方平台专用】
        /// 注：不支持“停车券”核销
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<ContractModel.DTO.V1.OpenAPI.UseCouponModel>> UseCoupon_CanNotUsePark_OP(ContractModel.DTO.V1.OpenAPI.UseCouponParam param)
        {
            return await _client.PostAsync<object, APIResponse<ContractModel.DTO.V1.OpenAPI.UseCouponModel>>(APIUrl.Open_UseCoupon_CanNotUsePark, param);
        }

        /// <summary>
        /// 券批量核销接口【第三方平台专用】
        /// 注：不支持“停车券”核销
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<ContractModel.DTO.V2.OpenAPI.BatchUseCouponModel>> BatchUseCoupon_CanNotUsePark_OP(ContractModel.DTO.V2.OpenAPI.BatchUseCouponParam param)
        {
            return await _client.PostAsync<object, APIResponse<ContractModel.DTO.V2.OpenAPI.BatchUseCouponModel>>(APIUrl.Open_BatchUseCoupon_CanNotUsePark, param);
        }
        #endregion

        #region 核销撤销接口【第三方平台专用】
        /// <summary>
        /// 核销撤销接口【第三方平台专用】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<ContractModel.DTO.V1.OpenAPI.CancelUseModel>> CancelUse_OP(ContractModel.DTO.V1.OpenAPI.CancelUseParam param)
        {
            return await _client.PostAsync<object, APIResponse<ContractModel.DTO.V1.OpenAPI.CancelUseModel>>(APIUrl.Open_CancelUse, param);
        }
        #endregion

        #region 获取当前用户在特点商户下可以核销的券列表接口【第三方平台专用】
        /// <summary>
        /// 获取当前用户在特点商户下可以核销的券列表接口【第三方平台专用】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<OpenAPIResponse<ContractModel.DTO.V1.OpenAPI.GetCouponByUserAndShopModel>> GetCouponByUserAndShop_OP(ContractModel.DTO.V1.OpenAPI.GetCouponByUserAndShopParam param)
        {
            return await _client.PostAsync<object, OpenAPIResponse<ContractModel.DTO.V1.OpenAPI.GetCouponByUserAndShopModel>>(APIUrl.Open_GetCouponByUserAndShop, param);
        }
        #endregion

        #region 通过券码获取券信息接口【第三方平台专用】
        /// <summary>
        /// 通过券码获取券信息接口【第三方平台专用】
        /// 注：支持“停车券”核销
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<OpenAPIResponse<ContractModel.DTO.V1.OpenAPI.GetCouponByVCodeModel>> GetCouponByVCode_OP(ContractModel.DTO.V1.OpenAPI.GetCouponByVCodeParam param)
        {
            return await _client.PostAsync<object, OpenAPIResponse<ContractModel.DTO.V1.OpenAPI.GetCouponByVCodeModel>>(APIUrl.Open_GetCouponByVCode, param);
        }

        /// <summary>
        /// 通过券码获取券信息接口【第三方平台专用】
        /// 注：不支持“停车券”核销
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<OpenAPIResponse<ContractModel.DTO.V1.OpenAPI.GetCouponByVCodeModel>> GetCouponByVCode_CanNotUsePark_OP(ContractModel.DTO.V1.OpenAPI.GetCouponByVCodeParam param)
        {
            return await _client.PostAsync<object, OpenAPIResponse<ContractModel.DTO.V1.OpenAPI.GetCouponByVCodeModel>>(APIUrl.Open_GetCouponByVCode_CanNotUsePark, param);
        }
        #endregion

        #region 批量新增第三方券码到数据库中
        /// <summary>
        /// 批量新增第三方券码到数据库中【异步】【第三方平台专用】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<ContractModel.DTO.V1.OpenAPI.ThirdVCodeBatchAddModel>> ThirdVCodeBatchAddAsync_OP(ContractModel.DTO.V1.OpenAPI.ThirdVCodeBatchAddParam request)
        {
            return await _client.PostAsync<object, APIResponse<ContractModel.DTO.V1.OpenAPI.ThirdVCodeBatchAddModel>>(APIUrl.Open_ThirdVCodeBatchAdd, request);
        }

        /// <summary>
        /// 批量新增第三方券码到数据库中【同步】【第三方平台专用】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<ThirdVCodeBatchAddModel> ThirdVCodeBatchAdd_OP(ThirdVCodeBatchAddParam request)
        {
            return _client.Post<object, APIResponse<ThirdVCodeBatchAddModel>>(APIUrl.Open_ThirdVCodeBatchAdd, request);
        }
        #endregion

        #region 根据券码批量查询券状态【第三方平台专用】
        /// <summary>
        /// 根据券码批量查询券状态【异步】【第三方平台专用】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<ContractModel.DTO.V1.OpenAPI.GetBatchUseStateByVCodeModel>>> GetBatchUseStateByVCode_OP(ContractModel.DTO.V1.OpenAPI.GetBatchUseStateByVCodeParam request)
        {
            return await _client.PostAsync<object, APIResponse<List<ContractModel.DTO.V1.OpenAPI.GetBatchUseStateByVCodeModel>>>(APIUrl.Open_GetBatchUseStateByVCode, request);
        }
        #endregion

        #region 券作废（券领取撤销）接口【第三方平台专用】
        /// <summary>
        /// 券领取撤销（券作废）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<OpenAPIResponse<List<ContractModel.DTO.V1.OpenAPI.CancelByBusinessIDModel>>> CancelByBusinessID_OP(ContractModel.DTO.V1.OpenAPI.CancelByBusinessIDParam request)
        {
            return await _client.PostAsync<object, OpenAPIResponse<List<ContractModel.DTO.V1.OpenAPI.CancelByBusinessIDModel>>>(APIUrl.Open_CancelByBusinessID, request);
        }
        #endregion

        #region 根据UID查询该用户所有指定的券（分页）【第三方平台专用】
        /// <summary>
        /// 根据UID查询该用户所有指定的券（分页）【第三方平台专用】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<OpenAPIResponse<ContractModel.DTO.V1.OpenAPI.CouponPageByUIDModel>> CouponPageByUID_OP(ContractModel.DTO.V1.OpenAPI.CouponPageByUIDParam request)
        {
            return await _client.PostAsync<object, OpenAPIResponse<ContractModel.DTO.V1.OpenAPI.CouponPageByUIDModel>>(APIUrl.Open_CouponPageByUID, request);
        }
        #endregion 

        #region 根据CouponID或VCode获取指定券的明细【第三方平台专用】
        /// <summary>
        /// 根据CouponID或VCode获取指定券的明细【第三方平台专用】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<OpenAPIResponse<ContractModel.DTO.V1.OpenAPI.CouponByIDOrVCodeModel>> CouponByIDOrVCode_OP(ContractModel.DTO.V1.OpenAPI.CouponByIDOrVCodeParam request)
        {
            return await _client.PostAsync<object, OpenAPIResponse<ContractModel.DTO.V1.OpenAPI.CouponByIDOrVCodeModel>>(APIUrl.Open_CouponByIDOrVCode, request);
        }
        #endregion 

        #endregion

        #region 获取券模板集合【券模板ID必须有值，投放ID为选填如果没有投放ID着不查询对应的投放库存信息】
        /// <summary>
        /// 获取券模板集合【券模板ID必须有值，投放ID为选填如果没有投放ID着不查询对应的投放库存信息】【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetCouponRuleListModel>> GetCouponRuleListAsync(GetCouponRuleListParam request)
        {
            return await _client.PostAsync<object, APIResponse<GetCouponRuleListModel>>(APIUrl.GetCouponRuleList, request);
        }

        /// <summary>
        /// 获取券模板集合【券模板ID必须有值，投放ID为选填如果没有投放ID着不查询对应的投放库存信息】【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<GetCouponRuleListModel> GetCouponRuleList(GetCouponRuleListParam request)
        {
            return _client.Post<object, APIResponse<GetCouponRuleListModel>>(APIUrl.GetCouponRuleList, request);
        }
        #endregion

        #region 获取可以显示在前台的卡券模板集合【C端接口】
        /// <summary>
        /// 获取可以显示在前台的卡券模板集合【C端接口】【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetCouponRuleList_LappModel>> GetCouponRuleList_LappAsync(GetCouponRuleList_LappParam request)
        {
            return await _client.PostAsync<object, APIResponse<GetCouponRuleList_LappModel>>(APIUrl.GetCouponRuleList_Lapp, request);
        }

        /// <summary>
        /// 获取可以显示在前台的卡券模板集合【C端接口】【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<GetCouponRuleList_LappModel> GetCouponRuleList_Lapp(GetCouponRuleList_LappParam request)
        {
            return _client.Post<object, APIResponse<GetCouponRuleList_LappModel>>(APIUrl.GetCouponRuleList_Lapp, request);
        }
        #endregion

        #region 获取某商场下用户指定的券
        /// <summary>
        /// 获取某商场下用户指定的券【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetUserAppointCouponList_LappModel>> GetUserAppointCouponList_LappAsync(GetUserAppointCouponList_LappParam request)
        {
            return await _client.PostAsync<object, APIResponse<GetUserAppointCouponList_LappModel>>(APIUrl.GetUserAppointCouponList_Lapp, request);
        }
        /// <summary>
        /// 获取某商场下用户指定的券【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<GetUserAppointCouponList_LappModel> GetUserAppointCouponList_Lapp(GetUserAppointCouponList_LappParam request)
        {
            return _client.Post<object, APIResponse<GetUserAppointCouponList_LappModel>>(APIUrl.GetUserAppointCouponList_Lapp, request);
        }
        #endregion

        #region 获取需要升级到新版猫管家的MallID

        /// <summary>
        /// 获取需要升级到新版猫管家的MallID【异步】
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<List<long>>> GetNeedUpdateMallIDsAsync()
        {
            return await _client.PostAsync<object, APIResponse<List<long>>>(APIUrl.GetNeedUpdateMallIDs, null);
        }
        /// <summary>
        /// 获取需要升级到新版猫管家的MallID【同步】
        /// </summary>
        /// <returns></returns>
        public APIResponse<List<long>> GetNeedUpdateMallIDs()
        {
            return _client.Post<object, APIResponse<List<long>>>(APIUrl.GetNeedUpdateMallIDs, null);
        }

        #endregion

        #region 根据事务ID集合获取对应的卡券集合
        /// <summary>
        /// 根据事务ID集合获取对应的卡券集合【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetCouponListByBusinessIDsModel>> GetCouponListByBusinessIDsAsync(GetCouponListByBusinessIDsParam request)
        {
            return await _client.PostAsync<object, APIResponse<GetCouponListByBusinessIDsModel>>(APIUrl.GetCouponListByBusinessIDs, request);
        }

        /// <summary>
        /// 根据事务ID集合获取对应的卡券集合【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<GetCouponListByBusinessIDsModel> GetCouponListByBusinessIDs(GetCouponListByBusinessIDsParam request)
        {
            return _client.Post<object, APIResponse<GetCouponListByBusinessIDsModel>>(APIUrl.GetCouponListByBusinessIDs, request);
        }
        #endregion

        #region 后台发券

        #region 根据ID获取后台发券任务信息
        /// <summary>
        /// 根据ID获取后台发券任务信息【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetmppicrByIDModel>> GetmppicrByID(GetmppicrByIDParam request)
        {
            return await _client.PostAsync<object, APIResponse<GetmppicrByIDModel>>(APIUrl.GetmppicrByID, request);
        }
        /// <summary>
        /// 根据ID获取后台发券任务信息【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<GetmppicrByIDModel> GetmppicrByIDSync(GetmppicrByIDParam request)
        {
            return _client.Post<object, APIResponse<GetmppicrByIDModel>>(APIUrl.GetmppicrByID, request);
        }
        #endregion

        #endregion

        #region 用户领券相关

        #region 通过发券ID查询券模板信息接口
        /// <summary>
        /// 通过发券ID查询券模板信息接口【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetCardVoucherRuleBySCIIDModel>> GetCardVoucherRuleBySCIIDAsync(GetCardVoucherRuleBySCIIDParam request)
        {
            return await _client.PostAsync<object, APIResponse<GetCardVoucherRuleBySCIIDModel>>(APIUrl.GetCardVoucherRuleBySCIID, request);
        }
        /// <summary>
        /// 通过发券ID查询券模板信息接口【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<GetCardVoucherRuleBySCIIDModel> GetCardVoucherRuleBySCIID(GetCardVoucherRuleBySCIIDParam request)
        {
            return _client.Post<object, APIResponse<GetCardVoucherRuleBySCIIDModel>>(APIUrl.GetCardVoucherRuleBySCIID, request);
        }
        #endregion

        #endregion

        #region 根据券模板ID获取其对应商户以及业态基本信息
        /// <summary>
        /// 根据券模板ID获取其对应商户以及业态基本信息【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<GetShopByCVRIDModel>>> GetShopByCVRIDAsync(GetShopByCVRIDParam request)
        {
            return await _client.PostAsync<object, APIResponse<List<GetShopByCVRIDModel>>>(APIUrl.GetShopByCVRID, request);
        }

        /// <summary>
        /// 根据券模板ID获取其对应商户以及业态基本信息【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<List<GetShopByCVRIDModel>> GetShopByCVRID(GetShopByCVRIDParam request)
        {
            return _client.Post<object, APIResponse<List<GetShopByCVRIDModel>>>(APIUrl.GetShopByCVRID, request);
        }
        #endregion

        #region 获取商场关于卡券系统的配置信息

        /// <summary>
        /// 获取商场关于卡券系统的配置信息【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<CouponConfigModel>> GetCouponConfigAsync(GetCouponConfigParam request)
        {
            return await _client.PostAsync<object, APIResponse<CouponConfigModel>>(APIUrl.GetCouponConfig, request);
        }

        /// <summary>
        /// 获取商场关于卡券系统的配置信息【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<CouponConfigModel> GetCouponConfig(GetCouponConfigParam request)
        {
            return _client.Post<object, APIResponse<CouponConfigModel>>(APIUrl.GetCouponConfig, request);
        }

        #endregion

        #region 批量新增第三方券码到数据库中
        /// <summary>
        /// 批量新增第三方券码到数据库中【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<ThirdVCodeBatchAddModel>> ThirdVCodeBatchAddAsync(ThirdVCodeBatchAddParam request)
        {
            return await _client.PostAsync<object, APIResponse<ThirdVCodeBatchAddModel>>(APIUrl.ThirdVCodeBatchAdd, request);
        }

        /// <summary>
        /// 批量新增第三方券码到数据库中【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<ThirdVCodeBatchAddModel> ThirdVCodeBatchAdd(ThirdVCodeBatchAddParam request)
        {
            return _client.Post<object, APIResponse<ThirdVCodeBatchAddModel>>(APIUrl.ThirdVCodeBatchAdd, request);
        }
        #endregion

        #region 获取当前用户的指定一张卡券详细信息

        /// <summary>
        /// 获取当前用户的指定一张卡券详细信息【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetCVIDetailByIDAndUserModel>> GetCVIDetailByIDAndUserAsync(GetCVIDetailByIDAndUserParam request)
        {
            return await _client.PostAsync<object, APIResponse<GetCVIDetailByIDAndUserModel>>(APIUrl.GetCVIDetailByIDAndUser, request);
        }

        /// <summary>
        /// 获取当前用户的指定一张卡券详细信息【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<GetCVIDetailByIDAndUserModel> GetCVIDetailByIDAndUser(GetCVIDetailByIDAndUserParam request)
        {
            return _client.Post<object, APIResponse<GetCVIDetailByIDAndUserModel>>(APIUrl.GetCVIDetailByIDAndUser, request);
        }

        #endregion

        #region 我的券列表查询（支持多种组合条件，查询某个用户的券列表）

        /// <summary>
        /// 我的券列表查询（支持多种组合条件，查询某个用户的券列表）【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<GetMyCouponListModel>>> GetMyCouponListAsync(GetMyCouponListParam request)
        {
            return await _client.PostAsync<object, APIResponse<List<GetMyCouponListModel>>>(APIUrl.GetMyCouponList, request);
        }
        /// <summary>
        /// 我的券列表查询（支持多种组合条件，查询某个用户的券列表）【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<List<GetMyCouponListModel>> GetMyCouponList(GetMyCouponListParam request)
        {
            return _client.Post<object, APIResponse<List<GetMyCouponListModel>>>(APIUrl.GetMyCouponList, request);
        }

        /// <summary>
        /// 我的券数量查询（支持多种组合条件，查询某个用户的券数量）【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<long>> GetMyCouponCountAsync(GetMyCouponListBaseParam request)
        {
            return await _client.PostAsync<object, APIResponse<long>>(APIUrl.GetMyCouponCount, request);
        }
        /// <summary>
        /// 我的券数量查询（支持多种组合条件，查询某个用户的券数量）【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<long> GetMyCouponCount(GetMyCouponListBaseParam request)
        {
            return _client.Post<object, APIResponse<long>>(APIUrl.GetMyCouponCount, request);
        }
        #endregion

        #region 获取投放信息集合（根据投放ID集合）
        /// <summary>
        /// 获取投放信息集合（根据投放ID集合）【异步】
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        public async Task<APIResponse<List<GetPutListByIDsModel>>> GetPutListByIDsAsync(GetPutListByIDsParam request)
        {
            return await _client.PostAsync<object, APIResponse<List<GetPutListByIDsModel>>>(APIUrl.GetPutListByIDs, request);
        }
        /// <summary>
        /// 获取投放信息集合（根据投放ID集合）【同步】
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        public APIResponse<List<GetPutListByIDsModel>> GetPutListByIDs(GetPutListByIDsParam request)
        {
            return _client.Post<object, APIResponse<List<GetPutListByIDsModel>>>(APIUrl.GetPutListByIDs, request);
        }
        #endregion

        #region 获取可用的券模板
        /// <summary>
        /// 获取可用的券模板[异步]
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetRulesModel>> GetRulesAsync(GetRulesParam request)
        {
            return await _client.PostAsync<object, APIResponse<GetRulesModel>>(APIUrl.GetRules, request);
        }

        /// <summary>
        /// 获取可用的券模板[同步]
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<GetRulesModel> GetRules(GetRulesParam request)
        {
            return _client.Post<object, APIResponse<GetRulesModel>>(APIUrl.GetRules, request);
        }

        #endregion

    }
}

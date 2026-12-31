using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.Donation;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Coupon.API.ContractModel.DTO.V1.Rule;
using Mc.Coupon.API.ContractModel.DTO.V2.OperatingCoupon;
using Mc.Coupon.API.HostCore.Core;
using Mc.Coupon.API.Service;
using Mc.Coupon.API.Service.Operating;
using Mc.Coupon.API.Service.PutIn;
using Mc.Coupon.API.Service.Rule;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Coupon.API.HostCore.Area.SendCoupon.Controllers.V1
{
    /// <summary>
    /// 券相关接口
    /// </summary>
    [Route("Coupon/Operating/v1")]
    public class OperatingV1Controller : BaseController
    {
        #region 初始化

        /// <summary>
        /// 发券服务
        /// </summary>
        public static SendCouponService scService = new SendCouponService();

        /// <summary>
        /// 券操作服务
        /// </summary>
        public static OperatingCouponService ocService = new OperatingCouponService();

        /// <summary>
        /// 券模板投放服务
        /// </summary>
        public static CouponRulePutInService cpiService = new CouponRulePutInService();

        #endregion

        #region 发券

        /// <summary>
        /// 发券
        /// </summary>
        /// <param name="param"></param>
        /// <returns>可能会返回的Code有：1、3、7、625、638、670、671、70001</returns>
        [HttpPost]
        [Route("Send/")]
        public Task<APIResponse<List<SendCouponModel>>> SendCoupon([FromBody]SendCouponParam param)
        {
            return scService.SendCoupon(param, WebConfig.SendCouponMaxCount);
        }

        #endregion

        #region 券核销

        /// <summary>
        /// 券核销
        /// </summary>
        /// <param name="param"></param>
        /// <returns>可能会返回的Code有：1、3、7、615、616、617、626、641、7002、7003、7004</returns>
        [HttpPost]
        [Route("Use/")]
        public Task<APIResponse<UseCouponModel>> UseCoupon([FromBody]UseCouponParam param)
        {
            return UseCouponService.GetInstance.UseCoupon(param);
        }

        #endregion

        #region 校验VCode

        /// <summary>
        /// 校验VCode
        /// </summary>
        /// <param name="param"></param>
        /// <returns>可能会返回的Code有：1、3、7、616、617、626、642、7500、7501、7503、7502</returns>
        [HttpPost]
        [Route("CheckVCode/")]
        public Task<APIResponse<CheckVCodeModel>> CheckVCode([FromBody]CheckVCodeParam param)
        {
            return CheckVCodeService.GetInstance.CheckVCode(param, WebConfig.CheckVCode_API_MAXData);
        }

        #endregion

        #region 券合并

        /// <summary>
        /// 券合并
        /// </summary>
        /// <param name="param"></param>
        /// <returns>可能会返回的Code有：1、3</returns>
        [HttpPost]
        [Route("Merge/")]
        public Task<APIResponse<MergeModel>> Merge(MergeParam param)
        {
            return ocService.Merge(param);
        }

        #endregion

        #region 口令核销

        /// <summary>
        /// 口令核销
        /// </summary>
        /// <param name="param"></param>
        /// <returns>可能会返回的Code有：1、2、3、7、615、616、617、626、633、634、641、7002、7004、7005、7006</returns>
        [HttpPost]
        [Route("PasswordUse/")]
        public Task<APIResponse<PasswordUseModel>> PasswordUse(PasswordUseParam param)
        {
            return UseCouponService.GetInstance.PasswordUse(param);
        }

        #endregion

        #region 删除券【逻辑删除】

        /// <summary>
        /// 删除券【逻辑删除】(目前只能删除已过期或者已经使用的，且删除之后C端不会展示出来)
        /// </summary>
        /// <param name="param"></param>
        /// <returns>可能会返回的Code有：1、2、3</returns>
        [Obsolete("废弃，没有业务需要此能力")]
        [HttpPost]
        [Route("Delete/")]
        public Task<APIResponse> Delete(DeleteParam param)
        {
            return ocService.Delete(param);
        }

        #endregion

        #region 券冻结与解冻(恢复正常)

        /// <summary>
        /// 券冻结与解冻(恢复正常)【此接口执行的结果要么成功要么失败，不会存在部分成功的情况】
        /// </summary>
        /// <param name="param"></param>
        /// <returns>可能会返回的Code有：1、2、3、6、649</returns>
        [HttpPost]
        [Route("FreezeAndThaw/")]
        public Task<APIResponse<FreezeAndThawV2Model>> FreezeAndThaw(FreezeAndThawParam param)
        {
            return FreezeAndThawService.GetInstance.FreezeAndThawAllSuccess(param);
        }

        #endregion

        #region 领取指定券（将券从“未领取”状态，变更为“领取”状态）
        /// <summary>
        /// 领取指定券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Obsolete("废弃，没有业务需要此能力")]
        [HttpPost]
        [Route("Receive/ByVCode")]
        public async Task<APIResponse> ReceiveByVCode(ReceiveByVCodeParam request)
        {
            return await ocService.ReceiveByVCode(request);
        }
        #endregion

        #region 券撤销核销相关接口
        /// <summary>
        /// 券撤销核销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CancelVerifi/")]
        public async Task<APIResponse<CancelVerifiModel>> CancelVerifi(CancelVerifiParam request)
        {
            return await ocService.CancelVerifi(request, WebConfig.BatchAPIMaxCount);
        }

        /// <summary>
        /// 券撤销核销前的Check接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CancelVerifiCheck/")]
        public async Task<APIResponse<CancelVerifiCheckModel>> CancelVerifiCheck(CancelVerifiParam request)
        {
            return await ocService.CancelVerifiCheck(request, WebConfig.BatchAPIMaxCount);
        }
        #endregion

        #region 券领取撤销接口（券作废）【根据BusinessID（三级渠道ID）作废】
        /// <summary>
        /// 券领取撤销（券作废）【根据BusinessID（三级渠道ID）作废】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CancelByBusinessID/")]
        public async Task<APIResponse<List<CancelByBusinessIDModel>>> CancelByBusinessID(CancelByBusinessIDParam request)
        {
            return await ocService.CancelByBusinessID(request);
        }
        #endregion

        #region 券领取撤销接口（券作废）【根据券码集合批量作废】
        /// <summary>
        /// 券领取撤销（券作废）【根据券码集合批量作废】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Cancel/ByVCodes")]
        public async Task<APIResponse<List<CancelByBusinessIDModel>>> CancelByVCodes(CancelByVCodesParam request)
        {
            return await ocService.CancelByVCodes(request);
        }
        #endregion

        #region 检查是否可以做领取撤销（券作废）操作
        /// <summary>
        /// 检查是否可以做领取撤销（券作废）操作【单BusinessID】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CheckCancelByBusinessID/")]
        public async Task<APIResponse<List<CancelByBusinessIDModel>>> CheckCancelByBusinessID(CheckCancelByBusinessIDParam request)
        {
            return await ocService.CheckCancelByBusinessID(request);
        }

        /// <summary>
        /// 检查是否可以做领取撤销（券作废）操作【多BusinessID】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CheckCancel/ByBusinessIDs")]
        public async Task<APIResponse<List<CancelByBusinessIDModel>>> CheckCancelByBusinessIDs(CheckCancelByBusinessIDsParam request)
        {
            return await ocService.CheckCancelByBusinessIDs(request);
        }
        #endregion


        #region 投放批量接口

        /// <summary>
        /// 投放批量接口，支持新增投放，修改投放，删除投放
        /// </summary>
        /// <param name="putinList"></param>
        /// <returns></returns>
        [Obsolete("废弃，改为券中心直接提供能力")]
        [HttpPost]
        [Route("PutInCouponBatch/")]
        public async Task<APIResponse<PutInCouponBatchModel>> PutInCouponBatch([FromBody]PutInCouponsParam putinList)
        {
            return await cpiService.PutInCouponBatch(putinList);
        }

        #endregion

        #region 批量导入第三方券码到数据库中
        /// <summary>
        /// 批量新增第三方券码到数据库中
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [HttpPost]
        [Route("ThirdVCode/BatchAdd")]
        public async Task<APIResponse<ThirdVCodeBatchAddModel>> ThirdVCodeBatchAdd(ThirdVCodeBatchAddParam request)
        {
            return await ThirdPartyVCodeService.GetInstance.ThirdVCodeBatchAdd(request, WebConfig.ThirdPartyVCodeAddMaxCount);
        }
        #endregion

        #region 生成转赠接口
        /// <summary>
        /// 券生成转赠接口
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        [HttpPost]
        [Route("Donation/Create")]
        public async Task<APIResponse<CreateDonationModel>> CreateDonation(CreateDonationParam request)
        {
            return await DonationService.GetInstance.CreateDonation(request);
        }
        #endregion

        #region 领取转赠接口
        /// <summary>
        /// 领取转赠接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Donation/Receive")]
        public async Task<APIResponse> ReceiveDonation(ReceiveDonationParam request)
        {
            return await DonationService.GetInstance.ReceiveDonation(request
                , WebConfig.Hangfire_AppID_ReceiveDonationFollowUpTask, WebConfig.Hangfire_Route_ReceiveDonationFollowUpTask);
        }
        #endregion

    }
}

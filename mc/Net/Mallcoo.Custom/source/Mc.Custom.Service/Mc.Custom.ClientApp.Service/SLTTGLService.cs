using Mc.Custom.ClientApp.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class SLTTGLService
    {
        private const string TrdAction_CouponSyncToCRM = "CouponSyncToCRM";
        private const string MallExConfig_BoHuiCRMCouponSyncAuth = "SLTTGLCRMCouponSyncAuth";

        private static Lazy<CouponSyncService<UseCouponSyncToCRMParamModel>> couponSyncService => new Lazy<CouponSyncService<UseCouponSyncToCRMParamModel>>();

        #region class
        public class UseCouponSyncToCRMParamModel
        {
            public long MallId { get; set; }
            public string TraceId { get; set; }
            public int Flag { get; set; }
            public long CouponId { get; set; }
            public string Vcode { get; set; }
            public string CouponRuleNo { get; set; }
            public int StoreCount { get; set; }
        }
        #endregion

        #region 消息订阅 - 券

        /// <summary>
        /// 券核销处理
        /// </summary>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponUseNotify(ContractModel.Coupons.MQCouponUseNotifyModel notify)
        {
            var res = await TrdUseCouponSyncToCRMAsync(notify.MallID, notify.TraceID, 4, couponId: notify.CouponID, vcode: notify.VCode);
            return new ContractModel.MQ.MQNoResultResponse()
            {
                Code = res.Code,
                Message = res.Message
            };
        }

        /// <summary>
        /// 券撤销核销处理
        /// </summary>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponCancelUseNotify(ContractModel.Coupons.MQCouponCancelUseNotifyModel notify)
        {
            //四级Id为空时自动生成
            if (string.IsNullOrWhiteSpace(notify.TraceID))
            {
                notify.TraceID = $"{notify.VCode}_{notify.UseCancelTime.ToString("yyyyMMddHHmmss")}";
            }
            //券同步
            var res = await TrdUseCouponSyncToCRMAsync(notify.MallID, notify.TraceID, 3, vcode: notify.VCode);
            return new ContractModel.MQ.MQNoResultResponse()
            {
                Code = res.Code,
                Message = res.Message
            };
        }
        /// <summary>
        /// 券过期处理
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponExpireNotify(ContractModel.MQ.MQCouponExpireNotifyModel notify)
        {
            //四级Id为空时自动生成
            if (string.IsNullOrWhiteSpace(notify.TraceID))
            {
                notify.TraceID = $"{notify.VCode}_{notify.OverdueTime.ToString("yyyyMMddHHmmss")}";
            }
            //券同步
            var res = await TrdUseCouponSyncToCRMAsync(notify.MallID, notify.TraceID, 1, vcode: notify.VCode);
            return new ContractModel.MQ.MQNoResultResponse()
            {
                Code = res.Code,
                Message = res.Message
            };
        }
        /// <summary>
        /// 券作废处理
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponInvalidNotify(ContractModel.MQ.MQCouponInvalidNotifyModel notify)
        {
            //四级Id为空时自动生成
            if (string.IsNullOrWhiteSpace(notify.TraceID))
            {
                notify.TraceID = $"{notify.VCode}_{notify.InvalidTime.ToString("yyyyMMddHHmmss")}";
            }
            //券同步
            var res = await TrdUseCouponSyncToCRMAsync(notify.MallID, notify.TraceID, 2, vcode: notify.VCode);
            return new ContractModel.MQ.MQNoResultResponse()
            {
                Code = res.Code,
                Message = res.Message
            };
        }




        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="traceId"></param>
        /// <param name="flag">1:券过期,2:券作废,3:撤销核销,4:核销</param>
        /// <param name="couponId"></param>
        /// <param name="vcode"></param>
        /// <param name="couponRuleNo"></param>
        /// <returns></returns>
        private static async Task<ResponseModel> TrdUseCouponSyncToCRMAsync(long mallId, string traceId, int flag, long couponId = 0, string vcode = null, string couponRuleNo = null)
        {

            if (string.IsNullOrEmpty(couponRuleNo))
            {
                var couponRuleRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeParam()
                {
                    MallID = mallId,
                    CouponID = couponId,
                    VCode = vcode,
                });
                if (couponRuleRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    return new ContractModel.MQ.MQNoResultResponse() { Code = (int)couponRuleRes.Code, Message = couponRuleRes.Message };
                }
                couponRuleNo = couponRuleRes.Data.CouponRuleNo;
            }
            var param = new UseCouponSyncToCRMParamModel()
            {
                MallId = mallId,
                TraceId = traceId,
                Flag = flag,
                CouponId = couponId,
                CouponRuleNo = couponRuleNo,
                Vcode = vcode,
            };
            var trdRes = await TrdUseCouponSyncToCRMAsync(param);
            if (trdRes.Code != 1)
            {
                await couponSyncService.Value.AddNewCouponSyncTask(new Entity.Coupons.CouponSyncTask<UseCouponSyncToCRMParamModel>()
                {
                    MallType = "SLTTGL",
                    MallID = mallId,
                    CouponRuleId = couponId,
                    CouponRuleNo = couponRuleNo,
                    VCode = vcode,
                    TryNum = 0,
                    TraceId = traceId,
                    FuncParam = param,
                });
                return new ResponseModel() { Code = 0, Message = trdRes.Message };
            }
            return new ResponseModel() { Code = 1 };
        }
        public static async Task<ResponseModel> TrdUseCouponSyncToCRMAsync(UseCouponSyncToCRMParamModel param)
        {
            var authConfig = await MallExtentionConfigService.GetMallExtentionConfigValue<string>(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = param.MallId,
                ConfigKey = MallExConfig_BoHuiCRMCouponSyncAuth,
            });
            var trdRes = await MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam()
            {
                MallID = param.MallId,
                Method = TrdAction_CouponSyncToCRM,
                Args = new List<string>()
                {
                    authConfig.Item2,
//#if DEBUG
//                    "11680",
//                    "KQ10016202205270002",
//#else
                    param.MallId.ToString(),
                    param.CouponRuleNo,
//#endif
                    param.TraceId,
                    param.Vcode,
                    param.Flag.ToString(),
                }
            });
            if (trdRes.Code != 1 || trdRes.Data.IsSuccess == false)
            {
                return new ResponseModel() { Code = 0, Message = trdRes.Message };
            }
            return new ResponseModel() { Code = 1 };
        }
    }
}

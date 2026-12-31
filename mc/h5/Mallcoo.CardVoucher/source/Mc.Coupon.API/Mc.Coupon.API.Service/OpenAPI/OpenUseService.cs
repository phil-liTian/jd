using Mc.CardVoucher.Enum;
using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Coupon.API.Repository;
using Mc.Util;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Service.OpenAPI
{
    /// <summary>
    /// 开放平台 核销 相关Service
    /// </summary>
    public class OpenUseService
    {
        //#region Instance
        //private static Lazy<OpenUseService> _lazy = new Lazy<OpenUseService>(() => { return new OpenUseService(); });
        //public static OpenUseService GetInstance
        //{
        //    get { return _lazy.Value; }
        //}
        //private OpenUseService() { }
        //#endregion

        //#region Init
        //private readonly static OpenAPIService OpenAPISer = new OpenAPIService();

        ///// <summary>
        ///// 券操作
        ///// </summary>
        //private readonly static OperatingCouponService OpCouponSer = new OperatingCouponService();

        ///// <summary>
        ///// 商场信息-异步仓储
        ///// </summary>
        //private MallRepositoryReaderAsync MallRepAsync
        //{
        //    get
        //    {
        //        return RepositoryContainer.Resolve<MallRepositoryReaderAsync>();
        //    }
        //}

        ///// <summary>
        ///// 商户信息-异步仓储
        ///// </summary>
        //private ShopRepositoryReaderAsync ShopRepAsync
        //{
        //    get
        //    {
        //        return RepositoryContainer.Resolve<ShopRepositoryReaderAsync>();
        //    }
        //}
        //#endregion

        //#region 券核销接口【第三方平台专用】
        ///// <summary>
        ///// 券批量核销接口【第三方平台专用】
        ///// </summary>
        ///// <param name="param">入参</param>
        ///// <param name="canUseParkingTicket">可以核销停车券（true：可以，false：不可）</param>
        ///// <returns></returns>
        //public async Task<APIResponse<ContractModel.DTO.V2.OpenAPI.BatchUseCouponModel>> BatchUse(ContractModel.DTO.V2.OpenAPI.BatchUseCouponParam param, bool canUseParkingTicket = false)
        //{
        //    APIResponse<ContractModel.DTO.V2.OpenAPI.BatchUseCouponModel> respnose = new APIResponse<ContractModel.DTO.V2.OpenAPI.BatchUseCouponModel>();

        //    #region 参数校验
        //    if (param == null || param.MallID <= 0 || param.UseInfoList == null || param.UseInfoList.Count == 0)
        //    {
        //        respnose.Code = ClientCode.APIClientCode.ParamError;
        //        respnose.Message = respnose.Code.Description();
        //        return respnose;
        //    }
        //    #endregion

        //    var cviList = await OpenVCodeService.GetInstance.GetCVIInfoList(param.MallID, param.UseInfoList.Select(x => x.VCode));
        //    if (cviList == null || cviList.Count == 0)
        //    {
        //        respnose.Code = ClientCode.APIClientCode.VCodeIsNullOrExpried;
        //        respnose.Message = respnose.Code.Description();
        //        return respnose;
        //    }

        //    #region 当不支持使用停车券，且当前核销的是停车券类型时，禁止核销
        //    if (!canUseParkingTicket && cviList.FirstOrDefault(x => x.Type == CardVoucherType.ParkingTicket) != null)
        //    {
        //        respnose.Code = ClientCode.APIClientCode.OpenAPICanNotUseParkingTicket;
        //        respnose.Message = respnose.Code.Description();
        //        return respnose;
        //    }
        //    #endregion

        //    #region 核销方处理
        //    //兼容老版本没有“param.Verification”参数的情况，当核销方错误时，直接返回错误提示
        //    if (param.Verification != VerificationType.None && cviList.FirstOrDefault(x => x.Verification != param.Verification) != null)
        //    {
        //        respnose.Code = ClientCode.APIClientCode.ParamError;
        //        respnose.Message = "传入核销方跟该券的核销方不一致，无法进行核销";
        //        return respnose;
        //    }
        //    if (cviList.FirstOrDefault(x => x.Verification == VerificationType.ShopVerification) != null && (param.McShopID < 1 && string.IsNullOrWhiteSpace(param.CrmShopID)))
        //    {
        //        respnose.Code = ClientCode.APIClientCode.VerificationShopNotEmpty;
        //        respnose.Message = respnose.Code.Description();
        //        return respnose;
        //    }
        //    Mall.Service.ContractModel.GetShopInfoResponse shop = null;
        //    if (cviList.FirstOrDefault(x => x.Verification == VerificationType.ShopVerification) != null && param.McShopID < 1)
        //    {
        //        var request = new Mall.Service.ContractModel.GetShopInfoRequest();
        //        request.MallID = param.MallID;
        //        request.ShopCode = param.CrmShopID;
        //        shop = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(request);
        //        if (shop.Code != 1 || shop.Data == null)
        //        {
        //            respnose.Code = ClientCode.APIClientCode.ShopCodeError;
        //            respnose.Message = respnose.Code.Description();
        //            return respnose;
        //        }
        //        param.McShopID = shop.Data.ShopID;
        //    }
        //    #endregion

        //    #region 调用卡券统一的批量核销接口
        //    var useParam = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCouponParam
        //    {
        //        ChangeChannel = CouponChangeChannelV2.OpenPlatform,
        //        ChangePlatform = CouponChangePlatformV2.Web,
        //        IsAllSuccess = param.IsAllSuccess,
        //        MallID = param.MallID,
        //        MallName = await MallRepAsync.GetByMallName(mallID: param.MallID),// param.MallID.ToString();
        //        OperatorID = param.OperatorID,
        //        OperatorName = param.OperatorName,
        //        OrderNo = param.OrderNo,
        //        POSID = param.POSID,
        //        ThirdOperator = param.ThirdOperator,
        //        TradeSerialNo = param.TradeSerialNo,
        //        UseShopID = param.McShopID
        //    };
        //    if (useParam.UseShopID > 0)
        //    {
        //        useParam.UseShopName = await ShopRepAsync.GetByName(useParam.UseShopID);// param.McShopID.ToString();
        //    }
        //    useParam.UseInfoList = new List<UseCoupon_Input>();
        //    foreach (var cvi in cviList)
        //    {
        //        useParam.UseInfoList.Add(new UseCoupon_Input() { VCode = cvi.VCode });
        //    }

        //    var useResult = await OpCouponSer.UseCoupon(useParam);
        //    #endregion

        //    #region 卡券核销结果Code赋值
        //    respnose.Code = useResult.Code;
        //    respnose.Message = useResult.Message;
        //    #endregion
        //    #region 结果集拼接
        //    respnose.Data = new ContractModel.DTO.V2.OpenAPI.BatchUseCouponModel()
        //    {
        //        CrmShopID = param.CrmShopID,
        //        DevShopID = param.DevShopID,
        //        McShopID = param.McShopID,
        //        OrderNo = param.OrderNo,
        //        POSID = param.POSID,
        //        ThirdOperator = param.ThirdOperator,
        //        TradeSerialNo = param.TradeSerialNo,
        //        UseInfoList = new List<ContractModel.DTO.V2.OpenAPI.BatchUseCoupon_Out>()
        //    };
        //    if (respnose.Code == ClientCode.APIClientCode.Success || respnose.Code == ClientCode.APIClientCode.Used)
        //    {
        //        foreach (var useInfo in useResult.Data.UseInfoList)
        //        {
        //            var batchUse = new ContractModel.DTO.V2.OpenAPI.BatchUseCoupon_Out()
        //            {
        //                VCode = useInfo.VCode,
        //                OperatorTime = useInfo.OperatorTime,
        //                Code = useInfo.Code,
        //                CodeMsg = useInfo.CodeMsg
        //            };

        //            #region 返回值的 VCode 处理（确保传入VCode与返回VCode一致）
        //            var rawVCode = param.UseInfoList.FirstOrDefault(x => batchUse.VCode.Contains(x.VCode));
        //            if (rawVCode == null) { rawVCode = param.UseInfoList.FirstOrDefault(x => x.VCode.Contains(batchUse.VCode)); }
        //            if (rawVCode != null) { batchUse.VCode = rawVCode.VCode; }
        //            #endregion

        //            respnose.Data.UseInfoList.Add(batchUse);
        //        }
        //    }
        //    #endregion

        //    return respnose;
        //}
        //#endregion

        //#region 券核销接口【第三方平台专用】
        ///// <summary>
        ///// 券核销接口【第三方平台专用】
        ///// </summary>
        ///// <param name="param"></param>
        ///// <param name="canUseParkingTicket">是否可以使用“停车券”类型的卡券（true：可以使用）</param>
        ///// <returns></returns>
        //public async Task<APIResponse<ContractModel.DTO.V1.OpenAPI.UseCouponModel>> UseCoupon(ContractModel.DTO.V1.OpenAPI.UseCouponParam param, bool canUseParkingTicket = false)
        //{
        //    if (param.MallID < 1 || string.IsNullOrEmpty(param.VCode))
        //    {
        //        return new APIResponse<ContractModel.DTO.V1.OpenAPI.UseCouponModel>() { Code = ClientCode.APIClientCode.ParamError, Message = Code.ParameterError.Description() };
        //    }

        //    ContractModel.DTO.V2.OpenAPI.BatchUseCouponParam batchRequest = ModelConverter.ConvertObject<ContractModel.DTO.V1.OpenAPI.UseCouponParam, ContractModel.DTO.V2.OpenAPI.BatchUseCouponParam>(param);
        //    batchRequest.UseInfoList = new List<ContractModel.DTO.V2.OpenAPI.BatchUseCoupon_In>() { new ContractModel.DTO.V2.OpenAPI.BatchUseCoupon_In() { VCode = param.VCode } };
        //    var batchResponse = await BatchUse(batchRequest, canUseParkingTicket);

        //    #region 结果集处理
        //    var response = ModelConverter.ConvertObject<APIResponse<ContractModel.DTO.V2.OpenAPI.BatchUseCouponModel>, APIResponse<ContractModel.DTO.V1.OpenAPI.UseCouponModel>>(batchResponse);
        //    if ((response.Code == ClientCode.APIClientCode.Success || response.Code == ClientCode.APIClientCode.Used) && batchResponse.Data != null && batchResponse.Data.UseInfoList != null)
        //    {
        //        var data = batchResponse.Data.UseInfoList.FirstOrDefault();
        //        response.Data.Verification = (int)param.Verification;
        //        response.Data.OperatorTime = data.OperatorTime;
        //        response.Code = data.Code;
        //        response.Message = data.CodeMsg;
        //    }
        //    #endregion
        //    return response;
        //}

        //#endregion
    }
}

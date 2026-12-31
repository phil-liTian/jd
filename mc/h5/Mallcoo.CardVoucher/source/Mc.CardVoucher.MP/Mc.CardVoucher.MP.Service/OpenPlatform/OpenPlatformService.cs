
namespace Mc.CardVoucher.MP.Service.OpenPlatform
{
    ///// <summary>
    ///// 开放平台接口服务
    ///// </summary>
    //public class OpenPlatformService
    //{
    //    #region 初始化

    //    /// <summary>
    //    /// 券模板信息-异步仓储【开放平台专用】
    //    /// </summary>
    //    private CardVoucherRuleRepositoryAsync cvrRepAsync => RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>();

    //    /// <summary>
    //    /// 券信息-异步仓储【开放平台专用】
    //    /// </summary>
    //    private CardVoucherInfoRepositoryAsync cviRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

    //    #endregion

    //    #region 获取当前用户在特点商户下可以核销的券列表接口

    //    /// <summary>
    //    /// 获取当前用户在特点商户下可以核销的券列表接口
    //    /// </summary>
    //    /// <param name="param"></param>
    //    /// <returns></returns>
    //    public async Task<OpenAPIResponse<GetCouponByUserAndShopModel>> GetCouponByUserAndShop(GetCouponByUserAndShopParam param)
    //    {
    //        var result = new OpenAPIResponse<GetCouponByUserAndShopModel>();
    //        if (param.MallID < 1 || param.MinID < 0 || param.PageSize < 1 || param.UserID < 1)
    //        {
    //            result.Code = ClientCode.ClientCode_OpenAPI.ParameterError;
    //            result.Message = result.Code.Description();
    //            result.Data = null;
    //            return result;
    //        }

    //        //获取满足条件的券模板数据
    //        var cvrList = await cvrRepAsync.GetByMallIDAndShopID(param);
    //        //判断是否存在数据
    //        if (cvrList == null || cvrList.Count == 0)
    //        {
    //            result.Code = ClientCode_OpenAPI.DataIsNull;
    //            result.Message = result.Code.Description();
    //            result.Data = null;
    //            return result;
    //        }
    //        //获取当前用户下状态正常的券
    //        var cviData = await cviRepAsync.GetByUserList(param, cvrList.Select(x => x.ID).ToList());
    //        //判断是否存在数据
    //        if (cviData.Item1 == null || cviData.Item1.Count == 0)
    //        {
    //            result.Code = ClientCode_OpenAPI.DataIsNull;
    //            result.Message = result.Code.Description();
    //            result.Data = null;
    //            return result;
    //        }

    //        result.Code = ClientCode_OpenAPI.Success;
    //        result.Message = result.Code.Description();
    //        result.Data = new GetCouponByUserAndShopModel();
    //        result.Data.Count = (int)cviData.Item2;

    //        GetCouponByUserAndShop_CouponInfo model = null;
    //        foreach (var item in cviData.Item1)
    //        {
    //            model = new GetCouponByUserAndShop_CouponInfo();
    //            var _cvrList = cvrList.Where(x => x.ID == item.CardVoucherRuleID).ToList();
    //            if(_cvrList == null || _cvrList.Count <1)
    //            {
    //                continue;
    //            }
    //            var cvr = _cvrList[0];
    //            model.CouponID = item.ID;
    //            model.CouponName = cvr.Name;
    //            model.CouponRuleNo = cvr.RuleNo;
    //            model.CouponSubtitle = cvr.Subtitle;
    //            model.CouponType = (int)cvr.Type;
    //            model.DPTList = Mc.Util.ModelConverter.ConvertObject<List<Entity.DailyPartTime>, List<ContractModel.DailyPartTime>>(cvr.DPTList);
    //            model.EnableTime = item.EnableTime;
    //            model.OverdueTime = item.OverdueTime;
    //            model.PartTimeList = cvr.PartTimeList;
    //            model.VCode = item.VCode;
    //            model.CouponDesc = CouponBusiness.GenerateCouponDesc(cvr);
    //            model.Deductible = cvr.Deductible == null ? 0 : (double)cvr.Deductible; ;
    //            model.DiscountAmount = cvr.DiscountAmount == null ? 0 : (double)cvr.DiscountAmount;
    //            model.ExchangeInfo = cvr.ExchangeInfo;
    //            model.InsteadMoney = cvr.InsteadMoney;
    //            model.InsteadTime = cvr.InsteadTime;
    //            model.PromotionInfo = cvr.YouHuiInfo;
    //            model.ReduceMoney = cvr.ReduceMoney == null ? 0 : (double)cvr.ReduceMoney;
    //            result.Data.CouponInfoList.Add(model);
    //        }

    //        return result;
    //    }

    //    #endregion

    //    #region 通过券码获取券信息接口

    //    /// <summary>
    //    /// 通过券码获取券信息接口
    //    /// </summary>
    //    /// <param name="param"></param>
    //    /// <returns></returns>
    //    public async Task<OpenAPIResponse<GetCouponByVCodeModel>> GetCouponByVCode(GetCouponByVCodeParam param)
    //    {
    //        var result = new OpenAPIResponse<GetCouponByVCodeModel>();
    //        if (param.MallID < 1 || string.IsNullOrWhiteSpace(param.VCode))
    //        {
    //            result.Code = ClientCode_OpenAPI.ParameterError;
    //            result.Message = result.Code.Description();
    //            result.Data = null;
    //            return result;
    //        }

    //        //查询券是否存在
    //        var cvi = await cviRepAsync.GetByMallIDAndVCode(param);
    //        if (cvi == null)
    //        {
    //            result.Code = ClientCode_OpenAPI.DataIsNull;
    //            result.Message = result.Code.Description();
    //            result.Data = null;
    //            return result;
    //        }

    //        //判断券状态是否为异常状态
    //        if ((cvi.UseState != UseCouponState.Normal && cvi.UseState != UseCouponState.Used) || cvi.ReceiveState != ReceiveState.Receive || cvi.State != State.Normal)
    //        {
    //            result.Code = ClientCode_OpenAPI.NotVerification;
    //            result.Message = result.Code.Description();
    //            result.Data = null;
    //            return result;
    //        }

    //        //查询券模板信息
    //        var cvr = await cvrRepAsync.Get(cvi.CardVoucherRuleID, param.ShopID);
    //        if (cvr == null)
    //        {
    //            result.Code = ClientCode_OpenAPI.VerificationShopError;
    //            result.Message = result.Code.Description();
    //            result.Data = null;
    //            return result;
    //        }
    //        result.Data = new GetCouponByVCodeModel();
    //        result.Data.CouponID = cvi.ID;
    //        result.Data.CouponName = cvr.Name;
    //        result.Data.CouponRuleNo = cvr.RuleNo;
    //        result.Data.CouponSubtitle = cvr.Subtitle;
    //        result.Data.CouponType = (int)cvr.Type;
    //        result.Data.CouponDesc = CouponBusiness.GenerateCouponDesc(cvr);
    //        result.Data.Deductible = cvr.Deductible == null ? 0 : (double)cvr.Deductible;
    //        result.Data.DiscountAmount = cvr.DiscountAmount == null ? 0 : (double)cvr.DiscountAmount;
    //        result.Data.DPTList = Mc.Util.ModelConverter.ConvertObject<List<Entity.DailyPartTime>, List<ContractModel.DailyPartTime>>(cvr.DPTList);
    //        result.Data.EnableTime = cvi.EnableTime;
    //        result.Data.ExchangeInfo = cvr.ExchangeInfo;
    //        result.Data.InsteadMoney = cvr.InsteadMoney;
    //        result.Data.InsteadTime = cvr.InsteadTime;
    //        result.Data.OverdueTime = cvi.OverdueTime;
    //        result.Data.PartTimeList = cvr.PartTimeList;
    //        result.Data.PromotionInfo = cvr.YouHuiInfo;
    //        result.Data.ReduceMoney = cvr.ReduceMoney == null ? 0 : (double)cvr.ReduceMoney;

    //        //判断此券是否已经核销过啦
    //        if (cvi.UseState == UseCouponState.Used)
    //        {
    //            result.Data.UseState = 1;
    //            result.Data.UseTiem = cvi.OperatorTime;
    //            result.Code = ClientCode_OpenAPI.Used;
    //            result.Message = result.Code.Description();
    //            return result;
    //        }

    //        result.Data.UseState = 2;
    //        result.Data.UseTiem = null;
    //        result.Code = ClientCode_OpenAPI.Success;
    //        result.Message = result.Code.Description();
    //        return result;
    //    }

    //    #endregion
    //}
}

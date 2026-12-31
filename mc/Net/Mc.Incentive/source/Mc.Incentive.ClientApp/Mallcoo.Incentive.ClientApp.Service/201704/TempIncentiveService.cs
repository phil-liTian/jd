namespace Mc.Incentive.ClientApp.Service._201704
{
    ///// <summary>
    ///// 临时满赠服务
    ///// </summary>
    //public class TempIncentiveService
    //{
    //    #region 初始化

    //    /// <summary>
    //    /// 2017年4月临时满赠用户领取记录-异步仓储
    //    /// </summary>
    //    private UserGetRecord_201704RepositoryAsync ugrRepAsync
    //    {
    //        get { return RepositoryContainer.Resolve<UserGetRecord_201704RepositoryAsync>(); }
    //    }

    //    /// <summary>
    //    /// 2017年4月临时满赠规则-异步仓储
    //    /// </summary>
    //    private IncentiveRule_201704RepositoryAsync irRepAsync
    //    {
    //        get { return RepositoryContainer.Resolve<IncentiveRule_201704RepositoryAsync>(); }
    //    }

    //    /// <summary>
    //    /// 2017年4月临时满赠规则-同步仓储
    //    /// </summary>
    //    private IncentiveRule_201704Repository irRep
    //    {
    //        get { return RepositoryContainer.Resolve<IncentiveRule_201704Repository>(); }
    //    }

    //    /// <summary>
    //    /// 2017年4月临时满赠券投放信息-异步仓储
    //    /// </summary>
    //    private CouponPutInInfo_201704RepositoryAsync cpiiRepAsync
    //    {
    //        get { return RepositoryContainer.Resolve<CouponPutInInfo_201704RepositoryAsync>(); }
    //    }

    //    /// <summary>
    //    /// 2017年4月临时满赠券投放信息-同步仓储
    //    /// </summary>
    //    private CouponPutInInfo_201704Repository cpiiRep
    //    {
    //        get { return RepositoryContainer.Resolve<CouponPutInInfo_201704Repository>(); }
    //    }

    //    /// <summary>
    //    /// 大POS盒子扫描积分记录-异步仓储
    //    /// </summary>
    //    private PosPointsRecordRepositoryAsync pprRepAsync
    //    {
    //        get { return RepositoryContainer.Resolve<PosPointsRecordRepositoryAsync>(); }
    //    }

    //    #endregion

    //    #region 初始化满赠发券

    //    /// <summary>
    //    /// 初始化满赠发券
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<LappResponse<InitIncentiveModel>> InitIncentive(InitIncentiveParam param)
    //    {
    //        var result = new LappResponse<InitIncentiveModel>();

    //        //查询用户是否领取过
    //        var ugr = await ugrRepAsync.Get(param.MallID, param.UserID, param.PPRID);
    //        if (ugr != null)
    //        {
    //            result.Code = ClientCode.AlreadyGet;
    //            result.Message = result.Code.Desc();
    //            result.Data = null;
    //            return result;
    //        }

    //        //查询大POS扫码积分记录
    //        var ppr = await pprRepAsync.Get(param.PPRID);
    //        if (ppr == null)
    //        {
    //            result.Code = ClientCode.ParamsError;
    //            result.Message = result.Code.Desc() + "，无法识别的小票数据！";
    //            result.Data = null;
    //            return result;
    //        }

    //        //查询符合条件的满赠
    //        var ir = await irRepAsync.Get(param.MallID, ppr.Money, false);
    //        if (ir == null)
    //        {
    //            if (param.IsNewUser)
    //            {
    //                ir = await irRepAsync.Get(param.MallID, ppr.Money, param.IsNewUser);
    //            }

    //            if (ir == null)
    //            {
    //                result.Code = ClientCode.NotSatisfiedCondition;
    //                result.Message = "对不起，您不满足领取条件";
    //                result.Data = null;
    //                return result;
    //            }
    //        }
    //        //var datetime = DateTime.Now;
    //        //if (ir.BeginTime > datetime)
    //        //{
    //        //    result.Code = ClientCode.NotStart;
    //        //    result.Message = result.Code.Description();
    //        //    result.Data = null;
    //        //    return result;
    //        //}

    //        //if (ir.EndTime < datetime)
    //        //{
    //        //    result.Code = ClientCode.ActivityEnd;
    //        //    result.Message = result.Code.Description();
    //        //    result.Data = null;
    //        //    return result;
    //        //}

    //        //只有当日的消费的小票才能满赠
    //        if (ppr.UseTime.Date != DateTime.Now.Date)
    //        {
    //            result.Code = ClientCode.NotSatisfiedCondition;
    //            result.Message = "对不起，只有当天消费的小票才能领取";
    //            result.Data = null;
    //            return result;
    //        }

    //        //获取券投放信息
    //        var cpiiList = await cpiiRepAsync.Get(ir.ID);
    //        if (cpiiList == null || cpiiList.Count == 0)
    //        {
    //            result.Code = ClientCode.Fail;
    //            result.Message = "没有可以领取的券";
    //            result.Data = null;
    //            return result;
    //        }

    //        result.Code = ClientCode.Success;
    //        result.Message = result.Code.Desc();
    //        result.Data = new InitIncentiveModel();
    //        result.Data.CouponList = new List<CouponInfo>();

    //        var ruleList = ir.RuleList.Where(x => x.Money <= ppr.Money).OrderByDescending(x => x.Money).ToList();

    //        if (ruleList == null || ruleList.Count() == 0)
    //        {
    //            result.Code = ClientCode.Fail;
    //            result.Message = "没有可以领取的券";
    //            result.Data = null;
    //            return result;
    //        }

    //        var rule = ruleList[0];
    //        //库存错误的
    //        int StoreCountError = 0;
    //        //错误的
    //        int FailCount = 0;

    //        for (var i = 0; i < rule.SendCouponCount; i++)
    //        {
    //            var entity = new UserGetRecord_201704();
    //            entity.MallID = param.MallID;
    //            entity.PPRID = param.PPRID;
    //            entity.UserID = param.UserID;
    //            entity.ID = entity.MallID.ToString() + entity.UserID.ToString() + entity.PPRID + i;
    //            //创建用户领取记录
    //            await ugrRepAsync.Add(entity);

    //            var apiParam = new Mc.CardVoucher.ContractModel.GetMultiCoupon_LappParam();
    //            apiParam.mallID = param.MallID;
    //            apiParam.userID = param.UserID;
    //            //apiParam.getType = CardVoucher.Enum.OPType.Lapp;
    //            apiParam.getType = CardVoucher.Enum.OPType.Web;
    //            apiParam.receiveState = CardVoucher.Enum.ReceiveState.Receive;
    //            apiParam.IsTraceID = false;
    //            apiParam.bussinessID = entity.ID;
    //            apiParam.picmIDList = cpiiList.Select(x => x.PICMID).ToList();
    //            var apiResult = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetMultiCoupon_Lapp(apiParam);

    //            if (apiResult.Code != CardVoucher.Enum.Code.Success)
    //            {
    //                result.Code = ClientCode.Fail;
    //                result.Message = apiResult.Message;
    //                result.Data = null;
    //                return result;
    //            }

    //            CouponInfo model;
    //            foreach (var item in apiResult.Data)
    //            {
    //                model = new CouponInfo();

    //                if (item.Code == CardVoucher.Enum.Code.EDGetInventoryShortage || item.Code == CardVoucher.Enum.Code.UserGetInventoryShortage || item.Code == CardVoucher.Enum.Code.StockNotEnough)
    //                {
    //                    StoreCountError++;
    //                }

    //                if (item.Code == CardVoucher.Enum.Code.Success)
    //                {
    //                    model.StateMsg = "已领取";
    //                }
    //                else
    //                {
    //                    FailCount++;
    //                    model.StateMsg = "领取失败";
    //                    //领取失败删除领取成功记录
    //                    await ugrRepAsync.DeleteOneAsync(entity.ID);
    //                }

    //                if (item.Data != null)
    //                {
    //                    model.Name = item.Data.Name;
    //                    model.Type = (int)item.Data.Type;
    //                    model.ValidTime = string.Format("有效期: {0} - {1}", item.Data.EnableTime.ToString("yyyy-MM-dd"), item.Data.OverdueTime.ToString("yyyy-MM-dd"));
    //                    result.Data.CouponList.Add(model);
    //                }
    //            }
    //        }

    //        if (result.Data.CouponList.Count == StoreCountError)
    //        {
    //            result.Code = ClientCode.GetUpperLimit;
    //            result.Message = "您已达到优惠券领取限额";
    //            result.Data = null;
    //            return result;
    //        }

    //        if (result.Data.CouponList.Count == FailCount && FailCount != StoreCountError)
    //        {
    //            result.Code = ClientCode.Fail;
    //            result.Message = result.Code.Desc();
    //            result.Data = null;
    //        }

    //        return result;
    //    }

    //    #endregion

    //    #region 新增临时满赠规则

    //    /// <summary>
    //    /// 新增临时满赠规则
    //    /// </summary>
    //    /// <param name="entity"></param>
    //    /// <returns></returns>
    //    public void AddIncentiveRule(IncentiveRule_201704 entity)
    //    {
    //        irRep.Add(entity);
    //    }

    //    #endregion

    //    #region 新增满赠券投放信息

    //    /// <summary>
    //    /// 新增满赠券投放信息
    //    /// </summary>
    //    /// <param name="entity"></param>
    //    /// <returns></returns>
    //    public void AddCouponPutInInfo(CouponPutInInfo_201704 entity)
    //    {
    //        cpiiRep.Add(entity);
    //    }

    //    #endregion

    //    #region 更新满赠券投放数据

    //    /// <summary>
    //    /// 更新满赠券投放数据
    //    /// </summary>
    //    /// <param name="entity"></param>
    //    /// <returns></returns>
    //    public void ModifyCouponPutInInfo(CouponPutInInfo_201704 entity)
    //    {
    //        cpiiRep.Modify(entity);
    //    }

    //    #endregion
    //}
}

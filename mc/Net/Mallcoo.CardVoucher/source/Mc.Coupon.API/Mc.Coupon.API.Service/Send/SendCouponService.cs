using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.CardVoucher.API.Business;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.Coupon.API.ClientCode;
using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Coupon.API.Repository;
using Mc.Coupon.API.Repository.Record;
using Mc.Coupon.API.Repository.TaskR;
using Mc.UniqueCode.Client;
using MongoDB.Driver;
using MongoDB.Repository;

namespace Mc.Coupon.API.Service
{
    /// <summary>
    /// 发券服务
    /// </summary>
    public class SendCouponService
    {
        #region 初始化

        /// <summary>
        /// 投放券管理-异步仓储
        /// </summary>
        private PutInCouponManageRepositoryAsync picmRepAsync => RepositoryContainer.Resolve<PutInCouponManageRepositoryAsync>();

        /// <summary>
        /// 券信息-异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync cviRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        /// <summary>
        /// 用户领取券记录-异步仓储
        /// </summary>
        private UserGetCouponRecordRepositoryAsync ugcrRepAsync => RepositoryContainer.Resolve<UserGetCouponRecordRepositoryAsync>();

        /// <summary>
        /// 每日领券记录-异步仓储
        /// </summary>
        private EDGetCouponRecordRepositoryAsync edgcrRepAsync => RepositoryContainer.Resolve<EDGetCouponRecordRepositoryAsync>();

        /// <summary>
        /// 每人每日领券记录 - 异步仓储
        /// </summary>
        private UserEDGetCouponRecordRepository UserEDGetCouponRecordRep => RepositoryContainer.Resolve<UserEDGetCouponRecordRepository>();

        /// <summary>
        /// 券模板信息-异步仓储
        /// </summary>
        private CardVoucherRuleRepositoryAsync cvrRepAsync => RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>();

        /// <summary>
        /// 第三方VCode-异步仓储
        /// </summary>
        private ThirdPartyVCodeRepositoryAsync tpvcRepAsync => RepositoryContainer.Resolve<ThirdPartyVCodeRepositoryAsync>();

        ///// <summary>
        ///// 券操作记录-异步仓储
        ///// </summary>
        //private CouponLifeCycleRepositoryAsync coRepAsync => RepositoryContainer.Resolve<CouponLifeCycleRepositoryAsync>();

        ///// <summary>
        ///// 领取通知 任务-异步仓储
        ///// </summary>
        //private SendCouponNoticeTaskRepositoryAsync scntRepAsync => RepositoryContainer.Resolve<SendCouponNoticeTaskRepositoryAsync>();

        ///// <summary>
        ///// 发券信息实体-异步仓储
        ///// </summary>
        //private SendCouponInfoRepositoryAsync sciRepAsync => RepositoryContainer.Resolve<SendCouponInfoRepositoryAsync>();

        ///// <summary>
        ///// 小票二维码详情-异步仓储
        ///// </summary>
        //private SmallTicketQrCodeInfoRepositoryAsync stqciRepAsync => RepositoryContainer.Resolve<SmallTicketQrCodeInfoRepositoryAsync>();

        ///// <summary>
        ///// 小票二维码-异步仓储
        ///// </summary>
        //private SmallTicketQrCodeRepositoryAsync stqcRepAsync => RepositoryContainer.Resolve<SmallTicketQrCodeRepositoryAsync>();

        ///// <summary>
        ///// 卡券用户信息补全任务 - 异步仓储
        ///// </summary>
        //private CouponUserComplementTaskRepositoryAsync cuctRepAsync => RepositoryContainer.Resolve<CouponUserComplementTaskRepositoryAsync>();

        /// <summary>
        /// 卡券过期任务表，将到了过期时间的卡券全部过期掉 - 异步仓储
        /// </summary>
        private CouponExpireTaskRepository couponExpireTaskRepAsync => RepositoryContainer.Resolve<CouponExpireTaskRepository>();

        /// <summary>
        /// 券附属模板信息表 仓储
        /// </summary>
        //private CouponAffiliateRepositoryAsync couponAffiliateRepAsync => RepositoryContainer.Resolve<CouponAffiliateRepositoryAsync>();

        /// <summary>
        /// 券附属模板信息表V2 仓储
        /// </summary>
        private CouponAffiliateV2RepositoryAsync couponAffiliateV2RepAsync => RepositoryContainer.Resolve<CouponAffiliateV2RepositoryAsync>();

        /// <summary>
        /// 券中心 - 券模板表 仓储
        /// </summary>
        private CouponRuleRepositoryAsync cc_CouponRuleRepAsync => RepositoryContainer.Resolve<CouponRuleRepositoryAsync>();

        /// <summary>
        /// 发券接口后续流程补全任务 - 异步仓储
        /// </summary>
        private SendCouponFollowUpTaskRepositoryAsync scfuTaskRepAsync => RepositoryContainer.Resolve<SendCouponFollowUpTaskRepositoryAsync>();

        /// <summary>
        /// 已发券删除任务 异步仓储
        /// </summary>
        private SendAbandonedTaskRepositoryAsync sendAbandonedTaskRepAsync => RepositoryContainer.Resolve<SendAbandonedTaskRepositoryAsync>();

        #endregion

        #region 发券
        /// <summary>
        /// 发券
        /// </summary>
        /// <param name="param"></param>
        /// <param name="sendMax">发券接口一次最多支持发放的卡券张数</param>
        /// <returns></returns>
        public async Task<APIResponse<List<SendCouponModel>>> SendCoupon(SendCouponParam param, int sendMax = 100)
        {
            APIResponse<List<SendCouponModel>> result = new APIResponse<List<SendCouponModel>>();

            #region 基础参数验证
            APIResponse<List<PutInCouponManage>> sendCouponParamCheckResult = await SendCouponParamCheck(param, sendMax);
            if (sendCouponParamCheckResult.Code != APIClientCode.Success)
            {
                result.Code = sendCouponParamCheckResult.Code;
                result.Message = sendCouponParamCheckResult.Message;
                return result;
            }
            //获取其对应的投放数据集合
            List<PutInCouponManage> picmList = sendCouponParamCheckResult.Data;
            #endregion

            #region 获取券模板数据
            var getCVRListResponse = await GetCVRListBySend(param, picmList);
            if (getCVRListResponse.Code != APIClientCode.Success)
            {
                result.Code = getCVRListResponse.Code;
                result.Message = getCVRListResponse.Message;
                return result;
            }
            List<CardVoucherRule> cvrList = getCVRListResponse.Data.Item1;
            List<CouponRule> ccRuleList = getCVRListResponse.Data.Item2;
            #endregion

            var nowTime = DateTime.Now;

            #region 请求参数 与 数据库中 实际数据对比验证
            result = SendDataComparison(param, picmList, cvrList, nowTime);
            if (result.Code != APIClientCode.Success)
            {
                return result;
            }
            #endregion

            #region 获取本批次发券信息中，已经发放过的券集合
            List<CardVoucherInfo> checkList = await cviRepAsync.BatchCheckSend(param.MallID, param.UserList);
            #endregion

            #region 循环发券
            //已生成的券实体集合
            List<CardVoucherInfo> couponList = new List<CardVoucherInfo>();
            //已经成功绑定过券的第三方券码实体
            List<ThirdPartyVCode> tpvcList = new List<ThirdPartyVCode>();

            //存储发券成功的
            var successList = new List<SendCouponModel>();
            //存储发券失败的
            var failureList = new List<SendCouponModel>();
            //已经发送成功的券信息
            var cviList_success = new List<CardVoucherInfo>();
            foreach (var item in param.UserList)
            {
                #region 判断是否还需要继续执行
                if (param.IsAllSuccess && failureList.Count > 0)
                {
                    break;
                }
                #endregion

                //获取对应投放实体数据
                var picm = picmList.FirstOrDefault(x => x.ID == item.PICMID);
                //获取对应券模板实体数据
                var cvr = cvrList.FirstOrDefault(x => x.ID == picm.CardVoucherRuleID);
                //获取对应券中心的券模板实体数据
                var ccRule = ccRuleList.FirstOrDefault(x => x.PlatformID == picm.CardVoucherRuleID);
                //获取对应商场的名称
                string mallName = GetMallNameByCvr(cvr, param.MallID);

                #region 检查券是否已经发放过
                var repeatCheckResult = RepeatSendCheck(param.MallID, item.UserID, item.TraceID, item.BussinessID, cvr, checkList, successList);
                if (!repeatCheckResult) { continue; }
                #endregion

                #region 领取限制验证
                bool maxGetInfiniteCheckResult = await MaxGetInfiniteCheck(param.MallID, picm, item, failureList);
                if (!maxGetInfiniteCheckResult) { continue; }
                #endregion

                #region 获取第三方券码
                ThirdPartyVCode tpvc = null;
                //判断是否需要获取第三方券码
                if (cvr.IsThirdVCode)
                {
                    //获取第三方券码
                    tpvc = await tpvcRepAsync.GetVCode(param.MallID, picm.CardVoucherRuleID);
                    if (tpvc == null)
                    {
                        #region 恢复【每日领取数量】和【每人领取数量】和【每人每日领取数量】的统计数据
                        await RestoreGetCount(param.MallID, item.UserID, item.PICMID, true, true, true);
                        #endregion
                        var model = Mc.Util.ModelConverter.ConvertObject<SendCoupon_UserInfo, SendCouponModel>(item);
                        model.Code = APIClientCode.StockNotEnough;
                        model.CodeMsg = model.Code.GetDesc() + "【获取第三方券码失败】";
                        failureList.Add(model);
                        continue;
                    }
                }
                #endregion

                #region 扣除库存
                //扣除库存
                var StoreOverCount = await picmRepAsync.OperatingStoreOverCount(item.PICMID, param.MallID, param.GroupID, -1);
                //判断库存是否扣除成功
                if (StoreOverCount == null) //扣除失败
                {
                    #region 恢复【每日领取数量】和【每人领取数量】和【每人每日领取数量】的统计数据
                    await RestoreGetCount(param.MallID, item.UserID, item.PICMID, true, true, true);
                    #endregion
                    #region 第三方券码还原
                    await RestoreThirdVCode(cvr.IsThirdVCode, tpvc);
                    #endregion
                    var model = Mc.Util.ModelConverter.ConvertObject<SendCoupon_UserInfo, SendCouponModel>(item);
                    model.Code = APIClientCode.StockNotEnough;
                    model.CodeMsg = model.Code.GetDesc() + "【投放库存扣除失败】";
                    failureList.Add(model);
                    continue;
                }
                #endregion

                #region 生成券
                CardVoucherInfo coupon = GetCouponEntity(param, item, picm, cvr, ccRule, tpvc, nowTime, mallName);
                coupon.ID = coupon.PlatformID = await cviRepAsync.CreateIncIDAsync();
                couponList.Add(coupon);
                #endregion

                #region 第三方券码绑定到券
                //判断是否需要绑定
                if (cvr.IsThirdVCode && tpvc != null)
                {
                    tpvc = await tpvcRepAsync.BindCoupon(tpvc.ID, coupon.ID);
                    tpvcList.Add(tpvc);
                }
                #endregion
            }

            //批量生成猫酷券码并绑定到券
            await SetVCodeBatch(couponList, cvrList);

            #region 保存券实体数据到数据库中
            await SaveCouponList(param, picmList, cvrList, ccRuleList, nowTime, couponList, tpvcList, successList, failureList, cviList_success);
            #endregion

            #endregion

            #region 判断是否需进行退券的
            var failBackResponse = await FailBack(param, cviList_success, failureList);
            if (failBackResponse.Code != APIClientCode.Success)
            {
                return failBackResponse;
            }
            #endregion

            //修改券的领取状态
            await ReceiveCVI(param, cviList_success);

            //将发放成功的卡券保存到 卡券待过期任务表 中
            await AddCouponExpireTask(cviList_success);

            //发券成功后续流程补全任务保存
            await SavenSendFollowUp(cviList_success, param);

            ////成功的券处理（增加发券统计、创建券生命周期）
            //await SaveStatistics(cviList_success, param);

            ////领券成功推送消息任务保存
            //await SaveSendNoticeTask(cviList_success, param.MallID, param.ChangeChannel);

            ////发券成功后的用户信息补全任务
            //await AddMakeCouponUserTask(cviList_success);

            ////将状态变更需要通知的券保存到 券状态变更通知任务表 中
            //await TaskService.GetInstance.SaveCouponUseStateNotityTask(cviList_success, CouponChangeType.Receive);

            #region 组装成功返回结果
            result.Code = APIClientCode.Success;
            result.Message = result.Code.GetDesc();
            result.Data = new List<SendCouponModel>();
            result.Data.AddRange(successList);
            if (!param.IsAllSuccess && failureList.Count > 0)
            {
                result.Data.AddRange(failureList);
            }
            return result;
            #endregion
        }

        /// <summary>
        /// 从券模板中获取对应商场的名称
        /// </summary>
        /// <param name="cvr"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        private string GetMallNameByCvr(CardVoucherRule cvr, long mallID)
        {
            if (cvr.JoinMallList == null || cvr.JoinMallList.Count == 0)
            {
                return null;
            }

            JoinMall joinMall = cvr.JoinMallList.FirstOrDefault(x => x.ID == mallID);
            if (joinMall == null)
            {
                return null;
            }

            return joinMall.Name;
        }

        /// <summary>
        /// 获取已领取券的返回Model
        /// </summary>
        /// <param name="check"></param>
        /// <param name="cvr"></param>
        /// <param name="traceID"></param>
        /// <param name="businessID"></param>
        /// <returns></returns>
        private SendCouponModel GetCouponReceiveModel(CardVoucherInfo check, CardVoucherRule cvr, string traceID, string businessID)
        {
            var model = Mc.Util.ModelConverter.ConvertObject<CardVoucherInfo, SendCouponModel>(check);
            model.Code = APIClientCode.CouponReceive;
            model.CodeMsg = "通过检查【TraceID】发现券" + model.Code.GetDesc();
            model.CVIID = check.ID;
            model.CVRID = check.CardVoucherRuleID;
            model.PICMID = check.PutInCouponManageID.ToString();
            model.ShowType = cvr.ShowType;
            model.MallID = check.MallID;
            model.VCode = check.VCode;
            model.EnableTime = check.EnableTime;
            model.OverdueTime = check.OverdueTime;

            model.BussinessID = businessID;
            model.TraceID = traceID;

            return model;
        }

        #region 保存券实体数据到数据库中
        /// <summary>
        /// 保存券实体数据到数据库中
        /// </summary>
        /// <param name="param"></param>
        /// <param name="picmList"></param>
        /// <param name="cvrList"></param>
        /// <param name="ccRuleList"></param>
        /// <param name="nowTime"></param>
        /// <param name="couponList"></param>
        /// <param name="tpvcList"></param>
        /// <param name="successList"></param>
        /// <param name="failureList"></param>
        /// <param name="cviList_success"></param>
        /// <returns></returns>
        private async Task SaveCouponList(SendCouponParam param, List<PutInCouponManage> picmList, List<CardVoucherRule> cvrList, List<CouponRule> ccRuleList, DateTime nowTime, List<CardVoucherInfo> couponList, List<ThirdPartyVCode> tpvcList, List<SendCouponModel> successList, List<SendCouponModel> failureList, List<CardVoucherInfo> cviList_success)
        {
            var affiliateV2Cache = new Dictionary<string, CouponAffiliateV2>();
            foreach (CardVoucherInfo coupon in couponList)
            {
                SendCoupon_UserInfo sendUserInfo = param.UserList.First(x => x.UserID == coupon.UserID && x.TraceID == coupon.TraceID);
                ThirdPartyVCode tpvc = tpvcList.FirstOrDefault(x => x.CardVoucherInfoID == coupon.ID);

                //获取对应投放实体数据
                var picm = picmList.FirstOrDefault(x => x.ID == sendUserInfo.PICMID);
                //获取对应券模板实体数据
                var cvr = cvrList.FirstOrDefault(x => x.ID == picm.CardVoucherRuleID);
                //获取对应券中心的券模板实体数据
                var ccRule = ccRuleList.FirstOrDefault(x => x.PlatformID == picm.CardVoucherRuleID);

                //如果没有正确的生成券码，则将其全部还原
                if (string.IsNullOrWhiteSpace(coupon.VCode))
                {
                    failureList.Add(await FailRestoreBase(param, sendUserInfo, picm, coupon, cvr, tpvc, APIClientCode.CouponGeneralVCodeFail));
                    continue;
                }

                //保存券数据
                var createCouponResult = await CreateCoupon(coupon, param, sendUserInfo, picm, cvr, ccRule, tpvc, nowTime, failureList, affiliateV2Cache);
                if (!createCouponResult) { continue; }
                cviList_success.Add(coupon);

                #region 组装发券成功结果
                var successModel = Mc.Util.ModelConverter.ConvertObject<SendCoupon_UserInfo, SendCouponModel>(sendUserInfo);
                successModel.MallID = param.MallID;
                successModel.Code = APIClientCode.Success;
                successModel.CodeMsg = successModel.Code.GetDesc();
                successModel.OverdueTime = coupon.OverdueTime;
                successModel.EnableTime = coupon.EnableTime;
                successModel.VCode = coupon.VCode;
                successModel.CVIID = coupon.ID;
                successModel.CVRID = coupon.CardVoucherRuleID;
                successModel.ShowType = cvr.ShowType;
                successList.Add(successModel);
                #endregion
            }
        }
        #endregion

        #region 发券接口入参基础校验
        /// <summary>
        /// 发券接口入参基础校验
        /// </summary>
        /// <param name="param">发券接口入参</param>
        /// <param name="sendMax">最大发券数量限制</param>
        /// <returns></returns>
        private async Task<APIResponse<List<PutInCouponManage>>> SendCouponParamCheck(SendCouponParam param, int sendMax)
        {
            var result = new APIResponse<List<PutInCouponManage>>();
            if (param.UserList.Where(x => string.IsNullOrWhiteSpace(x.TraceID) || x.UserID < 1
            || x.PICMID < 1).ToList().Count > 0 || param.ChangeChannel == CouponChangeChannelV2.None || param.ChangePlatform == CouponChangePlatformV2.None)
            {
                result.Code = APIClientCode.ParamError;
                result.Message = result.Code.GetDesc() + ".01";
                return result;
            }
            #region “发券方”相关信息处理
            var tupSendInfo = CouponBusiness.GetSendInfo(param.SendType, param.SendShopID, param.ChangeChannel);
            param.SendType = tupSendInfo.Item1;
            param.SendShopID = tupSendInfo.Item2;
            #endregion
            #region 发券方验证（主动式发券）
            if (param.SendType == OperationMethod.Shop && param.SendShopID <= 0)
            {
                result.Code = APIClientCode.ParamError;
                result.Message = result.Code.GetDesc() + "【发券方为商户时，SendShopID必须有值】";
                return result;
            }
            #endregion
            #region 每次最多发放卡券数量验证
            if (param.UserList.Count > sendMax)
            {
                result.Code = APIClientCode.DataOverflow;
                result.Message = string.Format(result.Code.GetDesc() + "【MaxCount：{0}】", sendMax);
                return result;
            }
            #endregion

            #region 验证并获取券模板投放数据
            //获取不重复的投放ID
            var picmIDList = param.UserList.Select(x => x.PICMID).Distinct().ToList();
            if (picmIDList == null || picmIDList.Count == 0)
            {
                result.Code = APIClientCode.ParamError;
                result.Message = result.Code.GetDesc() + "【部分投放ID有问题】";
                return result;
            }
            //获取券模板投放信息
            var picmList = await picmRepAsync.GetListForSend(picmIDList);
            //判断投放数据是否正常
            if (picmList == null || picmIDList.Count != picmList.Count)
            {
                result.Code = APIClientCode.ParamError;
                result.Message = result.Code.GetDesc() + "【所有投放ID有问题】";
                return result;
            }
            #endregion

            result.Data = picmList;
            return result;
        }
        #endregion

        #region 发券接口的券是否已发放过验证
        /// <summary>
        /// 发券接口的券是否已发放过验证
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="traceID">TraceID</param>
        /// <param name="cvr">券模板实体</param>
        /// <param name="checkList">重复发放的券集合</param>
        /// <param name="successList">发放成功的券集合</param>
        /// <returns>true：无需暂停，false：要暂停</returns>
        private bool RepeatSendCheck(long mallID, long userID, string traceID, string businessID, CardVoucherRule cvr
            , List<CardVoucherInfo> checkList, List<SendCouponModel> successList)
        {
            CardVoucherInfo check = checkList.FirstOrDefault(x => x.MallID == mallID && x.UserID == userID && x.TraceID == traceID);
            if (check != null)
            {
                successList.Add(GetCouponReceiveModel(check, cvr, traceID, businessID));
                return false;
            }

            return true;
        }
        #endregion

        #region 创建并保存券数据
        /// <summary>
        /// 创建并保存券数据
        /// </summary>
        /// <param name="coupon">券实体</param>
        /// <param name="param">发券接口入参</param>
        /// <param name="item">发券接口入参的具体发券参数</param>
        /// <param name="picm">投放实体</param>
        /// <param name="cvr">猫酷券模板实体</param>
        /// <param name="ccRule">券中心模板实体</param>
        /// <param name="tpvc">第三方券码实体</param>
        /// <param name="nowTime">当前时间</param>
        /// <param name="failureList">发放失败的券结果集合</param>
        /// <returns>item1：（true：无需暂停，false：要暂停），item2：生成的券实体</returns>
        private async Task<bool> CreateCoupon(CardVoucherInfo coupon, SendCouponParam param, SendCoupon_UserInfo item, PutInCouponManage picm, CardVoucherRule cvr
            , CouponRule ccRule, ThirdPartyVCode tpvc, DateTime nowTime, List<SendCouponModel> failureList, Dictionary<string, CouponAffiliateV2> affiliateV2Cache)
        {
            /**
             * 这里之所以增加try catch 是因为新增的时候可能触碰到唯一索引报错（防止并发导致重复发放）
             */
            try
            {

                //获取附属券信息实体
                CouponAffiliate affiliate = GetCouponAffiliateEntity(cvr, ccRule, coupon.ID, item.RemarkNodeList, nowTime);
                //获取对应附属信息V2
                string uniqueID = CouponBusiness.BuildUniqueId(affiliate);
                CouponAffiliateV2 affiliateV2;
                //是否需要新增V2
                bool isV2Add = false;
                if (affiliateV2Cache.TryGetValue(uniqueID, out affiliateV2))
                {
                    isV2Add = false;
                }
                else
                {
                    affiliateV2 = await couponAffiliateV2RepAsync.GetByUniqueID(uniqueID);
                    if (affiliateV2 == null)
                    {
                        isV2Add = true;
                        affiliateV2 = CouponBusiness.ConvertV1ToV2(affiliate, uniqueID);
                        affiliateV2.ID = await couponAffiliateV2RepAsync.CreateNewID();
                    }
                    affiliateV2Cache[uniqueID] = affiliateV2;
                }
                coupon.CAV2ID = affiliateV2.ID;

                //新增券
                await cviRepAsync.Add(coupon);
                //新增券对应的附属模板信息
                //await couponAffiliateRepAsync.InsertAsync(affiliate);
                //新增券对应的附属模板信息V2
                if (isV2Add)
                {
                    await couponAffiliateV2RepAsync.Add(affiliateV2);
                }
                return true;
            }
            catch (Exception ex)
            {
                #region 失败还原
                APIClientCode failCode = APIClientCode.SaveCouponFail;
                CardVoucherInfo existsCoupon = await cviRepAsync.CheckSend(param.MallID, item);
                if (existsCoupon != null)
                {
                    failCode = APIClientCode.CouponReceive;
                }
                failureList.Add(await FailRestoreBase(param, item, picm, existsCoupon, cvr, tpvc, failCode));
                return false;
                #endregion
            }
        }

        /// <summary>
        /// 获取新增券数据报错的失败Code
        /// </summary>
        /// <param name="param"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task<APIClientCode> GetAddCouponFailCode(SendCouponParam param, SendCoupon_UserInfo item)
        {
            APIClientCode failCode = APIClientCode.SaveCouponFail;
            CardVoucherInfo existsCoupon = await cviRepAsync.CheckSend(param.MallID, item);
            if (existsCoupon != null)
            {
                failCode = APIClientCode.CouponReceive;
            }

            return failCode;
        }

        /// <summary>
        /// 失败还原基本信息
        /// </summary>
        /// <param name="param"></param>
        /// <param name="item"></param>
        /// <param name="picm"></param>
        /// <param name="check"></param>
        /// <param name="cvr"></param>
        /// <param name="tpvc"></param>
        /// <returns></returns>
        private async Task<SendCouponModel> FailRestoreBase(SendCouponParam param, SendCoupon_UserInfo item, PutInCouponManage picm, CardVoucherInfo check
            , CardVoucherRule cvr, ThirdPartyVCode tpvc, APIClientCode failCode)
        {
            #region 恢复【每日领取数量】和【每人领取数量】和【每人每日领取数量】的统计数据
            await RestoreGetCount(param.MallID, item.UserID, item.PICMID, true, true, true);
            #endregion
            #region 第三方券码还原
            await RestoreThirdVCode(cvr.IsThirdVCode, tpvc);
            #endregion
            #region 库存还原
            await picmRepAsync.OperatingStoreOverCount(picm.ID, param.MallID, param.GroupID, 1);
            #endregion

            SendCouponModel model = null;
            if (failCode == APIClientCode.CouponReceive)
            {
                //已经领取过
                model = GetCouponReceiveModel(check, cvr, item.TraceID, item.BussinessID);
            }
            else
            {
                //常规错误
                model = Mc.Util.ModelConverter.ConvertObject<SendCoupon_UserInfo, SendCouponModel>(item);
                model.Code = failCode;
                model.CodeMsg = model.Code.GetDesc();
            }
            return model;
        }
        #endregion

        #region 发券时的领取限制验证
        /// <summary>
        /// 发券时的领取限制验证
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="picm">投放实体</param>
        /// <param name="item">发券接口入参中的要发放券信息的入参实体</param>
        /// <param name="failureList">发放失败的券信息集合</param>
        /// <returns>true：无需暂停，false：要暂停</returns>
        private async Task<bool> MaxGetInfiniteCheck(long mallID, PutInCouponManage picm, SendCoupon_UserInfo item, List<SendCouponModel> failureList)
        {
            #region 每日领取限制验证
            //判断是否开启啦每日无限领取
            if (!picm.IsEDMaxGetInfinite)
            {
                //当未开启每日无限领取时，判断后台设置的每日最多领取数量是否有值
                if (picm.EDMaxGet <= 0)
                {
                    var model = Mc.Util.ModelConverter.ConvertObject<SendCoupon_UserInfo, SendCouponModel>(item);
                    model.Code = APIClientCode.UpdateEDGetFailure;
                    model.CodeMsg = model.Code.GetDesc() + "【后台设置的每日最多领取数量为0】";
                    failureList.Add(model);
                    return false;
                }
            }
            //增加券模板的当日领取数量
            var edgcr = await edgcrRepAsync.UpdateGetCount(picm.ID, picm.EDMaxGet, Mc.Web.Util.Common.GetDaysNumber(), mallID, picm.IsEDMaxGetInfinite);
            if (edgcr == null)
            {
                var model = Mc.Util.ModelConverter.ConvertObject<SendCoupon_UserInfo, SendCouponModel>(item);
                model.Code = APIClientCode.EDGetInventoryShortage;
                model.CodeMsg = model.Code.GetDesc();
                failureList.Add(model);
                return false;
            }
            #endregion

            #region 每人领取限制验证
            if (!picm.IsEPMaxGetInfinite)
            {
                //当未开启每人无限领取时，判断后台设置的每人最多领取数量是否有值
                if (picm.EPMaxGet <= 0)
                {
                    var model = Mc.Util.ModelConverter.ConvertObject<SendCoupon_UserInfo, SendCouponModel>(item);
                    model.Code = APIClientCode.UpdateEPGetFailure;
                    model.CodeMsg = model.Code.GetDesc() + "【后台设置的每人最多领取数量为0】";
                    failureList.Add(model);
                    return false;
                }
            }
            //增加券模板的每人领取数量
            var ugcr = await ugcrRepAsync.UpdateUserGetCount(item.UserID, item.PICMID, mallID, picm.EPMaxGet, picm.IsEPMaxGetInfinite);
            if (ugcr == null)
            {
                #region 回滚每日领取数量
                await RestoreGetCount(mallID, item.UserID, item.PICMID, true);
                #endregion
                var model = Mc.Util.ModelConverter.ConvertObject<SendCoupon_UserInfo, SendCouponModel>(item);
                model.Code = APIClientCode.UserGetInventoryShortage;
                model.CodeMsg = model.Code.GetDesc();
                failureList.Add(model);
                return false;
            }
            #endregion

            #region 每人每日领取限制
            //当未开启每人无限领取时，判断后台设置的每人最多领取数量是否有值
            if (picm.IsEPEDMaxGetInfinite.HasValue) //兼容老数据和老的操作
            {
                if (!picm.IsEPEDMaxGetInfinite.Value && picm.EPEDMaxGet <= 0)
                {
                    var model = Mc.Util.ModelConverter.ConvertObject<SendCoupon_UserInfo, SendCouponModel>(item);
                    model.Code = APIClientCode.UpdateEPEDGetFailure;
                    model.CodeMsg = model.Code.GetDesc() + "【后台设置的每人每日最多领取数量为0】";
                    failureList.Add(model);
                    return false;
                }
                //增加券模板的每人领取数量
                var userEDGet = await UserEDGetCouponRecordRep.AddGetCount(mallID, item.PICMID, item.UserID, Mc.Web.Util.Common.GetDaysNumber(), picm.EPEDMaxGet, picm.IsEPEDMaxGetInfinite.Value);
                if (userEDGet == null)
                {
                    //回滚每日领取数量 和 每人领取数量
                    await RestoreGetCount(mallID, item.UserID, item.PICMID, true, true);

                    var model = Mc.Util.ModelConverter.ConvertObject<SendCoupon_UserInfo, SendCouponModel>(item);
                    model.Code = APIClientCode.UserEDGetInventoryShortage;
                    model.CodeMsg = model.Code.GetDesc();
                    failureList.Add(model);
                    return false;
                }
            }
            #endregion

            return true;
        }
        #endregion

        #region 将发放成功的卡券保存到 卡券待过期任务表 中
        /// <summary>
        /// 将发放成功的卡券保存到 卡券待过期任务表 中
        /// </summary>
        /// <param name="cviList">发放成功的卡券集合</param>
        /// <returns></returns>
        private async Task AddCouponExpireTask(List<CardVoucherInfo> cviList)
        {
            if (cviList == null || cviList.Count == 0) { return; }

            List<CouponExpireTask> couponExpireTasks = new List<CouponExpireTask>();
            foreach (var cvi in cviList)
            {
                couponExpireTasks.Add(new CouponExpireTask()
                {
                    PICID = cvi.PutInChannelID,
                    CVIID = cvi.ID,
                    MallID = cvi.MallID,
                    OverdueTime = cvi.OverdueTime,
                    OverdueTimeFormat = int.Parse(cvi.OverdueTime.ToString("yyyyMMdd")),
                });
            }

            if (couponExpireTasks.Count == 0) { return; }
            await couponExpireTaskRepAsync.AddBatch(couponExpireTasks);
        }
        #endregion

        //#region 发券成功后的用户信息补全任务
        ///// <summary>
        ///// 发券成功后的用户信息补全任务
        ///// </summary>
        ///// <param name="cviList">发放成功的卡券实体集合</param>
        ///// <returns></returns>
        //private async Task AddMakeCouponUserTask(List<CardVoucherInfo> cviList)
        //{
        //    if (cviList == null || cviList.Count == 0) { return; }

        //    List<CouponUserComplementTask> makeCouponUserTasks = new List<CouponUserComplementTask>();
        //    foreach (var cvi in cviList)
        //    {
        //        //已经有会员卡号、手机号、昵称的卡券，不需要再做补全
        //        if (!string.IsNullOrEmpty(cvi.CardNo) && !string.IsNullOrEmpty(cvi.Mobile) && !string.IsNullOrEmpty(cvi.NickName))
        //        {
        //            continue;
        //        }

        //        makeCouponUserTasks.Add(new CouponUserComplementTask() { MallID = cvi.MallID, CVIID = cvi.ID });
        //    }

        //    if (makeCouponUserTasks.Count == 0) { return; }
        //    await cuctRepAsync.AddBatch(makeCouponUserTasks);
        //}
        //#endregion

        #region 做退券处理
        /// <summary>
        /// 做退券处理
        /// </summary>
        /// <param name="param">发券请取参数</param>
        /// <param name="cviList_success">发放成功的券集合</param>
        /// <param name="failureList">发放失败的券集合</param>
        /// <returns></returns>
        private async Task<APIResponse<List<SendCouponModel>>> FailBack(SendCouponParam param, List<CardVoucherInfo> cviList_success, List<SendCouponModel> failureList)
        {
            APIResponse<List<SendCouponModel>> response = new APIResponse<List<SendCouponModel>>();

            //如果没要求全部成功 或者 没有发放失败的券时，则不需要做退券操作
            if (!param.IsAllSuccess || failureList.Count == 0)
            {
                return response;
            }

            //获取所有成功的券ID
            var cviIDList = cviList_success.Select(x => x.ID).ToList();
            //废弃已成功的券
            await AbandonedCoupon(cviIDList);
            //恢复已经使用掉的第三方券码
            await tpvcRepAsync.RestoreVCode(param.MallID, cviIDList);

            #region 库存与领取统计还原
            var picmDict = cviList_success.GroupBy(x => x.PutInCouponManageID).ToDictionary(x => x.Key);
            foreach (var item in picmDict)
            {
                //库存还原
                await picmRepAsync.OperatingStoreOverCount(item.Key, param.MallID, param.GroupID, item.Value.Count());
            }
            #endregion

            #region 【每日领取统计还原】、【每人领取统计还原】、【每人每日领取统计还原】
            foreach (var cvi_success in cviList_success)
            {
                await RestoreGetCount(param.MallID, cvi_success.UserID, cvi_success.PutInCouponManageID, true, true, true);
            }
            #endregion

            response.Code = APIClientCode.PartOfTheSuccessOfTheFailure;
            response.Message = response.Code.GetDesc() + "【有部分券未发放成功，导致整体发券失败了】";
            response.Data = failureList;
            return response;
        }

        #region 废弃已成功的券
        /// <summary>
        /// 废弃已成功的券
        /// </summary>
        /// <param name="cviIDList">发成功的券ID集合</param>
        /// <returns></returns>
        private async Task AbandonedCoupon(List<long> cviIDList)
        {
            //废弃已经领取到的券
            await cviRepAsync.Abandoned(cviIDList);

            //将废弃的券写入任务表中
            SendAbandonedTask saTask = new SendAbandonedTask()
            {
                CouponIDList = cviIDList,
                CreateTime = DateTime.Now
            };
            await sendAbandonedTaskRepAsync.Add(saTask);
        }
        #endregion
        #endregion

        #region 获取需要发放的券模板数据集合
        /// <summary>
        /// 获取需要发放的券模板数据集合
        /// </summary>
        /// <param name="param">发券接口入参</param>
        /// <param name="picmList">投放数据集合</param>
        /// <returns></returns>
        private async Task<APIResponse<Tuple<List<CardVoucherRule>, List<CouponRule>>>> GetCVRListBySend(SendCouponParam param
            , List<PutInCouponManage> picmList)
        {
            APIResponse<Tuple<List<CardVoucherRule>, List<CouponRule>>> response = new APIResponse<Tuple<List<CardVoucherRule>, List<CouponRule>>>();

            #region 获取猫酷券模板
            var cvrIDList = picmList.Select(x => x.CardVoucherRuleID).Distinct().ToList();
            List<CardVoucherRule> cvrList = await cvrRepAsync.GetListForSend(cvrIDList);
            if (cvrList == null || cvrList.Count != cvrIDList.Count)
            {
                response.Code = APIClientCode.DataError;
                response.Message = response.Code.GetDesc() + "【券模板数据有问题】";
                return response;
            }
            #endregion

            #region 获取券中心记录的券模板数据
            IEnumerable<long> cvrIDs = cvrList.Select(x => x.ID);
            List<CouponRule> ccRuleList = await cc_CouponRuleRepAsync.GetListForSend(cvrIDs, CouponBusiness.PLATFORMTYPE_VALUE);
            if (ccRuleList == null || ccRuleList.Count == 0)
            {
                response.Code = APIClientCode.DataError;
                response.Message = response.Code.GetDesc();
                return response;
            }
            #endregion

            response.Data = new Tuple<List<CardVoucherRule>, List<CouponRule>>(cvrList, ccRuleList);
            return response;
        }
        #endregion

        #region 拼接 券实体
        /// <summary>
        /// 拼接 券实体
        /// </summary>
        /// <param name="param">发券接口请求参数</param>
        /// <param name="item">发券接口当前要发放的这张券的请求参数</param>
        /// <param name="picm">投放实体</param>
        /// <param name="cvr">券模板实体</param>
        /// <param name="ccRule">券中心的券模板实体</param>
        /// <param name="tpvc">第三方券实体</param>
        /// <param name="nowTime">当前时间</param>
        /// <param name="mallName">商场名</param>
        /// <returns></returns>
        private CardVoucherInfo GetCouponEntity(SendCouponParam param, SendCoupon_UserInfo item, PutInCouponManage picm, CardVoucherRule cvr
           , CouponRule ccRule, ThirdPartyVCode tpvc, DateTime nowTime, string mallName)
        {
            var cvi = new CardVoucherInfo
            {
                BussinessID = item.BussinessID,
                CardNo = item.CardNo,
                CardVoucherRuleID = picm.CardVoucherRuleID,
                PlatformType = CouponBusiness.PLATFORMTYPE_VALUE,
                CouponCenterRuleID = ccRule.ID,
                ChannelNo = picm.PutInChannelNo,
                CreateTime = nowTime,
                UpdateTime = nowTime
            };

            //有效期拼接
            GetCouponInDate(cvr, cvi, item, nowTime);

            //当是 “入场券”时，将发券接口的 场次描述 赋值到券实体上
            if (cvr.Type == CardVoucherType.EntranceVoucher)
            {
                cvi.EntranceVoucherInfo = item.EntranceVoucherInfo;
            }
            cvi.IsExistWX = false;
            cvi.IsThirdVCode = cvr.IsThirdVCode;
            cvi.MallID = param.MallID;
            cvi.MallName = mallName;
            cvi.Mobile = item.Mobile;
            cvi.Name = cvr.Name;
            cvi.NickName = item.NickName;
            cvi.OPType = param.ChangePlatform;
            cvi.PutInChannelID = picm.PutInChannelID;
            cvi.PutInCouponManageID = picm.ID;
            cvi.ReceiveState = param.IsAllSuccess ? ReceiveState.NotReceive : param.ReceiveState;
            cvi.ReceiveTime = cvi.ReceiveState == ReceiveState.Receive ? DateTime.Now : DateTime.MinValue;
            cvi.State = State.Normal;
            cvi.ThirdPartyID = picm.ThirdPartyID;
            cvi.ThirdPartyItemID = picm.ThirdPartyItemID;
            cvi.ThirdPartyName = picm.ThirdPartyName;
            cvi.TraceID = item.TraceID;
            cvi.Type = cvr.Type;
            cvi.UserID = item.UserID;
            cvi.OriginalUID = item.UserID;
            cvi.UserName = item.UserName;
            cvi.VCode = (tpvc == null ? null : CouponBusiness.SynthetizeVCode(tpvc.Type, tpvc.VCode, cvr.ShowType));
            if (!string.IsNullOrEmpty(cvi.VCode))
            {
                cvi.PlatformVCode = cvi.VCode;
                cvi.CenterVCode = CouponBusiness.GetCenterVCode(cvi.VCode);
            }
            cvi.Verification = cvr.Verification;
            cvi.WXReceiveState = ReceiveState.NotReceive;
            #region 发券方信息记录（主动发券有，用户手动领取的则没有此记录）
            if (param.SendType != OperationMethod.None)
            {
                cvi.SendType = param.SendType;
                cvi.SendShopID = param.SendShopID;
            }
            #endregion
            cvi.VerifiRuleVersionID = cvr.VerifiRuleVersionID;
            #region 券所属方记录
            cvi.GroupID = cvr.GroupID;
            cvi.GroupRuleID = cvr.GroupRuleID;
            cvi.LevelType = cvr.LevelType;
            cvi.CreateLevelType = cvr.CreateLevelType;
            cvi.PutInLevelType = picm.PutInLevelType;
            if (cvr.JoinMallList != null && cvr.JoinMallList.Count > 0)
            {
                cvi.JoinMallIDList = cvr.JoinMallList.Select(x => x.ID).ToList();
            }
            else
            {
                cvi.JoinMallIDList = new List<long> { param.MallID };
            }
            cvi.ShopID = cvr.ShopID;
            cvi.ShopRuleID = cvr.ShopRuleID;
            #endregion
            //券优惠补差开关
            cvi.IsCompensation = cvr.IsCompensation;
            cvi.IsCompenScale = cvr.IsCompenScale;
            //券转赠开关
            cvi.IsDonation = cvr.IsDonation;
            //券消息提醒配置
            cvi.IsExpireMsg = cvr.IsExpireMsg;

            return cvi;
        }

        /// <summary>
        /// 拼接券信息的有效期
        /// </summary>
        /// <param name="cvr">券模板实体</param>
        /// <param name="cvi">券信息实体</param>
        /// <param name="item">发券接口当前要发放的这张券的请求参数</param>
        /// <param name="nowTime">当前时间</param>
        private void GetCouponInDate(CardVoucherRule cvr, CardVoucherInfo cvi, SendCoupon_UserInfo item, DateTime nowTime)
        {
            switch (cvr.IndateType)
            {
                case IndateType.Empty:  //当该券模板没有有效期时，从发券接口中获取有效期并赋值到券上
                    cvi.EnableTime = item.EnableTimeC.Value;
                    cvi.OverdueTime = item.OverdueTimeC.Value;
                    break;
                case IndateType.Fixed:  //固定有效期
                    cvi.EnableTime = cvr.FixedDateBegin;
                    cvi.OverdueTime = cvr.FixedDateEnd;
                    break;
                case IndateType.RelativeDays:   //相对有效期（天数）
                    //注：为了兼容老数据，DelayEffectiveTime = 0 表示当天生效，EffectiveDays = 1 有效天数 1 天
                    cvi.EnableTime = nowTime.Date.AddDays(cvr.DelayEffectiveDays).Add(cvr.DelayEffectiveTime);
                    cvi.OverdueTime = nowTime.Date.AddDays((cvr.DelayEffectiveDays + cvr.EffectiveDays - 1)).Add(cvr.EffectiveTime);
                    break;
                case IndateType.RelativeCycle:  //相对有效期（周期）
                    cvi.EnableTime = nowTime.Date;
                    #region 周期类别处理
                    switch (cvr.DateCycleType)
                    {
                        case DateCycleType.ThisWeek:
                            cvi.OverdueTime = nowTime.AddDays(7 - CouponBusiness.GetDayOfWeek(nowTime));
                            break;
                        case DateCycleType.ThisMonth:
                            //本月剩余的天数
                            int shortDays = DateTime.DaysInMonth(nowTime.Year, nowTime.Month) - nowTime.Day;
                            cvi.OverdueTime = nowTime.AddDays(shortDays);
                            break;
                        case DateCycleType.ThisYear:
                            DateTime addYearsTime = nowTime.AddYears(1);
                            cvi.OverdueTime = addYearsTime.AddDays(-addYearsTime.DayOfYear);
                            break;
                    }
                    cvi.OverdueTime = cvi.OverdueTime.Date.AddDays(1).AddSeconds(-1);
                    #endregion
                    break;
            }
            //券状态
            cvi.UseState = cvi.OverdueTime <= nowTime ? UseCouponState.Expire : UseCouponState.Normal;
        }

        #region 添加券附属模板信息表数据
        ///// <summary>
        ///// 添加券附属模板信息表数据
        ///// </summary>
        ///// <param name="cvr">猫酷券模板表</param>
        ///// <param name="ccRule">券中心模板表</param>
        ///// <param name="couponID">券ID</param>
        ///// <param name="remarkNodeList">备注集合</param>
        ///// <param name="nowTime">当前时间</param>
        ///// <returns></returns>
        //private async Task<CouponAffiliate> AddCouponAffiliate(CardVoucherRule cvr, CouponRule ccRule, long couponID
        //    , List<Remark_Node> remarkNodeList, DateTime nowTime)
        //{
        //    CouponAffiliate couponAffiliate = Mc.Util.ModelConverter.ConvertObject<CardVoucherRule, CouponAffiliate>(cvr);
        //    couponAffiliate.ID = null;
        //    couponAffiliate.CouponID = couponAffiliate.PlatformCouponID = couponID;
        //    couponAffiliate.PlatformType = CouponBusiness.PLATFORMTYPE_VALUE;
        //    couponAffiliate.PlatformRuleID = cvr.ID;
        //    couponAffiliate.PlatformRuleNo = cvr.RuleNo;
        //    couponAffiliate.CouponCenterRuleID = ccRule.ID;
        //    couponAffiliate.CouponCenterRuleNo = ccRule.RuleNo;
        //    couponAffiliate.CreateTime = nowTime;
        //    couponAffiliate.UpdateTime = nowTime;

        //    //备用字段拼接
        //    AffiliateJoinRemarkNode(couponAffiliate, remarkNodeList);

        //    await couponAffiliateRepAsync.InsertAsync(couponAffiliate);

        //    return couponAffiliate;
        //}

        /// <summary>
        /// 获取券附属模板信息表实体（不保存到数据库）
        /// </summary>
        /// <param name="cvr">猫酷券模板表</param>
        /// <param name="ccRule">券中心模板表</param>
        /// <param name="couponID">券ID</param>
        /// <param name="remarkNodeList">备注集合</param>
        /// <param name="nowTime">当前时间</param>
        /// <returns></returns>
        private CouponAffiliate GetCouponAffiliateEntity(CardVoucherRule cvr, CouponRule ccRule, long couponID
            , List<Remark_Node> remarkNodeList, DateTime nowTime)
        {
            CouponAffiliate couponAffiliate = CouponBusiness.GetCAEntityForSend(cvr, ccRule, couponID, nowTime);

            //备用字段拼接
            AffiliateJoinRemarkNode(couponAffiliate, remarkNodeList);

            return couponAffiliate;
        }

        /// <summary>
        /// 券附属信息拼接备用字段
        /// </summary>
        /// <param name="couponAffiliate">券附属信息实体</param>
        /// <param name="remarkNodeList">备用字段集合</param>
        private void AffiliateJoinRemarkNode(CouponAffiliate couponAffiliate, List<Remark_Node> remarkNodeList)
        {
            if (remarkNodeList == null || remarkNodeList.Count == 0)
            {
                return;
            }

            couponAffiliate.Remark1 = GetRemark(remarkNodeList, 0);
            couponAffiliate.Remark2 = GetRemark(remarkNodeList, 1);
            couponAffiliate.Remark3 = GetRemark(remarkNodeList, 2);
            couponAffiliate.Remark4 = GetRemark(remarkNodeList, 3);
            couponAffiliate.Remark5 = GetRemark(remarkNodeList, 4);
            couponAffiliate.Remark6 = GetRemark(remarkNodeList, 5);
            couponAffiliate.Remark7 = GetRemark(remarkNodeList, 6);
            couponAffiliate.Remark8 = GetRemark(remarkNodeList, 7);
            couponAffiliate.Remark9 = GetRemark(remarkNodeList, 8);
            couponAffiliate.Remark10 = GetRemark(remarkNodeList, 9);
        }

        /// <summary>
        /// 备用字段转换
        /// </summary>
        /// <param name="remarkNodeList">备用字段集合</param>
        /// <param name="index">备用字段集合的下标索引（从 0 开始）</param>
        /// <returns></returns>
        private RemarkNode GetRemark(List<Remark_Node> remarkNodeList, int index)
        {
            if (remarkNodeList.Count < (index + 1))
            {
                return null;
            }

            return Mc.Util.ModelConverter.ConvertObject<Remark_Node, RemarkNode>(remarkNodeList[index]);
        }
        #endregion

        #endregion

        #region 发券接口 传入数据 与 数据库中 实际数据对比验证
        /// <summary>
        /// 发券接口 传入数据 与 数据库中 实际数据对比验证
        /// </summary>
        /// <param name="param">发券接口请求参数</param>
        /// <param name="picmList">投放数据集合</param>
        /// <param name="cvrList">券模板数据集合</param>
        /// <param name="nowTime">当前时间</param>
        /// <returns></returns>
        private APIResponse<List<SendCouponModel>> SendDataComparison(SendCouponParam param, List<PutInCouponManage> picmList, List<CardVoucherRule> cvrList, DateTime nowTime)
        {
            APIResponse<List<SendCouponModel>> response = new APIResponse<List<SendCouponModel>>();

            foreach (var item in param.UserList)
            {
                #region 投放数据对应验证
                var picm = picmList.FirstOrDefault(x => x.ID == item.PICMID);
                if (picm == null)
                {
                    response.Code = APIClientCode.DataError;
                    response.Message = string.Format("{0}【投放ID({1})有问题】", response.Code.GetDesc(), item.PICMID);
                    return response;
                }
                #endregion
                #region 券模板数据对比验证
                var cvr = cvrList.FirstOrDefault(x => x.ID == picm.CardVoucherRuleID);
                if (cvr == null)
                {
                    response.Code = APIClientCode.DataError;
                    response.Message = string.Format("{0}【券模板({1})数据不存在或者状态异常】", response.Code.GetDesc(), picm.CardVoucherRuleID);
                    return response;
                }
                #endregion

                #region “入场券”券类型校验
                if (cvr.Type == CardVoucherType.EntranceVoucher)
                {
                    ////目前只有“活动”可以发放“入场券”类型的卡券
                    //if (param.ChangeChannel != CouponChangeChannelV2.Activity)
                    //{
                    //    response.Code = APIClientCode.ParamError;
                    //    response.Message = string.Format("{0}【TraceID:{1}，抱歉，当前只有“{2}”才能发放入场券】", response.Code.GetDesc(), item.TraceID, CouponChangeChannelV2.Activity.GetDesc());
                    //    return response;
                    //}
                    //如果场次描述有值，则值长度不能大于 200 字符
                    if (!string.IsNullOrEmpty(item.EntranceVoucherInfo) && item.EntranceVoucherInfo.Length > 200)
                    {
                        response.Code = APIClientCode.ParamError;
                        response.Message = string.Format("{0}【TraceID:{1}，场次信息描述 不能多于 200 个字符】", response.Code.GetDesc(), item.TraceID);
                        return response;
                    }
                }
                #endregion

                #region 券模板 有效期 做数据检查
                if (cvr.IndateType == IndateType.Empty)    //券模板中无有效期
                {
                    //过期时间和启用时间必须都要有值
                    if (!item.EnableTimeC.HasValue || !item.OverdueTimeC.HasValue)
                    {
                        response.Code = APIClientCode.ParamError;
                        response.Message = string.Format("{0}【TraceID:{1} 属于“入场券”类型，必须要传入发送券的 启用时间 和 过期时间】", response.Code.GetDesc(), item.TraceID);
                        return response;
                    }
                    //过期时间必须要 大于 当前时间
                    if (item.OverdueTimeC <= nowTime)
                    {
                        response.Code = APIClientCode.ParamError;
                        response.Message = string.Format("{0}【TraceID:{1}，过期时间必须要 大于 当前时间】", response.Code.GetDesc(), item.TraceID);
                        return response;
                    }
                    //过期时间必须要 大于 启用时间
                    if (item.OverdueTimeC <= item.EnableTimeC)
                    {
                        response.Code = APIClientCode.ParamError;
                        response.Message = string.Format("{0}【TraceID:{1}，过期时间必须要 大于 启用时间】", response.Code.GetDesc(), item.TraceID);
                        return response;
                    }
                    ////启用时间不能 小于 当前时间 一年以前（活动在发入场券时，券有效期开始时间是跟活动开始时间一致的，所以不能加上此限制）
                    //if (item.EnableTimeC < nowTime.AddYears(-1))
                    //{
                    //    response.Code = APIClientCode.ParamError;
                    //    response.Message = string.Format("{0}【TraceID:{1}，启用时间不能在 一年 之前】", response.Code.GetDesc(), item.TraceID);
                    //    return response;
                    //}
                    //过期时间必须要 距离当前时间 三年 以内
                    if (item.OverdueTimeC > nowTime.AddYears(3))
                    {
                        response.Code = APIClientCode.ParamError;
                        response.Message = string.Format("{0}【TraceID:{1}，请将过期时间缩短为 距离当前时间 三年 以内】", response.Code.GetDesc(), item.TraceID);
                        return response;
                    }
                }
                //else    //券模板中有有效期（还没想好要不要限制）
                //{
                //    //当券模板为固定有效期，且有效期结束时间 小于等于 当前时间，则视为已过期的券，无法进行发放
                //    if (cvr.IndateType == IndateType.Fixed && cvr.FixedDateEnd <= nowTime)
                //    {
                //        response.Code = APIClientCode.ParamError;
                //        response.Message = string.Format("{0}【TraceID:{1}，{2} 当前已过期，无法进行发放】", response.Code.GetDesc(), item.TraceID, cvr.Name);
                //        return response;
                //    }
                //}
                #endregion
            }

            return response;
        }
        #endregion

        #region 第三方券码还原
        /// <summary>
        /// 第三方券码还原
        /// </summary>
        /// <param name="isThirdVCode">是否为第三方券码</param>
        /// <param name="tpvc">第三方券码实体</param>
        /// <returns></returns>
        private async Task RestoreThirdVCode(bool isThirdVCode, ThirdPartyVCode tpvc)
        {
            if (isThirdVCode && tpvc != null)
            {
                //退回已经使用的第三方VCode
                await tpvcRepAsync.RestoreVCode(tpvc.ID);
            }
        }
        #endregion

        #region 领取数量还原（【每日领取数量还原】和【每人领取数量还原】）
        /// <summary>
        /// 领取数量还原（【每日领取数量还原】和【每人领取数量还原】）
        /// </summary>
        /// <param name="param">发券入参</param>
        /// <param name="item">发券入参详情</param>
        /// <param name="RestoreEDGC">是否需要回滚每日领取数量</param>
        /// <param name="RestoreUGCR">是否需要回滚每人领取数量</param>
        /// <param name="restoreUGEDGC">是否需要回滚每人每日领取数量</param>
        /// <returns></returns>
        private async Task RestoreGetCount(long mallID, long userID, long picmID, bool RestoreEDGC = false, bool RestoreUGCR = false, bool restoreUGEDGC = false)
        {
            #region 每日领取数量还原、每人领取数量还原 和 每人每日领取数量还原
            if (RestoreEDGC)
            {
                //回滚每日领取数量
                //不判断 picm.IsEDMaxGetInfinite 是因为即使开启了无限领取，也会在领取时增加领取数量
                await edgcrRepAsync.RestoreCount(picmID, Mc.Web.Util.Common.GetDaysNumber(), mallID);
            }

            if (RestoreUGCR)
            {
                //回滚每人领取数量
                //同上
                await ugcrRepAsync.RestoreCount(picmID, userID, mallID);
            }

            if (restoreUGEDGC)
            {
                //回滚每人每日领取数量
                //同上
                await UserEDGetCouponRecordRep.ReduceGetCount(mallID, picmID, userID, Mc.Web.Util.Common.GetDaysNumber());
            }
            #endregion
        }
        #endregion

        #region 将发放成功的券状态修改为已领取
        /// <summary>
        /// 将发放成功的券状态修改为已领取
        /// </summary>
        /// <param name="param">发券入参</param>
        /// <param name="cviList_success">发放成功的券</param>
        /// <returns></returns>
        private async Task ReceiveCVI(SendCouponParam param, List<CardVoucherInfo> cviList_success)
        {
            if (param.IsAllSuccess && param.ReceiveState == ReceiveState.Receive)
            {
                //获取所有成功的券ID
                var cviIDList = cviList_success.Select(x => x.ID).ToList();
                //更新领取状态
                await cviRepAsync.UpdateReceiveState(cviIDList, param.ReceiveState);
            }
        }
        #endregion

        //#region 成功的券处理（增加发券统计、创建券生命周期）
        ///// <summary>
        ///// 成功的券处理（增加发券统计、创建券生命周期）
        ///// </summary>
        ///// <param name="cviList_success">发送成功的券</param>
        ///// <param name="param">发券入参</param>
        ///// <returns></returns>
        //private async Task SaveStatistics(List<CardVoucherInfo> cviList_success, SendCouponParam param)
        //{
        //    if (cviList_success == null || cviList_success.Count == 0)
        //    {
        //        return;
        //    }
        //    var coList = new List<CouponLifeCycle>();
        //    CouponLifeCycle co = null;
        //    foreach (var item in cviList_success)
        //    {
        //        #region 发券统计（如果有发券方则需要统计）
        //        await Statistics.StatisticsService.GetInstance.SendStatistics(param.MallID, param.SendShopID, item.CouponCenterRuleID
        //            , param.ChangePeopleID, param.ChangePeople, param.SendType);
        //        #endregion

        //        #region 创建券生命周期
        //        co = new CouponLifeCycle();
        //        co.CardVoucherInfoID = item.ID;
        //        co.CardVoucherRuleID = item.CouponCenterRuleID;
        //        co.ChangeChannel = param.ChangeChannel;
        //        co.ChangePeople = param.ChangePeople;
        //        co.UserID = item.UserID;
        //        co.ChangePeopleID = param.ChangePeopleID;
        //        co.ChangePlatform = param.ChangePlatform;
        //        co.ChangeTime = item.CreateTime;
        //        co.ChangeType = CouponChangeType.Receive;
        //        co.MallID = co.OperatMallID = item.MallID;
        //        co.GroupID = item.GroupID;
        //        #region 发券方记录（如果有的话）
        //        co.OperationType = param.SendType;
        //        co.ShopID = param.SendShopID;
        //        #endregion
        //        coList.Add(co);
        //        #endregion
        //    }
        //    //新增券操作记录
        //    await coRepAsync.InsertBatchAsync(coList);
        //}
        //#endregion

        #region 批量获取猫酷券码并更新到对应券上面
        /// <summary>
        /// 批量获取猫酷券码并更新到对应券上面
        /// </summary>
        /// <param name="cviList">需要获取券码的券集合</param>
        /// <param name="cvrList">券对应的券模板集合</param>
        /// <returns></returns>
        private async Task<APIResponse> SetVCodeBatch(List<CardVoucherInfo> cviList, List<CardVoucherRule> cvrList)
        {
            var cviTPList = cviList.Where(x => !x.IsThirdVCode.Value);
            if (cviTPList == null || !cviTPList.Any())
            {
                return new APIResponse();
            }
            try
            {
                var cviIDList = cviTPList.Select(x => x.ID).ToList();
                var uniqueResult = await UniqueCodeAPIClient.GetInstance.GetUniqueCodeByIDsAsync(UCodeType.CouponSys, cviIDList, UniqueCode.ServiceModel.UCodeCategory.Num10);
                if (uniqueResult == null || uniqueResult.Data == null || uniqueResult.Data.Count == 0)
                {
                    return new APIResponse() { Code = APIClientCode.DataError, Message = "未获取到对应唯一码" };
                }
                if (uniqueResult.Code != UniqueCode.Code.CodeEnum.Success)
                {
                    return new APIResponse() { Code = (APIClientCode)((int)uniqueResult.Code), Message = uniqueResult.Message };
                }
                foreach (var cvi in cviTPList)
                {
                    if (!uniqueResult.Data.ContainsKey(cvi.ID))
                    {
                        continue;
                    }
                    var cvr = cvrList.FirstOrDefault(x => x.ID == cvi.CardVoucherRuleID);
                    cvi.PlatformVCode = cvi.VCode = CouponBusiness.SynthetizeVCode(cvi.Type, uniqueResult.Data[cvi.ID].Trim(), cvr.ShowType);
                    cvi.CenterVCode = CouponBusiness.GetCenterVCode(cvi.VCode);
                }

                return new APIResponse();
            }
            catch (Exception ex)
            {
                return new APIResponse() { Code = APIClientCode.Failure, Message = ex.Message };
            }
        }
        #endregion

        //#region 领券成功推送消息任务保存
        ///// <summary>
        ///// 领券成功推送消息任务保存
        ///// </summary>
        ///// <param name="cviList">发放成功的券列表</param>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="changeChannel">发券渠道</param>
        ///// <returns></returns>
        //private async Task SaveSendNoticeTask(List<CardVoucherInfo> cviList, long mallID, CouponChangeChannelV2 changeChannel)
        //{
        //    if (cviList == null || cviList.Count == 0) { return; }

        //    var cviDic = cviList.GroupBy(x => x.UserID).ToDictionary(x => x.Key);
        //    List<SendCouponNoticeTask> sendTaskList = new List<SendCouponNoticeTask>();
        //    foreach (var dicKey in cviDic.Keys)
        //    {
        //        SendCouponNoticeTask model = new SendCouponNoticeTask()
        //        {
        //            UserID = dicKey,
        //            MallID = mallID,
        //            ChangeChannel = changeChannel
        //        };
        //        model.CVIList = cviDic[dicKey].Select(x => x.ID).ToList();
        //        sendTaskList.Add(model);
        //    }

        //    await scntRepAsync.AddBatch(sendTaskList);
        //}
        //#endregion

        #region 发券成功后续流程补全任务保存
        /// <summary>
        /// 发券成功后续流程补全任务保存
        /// </summary>
        /// <param name="cviList_success">发放成功的券信息</param>
        /// <param name="param">发券接口入参</param>
        /// <returns></returns>
        private async Task SavenSendFollowUp(List<CardVoucherInfo> cviList_success, SendCouponParam param)
        {
            if (cviList_success == null || cviList_success.Count == 0) { return; }

            List<long> couponIDList = cviList_success.Select(x => x.ID).ToList();

            SendCouponFollowUpTask task = new SendCouponFollowUpTask()
            {
                ChangeChannel = param.ChangeChannel,
                ChangePlatform = param.ChangePlatform,
                ChangePeople = param.ChangePeople,
                ChangePeopleID = param.ChangePeopleID,
                CouponIDList = couponIDList
            };

            await scfuTaskRepAsync.Add(task);
        }
        #endregion

        #endregion

        //#region 通过发券ID查询券模板信息
        ///// <summary>
        ///// 通过发券ID查询券模板信息
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<GetCardVoucherRuleBySCIIDModel>> GetCardVoucherRuleBySCIID(GetCardVoucherRuleBySCIIDParam request)
        //{
        //    var result = new APIResponse<GetCardVoucherRuleBySCIIDModel>();

        //    #region 基础参数校验
        //    if (string.IsNullOrWhiteSpace(request.SCIID))
        //    {
        //        result.Code = APIClientCode.ParamError;
        //        result.Message = result.Code.Description();
        //        return result;
        //    }
        //    #endregion

        //    PutInCouponManage picm = null;
        //    CardVoucherRule cvr = null;
        //    if (request.Type == 1)
        //    {
        //        #region 猫管家
        //        var sci = await sciRepAsync.GetByID(request.SCIID);
        //        if (sci == null)
        //        {
        //            result.Code = APIClientCode.ParamError;
        //            result.Message = result.Code.Description();
        //            return result;
        //        }

        //        if (sci.ReceiveState != ReceiveState.NotReceive)
        //        {
        //            result.Code = APIClientCode.CouponReceive;
        //            result.Message = result.Code.Description();
        //            return result;
        //        }

        //        picm = await picmRepAsync.GetAsync(x => x.ID == sci.PutInCouponManageID & x.State == State.Normal, y => new { y.ID, y.MallID, y.CardVoucherRuleID });
        //        if (picm == null)
        //        {
        //            result.Code = APIClientCode.DataError;
        //            result.Message = result.Code.Description() + "，投放信息不存在";
        //            return result;
        //        }
        //        #endregion
        //    }
        //    else if (request.Type == 2)
        //    {
        //        #region 小票二维码
        //        //获取小票二维码详情
        //        var stqci = await stqciRepAsync.GetAsync(x => x.ID == request.SCIID, y => new { y.ID, y.ReceiveState, y.SmallTicketQrCodeID });
        //        if (stqci == null)
        //        {
        //            result.Code = APIClientCode.ParamError;
        //            result.Message = result.Code.Description();
        //            return result;
        //        }

        //        if (stqci.ReceiveState == ReceiveState.Receive)
        //        {
        //            result.Code = APIClientCode.CouponReceive;
        //            result.Message = result.Code.Description();
        //            return result;
        //        }

        //        //获取小票二维码规则
        //        var stqc = await stqcRepAsync.GetAsync(x => x.ID == stqci.SmallTicketQrCodeID, y => new { y.ID, y.PutInCouponManageID });
        //        if (stqc == null)
        //        {
        //            result.Code = APIClientCode.DataError;
        //            result.Message = result.Code.Description() + "，小票二维码信息查询失败!";
        //            return result;
        //        }

        //        picm = await picmRepAsync.GetAsync(x => x.ID == stqc.PutInCouponManageID & x.State == State.Normal, y => new { y.ID, y.MallID, y.CardVoucherRuleID });
        //        if (picm == null)
        //        {
        //            result.Code = APIClientCode.DataError;
        //            result.Message = result.Code.Description() + "，投放信息不存在";
        //            return result;
        //        }
        //        #endregion
        //    }
        //    else
        //    {
        //        result.Code = APIClientCode.ParamError;
        //        result.Message = result.Code.Description();
        //        return result;
        //    }

        //    cvr = await cvrRepAsync.GetByCVRIDAndMallID(picm.CardVoucherRuleID, picm.MallID);
        //    if (cvr == null)
        //    {
        //        result.Code = APIClientCode.DataError;
        //        result.Message = result.Code.Description() + "，卡券模板信息不存在";
        //        return result;
        //    }

        //    #region 拼接结果集
        //    var typeName = cvr.Type.Description().Substring(0, 1);

        //    var cvrbsciidm = new GetCardVoucherRuleBySCIIDModel();
        //    cvrbsciidm.ConsumerHotline = cvr.ConsumerHotline;
        //    cvrbsciidm.ID = cvr.ID;
        //    cvrbsciidm.Name = cvr.Name;
        //    cvrbsciidm.PICMID = picm.ID;
        //    cvrbsciidm.Subtitle = cvr.Subtitle;
        //    cvrbsciidm.Type = cvr.Type;
        //    cvrbsciidm.UseDesc = cvr.UseDesc;
        //    cvrbsciidm.Verification = cvr.Verification;
        //    cvrbsciidm.TypeName = typeName == "优" ? "惠" : typeName;
        //    cvrbsciidm.PartTime = CouponBusiness.GetPartTime(cvr.PartTimeList, cvr.DPTList);
        //    cvrbsciidm.Desc = CouponBusiness.GenerateCouponDesc(cvr);
        //    cvrbsciidm.ValidityPeriod = CouponBusiness.GetUseSpanDsc(cvr.IndateType, cvr.FixedDateBegin, cvr.FixedDateEnd, cvr.DelayEffectiveDays, cvr.DelayEffectiveTime, cvr.EffectiveDays, cvr.EffectiveTime, cvr.DateCycleType);
        //    result.Code = APIClientCode.Success;
        //    result.Message = result.Code.Description();
        //    result.Data = cvrbsciidm;
        //    #endregion

        //    return result;
        //}
        //#endregion
    }
}

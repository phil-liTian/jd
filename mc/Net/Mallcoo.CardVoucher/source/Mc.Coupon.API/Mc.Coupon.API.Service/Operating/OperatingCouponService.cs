using Mc.CardVoucher.API.Business;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Entity.CouponSettlement;
using Mc.CardVoucher.Entity.Info;
using Mc.CardVoucher.Enum;
using Mc.Coupon.API.ClientCode;
using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Coupon.API.Repository;
using Mc.Coupon.API.Repository.CouponSettlement;
using Mc.Coupon.API.Repository.Record;
using Mc.Mall.Entity;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Service
{
    /// <summary>
    /// 操作券服务
    /// </summary>
    public class OperatingCouponService
    {
        #region 初始化

        /// <summary>
        /// 券信息-异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync cviRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        /// <summary>
        /// 券信息【冷表】-异步仓储
        /// </summary>
        private CardVoucherInfo_historyRepositoryAsync cvi_historyRepAsync => RepositoryContainer.Resolve<CardVoucherInfo_historyRepositoryAsync>();

        /// <summary>
        /// 券操作记录-异步仓储
        /// </summary>
        private CouponLifeCycleRepositoryAsync coRepAsync => RepositoryContainer.Resolve<CouponLifeCycleRepositoryAsync>();

        /// <summary>
        /// 券系统配置-异步仓储
        /// </summary>
        private CouponConfigRepositoryAsync ccRepAsync => RepositoryContainer.Resolve<CouponConfigRepositoryAsync>();

        /// <summary>
        /// 第三方VCode-异步仓储
        /// </summary>
        private ThirdPartyVCodeRepositoryAsync tpvcRepAsync => RepositoryContainer.Resolve<ThirdPartyVCodeRepositoryAsync>();

        /// <summary>
        /// 投放券管理-异步仓储
        /// </summary>
        private PutInCouponManageRepositoryAsync picmRepAsync => RepositoryContainer.Resolve<PutInCouponManageRepositoryAsync>();

        /// <summary>
        /// 券明细结算信息补全任务表 - 异步仓储
        /// </summary>
        private CouponInfoCompleteTaskRepository couponInfoCompleteTaskRepAsync => RepositoryContainer.Resolve<CouponInfoCompleteTaskRepository>();
        #endregion

        #region 券合并

        /// <summary>
        /// 券合并
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<MergeModel>> Merge(MergeParam param)
        {
            #region 参数验证

            var result = new APIResponse<MergeModel>() { Data = new MergeModel() };
            if (param.ChangeChannel == CouponChangeChannelV2.None || param.ChangePlatform == CouponChangePlatformV2.None
                || param.MallID < 1 || string.IsNullOrWhiteSpace(param.Mobile) || param.NewUserID < 1
                || string.IsNullOrWhiteSpace(param.NickName) || param.OldUserID < 1)
            {
                return result.SetResponse(APIClientCode.ParamError);
            }

            #endregion

            #region 获取当前用户所有的券
            List<CardVoucherInfo> couponList = await cviRepAsync.GetListByOldUserID(param);
            List<CardVoucherInfo_history> couponHistoryList = await cvi_historyRepAsync.GetListByOldUserID(param);
            if (couponList.Count == 0 && couponHistoryList.Count == 0)
            {
                return result.SetResponse(APIClientCode.Success);
            }
            #endregion

            #region 合并热表数据
            if (couponList.Count > 0)
            {
                await cviRepAsync.Merge(param, couponList.Select(x => x.ID));
                //创建券生命周期
                await AddMergeLifeCycle(param, couponList);
                result.Data.Count += couponList.Count;
            }
            #endregion

            #region 合并热表数据
            if (couponHistoryList.Count > 0)
            {
                await cvi_historyRepAsync.Merge(param, couponHistoryList.Select(x => x.ID));
                //创建券生命周
                await AddMergeLifeCycle(param, Mc.Util.ModelConverter.ConvertObject<List<CardVoucherInfo_history>, List<CardVoucherInfo>>(couponHistoryList));
                result.Data.Count += couponHistoryList.Count;
            }
            #endregion

            return result;
        }

        /// <summary>
        /// 添加券合并的生命周期
        /// </summary>
        /// <param name="param"></param>
        /// <param name="cviList"></param>
        /// <returns></returns>
        private async Task AddMergeLifeCycle(MergeParam param, List<CardVoucherInfo> cviList)
        {
            List<CouponLifeCycle> coList = new List<CouponLifeCycle>();
            CouponLifeCycle co = null;
            var ChangeTime = DateTime.Now;
            foreach (var item in cviList)
            {
                co = new CouponLifeCycle();
                co.CardVoucherInfoID = item.ID;
                co.CardVoucherRuleID = item.CardVoucherRuleID;
                co.ChangeChannel = param.ChangeChannel;
                co.ChangePeople = param.ChangePeople;
                co.ChangePeopleID = param.ChangePeopleID;
                co.ChangePlatform = param.ChangePlatform;
                co.ChangeTime = ChangeTime;
                co.ChangeType = CouponChangeType.Merge;
                co.MallID = param.MallID;
                co.OperatMallID = param.MallID;
                co.UserID = param.NewUserID;
                co.UserIDOld = param.OldUserID;
                coList.Add(co);
            }
            //新增券合并生命周期
            await coRepAsync.InsertBatchAsync(coList);
        }

        #endregion

        #region 删除券【逻辑删除】(目前只能删除已过期或者已经使用的，且删除之后C端不会展示出来)

        /// <summary>
        /// 删除券【逻辑删除】(目前只能删除已过期或者已经使用的，且删除之后C端不会展示出来)
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse> Delete(DeleteParam param)
        {
            #region 参数验证

            var result = new APIResponse();
            if (param.ChangeChannel == CouponChangeChannelV2.None || param.MallID < 1 || param.ChangePlatform == CouponChangePlatformV2.None || param.UserID < 1 || param.CouponID < 1 || param.ChangePeopleID < 1 || string.IsNullOrWhiteSpace(param.ChangePeople) || param.MallID < 1)
            {
                result.Code = APIClientCode.ParamError;
                result.Message = result.Code.GetDesc();
                return result;
            }

            #endregion

            #region 执行删除操作

            var usList = new List<UseCouponState>();
            usList.Add(UseCouponState.Expire);
            usList.Add(UseCouponState.Used);
            //设置查询条件
            var cviFilter = CardVoucherInfoRepositoryAsync.Filter.And(
                CardVoucherInfoRepositoryAsync.Filter.Eq(nameof(CardVoucherInfo.CVIID), param.CouponID),
              CardVoucherInfoRepositoryAsync.Filter.Eq(nameof(CardVoucherInfo.MallID), param.MallID),
              CardVoucherInfoRepositoryAsync.Filter.Eq(nameof(CardVoucherInfo.UserID), param.UserID),
              CardVoucherInfoRepositoryAsync.Filter.In(nameof(CardVoucherInfo.UseState), usList));
            //设置修改内容
            var cviUpdate = CardVoucherInfoRepositoryAsync.Update
                .Set(nameof(CardVoucherInfo.State), State.Deleted)
                .Set(nameof(CardVoucherInfo.DelTime), DateTime.Now)
                .Set(nameof(CardVoucherInfo.UpdateTime), DateTime.Now);
            var deleteResult = await cviRepAsync.FindOneAndUpdateAsync(cviFilter, cviUpdate);
            //判断是否删除成功
            if (deleteResult == null)
            {
                result.Code = APIClientCode.Failure;
                result.Message = result.Code.GetDesc();
                return result;
            }

            #endregion

            #region 创建券生命周期

            var co = new CouponLifeCycle();
            co.CardVoucherInfoID = deleteResult.ID;
            co.CardVoucherRuleID = deleteResult.CardVoucherRuleID;
            co.ChangeChannel = param.ChangeChannel;
            co.ChangePeople = param.ChangePeople;
            co.ChangePeopleID = param.ChangePeopleID;
            co.ChangePlatform = param.ChangePlatform;
            co.ChangeTime = DateTime.Now;
            co.ChangeType = CouponChangeType.Deleted;
            co.MallID = param.MallID;
            co.UserID = param.UserID;
            //新增券生命周期
            await coRepAsync.InsertAsync(co);

            #endregion

            #region 组装返回结果

            result.Code = APIClientCode.Success;
            result.Message = result.Code.GetDesc();
            return result;

            #endregion
        }

        #endregion

        #region 券撤销核销相关接口
        /// <summary>
        /// 券撤销核销
        /// </summary>
        /// <param name="request"></param>
        /// <param name="BatchAPIMaxCount"></param>
        /// <returns></returns>
        public async Task<APIResponse<CancelVerifiModel>> CancelVerifi(CancelVerifiParam request, int BatchAPIMaxCount)
        {
            var response = new APIResponse<CancelVerifiModel>();

            #region 参数校验
            if (request.CouponInfoList == null || request.CouponInfoList.Count == 0
                || request.ChangeChannel == CouponChangeChannelV2.None || request.ChangePeopleID < 1
                || string.IsNullOrWhiteSpace(request.ChangePeople) || request.ChangePlatform == CouponChangePlatformV2.None)
            {
                response.Code = APIClientCode.ParamError;
                response.Message = response.Code.Description();
                return response;
            }

            if (request.CouponInfoList.Count > BatchAPIMaxCount)
            {
                response.Code = APIClientCode.DataOverflow;
                response.Message = string.Format("{0}[限制：{1}]", response.Code.Description(), BatchAPIMaxCount);
                return response;
            }
            #endregion

            var nowTime = DateTime.Now;
            response.Data = new CancelVerifiModel();
            CouponInfo_CancelVerifi model;
            #region 获取商场配置信息并做基础校验
            //商场ID集合
            var mallIDList = request.CouponInfoList.Select(x => x.MallID);
            var cConfigResponse = await GetCouponConfig(mallIDList, request.IsAllowCouponConfig);
            if (cConfigResponse.Code != APIClientCode.Success)
            {
                response.Code = cConfigResponse.Code;
                response.Message = cConfigResponse.Message;
                return response;
            }
            List<CouponConfig> couponConfigList = cConfigResponse.Data;
            #endregion

            #region 查询对应券集合
            //不验证UserID
            var CouponList = await cviRepAsync.GetMallAnVCodeList(request.CouponInfoList);
            if (CouponList == null || !CouponList.Any())
            {
                response.Code = APIClientCode.ParamError;
                response.Message = response.Code.Description();
                return response;
            }
            #endregion

            #region 第三方VCode处理
            await ThirdCodeConduct(CouponList, request);
            #endregion

            //核销成功的券记录
            List<CardVoucherInfo> cviList_Success = null;
            response.Data.CouponInfoList = new List<CouponInfo_CancelVerifi>();

            //撤销核销成功且是已过期的卡券集合（需要存入卡券过期推送任务表中）
            List<CardVoucherInfo> cviOK_Expire_List = new List<CardVoucherInfo>();

            #region 循环 撤销核销
            foreach (var item in request.CouponInfoList)
            {
                model = new CouponInfo_CancelVerifi();
                response.Data.CouponInfoList.Add(model);
                model.MallID = item.MallID;
                model.VCode = item.VCode;

                #region 基础的券状态验证
                UseStateCheck(item.VCode, CouponList, model, item.MallID, item.ShopID);
                if (model.Code != APIClientCode.Success)
                {
                    continue;
                }
                #endregion

                var entity = CouponList.First(x => x.VCode == item.VCode);

                #region 撤销核销配置验证
                CouponConfigCheck(request.IsAllowCouponConfig, couponConfigList, model, item.MallID, entity);
                if (model.Code != APIClientCode.Success)
                {
                    continue;
                }
                #endregion

                model.CVIID = entity.ID;
                model.CVRID = entity.CardVoucherRuleID;
                model.UserID = entity.UserID;
                UseCouponState useState;
                if (entity.OverdueTime > nowTime)
                {
                    useState = UseCouponState.Normal;
                }
                else
                {
                    useState = UseCouponState.Expire;
                }
                #region 开始 撤销核销 券
                //更新券使用状态
                var updateResult = await cviRepAsync.UpdateUseState_API(entity.ID, useState);
                if (updateResult != null)
                {
                    model.CancelCount = updateResult.CancelCount;
                    model.UseState = updateResult.UseState;

                    if (cviList_Success == null) { cviList_Success = new List<CardVoucherInfo>(); }
                    cviList_Success.Add(entity);

                    if (useState == UseCouponState.Expire)
                    {
                        cviOK_Expire_List.Add(entity);
                    }

                    model.Code = APIClientCode.Success;
                    model.IsSuccess = true;
                    model.Msg = "撤销核销成功";
                    if (request.IsAllowCouponConfig)
                    {
                        //如果使用商场配置 则记录撤销次数
                        await cviRepAsync.UpdateCancelCount(cviID: entity.ID);
                    }

                    //保存券结算明细信息补全任务
                    await SaveCouponInfoCompleteTask(request, entity);
                }
                else
                {
                    model.Code = APIClientCode.DataIsNull;
                    model.IsSuccess = false;
                    model.Msg = "撤销核销失败";
                }
                #endregion
            }
            #endregion

            #region 创建券的生命周期及保存撤销核销统计数据
            if (cviList_Success != null && cviList_Success.Count > 0)
            {
                var coList = new List<CouponLifeCycle>();
                CouponLifeCycle co = null;
                foreach (var item in cviList_Success)
                {
                    #region 获取撤销核销方信息
                    OperationMethod cancelVerifyType = OperationMethod.Mall;
                    var r_CouponInfo = request.CouponInfoList.FirstOrDefault(x => x.VCode == item.VCode);
                    if (r_CouponInfo.ShopID > 0)
                    {
                        cancelVerifyType = OperationMethod.Shop;
                    }
                    #endregion

                    #region 撤销核销 统计（商场/商户 核销的券中，又被撤销核销的数量）
                    /*
                     * 注意：
                     * 1. 传输的统计时间是券的核销时间
                     * 2. 撤销核销方是券的核销方
                     */
                    var coperaType = CouponBusiness.GetOperaType(item.Verification);
                    await Statistics.StatisticsService.GetInstance.VerifyStatistics_CancelCount(item.OperatorMallID, item.OperatorShopID, item.CouponCenterRuleID, request.ChangePeopleID, request.ChangePeople, coperaType, item.OperatorTime);
                    #endregion

                    #region 券生命周期
                    co = new CouponLifeCycle();
                    co.CardVoucherInfoID = item.ID;
                    co.CardVoucherRuleID = item.CardVoucherRuleID;
                    co.ChangeChannel = request.ChangeChannel;
                    co.ChangePlatform = request.ChangePlatform;
                    co.ChangePeopleID = request.ChangePeopleID;
                    co.ChangePeople = request.ChangePeople;
                    co.UserID = item.UserID;
                    co.ChangeTime = nowTime;
                    co.ChangeType = CouponChangeType.CancelVerification;
                    co.MallID = item.MallID;
                    co.CancelDesc = r_CouponInfo.CancelDesc;
                    co.CancelTypeList = r_CouponInfo.CancelTypeList;
                    co.OperatMallID = item.OperatorMallID;
                    co.OperatMallName = item.OperatorMallName;
                    #region 撤销核销方记录
                    co.OperationType = cancelVerifyType;
                    co.ShopID = item.OperatorShopID;//定死为此券的核销方shopID（即使撤销核销方是“商场”也一样）
                    #endregion
                    coList.Add(co);
                    #endregion
                }
                //新增券操作记录
                await coRepAsync.InsertBatchAsync(coList);
            }
            #endregion

            //将撤销核销成功且是已过期的券 存入券过期推送任务表中
            await TaskService.GetInstance.SaveExpiredCouponTask(cviOK_Expire_List);

            //将状态变更需要通知的券保存到 券状态变更通知任务 中（已过期）
            await TaskService.GetInstance.SaveCouponUseStateNotityTask(cviOK_Expire_List, CouponChangeType.Expire);

            //将状态变更需要通知的券保存到 券状态变更通知任务 中（撤销核销）
            await TaskService.GetInstance.SaveCouponUseStateNotityTask(cviList_Success, CouponChangeType.CancelVerification);

            return response;
        }

        /// <summary>
        /// 保存券结算明细信息补全任务
        /// </summary>
        /// <param name="request"></param>
        /// <param name="updateResult"></param>
        /// <returns></returns>
        private async Task SaveCouponInfoCompleteTask(CancelVerifiParam request, CardVoucherInfo updateResult)
        {
            CouponInfoCompleteTask task = new CouponInfoCompleteTask()
            {
                //撤销核销
                SettlementStatus = 2,
                TaskStatus = 1,
                Count = 0,
                NextExecTime = DateTime.Now,
                MallID = updateResult.MallID,
                CouponID = updateResult.ID,
                OperatorTime = DateTime.Now,
                OperatorName = request.ChangePeople,
                OperatorMallID = updateResult.OperatorMallID,
                OperatorMallName = updateResult.OperatorMallName,
                OperatorShopID = updateResult.OperatorShopID,
                OperatorShopName = updateResult.OperatorShopName,
                Desc = "撤销核销创建任务",
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now
            };
            await couponInfoCompleteTaskRepAsync.Add(task);
        }

        /// <summary>
        /// 券撤销核销Check【撤销核销专用】
        /// </summary>
        /// <param name="request"></param>
        /// <param name="BatchAPIMaxCount"></param>
        /// <returns></returns>
        public async Task<APIResponse<CancelVerifiCheckModel>> CancelVerifiCheck(CancelVerifiParam request, int BatchAPIMaxCount)
        {
            APIResponse<CancelVerifiCheckModel> response = new APIResponse<CancelVerifiCheckModel>();

            #region 参数校验
            if (request.CouponInfoList == null || request.CouponInfoList.Count == 0 || request.ChangeChannel == CouponChangeChannelV2.None
                || request.ChangePeopleID < 1 || string.IsNullOrWhiteSpace(request.ChangePeople) || request.ChangePlatform == CouponChangePlatformV2.None)
            {
                response.Code = APIClientCode.ParamError;
                response.Message = response.Code.Description();
                return response;
            }

            if (request.CouponInfoList.Count > BatchAPIMaxCount)
            {
                response.Code = APIClientCode.DataOverflow;
                response.Message = string.Format("{0}[限制：{1}]", response.Code.Description(), BatchAPIMaxCount);
                return response;
            }
            #endregion

            #region 获取商场配置信息并做基础校验
            //商场ID集合
            var mallIDList = request.CouponInfoList.Select(x => x.MallID);
            var cConfigResponse = await GetCouponConfig(mallIDList, request.IsAllowCouponConfig);
            if (cConfigResponse.Code != APIClientCode.Success)
            {
                response.Code = cConfigResponse.Code;
                response.Message = cConfigResponse.Message;
                return response;
            }
            List<CouponConfig> couponConfigList = cConfigResponse.Data;
            #endregion

            #region 查询对应券集合（无UserID）
            var CouponList = await cviRepAsync.GetMallAnVCodeList(request.CouponInfoList);
            if (CouponList == null || !CouponList.Any())
            {
                response.Code = APIClientCode.MallAndCouponNotMatched;
                response.Message = response.Code.Description();
                return response;
            }
            #endregion

            #region 第三方VCode处理
            await ThirdCodeConduct(CouponList, request);
            #endregion

            //核销成功的券记录
            response.Data = new CancelVerifiCheckModel();
            response.Data.CouponInfoList = new List<CouponInfo_CancelVerifiCheck>();

            #region 循环判断是否能 撤销核销
            foreach (var item in request.CouponInfoList)
            {
                CouponInfo_CancelVerifiCheck checkModel = new CouponInfo_CancelVerifiCheck();
                response.Data.CouponInfoList.Add(checkModel);
                checkModel.MallID = item.MallID;
                checkModel.VCode = item.VCode;

                #region 基础的券状态验证
                UseStateCheck(item.VCode, CouponList, checkModel, item.MallID, item.ShopID);
                if (checkModel.Code != APIClientCode.Success)
                {
                    continue;
                }
                #endregion

                var entity = CouponList.First(x => x.VCode == item.VCode);

                #region 撤销核销配置
                CouponConfigCheck(request.IsAllowCouponConfig, couponConfigList, checkModel, item.MallID, entity);
                if (checkModel.Code != APIClientCode.Success)
                {
                    continue;
                }
                #endregion

                #region 结果集拼接
                checkModel.Type = entity.Type;
                checkModel.Name = entity.Name;
                checkModel.UserID = entity.UserID;
                checkModel.Mobile = entity.Mobile;
                checkModel.CVIID = entity.ID;
                checkModel.CVRID = entity.CardVoucherRuleID;
                checkModel.OperatorTime = entity.OperatorTime;
                checkModel.CancelCount = entity.CancelCount;
                checkModel.UseState = entity.UseState;
                checkModel.IsSuccess = true;
                #endregion
            }
            #endregion

            return response;
        }

        #region 券状态检查【撤销核销专用】
        /// <summary>
        /// 券状态检查【撤销核销专用】
        /// </summary>
        /// <param name="vCode">券码</param>
        /// <param name="couponDic">券信息字典</param>
        /// <param name="model">撤销核销返回Model</param>
        /// <param name="operatorMallID">核销商场ID</param>
        /// <param name="operatorShopID">核销商户ID</param>
        /// <returns></returns>
        private void UseStateCheck(string vCode, List<CardVoucherInfo> couponList
            , CouponInfo_CancelVerifi model, long operatorMallID, long operatorShopID)
        {
            var coupon = couponList.FirstOrDefault(x => x.VCode == vCode);
            if (coupon == null)
            {
                model.Code = APIClientCode.DataIsNull;
                model.IsSuccess = false;
                model.Msg = "数据不存在";
                return;
            }

            if (coupon.State != State.Normal)
            {
                model.Code = APIClientCode.StateException;
                model.IsSuccess = false;
                model.Msg = "券状态异常，无法撤销核销";
                return;
            }

            if (coupon.UseState == UseCouponState.Normal)
            {
                model.Code = APIClientCode.StateNotUseException;
                model.IsSuccess = false;
                model.Msg = "券尚未使用，无法进行撤销核销操作";
                return;
            }

            if (coupon.UseState != UseCouponState.Used)
            {
                model.Code = APIClientCode.StateException;
                model.IsSuccess = false;
                model.Msg = "券使用状态不是已使用状态，无法撤销核销";
                return;
            }

            #region 撤销核销方与核销时的标识印证
            if (operatorMallID != coupon.OperatorMallID)
            {
                model.Code = APIClientCode.UseShopError;
                model.IsSuccess = false;
                model.Msg = "券不是该商场核销，不能撤销核销";
                return;
            }
            if (operatorShopID > 0 && operatorShopID != coupon.OperatorShopID)
            {
                model.Code = APIClientCode.UseShopError;
                model.IsSuccess = false;
                model.Msg = "券不是该商家核销，不能撤销核销";
                return;
            }
            #endregion
        }
        #endregion

        #region 券撤销核销配置的强验证【撤销核销专用】
        /// <summary>
        /// 券撤销核销配置的强验证【撤销核销专用】
        /// </summary>
        /// <param name="ssAllowCouponConfig">是否使用配置信息(内部部分接口需要撤销核销，不应用商场配置)默认false 不使用商场配置</param>
        /// <param name="couponConfigList"></param>
        /// <param name="model"></param>
        /// <param name="mid"></param>
        /// <param name="cviEntity">券实体</param>
        /// <returns></returns>
        private void CouponConfigCheck(bool ssAllowCouponConfig, List<CouponConfig> couponConfigList
            , CouponInfo_CancelVerifi model, long mid, CardVoucherInfo cviEntity)
        {
            if (!ssAllowCouponConfig)
            {
                return;
            }
            var couponConfigEntity = couponConfigList.Find(x => x.MallID == mid);
            if (couponConfigEntity == null)
            {
                return;
            }
            if (!couponConfigEntity.IsAllowCancelRecord)
            {
                model.IsSuccess = false;
                model.Code = APIClientCode.NotAllowCancelRecord;
                model.Msg = model.Code.Description();
                return;
            }
            var intervaltime = (DateTime.Now - cviEntity.OperatorTime);//间隔天数
            int day = intervaltime.Days;
            int hour = intervaltime.Hours;
            int minu = intervaltime.Minutes;
            int second = intervaltime.Seconds;
            int intervalhour = day * 24 + hour;
            if (intervalhour > couponConfigEntity.AllowRevokeHours
                || (intervalhour == couponConfigEntity.AllowRevokeHours && (minu > 0 || second > 0)))
            {
                model.IsSuccess = false;
                model.Code = APIClientCode.GtAllowRevokeHours;
                model.Msg = Code.GtAllowRevokeHours.Description();
                return;
            }
            if (couponConfigEntity.AllowRevokeCount > 0)
            {
                //核销次数
                if (couponConfigEntity.AllowRevokeCount <= cviEntity.CancelCount)
                {
                    model.IsSuccess = false;
                    model.Code = APIClientCode.GtAllowRevokeCount;
                    model.Msg = Code.GtAllowRevokeCount.Description();
                    return;
                }
            }
        }
        #endregion

        #region  第三方VCode处理【撤销核销专用】
        /// <summary>
        /// 第三方VCode处理【撤销核销专用】
        /// </summary>
        /// <param name="CouponDic"></param>
        /// <param name="queryList"></param>
        /// <returns></returns>
        private async Task ThirdCodeConduct(List<CardVoucherInfo> CouponList, CancelVerifiParam request)
        {
            var paramList = new List<CouponInfo_CancelVerifiParam>();
            foreach (var item in request.CouponInfoList)
            {
                if (CouponList.Where(x => x.VCode == item.VCode && x.MallID == item.MallID).ToList().Count == 0)
                {
                    paramList.Add(item);
                }
            }
            if (paramList.Count == 0)
            {
                return;
            }
            var ThirdPartyVCodeList = await tpvcRepAsync.GetVCodeList(paramList);
            if (ThirdPartyVCodeList == null || ThirdPartyVCodeList.Count == 0)
            {
                return;
            }
            var idList = ThirdPartyVCodeList.Select(x => x.CardVoucherInfoID).ToList();
            var ThirdCouponList = await cviRepAsync.GetByIDList(idList);
            foreach (var item in ThirdCouponList)
            {
                CouponList.Add(item);
                ////var key = item.MallID.ToString() + item.UserID.ToString() + item.VCode.Substring(2, item.VCode.Length - 2);
                //var key = item.MallID.ToString() + item.VCode;
                //CouponDic.Add(key, item);
            }
        }
        #endregion

        #region 获取商场卡券配置【撤销核销专用】
        /// <summary>
        /// 获取商场卡券配置【撤销核销专用】
        /// </summary>
        /// <param name="mallIDList">商场MallID集合</param>
        /// <param name="isAllowCouponConfig">是否使用配置信息(内部部分接口需要撤销核销，不应用商场配置)默认false 不使用商场配置</param>
        /// <returns></returns>
        private async Task<APIResponse<List<CouponConfig>>> GetCouponConfig(IEnumerable<long> mallIDList, bool isAllowCouponConfig)
        {
            APIResponse<List<CouponConfig>> response = new APIResponse<List<CouponConfig>>();
            if (isAllowCouponConfig == true && mallIDList.Count() > 0)
            {
                response.Data = await ccRepAsync.GetByMallIDs(mallIDList);
                if (response.Data == null || !response.Data.Any())
                {
                    response.Code = APIClientCode.CouponConfigIsNull;
                    response.Message = response.Code.Description();
                    return response;
                }
                var couponConfigOK = response.Data.FirstOrDefault(x => x.IsAllowCancelRecord);
                if (couponConfigOK == null)
                {
                    response.Code = APIClientCode.NotAllowCancelRecord;
                    response.Message = response.Code.Description();
                    return response;
                }
            }
            return response;
        }
        #endregion

        #endregion

        #region 券领取撤销接口（券作废）【根据BusinessID（三级渠道ID）作废】
        /// <summary>
        /// 券领取撤销（券作废）【根据BusinessID（三级渠道ID）作废】
        /// 注：有主操作结果（本次的整体流程结果），每张券也有自己的操作结果（每张券实际的操作结果）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<CancelByBusinessIDModel>>> CancelByBusinessID(CancelByBusinessIDParam request)
        {
            var response = new APIResponse<List<CancelByBusinessIDModel>>();

            #region 参数及基本数据校验
            if (request.MallID < 1 || string.IsNullOrEmpty(request.BussinessID))
            {
                response.Code = APIClientCode.ParamError;
                response.Message = response.Code.Description();
                return response;
            }
            #region 获取对应的券集合
            var cviList = await cviRepAsync.GetListForCancel(request.MallID, request.UID, new List<string>() { request.BussinessID }, null);
            if (cviList == null || cviList.Count == 0)
            {
                response.Code = APIClientCode.DataIsNull;
                response.Message = response.Code.Description();
                return response;
            }
            #endregion
            #endregion

            var nowTime = DateTime.Now;
            #region 更新状态为领取撤销
            //撤销领取成功的结果集合
            List<CancelByBusinessIDModel> successList = new List<CancelByBusinessIDModel>();
            //撤销领取失败的结果集合
            List<CancelByBusinessIDModel> failList = new List<CancelByBusinessIDModel>();
            //操作成功的券集合
            var cviSuccessList = new List<CardVoucherInfo>();
            await CancelForeach(request.MallID, request.IsAllSuccess, cviList, successList, failList, cviSuccessList);
            #endregion

            #region 卡券领取撤销状态回滚
            if (request.IsAllSuccess && failList.Any()) //需要全部成功但至少有一条失败了，则回滚所有撤销成功的券
            {
                foreach (var item in cviSuccessList)
                {
                    await cviRepAsync.CouponGetCancelRoolBack(item.ID, item.UseState);
                }
                response.Code = APIClientCode.CouponCancelError;
                response.Message = response.Code.Description();
                return response;
            }
            #endregion

            //作废成功的后续数据处理
            await CancelSuccess(request.MallID, cviSuccessList, request.ChangeChannel, request.ChangePlatform, request.ChangePeopleID, request.ChangePeople);

            #region 组装领券撤销结果
            response.Data = new List<CancelByBusinessIDModel>();
            response.Data.AddRange(successList);
            response.Data.AddRange(failList);
            #endregion

            return response;
        }

        #region 券领取撤销接口返回结果拼接【专用】
        /// <summary>
        /// 券领取撤销接口返回结果拼接【专用】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="bussinessID">三级渠道ID</param>
        /// <param name="vcode">券码</param>
        /// <param name="cviID">券ID</param>
        /// <param name="picmID">投放ID</param>
        /// <param name="cvrID">券模板ID</param>
        /// <param name="useState">券使用状态</param>
        /// <param name="code">作废结果</param>
        /// <param name="codeMsg">作废结果描述</param>
        /// <returns></returns>
        private CancelByBusinessIDModel CancelByBusinessIDModelPackage(long mallID, string bussinessID, long cviID, string vcode, string picmID
            , long cvrID, UseCouponState useState, APIClientCode code, string codeMsg = null)
        {
            if (string.IsNullOrEmpty(codeMsg))
            {
                codeMsg = code.Description();
            }
            CancelByBusinessIDModel cancelModel = new CancelByBusinessIDModel()
            {
                MallID = mallID,
                BussinessID = bussinessID,
                CVIID = cviID,
                CVRID = cvrID,
                VCode = vcode,
                PICMID = picmID,
                UseState = useState,
                Code = code,
                CodeMsg = codeMsg
            };
            return cancelModel;
        }
        #endregion

        #region 循环更新券为已作废状态
        /// <summary>
        /// 循环更新券为已作废状态
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="isAllSuccess">是否需要全部成功</param>
        /// <param name="cviList">需要作废的券信息集合</param>
        /// <param name="successList">撤销领取成功的结果集合</param>
        /// <param name="failList">撤销领取失败的结果集合</param>
        /// <param name="cviSuccessList">操作成功的券集合</param>
        /// <returns></returns>
        private async Task CancelForeach(long mallID, bool isAllSuccess, List<CardVoucherInfo> cviList, List<CancelByBusinessIDModel> successList
            , List<CancelByBusinessIDModel> failList, List<CardVoucherInfo> cviSuccessList)
        {
            foreach (var item in cviList)
            {
                //判断是否还要继续执行
                if (isAllSuccess && failList.Any())
                {
                    break;
                }

                #region 只能是非删除状态的券
                if (item.State == State.Deleted)
                {
                    //拼接当前券的操作结果
                    var cancelModel = CancelByBusinessIDModelPackage(mallID, item.BussinessID, item.ID, item.VCode
                        , item.PutInCouponManageID.ToString(), item.CardVoucherRuleID, item.UseState, APIClientCode.HasExecpCoupon, "券已被删除，无法撤销");
                    failList.Add(cancelModel);
                    continue;
                }
                #endregion

                #region 只能是使用状态为不可撤销的券
                if (item.UseState == UseCouponState.Used || item.UseState == UseCouponState.Donation)
                {
                    //拼接当前券的操作结果
                    var codeMsg = string.Format("券处于“{0}”状态，不可撤销", item.UseState.Description());
                    var cancelModel = CancelByBusinessIDModelPackage(mallID, item.BussinessID, item.ID
                        , item.VCode, item.PutInCouponManageID.ToString(), item.CardVoucherRuleID, item.UseState, APIClientCode.NotCancelCoupon, codeMsg);
                    failList.Add(cancelModel);
                    continue;
                }
                #endregion

                #region 重复撤销判断
                if (item.UseState == UseCouponState.GroupbuyCancel)
                {
                    var cancelModel = CancelByBusinessIDModelPackage(mallID, item.BussinessID, item.ID, item.VCode, item.PutInCouponManageID.ToString(), item.CardVoucherRuleID, item.UseState, APIClientCode.CancelCouponAgain);
                    successList.Add(cancelModel);
                    continue;
                }
                #endregion

                #region 更改券为领取撤销
                var cvi = await cviRepAsync.CouponGetCancelUpdateState(item.ID, item.State);
                if (cvi == null)
                {
                    //拼接当前券的操作结果
                    var cancelModel = CancelByBusinessIDModelPackage(mallID, item.BussinessID, item.ID, item.VCode, item.PutInCouponManageID.ToString(), item.CardVoucherRuleID, item.UseState, APIClientCode.CouponCancelError);
                    failList.Add(cancelModel);
                }
                else
                {
                    cviSuccessList.Add(item);
                    //拼接当前券的操作结果
                    var cancelModel = CancelByBusinessIDModelPackage(mallID, item.BussinessID, item.ID, item.VCode, cvi.PutInCouponManageID.ToString(), cvi.CardVoucherRuleID, cvi.UseState, APIClientCode.Success);
                    successList.Add(cancelModel);
                }
                #endregion
            }
        }
        #endregion

        #region 券作废成功之后的后续流程处理
        /// <summary>
        /// 券作废成功之后的后续流程处理
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="cviSuccessList">作废成功的券信息集合</param>
        /// <param name="changeChannel">券变更渠道</param>
        /// <param name="changePlatform">券变更平台</param>
        /// <param name="changePeopleID">变更人ID</param>
        /// <param name="changePeople">变更人名称</param>
        /// <returns></returns>
        private async Task CancelSuccess(long mallID, List<CardVoucherInfo> cviSuccessList, CouponChangeChannelV2 changeChannel, CouponChangePlatformV2 changePlatform
            , long changePeopleID, string changePeople)
        {
            #region 调整领取撤销数量
            foreach (var item in cviSuccessList)
            {
                await picmRepAsync.OperatingCancelCount(item.PutInCouponManageID, mallID, 1);
            }
            #endregion

            #region 创建券的生命周期
            if (cviSuccessList != null && cviSuccessList.Count > 0)
            {
                var coList = new List<CouponLifeCycle>();
                CouponLifeCycle co = null;
                foreach (var item in cviSuccessList)
                {
                    co = new CouponLifeCycle();
                    co.CardVoucherInfoID = item.ID;
                    co.CardVoucherRuleID = item.CardVoucherRuleID;
                    co.ChangeChannel = changeChannel;
                    co.ChangePeople = changePeople;
                    co.UserID = item.UserID;
                    co.ChangePeopleID = changePeopleID;
                    co.ChangePlatform = changePlatform;
                    co.ChangeTime = DateTime.Now;
                    co.ChangeType = CouponChangeType.ReturnCoupon;
                    co.MallID = mallID;
                    co.OperatMallID = mallID;
                    coList.Add(co);
                }
                //新增券操作记录
                await coRepAsync.InsertBatchAsync(coList);
            }
            #endregion

            //将状态变更需要通知的券保存到 券状态变更通知任务 中
            await TaskService.GetInstance.SaveCouponUseStateNotityTask(cviSuccessList, CouponChangeType.ReturnCoupon);
        }
        #endregion

        #endregion

        #region 券领取撤销接口（券作废）【根据券码集合批量作废】
        /// <summary>
        /// 券领取撤销（券作废）【根据券码集合批量作废】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<CancelByBusinessIDModel>>> CancelByVCodes(CancelByVCodesParam request)
        {
            APIResponse<List<CancelByBusinessIDModel>> response = new APIResponse<List<CancelByBusinessIDModel>>();

            #region 参数及基本数据校验
            if (request.MallID <= 0 || request.VCodes == null || request.VCodes.Count == 0
                || request.VCodes.FirstOrDefault(x => string.IsNullOrWhiteSpace(x)) != null)
            {
                response.Code = APIClientCode.ParamError;
                response.Message = response.Code.Description();
                return response;
            }
            #region 获取对应的券集合
            //var cviList = await cviRepAsync.GetListForCancel(request.MallID, request.UID, null, request.VCodes);
            var cviList = await GetListForCancel(request);
            if (cviList == null || cviList.Count == 0)
            {
                response.Code = APIClientCode.DataIsNull;
                response.Message = response.Code.Description();
                return response;
            }
            #endregion
            #endregion

            var nowTime = DateTime.Now;
            #region 更新状态为领取撤销
            //撤销领取成功的结果集合
            List<CancelByBusinessIDModel> successList = new List<CancelByBusinessIDModel>();
            //撤销领取失败的结果集合
            List<CancelByBusinessIDModel> failList = new List<CancelByBusinessIDModel>();
            //操作成功的券集合
            List<CardVoucherInfo> cviSuccessList = new List<CardVoucherInfo>();
            await CancelForeach(request.MallID, false, cviList, successList, failList, cviSuccessList);
            #endregion

            //作废成功的后续数据处理
            await CancelSuccess(request.MallID, cviSuccessList, request.ChangeChannel, request.ChangePlatform, request.ChangePeopleID, request.ChangePeople);

            #region 组装领券撤销结果
            response.Data = new List<CancelByBusinessIDModel>();
            response.Data.AddRange(successList);
            response.Data.AddRange(failList);
            #endregion

            return response;
        }

        /// <summary>
        /// 获取作废需要的券明细集合
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<List<CardVoucherInfo>> GetListForCancel(CancelByVCodesParam request)
        {
            request.VCodes = request.VCodes.Distinct().ToList();
            var cviList = await cviRepAsync.GetListForCancel(request.MallID, request.UID, null, request.VCodes);
            //如果数量相等，则表示无需做其它处理（没有第三方券码）
            if (cviList.Count == request.VCodes.Count)
            {
                return cviList;
            }

            //聚合所有没查到的券码（剩下的券码要在第三方券码表中再找一次）
            List<string> tpVCodeList = new List<string>();
            foreach (var vCode in request.VCodes)
            {
                if (cviList.FirstOrDefault(x => x.VCode == vCode) == null) { tpVCodeList.Add(vCode); }
            }

            //从第三方券码表中找到对应的券明细数据，并与前面的数据聚合到一起
            if (tpVCodeList.Count > 0)
            {
                List<ThirdPartyVCode> tpvcList = await tpvcRepAsync.GetListVCodesAndUse(request.MallID, tpVCodeList);
                if (tpvcList.Count > 0)
                {
                    var tp_cviIDs = tpvcList.Select(m => m.CardVoucherInfoID).ToList();
                    List<CardVoucherInfo> tp_cviList = await cviRepAsync.GetByIDList(tp_cviIDs);
                    if (tp_cviList.Count > 0) { cviList.AddRange(tp_cviList); }

                    //将券码转换为跟第三方券码一致，否则返回的结果集中的券码有9570X的前缀，可能导致业务无法正常识别
                    foreach (var tpvc in tpvcList)
                    {
                        var tp_cvi = tp_cviList.FirstOrDefault(x => x.ID == tpvc.CardVoucherInfoID);
                        if (tp_cvi != null)
                        {
                            tp_cvi.VCode = tpvc.VCode;
                        }
                    }
                }
            }



            return cviList;
        }
        #endregion

        #region 检查是否可以做领取撤销（券作废）操作
        /// <summary>
        /// 检查是否可以做领取撤销（券作废）操作【单BusinessID】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<CancelByBusinessIDModel>>> CheckCancelByBusinessID(CheckCancelByBusinessIDParam request)
        {
            var response = new APIResponse<List<CancelByBusinessIDModel>>();

            #region 参数及基本数据校验
            if (request == null || request.MallID < 1 || string.IsNullOrEmpty(request.BussinessID))
            {
                response.Code = APIClientCode.ParamError;
                response.Message = response.Code.Description();
                return response;
            }
            #endregion

            List<string> businessIDs = new List<string>() { request.BussinessID };
            response = await CheckCB(request.MallID, request.UID, businessIDs);
            return response;
        }

        /// <summary>
        /// 检查是否可以做领取撤销（券作废）操作【多BusinessID】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<CancelByBusinessIDModel>>> CheckCancelByBusinessIDs(CheckCancelByBusinessIDsParam request)
        {
            var response = new APIResponse<List<CancelByBusinessIDModel>>();

            #region 参数及基本数据校验
            if (request == null || request.MallID < 1 || request.BussinessIDs == null || !request.BussinessIDs.Any())
            {
                response.Code = APIClientCode.ParamError;
                response.Message = response.Code.Description();
                return response;
            }
            #endregion

            response = await CheckCB(request.MallID, request.UID, request.BussinessIDs);
            return response;
        }

        /// <summary>
        /// 根据传入参数获取其对应的券集合【券撤销领取Check接口专用】
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="businessIDList"></param>
        /// <returns></returns>
        private async Task<APIResponse<List<CancelByBusinessIDModel>>> CheckCB(long mallID, long uid, List<string> businessIDs)
        {
            var response = new APIResponse<List<CancelByBusinessIDModel>>();
            #region 获取符合条件的卡券集合
            var cviList = await cviRepAsync.GetListForCancel(mallID, uid, businessIDs, null);
            if (cviList == null || cviList.Count == 0)
            {
                response.Code = APIClientCode.DataIsNull;
                response.Message = response.Code.Description();
                return response;
            }
            #endregion

            //检查撤销领取可以成功的结果集合
            List<CancelByBusinessIDModel> successList = new List<CancelByBusinessIDModel>();
            //撤销领取会失败的结果集合
            List<CancelByBusinessIDModel> failList = new List<CancelByBusinessIDModel>();
            //操作成功的券集合
            var cviSuccessList = new List<CardVoucherInfo>();
            foreach (var item in cviList)
            {
                #region 只能是非删除状态的券
                if (item.State == State.Deleted)
                {
                    //拼接当前券的操作结果
                    var cancelModel = CancelByBusinessIDModelPackage(mallID, item.BussinessID, item.ID, item.VCode, item.PutInCouponManageID.ToString()
                        , item.CardVoucherRuleID, item.UseState, APIClientCode.HasExecpCoupon, "券已被删除，无法撤销");
                    failList.Add(cancelModel);
                    continue;
                }
                #endregion

                #region 只能是使用状态为不可撤销的券
                if (item.UseState == UseCouponState.Used || item.UseState == UseCouponState.GroupbuyCancel || item.UseState == UseCouponState.Donation)
                {
                    //拼接当前券的操作结果
                    var codeMsg = string.Format("券处于“{0}”状态，不可撤销", item.UseState.Description());
                    var cancelModel = CancelByBusinessIDModelPackage(mallID, item.BussinessID, item.ID, item.VCode, item.PutInCouponManageID.ToString()
                        , item.CardVoucherRuleID, item.UseState, APIClientCode.NotCancelCoupon, codeMsg);
                    failList.Add(cancelModel);
                    continue;
                }
                #endregion

                #region 通过检查
                //拼接当前券的操作结果
                var cancelModel_Success = CancelByBusinessIDModelPackage(mallID, item.BussinessID, item.ID, item.VCode
                    , item.PutInCouponManageID.ToString(), item.CardVoucherRuleID, item.UseState, APIClientCode.Success);
                successList.Add(cancelModel_Success);
                #endregion
            }

            #region 组装领券撤销结果
            response.Data = new List<CancelByBusinessIDModel>();
            response.Data.AddRange(successList);
            response.Data.AddRange(failList);
            #endregion

            return response;
        }
        #endregion

        #region 领取指定券（将券从“未领取”状态，变更为“领取”状态）
        /// <summary>
        /// 领取指定券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse> ReceiveByVCode(ReceiveByVCodeParam request)
        {
            APIResponse response = new APIResponse();

            #region 入参校验
            if (request == null || request.MallID <= 0 || request.VCodeList == null || request.VCodeList.Count == 0)
            {
                response.Code = APIClientCode.ParamError;
                response.Message = response.Code.GetDesc();
                return response;
            }
            #endregion

            //将券变更为领取状态
            await cviRepAsync.ReceiveByVCode(request.MallID, request.VCodeList);

            return response;
        }
        #endregion
    }
}

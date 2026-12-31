using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.Coupon.API.ClientCode;
using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Coupon.API.ContractModel.DTO.V2.OperatingCoupon;
using Mc.Coupon.API.Repository;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Service
{
    /// <summary>
    /// 券 冻结/解冻 相关service
    /// </summary>
    public class FreezeAndThawService
    {
        #region GetInstance
        private static Lazy<FreezeAndThawService> _lazy = new Lazy<FreezeAndThawService>(() => { return new FreezeAndThawService(); });
        public static FreezeAndThawService GetInstance
        {
            get { return _lazy.Value; }
        }
        private FreezeAndThawService() { }
        #endregion

        #region Repository Init
        /// <summary>
        /// 券信息-异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync CouponRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        /// <summary>
        /// 券操作记录-异步仓储
        /// </summary>
        private CouponLifeCycleRepositoryAsync CouponLifeCycleRepAsync => RepositoryContainer.Resolve<CouponLifeCycleRepositoryAsync>();
        #endregion

        #region 券冻结与解冻(恢复正常)【此接口执行的结果要么成功要么失败，不会存在部分成功的情况】

        /// <summary>
        /// 券冻结与解冻(恢复正常)【此接口执行的结果要么成功要么失败，不会存在部分成功的情况】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<FreezeAndThawV2Model>> FreezeAndThawAllSuccess(FreezeAndThawParam param)
        {
            var ftResponse = await FreezeAndThawConduct(param.MallID, param.UserID, param.BussinessID, param.CouponID, param.IsFreeze, param.ChangeChannel
                , param.ChangePlatform, param.ChangePeopleID, param.ChangePeople, true);

            return ftResponse;
        }

        /// <summary>
        /// 券冻结与解冻(恢复正常)【支持全部成功 或 部分成功】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<FreezeAndThawV2Model>> FreezeAndThaw(FreezeAndThawV2Param param)
        {
            var ftResponse = await FreezeAndThawConduct(param.MallID, param.UserID, param.BussinessID, param.CouponID, param.IsFreeze, param.ChangeChannel
                , param.ChangePlatform, param.ChangePeopleID, param.ChangePeople, param.IsAllSuccess);

            return ftResponse;

        }


        /// <summary>
        /// 券冻结与解冻(恢复正常)【此接口执行的结果要么成功要么失败，不会存在部分成功的情况】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        private async Task<APIResponse<FreezeAndThawV2Model>> FreezeAndThawConduct(long mallID, long userID, string businessID, long couponID, bool isFreeze
            , CouponChangeChannelV2 changeChannel, CouponChangePlatformV2 changePlatform, long changePeopleID, string changePeople, bool isAllSuccess)
        {
            #region 参数验证
            //注：不强制要求changePeople必须有值
            APIResponse<FreezeAndThawV2Model> response = new APIResponse<FreezeAndThawV2Model>();
            if (changeChannel == CouponChangeChannelV2.None || mallID < 1 || changePlatform == CouponChangePlatformV2.None
                || changePeopleID < 1 || (string.IsNullOrWhiteSpace(businessID) && couponID < 1))
            {
                response.Code = APIClientCode.ParamError;
                response.Message = response.Code.GetDesc();
                return response;
            }
            #endregion

            #region 初始化参数
            var filterBuilder = CardVoucherInfoRepositoryAsync.Filter;
            var ucsListForThaw = new List<UseCouponState>() { UseCouponState.Normal, UseCouponState.Expire };
            var SuccessListForFAT = new List<CardVoucherInfo>();
            #endregion

            #region 获取券数据
            #region 设置查询条件
            var cviFilter = filterBuilder.And(
                //filterBuilder.Eq(nameof(CardVoucherInfo.BussinessID), businessID),
                filterBuilder.Eq(nameof(CardVoucherInfo.MallID), mallID),
                //filterBuilder.Eq(nameof(CardVoucherInfo.UserID), userID),
                filterBuilder.Where(x => x.State != State.Deleted && x.State != State.None));
            if(userID > 0)
            {
                cviFilter = filterBuilder.And(cviFilter, filterBuilder.Where(x => x.UserID == userID));
            }
            //有券ID时，用券ID查询，否则用 BussinessID 查询
            if (couponID > 0) { cviFilter = filterBuilder.And(cviFilter, filterBuilder.Eq(nameof(CardVoucherInfo.ID), couponID)); }
            else { cviFilter = filterBuilder.And(cviFilter, filterBuilder.Eq(nameof(CardVoucherInfo.BussinessID), businessID)); }
            #endregion

            //获取券数据
            var cviList = await CouponRepAsync.GetListAsync(cviFilter);
            if (cviList == null || cviList.Count == 0)
            {
                response.Code = APIClientCode.DataIsNull;
                response.Message = "券数据不存在";
                return response;
            }
            #endregion

            List<FreezeAndThawV2_Out> successList = new List<FreezeAndThawV2_Out>();  //表示实际 冻结/解冻 操作成功的
            List<FreezeAndThawV2_Out> limboList = new List<FreezeAndThawV2_Out>();    //表示已经处于要“冻结/解冻”状态，无需再操作的
            List<FreezeAndThawV2_Out> failList = new List<FreezeAndThawV2_Out>();     //表示失败的
            #region 循环 冻结/解冻 券
            foreach (var coupon in cviList)
            {
                //判断是否还要继续执行
                if (isAllSuccess && failList.Count > 0) { break; }

                //券的使用状态处于 不可 冻结/解冻 的状态时，无法做此操作
                if (!ucsListForThaw.Contains(coupon.UseState))
                {
                    failList.Add(new FreezeAndThawV2_Out() { CouponID = coupon.ID, Name = coupon.Name, UseState = coupon.UseState, State = coupon.State, VCode = coupon.VCode, Code = APIClientCode.HasExecpCoupon, Message = APIClientCode.HasExecpCoupon.GetDesc() });
                    continue;
                }

                //券处于正准备操作到的状态（比如准备冻结券，但此券已处于冻结状态，解冻也一样）
                if ((isFreeze && coupon.State == State.Freezed) || (!isFreeze && coupon.State == State.Normal))
                {
                    limboList.Add(new FreezeAndThawV2_Out() { CouponID = coupon.ID, Name = coupon.Name, UseState = coupon.UseState, State = coupon.State, VCode = coupon.VCode, Code = APIClientCode.CouponIsFreezeAndThaw, Message = string.Format(APIClientCode.CouponIsFreezeAndThaw.GetDesc(), (isFreeze ? "冻结" : "解冻")) });
                    continue;
                }

                #region 开始 冻结/解冻 券
                var singleResult = await SingleFreezeAndThaw(mallID, coupon.ID, isFreeze);
                if (singleResult.Code == APIClientCode.Success)
                {
                    successList.Add(new FreezeAndThawV2_Out() { CouponID = singleResult.Data.ID, Name = singleResult.Data.Name, UseState = singleResult.Data.UseState, State = singleResult.Data.State, VCode = singleResult.Data.VCode, Code = APIClientCode.Success, Message = APIClientCode.Success.GetDesc() });
                }
                else
                {
                    failList.Add(new FreezeAndThawV2_Out() { CouponID = coupon.ID, Name = coupon.Name, UseState = coupon.UseState, State = coupon.State, VCode = coupon.VCode, Code = singleResult.Code, Message = singleResult.Message });
                    continue;
                }
                #endregion
            }
            #endregion

            #region 判断是否需要进行回滚操作
            if (isAllSuccess && failList.Count > 0)
            {
                //循环恢复（冻结失败，数据恢复）
                foreach (var coupon in successList)
                {
                    bool _isFreeze = !isFreeze;
                    await SingleFreezeAndThaw(mallID, coupon.CouponID, _isFreeze);
                }
                response.Data = new FreezeAndThawV2Model() { IsSuccess = false, FreezeAndThawV2List = failList };
                response.Code = APIClientCode.PartOfTheSuccessOfTheFailure;
                response.Message = response.Code.GetDesc() + "【有部分券未操作成功，导致整体操作失败了】";
                return response;
            }
            #endregion

            #region 创建券生命周期
            if (successList.Count > 0)
            {
                List<CouponLifeCycle> coList = new List<CouponLifeCycle>();
                foreach (var item in successList)
                {
                    var coupon = cviList.FirstOrDefault(x => x.ID == item.CouponID);
                    CouponLifeCycle lifeCycle = GetFAAddLifeCycleEntity(mallID, isFreeze, changeChannel, changePlatform, changePeopleID, changePeople, coupon);
                    coList.Add(lifeCycle);
                }
                await CouponLifeCycleRepAsync.InsertBatchAsync(coList);
            }
            #endregion

            #region 组装返回结果
            response.Data = new FreezeAndThawV2Model() { IsSuccess = true, FreezeAndThawV2List = new List<FreezeAndThawV2_Out>() };
            response.Data.FreezeAndThawV2List.AddRange(limboList);
            response.Data.FreezeAndThawV2List.AddRange(successList);
            if (!isAllSuccess && failList.Count > 0)
            {
                response.Data.FreezeAndThawV2List.AddRange(failList);
            }
            return response;
            #endregion
        }

        #region 单张冻结和解冻操作
        /// <summary>
        /// 单张冻结和解冻操作
        /// </summary>
        /// <param name="param"></param>
        /// <param name="AddLifeCycle">是否需要创建券生命周期</param>
        /// <returns></returns>
        private async Task<APIResponse<CardVoucherInfo>> SingleFreezeAndThaw(long mallID, long couponID, bool isFreeze)
        {
            var result = new APIResponse<CardVoucherInfo>();
            
            //执行修改
            var updateCoupon = await CouponRepAsync.SingleFreezeAndThaw(mallID,couponID,isFreeze);

            #region 判断修改结果
            if (updateCoupon == null)
            {
                result.Code = APIClientCode.Failure;
                result.Message = result.Code.GetDesc();
                return result;
            }
            #endregion

            result.Data = updateCoupon;
            return result;
        }
        #endregion

        /// <summary>
        /// 创建 冻结/解冻 的生命周期实体
        /// </summary>
        /// <param name="param">冻结/解冻 入参</param>
        /// <param name="coupon">卡券实体</param>
        /// <returns></returns>
        private CouponLifeCycle GetFAAddLifeCycleEntity(long mallID, bool isFreeze, CouponChangeChannelV2 changeChannel, CouponChangePlatformV2 changePlatform
            , long changePeopleID, string changePeople, CardVoucherInfo coupon)
        {
            var lifeCycle = new CouponLifeCycle
            {
                CardVoucherInfoID = coupon.ID,
                CardVoucherRuleID = coupon.CardVoucherRuleID,
                ChangeChannel = changeChannel,
                ChangePeople = changePeople,
                ChangePeopleID = changePeopleID,
                ChangePlatform = changePlatform,
                ChangeTime = DateTime.Now,
                ChangeType = isFreeze ? CouponChangeType.Freezed : CouponChangeType.Restore,
                MallID = mallID,
                OperatMallID = mallID,
                UserID = coupon.UserID
            };

            return lifeCycle;
        }

        #endregion
    }
}

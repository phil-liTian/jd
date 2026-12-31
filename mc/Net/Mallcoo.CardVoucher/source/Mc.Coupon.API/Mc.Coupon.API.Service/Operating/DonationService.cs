using Mc.CardVoucher.API.Business;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.Coupon.API.ClientCode;
using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.Donation;
using Mc.Coupon.API.Repository;
using Mc.Coupon.API.Service.Redis;
using Mc.Util;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Service.Operating
{
    /// <summary>
    /// 券转赠Service
    /// </summary>
    public class DonationService
    {
        #region GetInstance
        private static Lazy<DonationService> _lazy = new Lazy<DonationService>(() => { return new DonationService(); });
        public static DonationService GetInstance => _lazy.Value;
        private DonationService() { }
        #endregion

        #region Init
        /// <summary>
        /// 券信息-异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync cviRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        /// <summary>
        /// 券附属信息 - 异步仓储
        /// </summary>
        //private CouponAffiliateRepositoryAsync cviAffiliateRepAsync => RepositoryContainer.Resolve<CouponAffiliateRepositoryAsync>();
        private CouponAffiliateV2RepositoryAsync cviAffiliateRepAsync => RepositoryContainer.Resolve<CouponAffiliateV2RepositoryAsync>();

        /// <summary>
        /// 券生命周期 - 异步仓储
        /// </summary>
        private CouponLifeCycleRepositoryAsync cviLifeCycleRepAsync => RepositoryContainer.Resolve<CouponLifeCycleRepositoryAsync>();

        /// <summary>
        /// 核销规则表 - 异步仓储
        /// </summary>
        private VerificationRuleRepositoryAsync vrRepAsync => RepositoryContainer.Resolve<VerificationRuleRepositoryAsync>();

        /// <summary>
        /// 券转赠记录MongoDB - 异步仓储
        /// </summary>
        private CouponDonationInfoRepositoryAsync donationRepAsync => RepositoryContainer.Resolve<CouponDonationInfoRepositoryAsync>();

        /// <summary>
        /// 券转赠记录Redis - 异步仓储
        /// </summary>
        private CouponDonationInfo_Redis donationRepAsync_Redis => CouponDonationInfo_Redis.GetInstance;
        #endregion

        #region 创建券转赠
        /// <summary>
        /// 创建券转赠
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        public async Task<APIResponse<CreateDonationModel>> CreateDonation(CreateDonationParam request)
        {
            APIResponse<CreateDonationModel> response = new APIResponse<CreateDonationModel>();

            #region 基础参数校验
            if (request == null || request.MallID <= 0 || request.UserID <= 0 || (request.CouponID <= 0 && string.IsNullOrWhiteSpace(request.VCode)))
            {
                return response.SetResponse(APIClientCode.ParamError);
            }
            //将券码转换成券ID
            if (request.CouponID <= 0)
            {
                request.CouponID = await cviRepAsync.GetIDByVCode(request.MallID, request.VCode);
            }
            #endregion

            #region 开启锁
            bool lockResult = await donationRepAsync_Redis.LockeTake(request.UserID, request.CouponID);
            if (!lockResult)
            {
                return response.SetResponse(APIClientCode.DataProcessing);
            }
            #endregion

            try
            {
                //创建转赠记录（转赠前校验）
                response = await Create(request);
            }
            catch (Exception ex)
            {
                return response.SetResponse(APIClientCode.Failure, ex.ToString());
            }
            finally
            {
                //释放锁
                await donationRepAsync_Redis.LockRelease(request.UserID, request.CouponID);
            }

            return response;
        }

        #region 创建转赠记录
        /// <summary>
        /// 创建转赠记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<APIResponse<CreateDonationModel>> Create(CreateDonationParam request)
        {
            APIResponse<CreateDonationModel> response = new APIResponse<CreateDonationModel>();

            #region 处于转赠中的记录处理
            CouponDonationInfo donationProcessing = await donationRepAsync.GetProcessingByCouponID(request.MallID, request.UserID, request.CouponID);
            if (donationProcessing != null) //表示已有处于转赠中的数据，无需再重新创建，复用原单号并续期
            {
                //转赠有效期自最近一次发起时间起算1个月，复用旧单号时需刷新有效期起点
                await donationRepAsync.Renew(donationProcessing.DonationNo, request.MallID);
                response.Data = new CreateDonationModel() { DonationNo = donationProcessing.DonationNo };
                return response;
            }
            #endregion

            #region 创建新的转赠记录

            #region 转赠前校验
            APIResponse<CardVoucherInfo> checkDonationResponse = await CheckDonation_Create(request);
            if (checkDonationResponse.Code != APIClientCode.Success)
            {
                return response.SetResponse(checkDonationResponse);
            }
            CardVoucherInfo coupon = checkDonationResponse.Data;
            #endregion

            #region 创建转赠记录
            CouponDonationInfo donationInfo = ModelConverter.ConvertObject<CardVoucherInfo, CouponDonationInfo>(coupon);
            donationInfo.CVIID = coupon.ID;
            donationInfo.CVRID = coupon.CouponCenterRuleID;
            donationInfo.BestowUserID = coupon.UserID;
            donationInfo.BestowName = coupon.NickName;
            donationInfo.BestowMobile = coupon.Mobile;
            bool addResult = await donationRepAsync.Add(donationInfo);
            if (!addResult)
            {
                return response.SetResponse(APIClientCode.Failure, "创建转赠失败[99]");
            }
            response.Data = new CreateDonationModel() { DonationNo = donationInfo.DonationNo };
            #endregion

            #endregion

            return response;
        }
        #endregion

        /// <summary>
        /// 创建转赠前校验
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        private async Task<APIResponse<CardVoucherInfo>> CheckDonation_Create(CreateDonationParam request)
        {
            APIResponse<CardVoucherInfo> response = new APIResponse<CardVoucherInfo>();

            #region 转赠配置校验
            //券状态校验
            var checkCouponResponse = await CheckCoupon(request.UserID, request.CouponID, request.VCode);
            response.Data = checkCouponResponse.Data;
            if (checkCouponResponse.Code != APIClientCode.Success)
            {
                return response.SetResponse(checkCouponResponse);
            }

            //转赠次数校验
            long donationCount = await donationRepAsync.GetReceiveCountByCouponID(request.MallID, request.UserID, request.CouponID);
            //CouponAffiliate affiliate = await cviAffiliateRepAsync.GetByCouponID(request.CouponID);
            CouponAffiliateV2 affiliate = await cviAffiliateRepAsync.GetByCouponID(response.Data.CAV2ID);
            if (donationCount >= affiliate.DonationCount)
            {
                return response.SetResponse(APIClientCode.DonationCountToMax);
            }
            #endregion

            return response;
        }
        #endregion

        #region 领取券转赠
        /// <summary>
        /// 领取券转赠
        /// </summary>
        /// <param name="request">领取券转赠接口入参</param>
        /// <returns></returns>
        public async Task<APIResponse> ReceiveDonation(ReceiveDonationParam request, string hangfireAppID, string hangfireRoute)
        {
            APIResponse response = new APIResponse();

            #region 基础参数校验
            if (request == null || request.MallID <= 0 || request.UserID <= 0 || string.IsNullOrWhiteSpace(request.DonationNo))
            {
                return response.SetResponse(APIClientCode.ParamError);
            }
            #endregion

            #region 领取转赠券记录
            APIResponse<CouponDonationInfo> diResponse = await ReceiveDonationInfo(request);
            if (diResponse.Code != APIClientCode.Success)
            {
                return response.SetResponse(diResponse);
            }
            #endregion

            #region 领取转赠券记录对应的券
            APIResponse couponResponse = await ReceiveCoupon(request, diResponse.Data, hangfireAppID, hangfireRoute);
            if (couponResponse.Code != APIClientCode.Success)
            {
                return response.SetResponse(couponResponse);
            }
            #endregion

            return response;
        }

        #region 领取转赠记录
        /// <summary>
        /// 转赠记录领取
        /// </summary>
        /// <param name="request">领取券转赠接口入参</param>
        /// <returns></returns>
        private async Task<APIResponse<CouponDonationInfo>> ReceiveDonationInfo(ReceiveDonationParam request)
        {
            APIResponse<CouponDonationInfo> response = new APIResponse<CouponDonationInfo>();

            #region 转赠记录校验
            var checkDonationResponse = await CheckDonationByReceive(request.MallID, request.DonationNo);
            if (checkDonationResponse.Code != APIClientCode.Success)
            {
                return response.SetResponse(checkDonationResponse);
            }
            CouponDonationInfo donationInfo = checkDonationResponse.Data;
            #endregion

            #region 领取前判断要领取的券的状态
            APIResponse<CardVoucherInfo> checkCouponResponse = await CheckCoupon(donationInfo.BestowUserID, donationInfo.CVIID, null);
            if (checkCouponResponse.Code != APIClientCode.Success)
            {
                return response.SetResponse(checkCouponResponse);
            }
            #endregion

            #region 领取转赠券记录
            response.Data = await donationRepAsync.Receive(request.MallID, request.DonationNo, request.UserID);
            if (response.Data == null)
            {
                //转赠记录已被领取
                return response.SetResponse(APIClientCode.DonationReceived);
            }
            #endregion

            return response;

        }

        #endregion

        #region 转赠记录领取回滚
        /// <summary>
        /// 转赠记录领取回滚
        /// </summary>
        /// <param name="donationNo">转赠记录标识</param>
        /// <returns></returns>
        private async Task ReceiveDonationRollback(string donationNo)
        {
            await donationRepAsync.ReceiveRollBack(donationNo);
        }
        #endregion

        #region 领取转赠记录对应的券
        /// <summary>
        /// 领取转赠记录对应的券
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="donation">转赠记录实体</param>
        /// <param name="hangfireAppID"></param>
        /// <param name="hangfireRoute"></param>
        /// <returns></returns>
        private async Task<APIResponse> ReceiveCoupon(ReceiveDonationParam request, CouponDonationInfo donation
            , string hangfireAppID, string hangfireRoute)
        {
            APIResponse response = new APIResponse();

            #region 领取转赠券记录对应的券
            CardVoucherInfo coupon = await cviRepAsync.Donation(donation.CVIID, request.UserID);
            if (coupon == null) //券转赠领取失败
            {
                //回滚转赠券记录的领取
                await ReceiveDonationRollback(donation.ID);

                //返回结果
                return response.SetResponse(APIClientCode.Failure);
            }

            #region 记录券生命周期
            await AddLifeCycleForDonation(coupon, donation);
            #endregion

            #region 后续数据补全任务推入hangfire
            PutInHangfire(donation.ID, hangfireAppID, hangfireRoute);
            #endregion

            #endregion

            return response;
        }

        #region 转赠成功后添加券生命周期
        /// <summary>
        /// 转赠成功后添加券生命周期
        /// </summary>
        /// <param name="coupon">券实体</param>
        /// <param name="donation">转赠记录实体</param>
        /// <returns></returns>
        private async Task AddLifeCycleForDonation(CardVoucherInfo coupon, CouponDonationInfo donation)
        {
            CouponLifeCycle couponLife = new CouponLifeCycle()
            {
                CardVoucherInfoID = coupon.ID,
                CardVoucherRuleID = coupon.CardVoucherRuleID,
                ChangeChannel = CouponChangeChannelV2.ClientUser,
                ChangePeopleID = donation.BestowUserID,
                ChangePeople = donation.BestowName,
                UserID = coupon.UserID,
                ChangePlatform = CouponChangePlatformV2.Web,
                ChangeTime = DateTime.Now,
                ChangeType = CouponChangeType.Donation,
                MallID = coupon.MallID,
                OperatMallID = coupon.OperatorMallID,
                OperatMallName = coupon.OperatorMallName
            };

            await cviLifeCycleRepAsync.Add(couponLife);
        }
        #endregion

        #region 将后续数据补全任务压入Hangfire
        /// <summary>
        /// 将后续数据补全任务压入Hangfire
        /// </summary>
        /// <param name="donationID"></param>
        /// <param name="hangfireAppID"></param>
        /// <param name="hangfireRoute"></param>
        private void PutInHangfire(string donationID, string hangfireAppID, string hangfireRoute)
        {
            try
            {
                HF.Staging.Client.Factories.StagingServiceFactory.Instance.Send(new HF.Staging.StagingRequestString()
                {
                    AppID = hangfireAppID,
                    RouteUrl = hangfireRoute,
                    Data = donationID
                });
            }
            catch { }
        }
        #endregion

        #endregion

        #endregion

        #region 转赠记录校验
        /// <summary>
        /// 转赠记录校验
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="donationNo">转赠标识</param>
        /// <returns></returns>
        private async Task<APIResponse<CouponDonationInfo>> CheckDonationByReceive(long mallID, string donationNo)
        {
            APIResponse<CouponDonationInfo> response = new APIResponse<CouponDonationInfo>();

            //获取转赠记录数据
            CouponDonationInfo donation = await donationRepAsync.GetByDonationNo(mallID, donationNo);
            response.Data = donation;
            if (donation == null)
            {
                return response.SetResponse(APIClientCode.DataIsNull);
            }

            //如果转赠已领取，则直接返回提示
            if (donation.DonationState == CardVoucher.Enum.DonationState.Receive)
            {
                return response.SetResponse(APIClientCode.DonationReceived);
            }

            //转赠有效期自最近一次发起时间起算1个月，超过则视为已过期
            if (donation.CreateTime < DateTime.Now.AddMonths(-1))
            {
                return response.SetResponse(APIClientCode.DonationExpire);
            }

            return response;
        }
        #endregion

        #region 券数据校验
        /// <summary>
        /// 券数据校验
        /// </summary>
        /// <param name="userID">券所属用户</param>
        /// <param name="couponID">券ID</param>
        /// <param name="vcode">券码</param>
        /// <returns></returns>
        private async Task<APIResponse<CardVoucherInfo>> CheckCoupon(long userID, long couponID, string vcode)
        {
            APIResponse<CardVoucherInfo> response = new APIResponse<CardVoucherInfo>();

            CardVoucherInfo coupon = await cviRepAsync.GetByUserAndIdOrVCode(userID, couponID, vcode);
            response.Data = coupon;
            if (coupon == null || coupon.State != CardVoucher.Enum.State.Normal)
            {
                return response.SetResponse(APIClientCode.DataError);
            }

            #region 是否支持转赠判断
            if (!coupon.IsDonation)
            {
                return response.SetResponse(APIClientCode.DoNotSupportDonation);
            }
            #endregion

            #region 券使用状态判断
            if (coupon.UseState != CardVoucher.Enum.UseCouponState.Normal)
            {
                if (coupon.UseState == CardVoucher.Enum.UseCouponState.Used)    //券已被使用
                {
                    return response.SetResponse(APIClientCode.Used, "券已被使用，无法转赠");
                }
                else if (coupon.UseState == CardVoucher.Enum.UseCouponState.Expire)  //券已过期
                {
                    return response.SetResponse(APIClientCode.Expire, "券已过期，无法转赠");
                }
                else
                {
                    return response.SetResponse(APIClientCode.UseStateException, "券使用状态异常，无法转赠");
                }
            }
            #endregion

            return response;
        }
        #endregion

        #region 获取指定转赠信息
        /// <summary>
        /// 获取指定转赠信息
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        public async Task<APIResponse<GetDonationInfoByNoModel>> GetDonationInfoByNo(GetDonationInfoByNoParam request)
        {
            APIResponse<GetDonationInfoByNoModel> response = new APIResponse<GetDonationInfoByNoModel>();

            #region 基础参数校验
            if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.DonationNo))
            {
                return response.SetResponse(APIClientCode.ParamError);
            }
            #endregion

            #region 转赠记录校验
            var checkDonationResponse = await CheckDonationByReceive(request.MallID, request.DonationNo);
            if (checkDonationResponse.Code != APIClientCode.Success)
            {
                return response.SetResponse(checkDonationResponse);
            }
            CouponDonationInfo donation = checkDonationResponse.Data;
            #endregion

            #region 获取转赠记录对应的券信息
            var checkCouponResponse = await CheckCoupon(donation.BestowUserID, donation.CVIID, null);
            //如果券当前不可被领取转赠，则直接返回提示
            if (checkCouponResponse.Code != APIClientCode.Success)
            {
                return response.SetResponse(checkCouponResponse);
            }
            CardVoucherInfo coupon = checkCouponResponse.Data;
            #endregion

            #region 拼接结果集
            response.Data = await PackageGetInfoResponse(donation, coupon);
            #endregion

            return response;
        }

        #region 组装 获取转赠信息接口 返回值
        /// <summary>
        /// 组装 获取转赠信息接口 返回值
        /// </summary>
        /// <param name="donation">转赠记录实体</param>
        /// <param name="coupon">转赠记录对应券实体</param>
        /// <returns></returns>
        private async Task<GetDonationInfoByNoModel> PackageGetInfoResponse(CouponDonationInfo donation, CardVoucherInfo coupon)
        {
            #region 转赠信息赋值
            GetDonationInfoByNoModel getModel = ModelConverter.ConvertObject<CouponDonationInfo, GetDonationInfoByNoModel>(donation);
            #endregion

            #region 券信息赋值
            //CouponAffiliate affiliate = await cviAffiliateRepAsync.GetByCouponID(donation.CVIID);
            CouponAffiliateV2 affiliate = await cviAffiliateRepAsync.GetByCouponID(coupon.CAV2ID);

            getModel.DonationCouponInfo = ModelConverter.ConvertObject<CouponAffiliateV2, DonationCouponInfoModel>(affiliate);
            getModel.DonationCouponInfo.CouponID = coupon.ID;
            getModel.DonationCouponInfo.Name = coupon.Name;
            getModel.DonationCouponInfo.RuleNo = affiliate.CouponCenterRuleNo;
            getModel.DonationCouponInfo.EnableTime = coupon.EnableTime;
            getModel.DonationCouponInfo.OverdueTime = coupon.OverdueTime;
            getModel.DonationCouponInfo.ValidityPeriodDesc = CouponBusiness.GetUseSpanDesc_List(coupon.EnableTime, coupon.OverdueTime, coupon.State, coupon.UseState);
            getModel.DonationCouponInfo.VCode = CouponBusiness.GetVCodeByShowType(coupon.VCode, affiliate.ShowType);
            getModel.DonationCouponInfo.UseState = coupon.UseState;
            getModel.DonationCouponInfo.Verification = coupon.Verification;

            //核销规则
            VerificationRule vr = await vrRepAsync.GetByVerisionID(coupon.VerifiRuleVersionID);
            getModel.DonationCouponInfo.JoinShopList = ModelConverter.ConvertObject<List<JoinShop>, List<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.JoinShop>>(vr?.JoinShopList);
            #endregion

            #region 其它信息赋值
            //商场信息赋值
            PackageMallInfo(getModel, donation.MallID);

            //用户信息赋值
            await PackageUserInfo(getModel, donation.MallID, donation.BestowUserID);
            #endregion

            return getModel;
        }
        /// <summary>
        /// 组装商场基本信息数据
        /// </summary>
        /// <param name="getModel">获取满赠信息接口返回Model</param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        private void PackageMallInfo(GetDonationInfoByNoModel getModel, long mallID)
        {
            var mallInfoRequest = new Mall.Service.ContractModel.GetMallInfoRequest() { MallID = mallID };
            try
            {
                var mallInfoResponse = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(mallInfoRequest);
                if (mallInfoResponse.Data != null)
                {
                    getModel.MallName = mallInfoResponse.Data.MallName;
                    getModel.MallLogo = mallInfoResponse.Data.MallLogo;
                }
            }
            catch { }
        }
        /// <summary>
        /// 组装用户基本信息数据
        /// </summary>
        /// <param name="getModel">获取满赠信息接口返回Model</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        private async Task PackageUserInfo(GetDonationInfoByNoModel getModel, long mallID, long userID)
        {
            var getUserRequest = new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = mallID,
                UID = userID
            };
            try
            {
                var getUserResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(getUserRequest);
                if (getUserResponse.Data != null)
                {
                    getModel.BestowLogo = getUserResponse.Data.Avatar;
                }
            }
            catch { }
        }
        #endregion

        #endregion
    }
}

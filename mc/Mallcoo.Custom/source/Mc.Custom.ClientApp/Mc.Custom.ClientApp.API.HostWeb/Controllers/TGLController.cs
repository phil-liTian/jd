using Mc.Custom.BIAPIClient.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.TGL;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    public class TGLController : BaseApiController
    {
        private TGLService tglService => new TGLService();

        private Lazy<Service.Report.TaikooLiReportService> taikooLiReportService => new Lazy<Service.Report.TaikooLiReportService>();
        /// <summary>
        /// 获取问卷
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<string>> GetGroupSurvey(GroupSurveyRequest request)
        {
            return await tglService.GetGroupSurvey(request,UID);
        }
        /// <summary>
        /// 验证问卷活动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<string>> CheckSurvey(CheckSurveyRequest request)
        {
            request.UID = UID;
            return await tglService.CheckSurvey(request);
        }
        //发送答题奖励
        [HttpPost]
        public async Task<SendRewardResponse> SendReward(SendRewardRequest request)
        {
            return await tglService.SendReward(request);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<SalesListModel>> GetSalesList(SltSalesRequest request)
        {
            request.UserID = UID;
            return await GetResult(TGLService.GetSalesList, request);
        }

        [HttpPost]
        //[CheckUserToken]
        public async Task<ResponseModel<SaleDetailsModel>> GetSaleDetails(SltSalesRequest request)
        {
            //request.UserID = UID;
            return await GetResult(TGLService.GetSaleDetails, request);
        }

        /// <summary>
        /// 小程序定制首页配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<TGLHomeConfigModel>> GetHomeConfig(TGLHomeConfigRequest request)
        {
            return await GetResult(TGLService.GetHomeConfig, request);
        }
        /// <summary>
        /// 积分认购头图
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<TGLGoodsTopImage>> GetGoodsTopImage(TGLHomeConfigRequest request)
        {
            return await GetResult(TGLService.GetGoodsTopImage, request);
        }
        /// <summary>
        /// 小程序个人中心配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<TGLCenterConfig>> GetCenterConfig(TGLHomeConfigRequest request)
        {
            return await GetResult(TGLService.GetCenterConfig, request);
        }

        /// <summary>
        /// BI数据获取任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> TaikooliSPLBIJob(dynamic request)
        {
            Task.Run(() =>
            {
                taikooLiReportService.Value.TaikooliSPLBIJob(11125L, DateTime.Now.Date.AddDays(-1));
            });
            return new ResponseModel() { Code = 1 };
        }

        /// <summary>
        /// BI数据获取任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> TryTaikooliSPLBIJob(dynamic request)
        {
            long mallId = request.MallID ?? 11125L;
            DateTime? date = request.Date;
            if (date.HasValue == false)
            {
                date = DateTime.Now.Date.AddDays(-1);
            }
            var flag = await taikooLiReportService.Value.TaikooliSPLBIJob(mallId, date.Value);
            if (flag == true)
            {
                return new ResponseModel() { Code = 1 };
            }
            return new ResponseModel() { Message = "获取会员数据失败" };
        }

        #region 前滩 太古里 获取组件内容

        /// <summary>
        /// 前滩 太古里 获取组件内容
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<TGLComponentsConfigModel>> GetComponentsConfig(TGLComponentsConfigRequest request)
        {
            return await tglService.GetComponentsConfig(request);
        }
        #endregion


        /// <summary>
        /// 娃娃机扣除积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<DeductionPointsResponse>> DeductionPoints(DeductionPointsRequest request)
        {
            return await GetResult2(TGLService.DeductionPoints, request);
        }

        #region 前滩 太古里 新品推荐
        /// <summary>
        /// 新品推荐列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public  async Task<ResponseModel<List<Mc.OA.ClientApp.Service.ContractModel.NewProduct.NewProductApplyCListModel>>> GetNewProductList(NewProductPageRequest request)
        {
            return await TGLService.GetNewProductList(request);
        }
        /// <summary>
        /// 新品推荐详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public  async Task<ResponseModel<Mc.OA.ClientApp.Service.ContractModel.NewProduct.NewProductApplyCDetailModel>> GetNewProductDetail(NewProductApplyDetailRequest request)
        {
            return await TGLService.GetNewProductDetail(request);
        }
        #endregion

        #region 智能跑道
        /// <summary>
        /// 跑道用户绑定
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<bool>> BetaUserBind(BetaUserBindRequest request)
        {
            return await GetResult2(TGLService.BetaUserBind, request);
        }

        /// <summary>
        /// 验证用户是否绑定
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<bool>> IsBetaUserBind(IsBetaUserBindRequest request)
        {
            request.UserID = UID;
            return await GetResult2(TGLService.IsBetaUserBind, request);
        }

        /// <summary>
        /// 隐藏用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<bool>> ShowAndHideBetaUserInfo(ShowAndHideBetaUserInfoRequest request)
        {
            request.UserID = UID;
            return await GetResult2(TGLService.HideBetaUserInfo, request);
        }

        /// <summary>
        /// 更新用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<bool>> UpdateBetaUserInfo(UpdateBetaUserInfoRequest request)
        {
            request.UserID = UID;
            return await GetResult2(TGLService.UpdateBetaUserInfo, request);
        }



        /// <summary>
        /// 获取贝塔用户运动数据信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<BetaUserSportDataResponse>> GetBetaUserSportData(IsBetaUserBindRequest request)
        {
            request.UserID = UID;
            return await GetResult2(TGLService.GetBetaUserSportData, request);
        }

        /// <summary>
        /// 领取奖励
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<bool>> ReceiveRewardsByRuleNo(ReceiveRewardsByRuleNoRequest request)
        {
            request.UserID = UID;
            return await GetResult2(TGLService.ReceiveRewardsByRuleNo, request);
        }

        #endregion




        #region 积分规则
        /// <summary>
        /// 前滩 太古里 积分规则
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<TGLBonusConfigModel>> GetBonusConfig(TGLBonusConfigRequest request)
        {
            return await tglService.GetBonusConfig(request);
        }
        #endregion 积分规则

        #region 展示标签样式
        /// <summary>
        /// 前滩 太古里 标签展示
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<List<TGLTagContentModel>>> GetUserTagList(TGLTagContentRequest request)
        {
            request.UID = UID;
            return await tglService.GetUserTagList(request);
        }


        /// <summary>
        /// 前滩 太古里 标签展示
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<List<SPLBIProjectGetUserTagsByMemberIDModelV2>>> GetUserAllTag(TGLTagContentRequest request)
        {
            request.UID = UID;
            return await tglService.GetUserAllTag(request);
        }
        #endregion 展示标签样式

        #region 跑道协议
        /// <summary>
        /// 获取跑道协议
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<RunwayAgreementConfigModel>> GetRunwayAgreement(BaseMallIdRequest request)
        {
            return await TGLService.GetRunwayAgreement(request,UID);
        }

        /// <summary>
        /// 确认协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> ConfirmRunwayAgreement(ConfirmRunwayAgreementRequest request)
        {
            return await TGLService.ConfirmRunwayAgreement(request, UID);
        }
        #endregion

        #region 前滩太古里冰激凌博物馆
        /// <summary>
        /// 获取冰激凌博物馆配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<IceCreamMuseumConfigModel>> GetIceCreamMuseumConfig(BaseMallIdRequest request)
        {
            return await TGLService.GetIceCreamMuseumConfig(request);
        }

        /// <summary>
        /// 获取冰激凌博物馆购票券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public  async Task<ResponseModel<List<Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListModel>>> GetMyCouponForIceCreamMuseum(MyCouponForIceCreamMuseumRequest request)
        {
            return await TGLService.GetMyCouponForIceCreamMuseum(request,UID);
        }
        #endregion
    }
}

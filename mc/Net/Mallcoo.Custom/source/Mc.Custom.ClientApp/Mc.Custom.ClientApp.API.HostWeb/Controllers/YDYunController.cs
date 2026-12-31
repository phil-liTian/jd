using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.YDYun;
using Mc.Custom.Entity;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class YDYunController : BaseApiController
    {
        static YDYunService service = new YDYunService();

        /// <summary>
        /// 添加身体数据 （开放平台）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel> AddBodyData(BodyDataRequest request)
        {
            return await service.AddBodyData(request);
        }

        /// <summary>
        /// 添加闸机数据 （开放平台）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel> AddGateData(GateRequest request)
        {
            return await service.AddGateData(request);
        }

        /// <summary>
        /// 添加跑步仓数据 （开放平台）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel> AddRunningStoreData(RunningStoreRequest request)
        {
            return await service.AddRunningStoreData(request);
        }

        /// <summary>
        /// 用户绑定魔镜数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<BindDisplayDataResponse> BindDisplayData(BindDisplayDataRequest request)
        {
            return await service.BindDisplayData(request,UID);
        }

        /// <summary>
        /// 长风大悦城楼层签到
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<double>> UserCheckIn(UserCheckInRequest request)
        {
            request.UID = UID;
            return await service.UserCheckIn(request);
        }

        /// <summary>
        /// 长风大悦城楼层签到
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ClockInPointResponse> UserCheckInV3(UserCheckInRequest request)
        {
            request.UID = UID;
            return await service.UserCheckInV3(request);
        }

        /// <summary>
        /// 长风大悦城运动云首页滚屏
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FocusPhotosResponse> GetFocusPhotos(FocusPhotosRequest request)
        {
            return await service.GetFocusPhotos(request);
        }


        /// <summary>
        /// 长风大悦城运动云个人中心用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<UserInfoResponse> GetUserInfo(UserInfoRequest request)
        {
            request.UID = UID;
            return await service.GetUserInfo(request);
        }

        /// <summary>
        /// 获取最新limit个勋章
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<UserLimitMedalsResponse> GetUserLimitMedals(UserMedalRequest request)
        {
            request.UID = UID;
            return await service.GetUserLimitMedals(request);
        }

        /// <summary>
        /// 获取分类勋章
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<UserMedalsResponse> GetUserMedals(UserMedalRequest request)
        {
            request.UID = UID;
            return await service.GetUserMedals(request);
        }


        /// <summary>
        /// 获取用户总积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<BonusLedgerResponse> GetTotalRanking(BonusLedgerRequest request)
        {
            request.UID = UID;
            return await service.GetTotalRanking(request);
        }

        /// <summary>
         /// 获取积分明细
         /// </summary>
         /// <returns></returns>
         [HttpPost]
         [CheckUserToken]
        public async Task<BonusLedgerResponse> GetBonusLedger(BonusLedgerRequest request)
        {
            request.UID = UID;
            return await service.GetBonusLedger(request);
        }

        /// <summary>
        /// 获取周排名
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<BonusLedgerResponse> GetWeeklyReport(BonusLedgerRequest request)
        {
            request.UID = UID;
            return await service.GetWeeklyReport(request);
        }


        /// <summary>
        /// 批量获取用户昵称
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUserBatchResponse> GetWeeklyReportUserNickName(GetUserBatchRequest request)
        {
            return await service.GetWeeklyReportUserNickName(request);
        }
        /// <summary>
        /// 获取用户团购订单
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<TuanOrderListModelResponse> GetTuanOrderList(TuanOrderListRequest request)
        {
            request.UID = UID;
            return await service.GetTuanOrderList(request);
        }

        /// <summary>
        /// 查找勋章奖励
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<MedalRewardRecordResponse> GetMedalRewardRecordByID(MedalRewardRecordRequest request)
        {
            return await service.GetMedalRewardRecordByID(request);
        }

        /// <summary>
        /// 检查用户绑定魔镜数据
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<BindDisplayDataResponse> CheckDisplayData()
        {
            return await service.CheckDisplayData(UID);
        }

        /// <summary>
        /// 发邮件
        /// </summary>
        /// <returns></returns>
        public async Task<Service.ContractModel.ResponseModel> SendFaultEmail(SendEmailDataRequest request)
        {
            return await service.SendFaultEmail(request);

        }

        /// <summary>
        /// 获取设备页面信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<EquipmentResponse> GetEquipmentIntroductionById(EquipmentRequest request)
        {
            return await service.GetEquipmentIntroductionById(request);
        }

        /// <summary>
        /// 获取商品列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetGoodsModelResponse> GetGoodsList(GetGoodsListRequest request)
        {
            return await service.GetGoodsList(request);
        }

        /// <summary>
        /// 获取商品列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetDiscoverModelResponse> GetDiscoverGoodsList(GetDiscoverListRequest request)
        {
            return await service.GetDiscoverGoodsList(request);
        }
    }
}

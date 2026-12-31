using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.XYTGH;
using Mc.Custom.ClientApp.Service.ContractModel.XYTGL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    /// <summary>
    /// 兴业太古汇
    /// </summary>
    public class XYTGHController : BaseApiController
    {
        /// <summary>
        /// 获取邀请用户的信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<InvitedUserResponse> GetInvitedUser(InvitedUserRequest request)
        {
            return await XYTGHService.GetInvitedUser(request);
        }
        /// <summary>
        /// 获取用户标签以及个人中心背景图
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<List<string>>> GetUserTag(UserTagRequest request)
        {
            request.UID = UID;
            return await XYTGHService.GetUserTag(request);
        }

        #region 获取生日礼，升级礼
        [HttpPost]
        [CheckUserToken]
        public async Task<CouponGroupResponse> GetGiftCouponGroup(CouponGroupRequest request)
        {
            request.UID = UID;
            return await XYTGHService.GetGiftCouponGroup(request);
        }

        #endregion

        #region 领取生日礼，升级礼
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> GetCouponByChannel(ReceiveCouponRequest request)
        {
            request.UID = UID;
            return await XYTGHService.GetCouponByChannel(request);
        }
        #endregion

        #region 是否有待领取生日礼
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<bool>> CheckBirthdayCoupon(CouponGroupRequest request)
        {
            request.UID = UID;
            return await XYTGHService.CheckBirthdayCoupon(request);
        }
        #endregion

        #region 是否有待领取升级礼
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<bool>> CheckUpgradeCoupon(CouponGroupRequest request)
        {
            request.UID = UID;
            return await XYTGHService.CheckUpgradeCoupon(request);
        }
        #endregion

        #region 代客泊车会员权益
        [HttpPost]
        public async Task<ParkingRightsResponse> ParkingRights(ParkingRightsRequest request)
        {
            return await XYTGHService.ParkingRights(request);
        }
        #endregion

        #region 月度更新可领取数量服务

        public async Task<ResponseModel> XYTGH_QuotaCouponSyncJob()
        {
            return await DoService(XYTGHService.XYTGH_QuotaCouponSyncJob);

            //await XYTGHService.XYTGH_QuotaCouponSyncJob();
        }

        #endregion

        #region 小桔充电桩
        /// <summary>
        /// 小桔充电桩
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AddXiaoJuRight(AddXiaoJuRightRequest request)
        {
            return await XYTGHService.AddXiaoJuRight(request);
        }
        /// <summary>
        /// 查询小桔权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Park.DiscountService.ContractModel.GetStandardRightsResponse> GetXiaoJuCoupon(Park.DiscountService.ContractModel.GetStandardRightsRequest request)
        {
            return await XYTGHService.GetXiaoJuCoupon(request);
        }
        /// <summary>
        /// 核销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Park.DiscountService.ContractModel.DeductStandardRightsResponse> DeduXiaoJuCoupon(Park.DiscountService.ContractModel.DeductStandardRightsRequest request)
        {
            return await XYTGHService.DeduXiaoJuCoupon(request);
        }
        /// <summary>
        /// 回滚
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Park.DiscountService.ContractModel.RollbackStandardRightsResponse> RollbackXiaoJuCoupon(Park.DiscountService.ContractModel.RollbackStandardRightsRequest request)
        {
            return await XYTGHService.RollbackXiaoJuCoupon(request);
        }
        /// <summary>
        /// 小桔充电桩权益实时刷新状态
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel XiaoJuRightJob(Mc.Custom.ClientApp.Service.ContractModel.BaseRequest request)
        {
            return  XYTGHService.XiaoJuRightJob(request);
        }
        #endregion

    }
}

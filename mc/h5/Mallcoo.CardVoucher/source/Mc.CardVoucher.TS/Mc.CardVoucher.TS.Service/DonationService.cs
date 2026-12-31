using Mc.CardVoucher.ContractModel.DTO.Taskz.Donation;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.TS.Repository.Coupon;
using Mc.CardVoucher.TS.Service.Config;
using Mc.CardVoucher.TS.Service.Core;
using Mc.ClientUser.Service.ContractModel;
using Mc.HF.ContractModels;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service
{
    /// <summary>
    /// 券转赠service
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
        /// 券转赠记录 - 异步仓储
        /// </summary>
        private CouponDonationInfoRepositoryAsync donationRepAsync => RepositoryContainer.Resolve<CouponDonationInfoRepositoryAsync>();

        /// <summary>
        /// 券信息 - 异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync cviRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        #endregion

        #region 领取转赠接口后续流程处理任务
        /// <summary>
        /// 领取转赠接口后续流程处理任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<JobResponse<string>> ReceiveDonationFollowUp(JobRequestString request)
        {
            CouponDonationInfo donation = await donationRepAsync.GetByID(request.Data);
            if (donation == null) { return JobResponse.Bad(request.Data, "未获取到对应券转赠记录"); }

            #region 获取对应用户信息
            var userModel = await GetUserByID(donation.MallID, donation.AcceptUserID);
            if (userModel == null)
            {
                return JobResponse.Bad(request.Data, "用户信息获取失败");
            }
            #endregion

            //转赠记录中的用户信息补全
            await donationRepAsync.UserInfoCompletion(donation.ID, userModel.NickName, userModel.Mobile);

            //券上的用户信息补全
            await cviRepAsync.UserInfoCompletion(donation.CVIID, userModel.NickName, userModel.Mobile, userModel.CardNo);

            //发送转赠成功的消息通知
            DonationNotifyModel donationNotify = Mc.Util.ModelConverter.ConvertObject<CouponDonationInfo, DonationNotifyModel>(donation);
            MQClient.GetClient().Publish(donationNotify, ServiceConfig.RabbitMq_Donation_RouteKey, ServiceConfig.RabbitMq_Use_Exchange);

            return JobResponse.Ok(request.Data, "处理成功");
        }

        #region 获取对应用户信息
        /// <summary>
        /// 获取对应用户信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        private async Task<ClientUser.Service.ContractModel.UserBatchCModel> GetUserByID(long mallID, long userID)
        {
            GetUserBatchRequest userBatchRequest = new GetUserBatchRequest() { GetList = new List<GetUserBatchModel>() };
            userBatchRequest.GetList.Add(new GetUserBatchModel()
            {
                MallID = mallID,
                ParaType = 1,//1：userid
                ParaValue = userID.ToString(),
                RefID = userID.ToString()
            });

            try
            {
                var useBatch = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(userBatchRequest);
                if (useBatch.Code != 1 || useBatch.Data.UserBatchDic.Count() == 0)
                {
                    return null;//查询失败，跳出本次执行
                }

                return useBatch.Data.UserBatchDic.Values.FirstOrDefault();
            }
            catch { }

            return null;
        }
        #endregion

        #endregion
    }
}

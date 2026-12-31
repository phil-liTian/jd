using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp;
using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.SmallTicketQrCode.Model;
using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.SmallTicketQrCode.Param;
using Mc.CardVoucher.ClientApp.Repository;
using Mc.CardVoucher.ClientCode;
using Mc.CardVoucher.Entity;
using Mc.Mall.Code;
using MongoDB.Repository;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.Service.LAPP
{
    /// <summary>
    /// 小票二维码信息
    /// </summary>
    public class SmallTicketQrCodeService
    {
        #region 仓储

        private SmallTicketQrCodeRepo stQrCodeRepo = RepositoryContainer.Resolve<SmallTicketQrCodeRepo>();

        private SmallTicketQrCodeInfoRepo stQrCodeInfoRepo = RepositoryContainer.Resolve<SmallTicketQrCodeInfoRepo>();

        #endregion

        //抽奖API客户端
        private RpcHttpClient lotteryClient;
        /// <summary>
        /// 抽奖机会增加接口
        /// </summary>
        internal const string Lottery_AddUserChance = "Lottery/AddUserChance";

        #region Instance

        private static readonly Lazy<SmallTicketQrCodeService> lazy_stQrCodeService = new Lazy<SmallTicketQrCodeService>(() => { return new SmallTicketQrCodeService(); });

        public static SmallTicketQrCodeService GetInstance
        {
            get
            {
                return lazy_stQrCodeService.Value;
            }
        }

        private SmallTicketQrCodeService() { }

        #endregion

        /// <summary>
        /// 获取小票二维码信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<LappResponse<GetSTQRCodeInfoModel>> GetSTQrCodeInfo(GetSTQRCodeInfoParam request)
        {
            LappResponse<GetSTQRCodeInfoModel> response = new LappResponse<GetSTQRCodeInfoModel>() { Code = Code.Success };

            #region 数据验证
            //传入参数验证
            if (request == null || string.IsNullOrWhiteSpace(request.ID))
            {
                response.Code = Code.ParameterError;
                response.Message = Code.ParameterError.GetDesc();
                return response;
            }

            //获取小票二维码详情
            var stQrCodeInfo = await stQrCodeInfoRepo.GetInfo(request.MallID, request.ID);
            if (stQrCodeInfo == null)
            {
                //小票二维码不存在或已被使用
                response.Code = Code.DataEmpty;
                response.Message = Code.DataEmpty.GetDesc();
                return response;
            }

            //获取其对应的小票二维码规则
            var stQrCode = await stQrCodeRepo.GetInfo(request.MallID, stQrCodeInfo.SmallTicketQrCodeID, request.JumpType);
            if (stQrCode == null)
            {
                response.Code = Code.ParameterError;
                response.Message = Code.ParameterError.GetDesc();
                return response;
            }
            //小票二维码不能超过有效期
            if (stQrCode.EndTime < DateTime.Now)
            {
                response.Code = Code.Expire;
                response.Message = Code.Expire.GetDesc();
                return response;
            }
            #endregion

            response.Data = new GetSTQRCodeInfoModel()
            {
                EPCount = stQrCode.EPCount,
                ID = stQrCodeInfo.ID,
                SmallTicketQrCodeID = stQrCode.ID,
                JumpLink = stQrCode.JumpLink,
                JumpType = stQrCode.JumpType,
                Name = stQrCode.Name,
                Points = stQrCode.Points,
                ThirdPartyID = stQrCode.ThirdPartyID
            };
            return response;
        }

        /// <summary>
        /// 使用小票二维码
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid">用户ID</param>
        /// <param name="service_Lottery">抽奖API地址</param>
        /// <returns></returns>
        public async Task<LappResponse> UseByID(UseParam request, long uid, string service_Lottery)
        {
            LappResponse response = new LappResponse() { Code = Code.Success };

            #region 数据验证
            //传入参数验证
            if (request == null || string.IsNullOrWhiteSpace(request.ID) || uid <= 0)
            {
                response.Code = Code.ParameterError;
                response.Message = Code.ParameterError.GetDesc();
                return response;
            }
            //并发管控
            var stQrCodeInfo = await stQrCodeInfoRepo.GetByID_Lock(request.MallID, request.ID);
            if (stQrCodeInfo == null || string.IsNullOrEmpty(stQrCodeInfo.ID))
            {
                response.Code = Code.STQRCodeUse;
                response.Message = Code.STQRCodeUse.GetDesc();
                return response;
            }
            //获取其对应的小票二维码规则
            var stQrCode = await stQrCodeRepo.GetInfo(request.MallID, stQrCodeInfo.SmallTicketQrCodeID, request.JumpType);
            if (stQrCode == null)
            {
                response.Code = Code.ParameterError;
                response.Message = Code.ParameterError.GetDesc();
                return response;
            }
            //小票二维码不能超过有效期
            if (stQrCode.EndTime < DateTime.Now)
            {
                response.Code = Code.Expire;
                response.Message = Code.Expire.GetDesc();
                return response;
            }
            #endregion

            #region 按照类别，使用该小票二维码
            switch (request.JumpType)
            {
                case Enum.JumpType.Lottery: //领取抽奖机会
                    //增加抽奖机会
                    response = await PlusLotteryChance(request.MallID, stQrCode.ThirdPartyID, uid, stQrCode.EPCount, service_Lottery);
                    break;
                case Enum.JumpType.GetPointsPage: //领取积分 TODO
                    ////积分操作订单号
                    //var identityID = stQrCodeInfo.IdentityID;
                    //if (string.IsNullOrEmpty(identityID))
                    //{
                    //    identityID = Guid.NewGuid().ToString();
                    //}
                    //领积分
                    response = await PlusBonus(request.MallID, uid, stQrCode.EPCount);
                    break;
            }
            if (response.Code != Code.Success)
            {
                return response;
            }
            #endregion

            #region 把该小票二维码标识为已使用
            await stQrCodeInfoRepo.Use(request.MallID, stQrCodeInfo.ID, uid, stQrCode.ThirdPartyID);
            #endregion

            return response;
        }

        /// <summary>
        /// 增加抽奖机会
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="biid">抽奖ID</param>
        /// <param name="uid">用户ID</param>
        /// <param name="count">要增加的抽奖次数</param>
        /// <returns></returns>
        private async Task<LappResponse> PlusLotteryChance(long mid, string biid, long uid, int count, string service_Lottery)
        {
            LappResponse response = new LappResponse() { Code = Code.Success };

            var apl_param = new Dictionary<string, string>();
            apl_param.Add("mallID", mid.ToString());
            apl_param.Add("biid", biid);
            apl_param.Add("userID", uid.ToString());
            apl_param.Add("count", count.ToString());
            try
            {
                lotteryClient = new RpcHttpClient(service_Lottery);
                var api_result = await lotteryClient.PostAsync<APIResult>(Lottery_AddUserChance, new byte[0], urlParameters: apl_param);
                if (api_result.Code != 1)
                {
                    api_result = await lotteryClient.PostAsync<APIResult>(Lottery_AddUserChance, new byte[0], urlParameters: apl_param);
                }

                if (api_result.Code != 1)
                {
                    response.Code = Code.Failure;
                    response.Message = api_result.Message;
                }
            }
            catch (Exception ex)
            {
                response.Code = Code.Failure;
                response.Message = ex.Message;
            }
            return response;
        }

        /// <summary>
        /// 增加积分
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="uid">用户ID</param>
        /// <param name="bonus">要领取的积分数</param>
        /// <returns></returns>
        private async Task<LappResponse> PlusBonus(long mid, long uid, long bonus)
        {
            LappResponse response = new LappResponse() { Code = Code.Success };

            try
            {
                var bonusRequest = new ClientUser.Service.ContractModel.BonusPostRequest()
                {
                    UserID = uid,
                    MallID = mid,
                    Bonus = bonus,
                    BonusAction = ClientUser.Enum.BonusAction.CostScan,
                    BonusTime = DateTime.Now,
                    RefID = Guid.NewGuid().ToString(),
                    Reason = "小票二维码领取积分"
                };
                var bonusResponse = await ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(bonusRequest);
                //不属于直接扣除成功和已经扣除成功过的Code都算失败
                if (bonusResponse.Code != 1 && bonusResponse.Code != 3)
                {
                    if (bonusResponse.Code == 2003)
                    {
                        response.Code = Code.AboveLimit;
                        response.Message = "已达今日积分上限咯，明天再来吧";
                        return response;
                    }
                    response.Code = Code.Failure;
                    response.Message = bonusResponse.Message;
                }
            }
            catch (Exception ex)
            {
                response.Code = Code.Failure;
                response.Message = ex.Message;
            }
            return response;
        }
    }
}

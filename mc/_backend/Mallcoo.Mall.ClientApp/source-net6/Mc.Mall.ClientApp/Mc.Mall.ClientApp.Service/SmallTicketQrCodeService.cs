
using Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param;
using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 小票二维码
    /// </summary>
    public class SmallTicketQrCodeService
    {

        private readonly SmallTicketQrCodeRepo stQrCodeRepo;

        private readonly SmallTicketQrCodeInfoRepo stQrCodeInfoRepo;

        public SmallTicketQrCodeService(SmallTicketQrCodeRepo stQrCodeRepo, SmallTicketQrCodeInfoRepo stQrCodeInfoRepo)
        {
            this.stQrCodeRepo = stQrCodeRepo;
            this.stQrCodeInfoRepo = stQrCodeInfoRepo;
        }


        //抽奖API客户端
        private RpcHttpClient lotteryClient;
        /// <summary>
        /// 抽奖机会增加接口
        /// </summary>
        internal const string Lottery_AddUserChance = "Lottery/AddUserChance";


        #region 获取小票二维码信息
        /// <summary>
        /// 获取小票二维码信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetSTQRCodeInfoModel>> GetSTQrCodeInfo(GetSTQRCodeInfoParam request)
        {
            ResponseModel<GetSTQRCodeInfoModel> response = new ResponseModel<GetSTQRCodeInfoModel>() { Code = 1 };

            #region 数据验证
            //传入参数验证
            if (request == null || string.IsNullOrWhiteSpace(request.ID))
            {
                response.Code = 0;
                response.Message = "参数错误";
                return response;
            }

            //获取小票二维码详情
            var stQrCodeInfo = await stQrCodeInfoRepo.GetInfo(request.MallID, request.ID);
            if (stQrCodeInfo == null)
            {
                //小票二维码不存在或已被使用
                response.Code = 0;
                response.Message = "数据不存在";
                return response;
            }

            //获取其对应的小票二维码规则
            var stQrCode = await stQrCodeRepo.GetInfo(request.MallID, stQrCodeInfo.SmallTicketQrCodeID, request.JumpType);
            if (stQrCode == null)
            {
                response.Code = 0;
                response.Message = "参数错误";
                return response;
            }
            //小票二维码不能超过有效期
            if (stQrCode.EndTime < DateTime.Now)
            {
                response.Code = 0;
                response.Message = "已过期";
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
                ThirdPartyID = stQrCode.ThirdPartyID,
                ThirdPartyTypeID = stQrCode.ThirdPartyTypeID,
                ThirdPartyUrl = stQrCode.ThirdPartyUrl
            };
            return response;
        }
        #endregion

        #region 使用小票二维码
        /// <summary>
        /// 使用小票二维码
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid">用户ID</param>
        /// <param name="service_Lottery">抽奖API地址</param>
        /// <returns></returns>
        public async Task<ResponseModel<string>> UseByID(GetSTQRCodeInfoParam request, long uid, string service_Lottery)
        {
            ResponseModel<string> response = new ResponseModel<string>() { Code = 1 };

            #region 数据验证
            //传入参数验证
            if (request == null || string.IsNullOrWhiteSpace(request.ID) || uid <= 0)
            {
                response.Code = 0;
                response.Message = "参数错误";
                return response;
            }
            //并发管控
            var stQrCodeInfo = await stQrCodeInfoRepo.GetByID_Lock(request.MallID, request.ID);
            if (stQrCodeInfo == null || string.IsNullOrEmpty(stQrCodeInfo.ID))
            {
                response.Code = 0;
                response.Message = "小票二维码已经使用";
                return response;
            }
            //获取其对应的小票二维码规则
            var stQrCode = await stQrCodeRepo.GetInfo(request.MallID, stQrCodeInfo.SmallTicketQrCodeID, request.JumpType);
            if (stQrCode == null)
            {
                response.Code = 0;
                response.Message = "参数错误";
                return response;
            }
            //小票二维码不能超过有效期
            if (stQrCode.EndTime < DateTime.Now)
            {
                response.Code = 0;
                response.Message = "已过期";
                return response;
            }
            #endregion

            #region 按照类别，使用该小票二维码
            switch (request.JumpType)
            {
                case Enum.JumpType.Lottery: //领取抽奖机会
                    //增加抽奖机会
                    var response1 = await PlusLotteryChance(request.MallID, stQrCode.ThirdPartyID, stQrCode.ThirdPartyTypeID, uid, stQrCode.EPCount, stQrCode.ID, stQrCode.Name, request.ID);
                    response.Code = response1.Code;
                    response.Message = response1.Message;
                    break;
                case Enum.JumpType.GetPointsPage: //领取积分                   
                                                  //领积分
                    var response2 = await PlusBonus(request.MallID, uid, stQrCode.EPCount);
                    response.Code = response2.Code;
                    response.Message = response2.Message;
                    break;
            }
            if (response.Code != 1)
            {
                return response;
            }
            #endregion

            #region 把该小票二维码标识为已使用
            await stQrCodeInfoRepo.Use(request.MallID, stQrCodeInfo.ID, uid, stQrCode.ThirdPartyID);
            #endregion
            response.Data = stQrCode.ThirdPartyUrl;
            return response;
        }
        #endregion


        #region 增加抽奖机会
        /// <summary>
        /// 增加抽奖机会
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="biid">抽奖ID</param>
        /// <param name="uid">用户ID</param>
        /// <param name="count">要增加的抽奖次数</param>
        /// <returns></returns>
        private async Task<ResponseModel> PlusLotteryChance(long mid, string biid, int type, long uid, int count, long id, string name, string sciid)
        {
            ResponseModel response = new ResponseModel() { Code = 1 };

            //var apl_param = new Dictionary<string, string>();
            //apl_param.Add("mallID", mid.ToString());
            //apl_param.Add("biid", biid);
            //apl_param.Add("userID", uid.ToString());
            //apl_param.Add("count", count.ToString());
            try
            {
                //lotteryClient = new RpcHttpClient(service_Lottery);
                //var api_result = await lotteryClient.PostAsync<ResponseModel>(Lottery_AddUserChance, new byte[0], urlParameters: apl_param);
                //if (api_result.Code != 1)
                //{
                //    api_result = await lotteryClient.PostAsync<ResponseModel>(Lottery_AddUserChance, new byte[0], urlParameters: apl_param);
                //}

                //if (api_result.Code != 1)
                //{
                //    response.Code = 0;
                //    response.Message = api_result.Message;
                //}

                var result = await Mallcoo.Fun.Service.Client.APIClient.GetInstance.SendUserChance(new UserAddChanceParam()
                {
                    TracID = sciid,
                    MallID = mid,
                    ChannelNo = 32,
                    ChannelBusinessID = id.ToString(),
                    ChannelBusinessName = name,
                    SendUserChances = new List<SendUserChance>() {
                        new SendUserChance()
                        {
                            UserID=uid,
                            SendUserChanceItems=new List<SendUserChanceItem>(){
                                 new SendUserChanceItem(){
                                  LotteryID=long.Parse(biid),
                                  LotteryType=type,
                                  Count=count
                                 }
                            }
                        }
                      }
                });
                if (result.Code != 1)
                {
                    response.Code = 0;
                    response.Message = result.Message;
                }
            }
            catch (Exception ex)
            {
                response.Code = 0;
                response.Message = ex.Message;
            }
            return response;
        }
        #endregion


        #region 增加积分
        /// <summary>
        /// 增加积分
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="uid">用户ID</param>
        /// <param name="bonus">要领取的积分数</param>
        /// <returns></returns>
        private async Task<ResponseModel> PlusBonus(long mid, long uid, long bonus)
        {
            ResponseModel response = new ResponseModel() { Code = 1 };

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
                        response.Code = 0;
                        response.Message = "已达今日积分上限咯，明天再来吧";
                        return response;
                    }
                    response.Code = 0;
                    response.Message = bonusResponse.Message;
                }
            }
            catch (Exception ex)
            {
                response.Code = 0;
                response.Message = ex.Message;
            }
            return response;
        }
        #endregion

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.WebSite.Util;
using Mc.Custom.ClientApp.Service.ContractModel.BFC;
using Mc.Custom.ClientApp.Service.ContractModel.HL;
using System.Web.Services.Description;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class BFCController : BaseApiController
    {
        private CommonService commonService => new CommonService();

        /// <summary>
        ///  获取用户信息及卡数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<ExMallCardModel>> GetExMallCard(CommonRequest request)
        {
            request.UID = UID;
            var cardRes = await commonService.GetUserAndMallCard(request);
            if(cardRes.Code != 1)
            {
                return new ResponseModel<ExMallCardModel> {
                    Code = 0,
                    Message = cardRes.Message
                };
            }
            var exCard = new ExMallCardModel
            {
                Avatar = cardRes.Data.Avatar,
                Bonus = cardRes.Data.Bonus,
                CardNo = cardRes.Data.CardNo,
                CardTitle = cardRes.Data.CardTitle,
                CardLevel = cardRes.Data.CardLevel,
                Mobile = cardRes.Data.Mobile,
                RefID = cardRes.Data.RefID,
                UserName = cardRes.Data.UserName
            };
            var qrCodeRes = GetExQrCode(new ExQrCodeRequest {
                CardNo = exCard.CardNo
            });
            exCard.QrCode = qrCodeRes.Data;
            return new ResponseModel<ExMallCardModel> {
                Data = exCard
            };
        }

        /// <summary>
        ///  获取用户信息及卡数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<string> GetExQrCode(ExQrCodeRequest request)
        {
            // 生成加密二维码
            #region 二维码加密
            // 二维码加密规则为 qr+时间戳(30秒内的码有效)
            var qr = DateTime.Now.ToSeconds() + "_" + request.CardNo;
            // 加密
            qr = qr.DES64Encrypt("@#SnM*12");
            #endregion
            return new ResponseModel<string>
            {
                Data = qr
            };

        }
        /// <summary>
        /// 获取享道奖励
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<string>> ReceiveEnjoyRoadReward(ReceiveRewardRequest request)
        {
            request.UID = UID;
            return await BFCService.ReceiveEnjoyRoadReward(request);
        }
        /// <summary>
        /// 获取用户信息（获取用户信息用户(用户对接复游会)）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<MemberInfoForFYHResponse> GetMemberInfoForFYH(MemberInfoForFYHRequest request)
        {
            request.UID = UID;
            return await BFCService.GetMemberInfoForFYH(request);
        }
        /// <summary>
        ///领取复游会奖励
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> ReceiveFYHAward(ReceiveFYHAwardRequest request)
        {
            request.UID = UID;
            return await BFCService.ReceiveFYHAward(request);
        }

        /// <summary>
        /// BFC 升降级 规则列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetMallCardUpConditionResponse> GetMallCardUpCondition(GetMallCardUpConditionRequest request)
        {
            request.UID = UID;
            return await BFCService.GetMallCardUpCondition(request);
        }

        /// <summary>
        /// BFC 用户及商场卡级信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<UserAndMallCardListResponse> GetUserAndMallCardList(CommonRequest request)
        {
            request.UID = UID;
            return await BFCService.GetUserAndMallCardList(request);
        }
        [HttpPost]
        [CheckUserToken]
        public async Task<UserAndUpConditionResponse> GetUserAndUpCondition(CommonRequest request)
        {
            request.UID = UID;
            return await BFCService.GetUserAndUpCondition(request);
        }
        

        /// <summary>
        ///  根据用户ID 获取对应标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<BFCUserTagResponse> GetUserTagByUserID(BFCTagRightsRequest request)
        {
            request.UID = UID;
            return await BFCService.GetUserTagByUserID(request);
        }

        /// <summary>
        ///  根据用户ID 获取对应标签权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<BFCTagRightsResponse> GetTagRightsByUserID(BFCTagRightsRequest request)
        {
            request.UID = UID;
            return await BFCService.GetTagRightsByUserID(request);
        }


        #region 速宾 地锁
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<FloorLockListModelResponse> GetFloorLockList(GetMemberProfileRequest request)
        {
            request.UID = UID;
            var res = await BFCService.GetFloorLockList(request);
            return res;
        }

        /// <summary>
        /// 获取当前用户 绑定车牌:
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<List<string>>> GetMemberCarNoList(GetFloorLockListRequest request)
        {
            request.UID = UID;
            var res = await BFCService.SetFloorLockUpdownState(request);
            return res;
        }

        /// <summary>
        /// 确认降锁:
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> ConfirmFloorLockUpdownState(GetFloorLockListRequest request)
        {
            request.UID = UID;
            var res = await BFCService.ConfirmFloorLockUpdownState(request);
            return res;
        }

        /// <summary>
        /// 降锁记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<FloorLockLiftRecordResponse> GetFloorLockLiftRecord(GetFloorLockListRequest request)
        {
            request.UID = UID;
            var res = await BFCService.GetFloorLockLiftRecord(request);
            return res;
        }
        #endregion

    }
}

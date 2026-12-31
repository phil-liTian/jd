using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel;
using System;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class CommonService
    {

        /// <summary>
        /// 获取用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns> 
        public static  async Task<UserGetResponse> GetUserinfo(UserGetRequest request)
        {
            return await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(request);
        }

        /// <summary>
        /// 获取用户信息，根据手机号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns> 
        public static  async Task<UserGetResponse> GetUserInfoByMobile(UserGetRequest request)
        {
            return await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(request);
        }
        /// <summary>
        /// 获取用户信息，根据卡号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns> 
        public static  async Task<MallCardGetResponse> GetUserInfoByCardNo(CommonRequest request)
        {
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, CardNO = request.CardNo };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            return mallCardRes;
        }
        /// <summary>
        /// 获取用户手机号，根据入参
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns> 
        public static  async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetUserMobileByParam(CommonRequest request)
        {
            var res = new ContractModel.ResponseModel<string>();

            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, CardNO = request.CardNo, UserID = request.UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            if (mallCardRes.Code != 1)
            {
                res.Code = 0;
                res.Message = mallCardRes.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : mallCardRes.Message;
                return res;
            }
            if (mallCardRes.Data != null && !string.IsNullOrEmpty(mallCardRes.Data.Mobile))
            {
                res.Data = mallCardRes.Data.Mobile;
                res.Code = 1;
                return res;
            }
            res.Code = 0;
            res.Message = "未查询到该用户手机号";
            return res;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MallCardGetResponse> GetMallCard(GetMallCardRequest request)
        {
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID, ISRealBonus = request.ISRealBonus };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            return mallCardRes;
        }

        /// <summary>
        /// 用户中心 - 查询会员信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MallCardGetResponse> ClientUser_GetMallCardAsync(MallCardGetRequest request)
        {
            return await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(request);
        }


        /// <summary>
        /// 获取用户信息及卡数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetUserAndMallCardResponse> GetUserAndMallCard(CommonRequest request)
        {

            var res = new GetUserAndMallCardModel();
            var response = new GetUserAndMallCardResponse();

            var userReq = new UserGetRequest() { MallID = request.MallID, UID = request.UID };
            var userResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(userReq);

            if (userResponse.Code == 1)
            {
                var data = userResponse.Data;
                res.Avatar = data.Avatar;
                res.Birthday = data.Birthday;
                res.Mobile = data.Mobile;
                res.UserName = data.UserName;
                res.NickName = data.NickName;
                res.Gender = data.Gender_New;
                res.Email = data.Email;
                res.RegisterTime = data.CreateTime;
                res.IDNum = data.IDNum;
            }
            else
            {
                response.Code = userResponse.Code;
                response.Message = userResponse.Message;
                return response;
            }

            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID, ISRealBonus = request.ISRealBonus };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            if (mallCardRes.Code == 1)
            {
                var data = mallCardRes.Data;
                res.CardLevel = data.CardLevel;
                res.CardNo = data.CardNo;
                res.CardPhoto = data.CardPhoto;
                res.CardTitle = data.CardTitle;
                res.CardTitleUP = data.CardTitleUP;
                res.CardTypeID = data.CardTypeID;
                res.CardDegreedeBonus = data.CardDegreedeBonus;
                res.TotalBonus = data.TotalBonus;
                res.TotalConsume = data.TotalConsume;
                res.UpdateBonus = data.UpdateBonus;
                res.Bonus = data.Bonus;
                res.QrCode = data.QrCode;
                res.RefID = data.RefID;
            }
            response.Data = res;
            return response;
        }

        /// <summary>
        /// 获取用户信息及会员卡信息，先获取会员信息，无会员返回失败及311
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="cardNo"></param>
        /// <param name="isRealBonus">是否实时积分</param>
        /// <param name="isDynamicCardNoCheck">是否必须为动态卡号</param>
        /// <returns></returns>
        public static async Task<Tuple<bool, UserGetResponse, MallCardGetResponse>> GetMallCardAndUser(long mallId, string cardNo, bool isRealBonus = true, bool isDynamicCardNoCheck = false)
        {
            if (string.IsNullOrWhiteSpace(cardNo))
            {
                return new Tuple<bool, UserGetResponse, MallCardGetResponse>(false, null, new MallCardGetResponse() { Code = 403 });
            }
            var mallCardReq = new MallCardGetRequest() { MallID = mallId, CardNO = cardNo, ISRealBonus = isRealBonus };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            if (mallCardRes.Code == 1)
            {
                if (isDynamicCardNoCheck == true)
                {
                    if (cardNo == mallCardRes.Data.CardNo)
                    {
                        return new Tuple<bool, UserGetResponse, MallCardGetResponse>(false, null, new MallCardGetResponse() { Code = 403 });
                    }
                }
                var userReq = new UserGetRequest() { MallID = mallId, UID = mallCardRes.Data.UID };
                var userResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(userReq);
                var flag = userResponse.Code == 1;
                return new Tuple<bool, UserGetResponse, MallCardGetResponse>(flag, userResponse, mallCardRes);
            }
            else
            {
                return new Tuple<bool, UserGetResponse, MallCardGetResponse>(false, null, mallCardRes);
            }
        }

        /// <summary>
        /// 获取用户信息及会员卡信息，先获取会员信息，无会员返回失败及311
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="mobile"></param>
        /// <param name="cardNo"></param>
        /// <param name="isRealBonus">是否实时积分</param>
        /// <param name="isDynamicCardNoCheck">是否必须为动态卡号</param>
        /// <returns></returns>
        public static async Task<Tuple<bool, UserGetResponse, MallCardGetResponse>> GetMallCardAndUser(long mallId, string mobile, string cardNo, bool isRealBonus = true, bool isDynamicCardNoCheck = false)
        {
            if (string.IsNullOrWhiteSpace(cardNo))
            {
                return new Tuple<bool, UserGetResponse, MallCardGetResponse>(false, null, new MallCardGetResponse() { Code = 403 });
            }
            var mallCardReq = new MallCardGetRequest() { MallID = mallId, Mobile = mobile, CardNO = cardNo, ISRealBonus = isRealBonus };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            if (mallCardRes.Code == 1)
            {
                if (isDynamicCardNoCheck == true)
                {
                    if (cardNo == mallCardRes.Data.CardNo)
                    {
                        return new Tuple<bool, UserGetResponse, MallCardGetResponse>(false, null, new MallCardGetResponse() { Code = 403 });
                    }
                }
                var userReq = new UserGetRequest() { MallID = mallId, UID = mallCardRes.Data.UID };
                var userResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(userReq);
                var flag = userResponse.Code == 1;
                return new Tuple<bool, UserGetResponse, MallCardGetResponse>(flag, userResponse, mallCardRes);
            }
            else
            {
                return new Tuple<bool, UserGetResponse, MallCardGetResponse>(false, null, mallCardRes);
            }
        }


        /// <summary>
        /// 获取用户手机号-带星号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns> 
        public static async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetUserMobileHide(UserGetRequest request)
        {
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(request);
            if (user.Code == 1)
            {
                return new ContractModel.ResponseModel<string>()
                {
                    Data = user.Data.Mobile.Substring(0, 3) + "****" + user.Data.Mobile.Substring(7, 4)
                };
            }
            return new ContractModel.ResponseModel<string>() { Code = user.Code, Message = user.Message };
        }

        /// <summary>
        /// 获取商场会员卡等级信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MemberCardConfigResponse> GetMemberCardConfig(MemberCardConfigRequest request)
        {
            var memberCardConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(request);
            return memberCardConfig;
        }



    }
}


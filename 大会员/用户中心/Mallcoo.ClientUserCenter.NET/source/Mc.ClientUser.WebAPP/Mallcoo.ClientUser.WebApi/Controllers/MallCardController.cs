using Mc.ClientUser.API.Business;
using Mc.ClientUser.API.HostCore.Util;
using Mc.ClientUser.API.Repository;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;
using ApiCModel = Mc.ClientUser.API.ContractModel;

namespace Mc.ClientUser.API.HostCore.Controllers
{
    public class MallCardController : BaseApiController
    {
        private UserBusiness userBusiness = new UserBusiness();

        private static MallConfigRepo mcRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }

        #region 会员卡状态
        [HttpPost]
        public async Task<GetMallCardStatusResponse> GetMallCardStatus(GetMallCardStatusRequest request)
        {
            return await Service.Client.APIClient.GetInstance.GetMallCardStatusAsync(request);
        }
        #endregion

        #region 会员卡变化通知
        /// <summary>
        /// 会员卡变化通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> MallCardNotify(MallCardNotifyRequest request)
        {
            request.UserID = UID;
            return await Service.Client.APIClient.GetInstance.MallCardNotifyAsync(request);
        }
        #endregion

        #region 会员状态查询
        /// <summary>
        /// 会员状态查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetMallCardStatusResponseV2> GetMallCardStatusV2(GetMallCardStatusRequest request)
        {
            request.UserID = UID;
            return await Service.Client.APIClient.GetInstance.GetMallCardStatusV2Async(request);
        }
        #endregion

        #region 会员状态 及 商场配置
        /// <summary>
        /// 会员状态 及 商场配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ApiCModel.GetMallConfigAndMallCardStatusResponse> GetMallConfigAndMallCardStatus(GetMallCardStatusRequest request)
        {
            ApiCModel.GetMallConfigAndMallCardStatusResponse result = new ContractModel.GetMallConfigAndMallCardStatusResponse();
            result.Data = new ApiCModel.MallCardStatusAndMallConfigCModel();

            //会员状态查询
            request.UserID = UID;
            var resMCS = await Service.Client.APIClient.GetInstance.GetMallCardStatusV2Async(request);
            result.Data = ModelConverter.ConvertObject<MemberStateCModel, ApiCModel.MallCardStatusAndMallConfigCModel>(resMCS.Data);

            //CRM支持的平台方
            var resMC = await mcRepo.GetAsync(x => x.MallID == request.MallID);
            if (resMC != null)
            {
                result.Data.CRMSNSTypeList = resMC.CRMSNSTypeList;
            }

            return result;
        }
        #endregion

        #region 获取会员卡
        /// <summary>
        /// 获取会员卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<MallCardGetResponse> Get(MallCardGetRequest request)
        {
            MallCardGetResponse result = new MallCardGetResponse();
            result.Data = new MallCardCModel();
            //获取会员卡信息
            MallCardGetRequest reqMallCard = new MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = UID,
                IsCardDegree = true
            };
            //获取会员信息
            result = await Service.Client.APIClient.GetInstance.GetMallCardAsync(reqMallCard);

            //如果code为403（不是本商场会员），则将code改为1。
            if (result.Code == 403 && (result.Data.SyncState == SyncState.Processing || result.Data.SyncState == SyncState.Success))
            {
                result.Code = 1;
            }

            if (result.Code != 1 || result.Data == null)
            {
                return result;
            }
            //获取会员卡配置
            var mallCardSettingRes = await Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(new MallCardSettingGetRequest() { MallID = request.MallID });
            if (mallCardSettingRes.Code == 1 && mallCardSettingRes.Data != null)
            {
                var mallCardSetting = mallCardSettingRes.Data;
                //MP会员卡条形二维码展示方式如果是动态会员码
                if (mallCardSetting.CodeDisplayMode == CodeDisplayMode.DynamicMemberNo)
                {
                    //获取动态会员码
                    var dynamicMemberNoRes = await Service.Client.APIClient.GetInstance.GetDynamicMemberNoAsync(new GetDynamicMemberNoRequest() { MallID = request.MallID, UserID = UID });
                    if (dynamicMemberNoRes.Code == 1 && dynamicMemberNoRes.Data != null)
                    {
                        result.Data.BarCode = result.Data.QrCode = dynamicMemberNoRes.Data;
                    }
                    if (mallCardSetting.IsCodeRefresh)
                    {
                        result.Data.RefreshTime = mallCardSetting.CodeActiveRefreshNumber;
                    }
                }
                //MP会员卡条形二维码展示方式如果是自定义
                else if (mallCardSetting.CodeDisplayMode == CodeDisplayMode.Diy)
                {
                    //第三方返回有刷新时间直接使用，没有则获取MP会员卡配置刷新时间
                    if (result.Data.RefreshTime == 0)
                    {
                        if (mallCardSetting.IsCodeRefresh)
                        {
                            result.Data.RefreshTime = mallCardSetting.CodeActiveRefreshNumber;
                        }
                    }
                }
                else
                {
                    result.Data.RefreshTime = 0;
                }
            }

            return result;
        }

        [CheckUserToken]
        [HttpPost]
        public async Task<MallCardGetResponse> Get_Encrypt(MallCardGetRequest request)
        {
            var res = await Get(request);
            if (res != null && res.Data != null)
            {
                if (!string.IsNullOrEmpty(res.Data.Mobile))
                {
                    res.Data.Mobile = RSAUtraUtil.Encrypt_AES(res.Data.Mobile);
                }
                if (!string.IsNullOrEmpty(res.Data.UserName))
                {
                    res.Data.UserName = RSAUtraUtil.Encrypt_AES(res.Data.UserName);
                }
            }

            return res;
        }

        /// <summary>
        /// 第三方会员卡列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(IsThrowException = false)]
        public async Task<ApiCModel.MallCardThirdGetResponse> GetThirdList(MallCardThirdGetRequest request)
        {
            ApiCModel.MallCardThirdGetResponse result = new ContractModel.MallCardThirdGetResponse();

            result.Data = new ApiCModel.MallCardThirdCModel();
            return result;

            #region fix-未授权访问/越权 (IDOR/BOLA) — 跨租户批量 PII 泄露 漏洞修复

            /*if (UID > 0)
            {
                request.UserID = UID;

                //根据uid获取mobile
                var reqUser = new UserGetRequest()
                {
                    MallID = request.MallID,
                    UID = UID
                };
                var resUser = await Service.Client.APIClient.GetInstance.GetUserAsync(reqUser);
                if (resUser.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resUser.Code;
                    result.Message = resUser.Message;
                    return result;
                }
                request.Mobile = resUser.Data.Mobile;
            }

            MallCardSettingGetRequest reqMCS = new MallCardSettingGetRequest();
            reqMCS.MallID = request.MallID;

            MallCardSettingResponse response = await Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(reqMCS);
            //判断是否有会员卡配置项
            if (response.Code != CodeEnum.Success.GetValue())
            {
                result.Code = response.Code;
                result.Message = response.Message;
                return result;
            }
            request.BindSearchType = response.Data.BindSearchType;

            var resThi = await userBusiness.GetUserCardThirdListV2(request);
            if (resThi.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resThi.Code;
                result.Message = resThi.Message;
                return result;
            }
            result.Data = resThi.Data;
            return result;*/
            #endregion
        }

        [HttpPost]
        [CheckUserToken(IsThrowException = false)]
        public async Task<ApiCModel.MallCardThirdGetResponse> GetThirdList_Encrypt(MallCardThirdGetRequest request)
        {
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                request.Mobile = RSAUtraUtil.Decrypt_AES(request.Mobile);
            }
            var res = await GetThirdList(request);
            return res;
        }


        /// <summary>
        /// 第三方会员卡列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ApiCModel.MallCardThirdGetResponse> GetThirdListForUID(MallCardThirdGetRequest request)
        {
            ApiCModel.MallCardThirdGetResponse result = new ContractModel.MallCardThirdGetResponse();

            MallCardSettingGetRequest reqMCS = new MallCardSettingGetRequest();
            reqMCS.MallID = request.MallID;

            MallCardSettingResponse response = await Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(reqMCS);
            //判断是否有会员卡配置项
            if (response.Code != CodeEnum.Success.GetValue())
            {
                result.Code = response.Code;
                result.Message = response.Message;
                return result;
            }
            request.BindSearchType = response.Data.BindSearchType;

            //获取第三方会员卡列表
            request.UserID = UID;
            var resThi = await userBusiness.GetUserCardThirdList(request);
            if (resThi.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resThi.Code;
                result.Message = resThi.Message;
                return result;
            }
            result.Data = resThi.Data;

            //根据uid查询mallcard
            MallCardGetRequest reqMC = new MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UserID
            };
            var resMC = await Service.Client.APIClient.GetInstance.GetMallCardAsync(reqMC);
            if (resMC.Code == CodeEnum.Success.GetValue())
            {
                result.Data.CardNo = resMC.Data.CardNo;
                result.Data.RefID = resMC.Data.RefID;
            }
            return result;
        }
        #endregion

        #region 重新开卡
        /// <summary>
        /// 重新开卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> ReCreateMallcard(ReCreateMallcardRequest request)
        {
            request.UserID = UID;
            return await Service.Client.APIClient.GetInstance.ReCreateMallcardAsync(request);
        }
        #endregion

        #region {获取动态会员码}
        /// <summary>
        /// 获取动态会员码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetDynamicMemberNoResponse> GetDynamicMemberNo(GetDynamicMemberNoRequest request)
        {
            request.UserID = UID;
            return await Service.Client.APIClient.GetInstance.GetDynamicMemberNoAsync(request);
        }
        #endregion


        #region 获取用户消费金额总和
        /// <summary>
        /// 获取用户消费金额总和
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetConsumeAmonutSumResponse> GetConsumeAmonutSum(GetConsumeAmonutSumRequest request)
        {
            request.UserID = UID;
            return await Service.Client.APIClient.GetInstance.GetConsumeAmonutSumAsync(request);
        }
        #endregion
    }
}
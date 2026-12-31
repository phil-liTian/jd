using Mc.OpenPlatform.Service.ContractModel;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.Identity;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.User;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.User.Model;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.User.Param;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.Client
{
    /// <summary>
    /// 开放平台接口客户端
    /// </summary>
    public partial class APIClient
    {
        #region 初始化

        private static APIClient _instance = null;
        private RpcHttpClient _client;

        #endregion

        #region 获取实例

        /// <summary>
        /// 获取实例
        /// </summary>
        public static APIClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行APIClient.Init初始化方法");
                }
                return _instance;
            }
        }

        #endregion

        #region 构造函数

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        private APIClient(RpcHttpClient client)
        {
            _client = client;
        }

        #endregion

        #region 初始化方法

        /// <summary>
        /// 初始化方法
        /// </summary>
        /// <param name="client"></param>
        public static void Init(RpcHttpClient client)
        {
            _instance = new APIClient(client);
        }

        #endregion

        /// <summary>
        /// 根据UserID + TPSTID + UserType.SP_Lapp（默认）获取其对应的OpenUser【同步】
        /// 如果没有，则新增一条，并将新赠的返回
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetOpenUserByCreateResponse GetOpenUserByCreateV1(GetOpenUserByCreateParam request)
        {
            var res = _client.Post<GetOpenUserByCreateParam, GetOpenUserByCreateResponse>(APIUrl.GetOpenUserByCreateV1, request);
            return res;
        }

        /// <summary>
        /// 根据UserID + DevID + MallID对应的ProjectID + UserType.SP_Lapp（默认）获取其对应的OpenUser【同步】
        /// 如果没有，则新增一条，并将新增的OpenUser返回
        /// </summary>
        /// <param name="request"></param>
        public GetOpenUserByDevIDResponse GetOpenUserByDevIDV1(GetOpenUserByDevIDParam request)
        {
            var res = _client.Post<GetOpenUserByDevIDParam, GetOpenUserByDevIDResponse>(APIUrl.GetOpenUserByDevIDV1, request);
            return res;
        }

        /// <summary>
        /// 根据PublicKey来获取对应的应用信息【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetAppByPubKeyResponse GetAppByPubKeyV1(GetAppByPubKeyParam request)
        {
            var res = _client.Post<GetAppByPubKeyParam, GetAppByPubKeyResponse>(APIUrl.GetAppByPubKeyV1, request);
            return res;
        }

        /// <summary>
        /// 根据用户账号信息 + 第三方商户外部编号 获取其对应的猫酷商户ID【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<long> GetShopIDByThirdCodeV1(GetShopIDByThirdCodeParam request)
        {
            var res = _client.Post<GetShopIDByThirdCodeParam, ResponseModel<long>>(APIUrl.GetShopIDByThirdCode, request);
            return res;
        }

        /// <summary>
        /// 根据第三方平台ID获取商户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<ThirdPartyShopCodeModel>> GetShopIDListByThird(GetShopIDListByThirdParam request)
        {
            var res = _client.Post<GetShopIDListByThirdParam, ResponseModel<List<ThirdPartyShopCodeModel>>>(APIUrl.GetShopIDListByThird, request);
            return res;
        }

        /// <summary>
        /// 根据OpenUserID + DevID + MallID对应的ProjectID + UserType.SP_Lapp（默认）获取其对应的User
        /// </summary>
        /// <param name="request"></param>
        public GetUserByOpenUIDResponse GetUserByOpenUID(GetUserByOpenUIDParam request)
        {
            var res = _client.Post<GetUserByOpenUIDParam, GetUserByOpenUIDResponse>(APIUrl.GetUserByOpenUID, request);
            return res;
        }

        #region 小程序Oauth接口  包含接口检查，创建Ticket
        /// <summary>
        /// 检查接口权限
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public CheckAPIAuthorityResponse CheckAPIAuthority(CheckAPIAuthorityParam request)
        {
            var res = _client.Post<CheckAPIAuthorityParam, CheckAPIAuthorityResponse>(APIUrl.CheckAPIAuthority, request);
            return res;
        }
        /// <summary>
        /// 根据UserID + DevID + MallID对应的ProjectID + UserType.SP_Lapp（默认）生成临时票据
        /// 如果用户不存在，则新增一条，同时新增Ticket返回
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetAuthTempTicketResponse GetTicketByDevID(GetTicketByDevIDParam request)
        {
            var res = _client.Post<GetTicketByDevIDParam, GetAuthTempTicketResponse>(APIUrl.GetTicketByDevID, request);
            return res;
        }
        /// <summary>
        /// 根据UserID + DevID + MallID检查对应的用户是否已做过授权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public CheckUserAuthorityResponse CheckIsUserAuthored(GetTicketByDevIDParam request)
        {
            var res = _client.Post<GetTicketByDevIDParam, CheckUserAuthorityResponse>(APIUrl.CheckIsUserAuthored, request);
            return res;
        }
        #endregion


        /// <summary>
        /// 开放平台认证、鉴权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public CheckOpenAuthResponse CheckOpenAuth(CheckOpenAuthParam request)
        {
            var res = _client.Post<CheckOpenAuthParam, CheckOpenAuthResponse>(APIUrl.GetCheckOpenAuth, request);

            return res;
        }
        /// <summary>
        /// 根据商户ShopID获取第三方ThirdCode
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<ThirdPartyShopCodeModel>> GetThirdCodeByShopID(GetThirdCodeByShopIDParm request)
        {
            var res = _client.Post<GetThirdCodeByShopIDParm, ResponseModel<List<ThirdPartyShopCodeModel>>>(APIUrl.GetThirdCodeByShopID, request);
            return res;
        }

        /// <summary>
        /// 根据商户ShopID获取第三方商户信息集合
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetThirdShopListResponse GetThirdPartyShopListByShopID(GetThirdShopListByShopIDParm request)
        {
            var res = _client.Post<GetThirdShopListByShopIDParm, GetThirdShopListResponse>(APIUrl.GetThirdPartyShopListByShopID, request);
            return res;
        }

        /// <summary>
        /// 根据商场ID，商户平台ID，商户外部ID获取其对应的猫酷商户ID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<long> GetShopIDByThirdCodeAndTPSID(GetShopIDByThirdCodeAndTPSIDParam request)
        {
            var res = _client.Post<GetShopIDByThirdCodeAndTPSIDParam, ResponseModel<long>>(APIUrl.GetThirdCodeByShopID, request);
            return res;
        }

        /// <summary>
        /// 根据shopID、crmShopID、devShopID任意一个获取商户信息(shopID、crmShopID、devShopID)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetShopInfoModelResponse GetShopInfo(GetShopInfoParam request)
        {
            var res = _client.Post<GetShopInfoParam, GetShopInfoModelResponse>(APIUrl.GetShopInfo, request);
            return res;
        }

        /// <summary>
        /// 新增第三方商户关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel AddThirdPartyShopCode(AddThirdPartyShopCodeParam request)
        {
            var res =  _client.Post<AddThirdPartyShopCodeParam, ResponseModel>(APIUrl.AddThirdPartyShopCode, request);
            return res;
        }

        /// <summary>
        /// 获取第三方平台信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetThirdPartyInfoListModelResponse GetThirdPartyInfoList(GetThirdPartyInfoListParam request)
        {
            var res = _client.Post<GetThirdPartyInfoListParam, GetThirdPartyInfoListModelResponse>(APIUrl.GetThirdPartyInfoList, request);
            return res;
        }
    }
}

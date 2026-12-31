using Mc.ClientUser.Service.ContractModel;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.StandardClient
{
    public partial class APIClient
    {
        private static APIClient _instance = null;
        private RpcHttpClient _client;
        //private Func<string> tokenFunc;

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

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        private APIClient(RpcHttpClient client)
        {
            _client = client;
            //_client.RequestContentDataHandler += APIClient_RequestContentDataHandler;

        }
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static void Init(RpcHttpClient client)
        {
            _instance = new APIClient(client);
        }
        /// <summary>
        /// Get用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public UserGetResponse GetUser(UserGetRequest request)
        {
            var res = _client.Post<UserGetRequest, UserGetResponse>(APIUrl.GetUser, request);
            return res;
        }
        /// <summary>
        /// Get会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public MallCardGetResponse GetMallCard(MallCardGetRequest request)
        {
            var res = _client.Post<MallCardGetRequest, MallCardGetResponse>(APIUrl.GetMallCard, request);
            return res;
        }
        /// <summary>
        /// 更改积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public BonusPostResponse ModifyVipBonus(BonusPostRequest request)
        {
            var res = _client.Post<BonusPostRequest, BonusPostResponse>(APIUrl.ModifyVipBonus, request);
            return res;
        }
        /// <summary>
        /// 积分回滚接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public BonusRollbackResponse BonusRollback(BonusRollbackRequest request)
        {
            var res = _client.Post<BonusRollbackRequest, BonusRollbackResponse>(APIUrl.BonusRollback, request);
            return res;
        }
        /// <summary>
        /// 获取lightuid
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetLightUIDResponse GetLightUID(GetLightUIDRequest request)
        {
            return _client.Post<GetLightUIDRequest, GetLightUIDResponse>(APIUrl.GetLightUID, request);
        }
        #region GetConsumeBonusList
        /// <summary>
        /// 获取消费积分记录详情（提供给开放平台）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetConsumeBonusModelResponse GetConsumeBonusList(GetConsumeBonusModelRequest request)
        {
            var res = _client.Post<GetConsumeBonusModelRequest, GetConsumeBonusModelResponse>(APIUrl.GetConsumeBonusList, request);
            return res;
        }
        #endregion

        /// <summary>
        /// 获取用户信息For 开放接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetUserForOpenResponse GetUserForOpen(GetUserForOpenRequest request)
        {
            var res = _client.Post<GetUserForOpenRequest, GetUserForOpenResponse>(APIUrl.GetUserForOpen, request);
            return res;
        }

        /// <summary>
        /// 获取 SNS用户OpenID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetUserSNSInfoResponse GetUserSNSInfo(GetUserSNSInfoRequest request)
        {
            var res = _client.Post<GetUserSNSInfoRequest, GetUserSNSInfoResponse>(APIUrl.GetUserSNSInfo, request);
            return res;
        }

        /// <summary>
        /// 积分回滚
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ModifyVipBonusRevokeResponse ModifyVipBonusRevoke(ModifyVipBonusRevokeRequest request)
        {
            var res = _client.Post<ModifyVipBonusRevokeRequest, ModifyVipBonusRevokeResponse>(APIUrl.ModifyVipBonusRevoke, request);
            return res;
        }
    }
}

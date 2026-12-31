using Mc.MemberPro.ContractModel;
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
using Mc.MemberPro.ContractModel.Service.V1.Privilege;
using Mc.MemberPro.ContractModel.Service.V1.Order;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Service.Client
{
    /// <summary>
    /// 付费会员接口客户端 - 异步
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

        #region 冻结/解冻 指定的一个付费会员【异步】
        /// <summary>
        /// 冻结/解冻 指定的一个付费会员【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> FreezeAsync(FreezeRequest request)
        {
            return await _client.PostAsync<FreezeRequest, ResponseModel>(APIUrl.MemberPlusFreezeUrl, request);
        }
        #endregion

        #region 生效 指定的一个付费会员【异步】
        /// <summary>
        /// 生效 指定的一个付费会员【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> TakeEffectAsync(MemberPlusTakeEffectRequest request)
        {
            return await _client.PostAsync<MemberPlusTakeEffectRequest, ResponseModel>(APIUrl.MemberPlusTakeEffectUrl, request);
        }
        #endregion

        #region 获取某个用户的付费会员信息/获取指定用户是否为付费会员【异步】
        /// <summary>
        /// 获取某个用户的付费会员信息/获取指定用户是否为付费会员【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetInfoByUIDModel>> GetInfoByUIDAsync(GetInfoByUIDRequest request)
        {
            return await _client.PostAsync<GetInfoByUIDRequest, ResponseModel<GetInfoByUIDModel>>(APIUrl.MemberPlusGetInfoByUIDUrl, request);
        }
        #endregion

        #region 权益发放记录上传【异步】
        /// <summary>
        /// 权益发放记录上传【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> PrivilegeRecordUploadDataAsync(UploadDataRequest request)
        {
            return await _client.PostAsync<UploadDataRequest, ResponseModel>(APIUrl.PrivilegeRecordUploadDataUrl, request);
        }
        #endregion

        #region 身份认证
        /// <summary>
        /// 身份认证
        /// </summary>
        public Task<ResponseModel<CheckIdCardAuthenticationModel>> CheckIdCardAuthenticationAsync(CheckIdCardAuthenticationRequest request)
        {
            return _client.PostAsync<CheckIdCardAuthenticationRequest, ResponseModel<CheckIdCardAuthenticationModel>>(APIUrl.IdCardCheckAuthenticationUrl, request);
        }
        #endregion

        #region 获取指定商场的付费会员相关配置信息【异步】
        /// <summary>
        /// 获取指定商场的付费会员相关配置信息【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetConfigByMallIDModel>> GetConfigByMallIDAsync(GetConfigByMallIDRequest request)
        {
            return await _client.PostAsync<GetConfigByMallIDRequest, ResponseModel<GetConfigByMallIDModel>>(APIUrl.MemberPlusGetConfigByMallIDUrl, request);
        }
        #endregion

        #region 批量删除待支付订单请求【异步】

        /// <summary>
        /// 批量删除待支付订单请求【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> BulkCloseExpiredOrdersAsync(BCExpiredOrdersRequest request)
        {
            return await _client.PostAsync<BCExpiredOrdersRequest, ResponseModel>(APIUrl.BulkCloseExpiredOrdersUrl, request);
        }

        #endregion

        #region 兑换码，支付金额为0的订单完成【异步】

        /// <summary>
        /// 兑换码，支付金额为0的订单完成【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> ReleasedAsync(ReleasedRequest request)
        {
            return await _client.PostAsync<ReleasedRequest, ResponseModel>(APIUrl.ReleasedUrl, request);
        }

        #endregion
    }
}

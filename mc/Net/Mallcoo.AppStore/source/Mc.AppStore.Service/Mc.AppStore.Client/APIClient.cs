using Mc.AppStore.ClientApp.Service.ContractModel;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.AppStore.Client
{
    /// <summary>
    /// 接口客户端
    /// </summary>
    public partial class APIClient
    {
        #region 定义
        private static APIClient _instance = null;
        private RpcHttpClient _client;
        private Func<string> tokenFunc;

        /// <summary>
        /// 获取实例
        /// </summary>
        public static APIClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行AppStoreAPIClient.Init初始化方法");
                }
                return _instance;
            }
        }
        #endregion

        #region 初始化
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        private APIClient(RpcHttpClient client)
        {
            _client = client;
            _client.RequestContentDataHandler += APIClient_RequestContentDataHandler;
            _client.OnRequest += _client_OnRequest;
            _client.OnResponse += _client_OnResponse;
            _client.OnError += _client_OnError;

        }

        private void _client_OnError(Exception ex, System.Net.Http.HttpRequestMessage request, RpcContext rpcContext)
        {
            ;
        }

        private void _client_OnResponse(System.Net.Http.HttpResponseMessage response, RpcContext rpcContext)
        {
            ;
        }

        private void _client_OnRequest(System.Net.Http.HttpRequestMessage request, RpcContext rpcContext)
        {
            var content = request.Content;
            ;
        }

        private void APIClient_RequestContentDataHandler(ref object data)
        {
            if (tokenFunc != null)
            {
                var reqModel = (data as RequestModel);
                if (reqModel != null)
                {
                    reqModel.Header.Token = tokenFunc();
                }
            }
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
        /// 
        /// </summary>
        /// <param name="tokenFunc"></param>
        public void RegisterTokenFunc(Func<string> tokenFunc)
        {
            this.tokenFunc = tokenFunc;
        }
        #endregion


        #region 接口列表

        #region 商场订购插件相关接口【单商场】
        /// <summary>
        /// 判断商场购买的插件是否可以使用【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallPluginIsGrantedResponse> IsMallPluginGrantedAsync(MallPluginIsGrantedRequest request)
        {
            return await _client.PostAsync<MallPluginIsGrantedRequest, MallPluginIsGrantedResponse>(APIUrl.IsMallPluginGranted, request);
        }

        /// <summary>
        /// 判断商场购买的插件是否可以使用【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public MallPluginIsGrantedResponse IsMallPluginGranted(MallPluginIsGrantedRequest request)
        {
            return _client.Post<MallPluginIsGrantedRequest, MallPluginIsGrantedResponse>(APIUrl.IsMallPluginGranted, request);
        }
        #endregion

        #region 商场订购插件相关接口【多商场】
        /// <summary>
        /// 判断商场购买的插件是否可以使用【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallListPluginIsGrantedResponse> IsMallListPluginGrantedAsync(MallListPluginIsGrantedRequest request)
        {
            return await _client.PostAsync<MallListPluginIsGrantedRequest, MallListPluginIsGrantedResponse>(APIUrl.IsMallListPluginGranted, request);
        }

        /// <summary>
        /// 判断商场购买的插件是否可以使用【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public MallListPluginIsGrantedResponse IsMallListPluginGranted(MallListPluginIsGrantedRequest request)
        {
            return _client.Post<MallListPluginIsGrantedRequest, MallListPluginIsGrantedResponse>(APIUrl.IsMallListPluginGranted, request);
        }
        #endregion

        #region 我的应用
        /// <summary>
        /// 我的应用
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MyPluginListResponse> GetMyPluginListAsync(QueryMyPluginRequest request)
        {
            return await _client.PostAsync<QueryMyPluginRequest, MyPluginListResponse>(APIUrl.GetMyPluginList, request);
        }
        #endregion

        #region 我的订单
        /// <summary>
        /// 我的订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MyOrderListResponse> GetMyPluginOrderListAsync(QueryMyPluginRequest request)
        {
            return await _client.PostAsync<QueryMyPluginRequest, MyOrderListResponse>(APIUrl.GetMyPluginOrderList, request);
        }
        #endregion
        #endregion

        #region 服务市场插件
        /// <summary>
        /// 轮播图
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ScrollPictureResponse> GetScrollPictureAsync(ScrollPictureRequest request)
        {
            return await _client.PostAsync<ScrollPictureRequest, ScrollPictureResponse>(APIUrl.GetScrollPicture, request);
        }

        /// <summary>
        /// 查询插件列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PluginListResponse> GetPluginListAsync(QueryPluginRequest request)
        {
            return await _client.PostAsync<QueryPluginRequest, PluginListResponse>(APIUrl.GetPluginList, request);
        }
        /// <summary>
        /// 查询插件列表V2
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PluginListResponse> GetPluginListAsyncV2(QueryPluginRequest request)
        {
            return await _client.PostAsync<QueryPluginRequest, PluginListResponse>(APIUrl.GetPluginListV2, request);
        }


        /// <summary>
        /// 查询插件详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PluginDetailResponse> GetPluginDetailAsync(QueryPluginRequest request)
        {
            return await _client.PostAsync<QueryPluginRequest, PluginDetailResponse>(APIUrl.GetPluginDetail, request);
        }

        /// <summary>
        /// 单个服务商所有的插件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeveloperPluginsResponse> GetPluginListByDeveloperAsync(QueryDeveloperRequest request)
        {
            return await _client.PostAsync<QueryDeveloperRequest, DeveloperPluginsResponse>(APIUrl.GetPluginListByDeveloper, request);
        }
        #endregion


        /// <summary>
        /// 申请入驻
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.AppStore.ClientApp.Service.ContractModel.ResponseModel<bool>> ApplyEnterAsync(ApplyEnterRequest request)
        {
            return await _client.PostAsync<ApplyEnterRequest, Mc.AppStore.ClientApp.Service.ContractModel.ResponseModel<bool>>(APIUrl.ApplyEnter, request);
        }

        /// <summary>
        /// 获取基础信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BasicConfigResponse> GetBasicConfigAsync(BasicConfigRequest request)
        {
            return await _client.PostAsync<BasicConfigRequest, BasicConfigResponse>(APIUrl.GetBasicConfig, request);
        }

        /// <summary>
        /// 获取插件列表(可分页)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PluginListModelResponse> GetPluginV2ListAsync(PluginListModelRequest request)
        {
            return await _client.PostAsync<PluginListModelRequest, PluginListModelResponse>(APIUrl.GetPluginV2List, request);
        }

        /// <summary>
        /// 新增联系人
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.AppStore.ClientApp.Service.ContractModel.ResponseModel<bool>> AddContactInfoAsync(ContactInfoRequest request)
        {
            return await _client.PostAsync<ContactInfoRequest, Mc.AppStore.ClientApp.Service.ContractModel.ResponseModel<bool>>(APIUrl.AddContactInfo, request);
        }

        /// <summary>
        /// 插件详情列表(该插件被商场订购的列表)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallPluginListResponse> GetMallPluginListByIDAsync(MallPluginListRequest request)
        {
            return await _client.PostAsync<MallPluginListRequest, MallPluginListResponse>(APIUrl.GetMallPluginListByID, request);
        }

        /// <summary>
        /// 插件集合（商场购买过的插件集合）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallPluginPurchaseResponse> GetMallPluginListByPids(MallPluginPurchaseRequest request)
        {
            return await _client.PostAsync<MallPluginPurchaseRequest, MallPluginPurchaseResponse>(APIUrl.GetListByPids, request);
        }

        /// <summary>
        /// 获取商场插件详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallPluginDetailResponse> GetMallPluginDetail(MallPluginDetailRequest request)
        {
            return await _client.PostAsync<MallPluginDetailRequest, MallPluginDetailResponse>(APIUrl.GetMallPluginDetail, request);
        }

    }
}

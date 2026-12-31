using Mc.Mall.Service.ContractModel;
using Mc.Mall.Service.ContractModel.Export;
using Mc.Mall.Service.ContractModel.MallGroup;
using Mc.Mall.Service.ContractModel.News;
using Mc.Mall.Service.ContractModel.PQRCode;
using Mc.Mall.Service.ContractModel.Shop;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Client
{
    /// <summary>
    /// 接口客户端
    /// </summary>
    public partial class APIClient
    {
        private static APIClient _instance = null;
        private RpcHttpClient _client;
        private Func<string> tokenFunc;

        #region 初始化

        /// <summary>
        /// 获取实例
        /// </summary>
        public static APIClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行AuthAPIClient.Init初始化方法");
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
            _client.RequestContentDataHandler += APIClient_RequestContentDataHandler;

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


        #region 标准版商场、商户楼层信息处理
        /// <summary>
        /// 获取商场信息
        /// </summary>
        public GetMallInfoResponse GetMallInfo(GetMallInfoRequest request)
        {
            var res = _client.Post<GetMallInfoRequest, GetMallInfoResponse>(APIUrl.GetMallInfo, request);
            return res;
        }

        /// <summary>
        /// 更新商场信息
        /// </summary>
        public ResponseModel UpdateMallInfo(UpdateMallInfoRequest request)
        {
            var res = _client.Post<UpdateMallInfoRequest, ResponseModel>(APIUrl.UpdateMallInfo, request);
            return res;
        }
        /// <summary>
        /// 获取商场信息列表
        /// </summary>
        public GetMallListResponse GetMallList(GetMallListRequest request)
        {
            var res = _client.Post<GetMallListRequest, GetMallListResponse>(APIUrl.GetMallList, request);
            return res;
        }

        /// <summary>
        /// 获取商场信息列表（扩展方法，返回Count）
        /// </summary>
        public GetMallListExtResponse GetMallListExt(GetMallListRequest request)
        {
            var res = _client.Post<GetMallListRequest, GetMallListExtResponse>(APIUrl.GetMallListExt, request);
            return res;
        }
        /// <summary>
        /// 获取集团商场列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetGroupMallResponse> GetGroupMallList(GetGroupMallRequest request)
        {
            var res = _client.Post<GetGroupMallRequest, GetGroupMallResponse>(APIUrl.GetGroupMallList, request);
            return res;
        }

        /// <summary>
        /// 获取商户信息列表(支持分页)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetShopListResponse GetShopPageList(GetShopPageListRequest request)
        {
            var res = _client.Post<GetShopPageListRequest, GetShopListResponse>(APIUrl.GetShopPageList, request);
            return res;
        }

        /// <summary>
        /// 获取商户信息列表(支持分页)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetShopListResponse> GetShopPageListAsync(GetShopPageListRequest request)
        {
            var res = await _client.PostAsync<GetShopPageListRequest, GetShopListResponse>(APIUrl.GetShopPageList, request);
            return res;
        }

        /// <summary>
        /// 获取商户信息列表
        /// </summary>
        /// <returns>返回shopID,shopName列表；注意：由于获取列表用不到业态颜色值，因此没有返回</returns>
        public GetShopListResponse GetShopList(GetShopListRequest request)
        {
            var res = _client.Post<GetShopListRequest, GetShopListResponse>(APIUrl.GetShopList, request);
            return res;
        }

        /// <summary>
        /// 获取商户信息列表
        /// </summary>
        /// <returns>返回shopID,shopName列表；注意：由于获取列表用不到业态颜色值，因此没有返回</returns>
        public async Task<GetShopListResponse> GetShopListAsync(GetShopListRequest request)
        {
            var res = await _client.PostAsync<GetShopListRequest, GetShopListResponse>(APIUrl.GetShopList, request);
            return res;
        }

        /// <summary>
        /// 获取商户信息列表(后台分页)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetShopListWithTotalResponse GetShopListWithTotal(GetShopListWithTotalRequest request)
        {
            var res = _client.Post<GetShopListWithTotalRequest, GetShopListWithTotalResponse>(APIUrl.GetShopListWithTotal, request);
            return res;
        }

        /// <summary>
        /// 获取商户信息列表(后台分页)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetShopListWithTotalResponse> GetShopListWithTotalAsync(GetShopListWithTotalRequest request)
        {
            var res = await _client.PostAsync<GetShopListWithTotalRequest, GetShopListWithTotalResponse>(APIUrl.GetShopListWithTotal, request);
            return res;
        }

        #region 根据商户ID集合，获取其对应的商户基本信息集合
        /// <summary>
        /// 根据商户ID集合，获取其对应的商户基本信息集合【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<GetShopListByIDsResponse> GetShopListByIDs(GetShopListByIDsRequest request)
        {
            return _client.Post<GetShopListByIDsRequest, ResponseModel<GetShopListByIDsResponse>>(APIUrl.GetShopListByIDs, request);
        }

        /// <summary>
        /// 根据商户ID集合，获取其对应的商户基本信息集合【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetShopListByIDsResponse>> GetShopListByIDsAsync(GetShopListByIDsRequest request)
        {
            return await _client.PostAsync<GetShopListByIDsRequest, ResponseModel<GetShopListByIDsResponse>>(APIUrl.GetShopListByIDs, request);
        }
        #endregion


        #region 批量获取商户信息
        /// <summary>
        /// 批量获取商户信息【同步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<GetBatchShopsResponse> GetBatchShops(GetBatchShopsRequest request)
        {
            return _client.Post<GetBatchShopsRequest, ResponseModel<GetBatchShopsResponse>>(APIUrl.GetBatchShops, request);
        }

        /// <summary>
        /// 批量获取商户信息【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetBatchShopsResponse>> GetBatchShopsAsync(GetBatchShopsRequest request)
        {
            return await _client.PostAsync<GetBatchShopsRequest, ResponseModel<GetBatchShopsResponse>>(APIUrl.GetBatchShops, request);
        }
        #endregion
        /// <summary>
        /// 获取商户信息
        /// </summary>
        public GetShopInfoResponse GetShopInfo(GetShopInfoRequest request)
        {
            var res = _client.Post<GetShopInfoRequest, GetShopInfoResponse>(APIUrl.GetShopInfo, request);
            return res;
        }

        #region 单独根据ShopID获取商户信息
        /// <summary>
        /// 单独根据ShopID获取商户信息【异步】
        /// </summary>
        public async Task<GetShopInfoResponse> GetShopInfoAsync(GetShopInfoRequest request)
        {
            var res = await _client.PostAsync<GetShopInfoRequest, GetShopInfoResponse>(APIUrl.GetShopInfo, request);
            return res;
        }

        /// <summary>
        /// 单独根据ShopID获取商户信息【同步】
        /// </summary>
        public GetShopInfoByIDResponse GetShopInfoByID(GetShopInfoByIDRequest request)
        {
            var res = _client.Post<GetShopInfoByIDRequest, GetShopInfoByIDResponse>(APIUrl.GetShopInfoByID, request);
            return res;
        }
        #endregion

        /// <summary>
        /// 获取商户信息
        /// </summary>
        public async Task<GetShopInfoByIDResponse> GetShopInfoByIDAsync(GetShopInfoByIDRequest request)
        {
            var res = await _client.PostAsync<GetShopInfoByIDRequest, GetShopInfoByIDResponse>(APIUrl.GetShopInfoByID, request);
            return res;
        }

        /// <summary>
        /// 判断shopID列表是否存在，返回不存在的shopID列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<long>> ExistsShopIDs(ExistsShopIDsRequest request)
        {
            var res = _client.Post<ExistsShopIDsRequest, ResponseModel<List<long>>>(APIUrl.ExistsShopIDs, request);
            return res;
        }

        /// <summary>
        /// 更新商户信息
        /// </summary>
        public ResponseModel UpdateShopInfo(UpdateShopInfoRequest request)
        {
            var res = _client.Post<UpdateShopInfoRequest, ResponseModel>(APIUrl.UpdateShopInfo, request);
            return res;
        }

        /// <summary>
        /// 更新商户状态
        /// </summary>
        public ResponseModel UpdateShopStatus(UpdateShopStatusRequest request)
        {
            var res = _client.Post<UpdateShopStatusRequest, ResponseModel>(APIUrl.UpdateShopStatus, request);
            return res;
        }

        /// <summary>
        /// 更新商户主入口
        /// </summary>
        public ResponseModel UpdateShopDoorLoc(UpdateShopDoorLocRequest request)
        {
            var res = _client.Post<UpdateShopDoorLocRequest, ResponseModel>(APIUrl.UpdateShopDoorLoc, request);
            return res;
        }
        /// <summary>
        /// 更新商户列表
        /// </summary>
        public ResponseModel UpdateShopList(UpdateShopListRequest request)
        {
            var res = _client.Post<UpdateShopListRequest, ResponseModel>(APIUrl.UpdateShopList, request);
            return res;
        }
        /// <summary>
        /// 更新商户列表
        /// </summary>
        public async Task<ResponseModel> UpdateShopListAsync(UpdateShopListRequest request)
        {
            var res = await _client.PostAsync<UpdateShopListRequest, ResponseModel>(APIUrl.UpdateShopList, request);
            return res;
        }


        #endregion

        #region 根据商场ID获取ProjectConfigID
        /// <summary>
        /// 根据商场ID获取ProjectConfigID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<long> GetProjectConfigID(GetProjectConfigIDRequest request)
        {
            var res = _client.Post<GetProjectConfigIDRequest, ResponseModel<long>>(APIUrl.GetProjectConfigID, request);
            return res;
        }

        /// <summary>
        /// 根据商场ID获取ProjectConfigID及MallIDList
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<GetProjectConfigModel> GetProjectConfig(GetProjectConfigRequest request)
        {
            var res = _client.Post<GetProjectConfigRequest, ResponseModel<GetProjectConfigModel>>(APIUrl.GetProjectConfig, request);
            return res;
        }
        #endregion

        #region 活动
        /// <summary>
        /// 获取用于核销的活动列表
        /// </summary>
        public GetActivityList_ForConsumeResponse GetActivityList_ForConsume(GetActivityList_ForConsumeRequest request)
        {
            var res = _client.Post<GetActivityList_ForConsumeRequest, GetActivityList_ForConsumeResponse>(APIUrl.GetActivityList_ForConsume, request);
            return res;
        }

        /// <summary>
        /// 活动入场核销
        /// </summary>
        /// <returns>
        /// 该入场券已被核销！502；核销失败503；无效入场券！用户未报名本活动！504
        /// </returns>
        public ResponseModel ConsumeActivity(ConsumeActivityRequest request)
        {
            var res = _client.Post<ConsumeActivityRequest, ResponseModel>(APIUrl.ConsumeActivity, request);
            return res;
        }

        /// <summary>
        /// 活动报名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<bool> SignUp(PromotionSignRequest request)
        {
            var res = _client.Post<PromotionSignRequest, ResponseModel<bool>>(APIUrl.SignUp, request);
            return res;
        }
        #endregion

        #region 系统功能组件
        /// <summary>
        /// 从xml文件中获取系统功能列表
        /// </summary>
        /// <returns></returns>
        public ResponseModel<List<SysFuncOptionVM>> GetSysFuncOptionList(GetSysFuncOptionListRequest request)
        {
            var res = _client.Post<GetSysFuncOptionListRequest, ResponseModel<List<SysFuncOptionVM>>>(APIUrl.GetSysFuncOptionList, request);
            return res;
        }

        /// <summary>
        /// 解析系统功能组件url或js事件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetSysfunctionUrlResponse GetSysfunctionUrl(GetSysfunctionUrlRequest request)
        {
            var res = _client.Post<GetSysfunctionUrlRequest, GetSysfunctionUrlResponse>(APIUrl.GetSysfunctionUrl, request);
            return res;
        }

        /// <summary>
        /// 批量解析系统功能组件url或js事件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetSysfunctionUrlListResponse GetSysfunctionUrlList(GetSysfunctionUrlListRequest request)
        {
            var res = _client.Post<GetSysfunctionUrlListRequest, GetSysfunctionUrlListResponse>(APIUrl.GetSysfunctionUrlList, request);
            return res;
        }

        /// <summary>
        /// 保存系统功能值
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public UpdateSysfunctionResResponse UpdateSysfunctionRes(UpdateSysfunctionResRequest request)
        {
            var res = _client.Post<UpdateSysfunctionResRequest, UpdateSysfunctionResResponse>(APIUrl.UpdateSysfunctionRes, request);
            return res;
        }


        /// <summary>
        /// 获取系统功能资源
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetSysfunctionResListResponse GetSysfunctionResList(GetSysfunctionResListRequest request)
        {
            var res = _client.Post<GetSysfunctionResListRequest, GetSysfunctionResListResponse>(APIUrl.GetSysfunctionResList, request);
            return res;
        }
        #endregion

        #region 商场业态

        /// <summary>
        /// 业态列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetMallCateListResponse GetMallCategoryList(GetMallCateListRequest request)
        {
            var res = _client.Post<GetMallCateListRequest, GetMallCateListResponse>(APIUrl.GetMallCategoryList, request);

            return res;
        }

        /// <summary>
        /// 业态列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMallCateListResponse> GetMallCategoryListAsync(GetMallCateListRequest request)
        {
            var res = await _client.PostAsync<GetMallCateListRequest, GetMallCateListResponse>(APIUrl.GetMallCategoryList, request);

            return res;
        }
        /// <summary>
        /// 更新业态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel UpdateMallCategoryList(UpdateMallCategoryListRequest request)
        {
            var res = _client.Post<UpdateMallCategoryListRequest, ResponseModel>(APIUrl.UpdateMallCategoryList, request);

            return res;
        }
        /// <summary>
        /// 更新业态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> UpdateMallCategoryListAsync(UpdateMallCategoryListRequest request)
        {
            var res = await _client.PostAsync<UpdateMallCategoryListRequest, ResponseModel>(APIUrl.UpdateMallCategoryList, request);

            return res;
        }

        /// <summary>
        /// 业态列表V2
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetMallCateListV2Response GetMallCategoryListV2(GetMallCateListV2Request request)
        {
            var res = _client.Post<GetMallCateListV2Request, GetMallCateListV2Response>(APIUrl.GetMallCategoryListV2, request);

            return res;
        }

        /// <summary>
        /// 业态列表V2
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMallCateListV2Response> GetMallCategoryListV2Async(GetMallCateListV2Request request)
        {
            var res = await _client.PostAsync<GetMallCateListV2Request, GetMallCateListV2Response>(APIUrl.GetMallCategoryListV2, request);

            return res;
        }

        /// <summary>
        /// 更新业态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public UpdateMallCateResponse UpdateMallCategory(UpdateMallCateRequest request)
        {
            var res = _client.Post<UpdateMallCateRequest, UpdateMallCateResponse>(APIUrl.UpdateMallCategory, request);

            return res;
        }

        /// <summary>
        /// 更新业态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<UpdateMallCateResponse> UpdateMallCategoryAsync(UpdateMallCateRequest request)
        {
            var res = await _client.PostAsync<UpdateMallCateRequest, UpdateMallCateResponse>(APIUrl.UpdateMallCategory, request);

            return res;
        }

        /// <summary>
        /// 新增业态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public InsertMallCateResponse InsertMallCategory(InsertMallCateRequest request)
        {
            var res = _client.Post<InsertMallCateRequest, InsertMallCateResponse>(APIUrl.InsertMallCategory, request);

            return res;
        }

        /// <summary>
        /// 更新业态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<InsertMallCateResponse> InsertMallCategoryAsync(InsertMallCateRequest request)
        {
            var res = await _client.PostAsync<InsertMallCateRequest, InsertMallCateResponse>(APIUrl.InsertMallCategory, request);

            return res;
        }



        #endregion

        #region 商场配置
        /// <summary>
        /// 获取商场信息
        /// </summary>
        public GetMallConfigResponse GetMallConfig(GetMallConfigRequest request)
        {
            var res = _client.Post<GetMallConfigRequest, GetMallConfigResponse>(APIUrl.GetMallConfig, request);
            return res;
        }
        #endregion

        #region 带参二维码

        /// <summary>
        /// 带参二维码-扫码后处理
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PQRResponse PQRScanDeal(PQRRequest request)
        {
            var res = _client.Post<PQRRequest, PQRResponse>(APIUrl.PQRScanDeal, request);

            return res;
        }

        /// <summary>
        /// 带参二维码-猫管家扫码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<PQRModel>> PQRScanMGAsync(PQRScanRequest request)
        {
            var res = await _client.PostAsync<PQRScanRequest, ResponseModel<PQRModel>>(APIUrl.PQRScanMG, request);

            return res;
        }

        /// <summary>
        /// 带参二维码-编辑投放点
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> PQRUpdateLocationAsync(PQRLocationRequest request)
        {
            var res = await _client.PostAsync<PQRLocationRequest, ResponseModel>(APIUrl.PQRUpdateLocation, request);

            return res;
        }

        #endregion

        #region 商家

        /// <summary>
        /// 更新商户指定信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel UpdateShopInfoData(UpdateShopInfoDataRequest request)
        {
            var res = _client.Post<UpdateShopInfoDataRequest, ResponseModel>(APIUrl.UpdateShopInfoData, request);
            return res;
        }

        /// <summary>
        /// 获取商户数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetShopCountResponse GetShopCount(GetShopCountRequest request)
        {
            var res = _client.Post<GetShopCountRequest, GetShopCountResponse>(APIUrl.GetShopCount, request);
            return res;
        }


        /// <summary>
        /// 更新商户指定信息【商户名称、商户自定义编号、营业面积】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> UpdateShopField(ShopModelRequest request)
        {
            var res = await _client.PostAsync<ShopModelRequest, ResponseModel>(APIUrl.UpdateShopField, request);
            return res;
        }

        /// <summary>
        /// 更新商户指定信息【商户名称、商户自定义编号、营业面积等】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<UpdateShopFieldResponse> UpdateShopFieldV2(UpdateShopFieldRequest request)
        {
            var res = await _client.PostAsync<UpdateShopFieldRequest, UpdateShopFieldResponse>(APIUrl.UpdateShopFieldV2, request);
            return res;
        }

        /// <summary>
        /// 新增商户指定信息【商户名称、商户自定义编号、营业面积等】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<AddShopFieldResponse> AddShopField(AddShopFieldRequest request)
        {
            var res = await _client.PostAsync<AddShopFieldRequest, AddShopFieldResponse>(APIUrl.AddShopField, request);
            return res;
        }
        #endregion

        #region 商家Ext

        /// <summary>
        /// 获取商户中包含哪些团购信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<long>>> GetShopGrouponIDList(GetShopGrouponIDListRequest request)
        {
            var res = await _client.PostAsync<GetShopGrouponIDListRequest, ResponseModel<List<long>>>(APIUrl.GetShopGrouponIDList, request);
           
            return res;
        }

        #endregion


        #region 页面管理
        /// <summary>
        /// 获取页面管理Json，用于生成C端页面
        /// </summary>
        public ResponseModel<string> GetPageJson(GetPageJsonRequest request)
        {
            return _client.Post<GetPageJsonRequest, ResponseModel<string>>(APIUrl.GetPageJson, request);
        }

        /// <summary>
        /// 获取页面管理Json，用于生成C端页面
        /// </summary>
        public Task<ResponseModel<string>> GetPageJsonAsync(GetPageJsonRequest request)
        {
            return _client.PostAsync<GetPageJsonRequest, ResponseModel<string>>(APIUrl.GetPageJson, request);
        }

        /// <summary>
        /// 获取页面数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<HomeModel> GetPage(GetPageJsonRequest request)
        {
            return _client.Post<GetPageJsonRequest, ResponseModel<HomeModel>>(APIUrl.GetPage, request);
        }
        /// <summary>
        /// 获取页面数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<ResponseModel<HomeModel>> GetPageAsync(GetPageJsonRequest request)
        {
            return _client.PostAsync<GetPageJsonRequest, ResponseModel<HomeModel>>(APIUrl.GetPage, request);
        }

        /// <summary>
        /// 获取全局页面数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<string> GetGlobalJson(GetPageJsonRequest request)
        {
            return _client.Post<GetPageJsonRequest, ResponseModel<string>>(APIUrl.GetGlobalJson, request);
        }
        /// <summary>
        /// 获取页面数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<ResponseModel<string>> GetGlobalJsonAsync(GetPageJsonRequest request)
        {
            return _client.PostAsync<GetPageJsonRequest, ResponseModel<string>>(APIUrl.GetGlobalJson, request);
        }
        /// <summary>
        /// 获取页面主题Json，用于生成C端页面
        /// </summary>
        public ResponseModel<string> GetPageThemeJson(GetMallThemeRequest request)
        {
            return _client.Post<GetMallThemeRequest, ResponseModel<string>>(APIUrl.GetPageThemeJson, request);
        }
        /// <summary>
        /// 获取页面主题Json，用于生成C端页面
        /// </summary>
        public Task<ResponseModel<string>> GetPageThemeJsonAsync(GetMallThemeRequest request)
        {
            return _client.PostAsync<GetMallThemeRequest, ResponseModel<string>>(APIUrl.GetPageThemeJson, request);
        }

        #endregion


        ///// <summary>
        ///// 更新商户指定信息【商户名称、商户自定义编号、营业面积】
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<ResponseModel> UpdateShopField(ShopModelRequest request)
        //{
        //    var res =await _client.PostAsync<ShopModelRequest, ResponseModel>(APIUrl.UpdateShopField, request);
        //    return res;
        //}
        #region 获取待处理事项
        /// <summary>
        /// 获取待处理事项
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TodoResponse> GetTodoAsync(GetTodoRequest request)
        {
            var res = await _client.PostAsync<GetTodoRequest, TodoResponse>(APIUrl.GetTodoList, request);
            return res;
        }

        /// <summary>
        /// 获取待处理事项
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public TodoResponse GetTodo(GetTodoRequest request)
        {
            var res = _client.Post<GetTodoRequest, TodoResponse>(APIUrl.GetTodoList, request);
            return res;
        }
        #endregion

        #region 国际手机号代码
        /// <summary>
        /// 获取国际手机号代码集合
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetInterMobileCodeResponse> GetInterMobileCode(GetInterMobileCodeRequest request)
        {
            var res = await _client.PostAsync<GetInterMobileCodeRequest, GetInterMobileCodeResponse>(APIUrl.GetInterMobileCode, request);
            return res;
        }

        /// <summary>
        /// 获取国际手机号代码集合
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetInterMobileCodeResponse GetInterMobileCodeSynchronize(GetInterMobileCodeRequest request)
        {
            var res = _client.Post<GetInterMobileCodeRequest, GetInterMobileCodeResponse>(APIUrl.GetInterMobileCode, request);
            return res;
        }
        #endregion

        #region 获取基础数据
        /// <summary>
        /// 获取基础数据下拉数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BasicDataResponse> GetBasicDataAsync(GetBasicDataRequest request)
        {
            var res = await _client.PostAsync<GetBasicDataRequest, BasicDataResponse>(APIUrl.GetBasicData, request);
            return res;
        }

        /// <summary>
        /// 获取基础数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public BasicDataResponse GetBasicData(GetBasicDataRequest request)
        {
            var res = _client.Post<GetBasicDataRequest, BasicDataResponse>(APIUrl.GetBasicData, request);
            return res;
        }

        /// <summary>
        /// 根据ParentID查列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BasicDataListResponse> GetBasicDataListAsync(GetBasicDataListRequest request)
        {
            var res = await _client.PostAsync<GetBasicDataListRequest, BasicDataListResponse>(APIUrl.GetBasicDataList, request);
            return res;
        }

        /// <summary>
        /// 根据ParentID查列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public BasicDataListResponse GetBasicDataList(GetBasicDataListRequest request)
        {
            var res = _client.Post<GetBasicDataListRequest, BasicDataListResponse>(APIUrl.GetBasicDataList, request);
            return res;
        }

        #endregion

        #region 批量获取商户对应的商户配置信息
        /// <summary>
        /// 批量获取商户对应的商户配置信息【异步】
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public async Task<ResponseModel<List<GetShopConfigModel>>> GetShopConfigListAsync(GetShopConfigRequest request)
        {
            return await _client.PostAsync<GetShopConfigRequest, ResponseModel<List<GetShopConfigModel>>>(APIUrl.GetShopConfigList, request);
        }
        /// <summary>
        /// 批量获取商户对应的商户配置信息【异步】
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public ResponseModel<List<GetShopConfigModel>> GetShopConfigList(GetShopConfigRequest request)
        {
            return _client.Post<GetShopConfigRequest, ResponseModel<List<GetShopConfigModel>>>(APIUrl.GetShopConfigList, request);
        }
        #endregion

        #region 招商银行授权
        /// <summary>
        /// 获取招商银行授权信息
        /// </summary>
        public ResponseModel<CmbchinaAuthInfoModel> GetCmbchinaAuthInfo(CommonRequest request)
        {
            return _client.Post<CommonRequest, ResponseModel<CmbchinaAuthInfoModel>>(APIUrl.GetCmbchinaAuthInfo, request);
        }

        /// <summary>
        /// 获取招商银行授权信息
        /// </summary>
        public Task<ResponseModel<CmbchinaAuthInfoModel>> GetCmbchinaAuthInfoAsync(CommonRequest request)
        {
            return _client.PostAsync<CommonRequest, ResponseModel<CmbchinaAuthInfoModel>>(APIUrl.GetCmbchinaAuthInfo, request);
        }
        #endregion

        #region 获取公告信息
        /// <summary>
        /// 获取公告信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<NewsResponse> GetNewsListAsync(GetNewsRequest request)
        {
            var res = await _client.PostAsync<GetNewsRequest, NewsResponse>(APIUrl.GetNewsList, request);
            return res;
        }

        /// <summary>
        /// 获取公告信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public NewsResponse GetNewsList(GetNewsRequest request)
        {
            var res = _client.Post<GetNewsRequest, NewsResponse>(APIUrl.GetNewsList, request);
            return res;
        }
        #endregion

        #region 进件信息
        /// <summary>
        /// 获取进件信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ShopQualifyResponse> GetShopQualifyInfo(GetShopQualifyRequest request)
        {
            return await _client.PostAsync<GetShopQualifyRequest, ShopQualifyResponse>(APIUrl.GetShopQualifyInfo, request);
        }

        /// <summary>
        /// 同步进件信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> SynchronizationShopQualify(ShopQualifyRequest request)
        {
            return await _client.PostAsync<ShopQualifyRequest, ResponseModel>(APIUrl.SynchronizationShopQualify, request);
        }

        #endregion

        #region 省市县信息
        /// <summary>
        /// 通过子集ID查询所属父类的数据
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public async Task<RegionInfoModel> GetRegionListBySubsetID(RegionRequest request)
        {
            return await _client.PostAsync<RegionRequest, RegionInfoModel>(APIUrl.GetRegionListBySubsetID, request);
        }
        /// <summary>
        /// 通过父类ID查询子集数据
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public async Task<RegionInfoModel> GetRegionListByParentID(GetRegionSubSetRequest request)
        {
            return await _client.PostAsync<GetRegionSubSetRequest, RegionInfoModel>(APIUrl.GetRegionListByParentID, request);
        }
        /// <summary>
        /// 省市区查询
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public async Task<SearchRegionResponse> Search(SearchRegionRequest request)
        {
            return await _client.PostAsync<SearchRegionRequest, SearchRegionResponse>(APIUrl.Search, request);
        }

        /// <summary>
        /// 通过子集名称查询所属父类的数据
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public async Task<RegionInfoModel> GetRegionListByName(GetRegionListRequest request)
        {
            return await _client.PostAsync<GetRegionListRequest, RegionInfoModel>(APIUrl.GetRegionListByName, request);
        }
        #endregion

        #region 获取带参二维码列表
        /// <summary>
        /// 获取带参二维码列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PQRSceneResponse> GetPQRSceneListAsync(PQRSceneRequest request)
        {
            var res = await _client.PostAsync<PQRSceneRequest, PQRSceneResponse>(APIUrl.GetPQRSceneList, request);
            return res;
        }

        /// <summary>
        /// 获取带参二维码列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PQRSceneResponse GetPQRSceneList(PQRSceneRequest request)
        {
            var res = _client.Post<PQRSceneRequest, PQRSceneResponse>(APIUrl.GetPQRSceneList, request);
            return res;
        }
        #endregion

        #region 获取所有集团商场及集团下的商场列表
        /// <summary>
        /// 获取所有集团商场及集团下的商场列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<AllGroupMallModel> GetAllGroupMallListAsync(AllGroupMallRequest request)
        {
            var res = await _client.PostAsync<AllGroupMallRequest, AllGroupMallModel>(APIUrl.GetAllGroupMallList, request);
            return res;
        }
        /// <summary>
        /// <summary>
        /// 获取所有集团商场及集团下的商场列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public AllGroupMallModel GetAllGroupMallList(AllGroupMallRequest request)
        {
            var res = _client.Post<AllGroupMallRequest, AllGroupMallModel>(APIUrl.GetAllGroupMallList, request);
            return res;
        }

        #region 小票二维码
        /// <summary>
        /// 微信回调接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<WXCallbackToSendCouponModel>> WXCallback(WXCallbackToSendCouponParam request)
        {
            return await _client.PostAsync<WXCallbackToSendCouponParam, ResponseModel<WXCallbackToSendCouponModel>>(APIUrl.WXCallback, request);
        }

        #endregion

        /// 获取小票二维码信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetSTQRCodeInfoModel>> GetSTQrCodeInfo(GetSTQRCodeInfoParam request)
        {
            return await _client.PostAsync<GetSTQRCodeInfoParam, ResponseModel<GetSTQRCodeInfoModel>>(APIUrl.GetSTQrCodeInfo, request);
        }

        /// <summary>
        /// 通过发券ID查询券模板信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetPQRTCodeCouponInfoBySTQCIDModel>> GetCardVoucherRuleBySCIID(GetPQRTCodeCouponInfoBySTQCID request)
        {
            return await _client.PostAsync<GetPQRTCodeCouponInfoBySTQCID, ResponseModel<GetPQRTCodeCouponInfoBySTQCIDModel>>(APIUrl.GetCardVoucherRuleBySCIID, request);
        }

        /// <summary>
        /// 小票二维码发券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<SendCouponBySCIIDModel>> SendCouponBySCIID(SendCouponBySCIIDParam request)
        {
            return await _client.PostAsync<SendCouponBySCIIDParam, ResponseModel<SendCouponBySCIIDModel>>(APIUrl.SendCouponBySCIID, request);
        }
        #endregion

        /// <summary>
        /// 获取所有商场列表(下拉列表)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetAllMallListResponse> GetAllMallListAsync(GetAllMallListRequest request)
        {
            var url = APIUrl.GetAllMallList;
            if (request.GetMallType > 0)
                url = url + "?getMallType=" + request.GetMallType.ToString();
            var res = await _client.PostAsync<GetAllMallListRequest, GetAllMallListResponse>(url, request);
            return res;
        }


        #region 商场ID列表获取商场基础信息
        /// <summary>
        /// 商场ID列表获取商场基础信息
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel<List<MallSimpleModel>>> GetMallSimpleListByIds(List<long> IdList)
        {
            return await _client.PostAsync<List<long>, ResponseModel<List<MallSimpleModel>>>(APIUrl.GetMallSimpleListByIds, IdList);
        }
        #endregion

        #region 集团ID列表获取集团基础信息
        /// <summary>
        /// 集团ID列表获取集团基础信息
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel<List<MallGroupSimpleModel>>> GetMallGroupSimpleListByIds(List<long> IdList)
        {
            return await _client.PostAsync<List<long>, ResponseModel<List<MallGroupSimpleModel>>>(APIUrl.GetMallGroupSimpleListByIds, IdList);
        }
        #endregion

        #region 导出Excel
        /// <summary>
        /// 插入Excel
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<AddExportExcelResponse> AddExcel(AddExportExcelRequest request)
        {
            var res = await _client.PostAsync<AddExportExcelRequest, AddExportExcelResponse>(APIUrl.ExportInsert, request);
            return res;
        }

        /// <summary>
        /// 获取Excel
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetExportExcelResponse> GetExcel(GetExportExcelRequest request)
        {
            var res = await _client.PostAsync<GetExportExcelRequest, GetExportExcelResponse>(APIUrl.ExportGet, request);
            return res;
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<UpdateExportExcelResponse> UpdateExcel(UpdateExportExcelRequest request)
        {
            var res = await _client.PostAsync<UpdateExportExcelRequest, UpdateExportExcelResponse>(APIUrl.ExportUpdate, request);
            return res;
        }

        /// <summary>
        /// 插入Excel(开放平台)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<AddExportExcelResponse> AddExcelForOpen(AddExportExcelRequest2 request)
        {
            var res = await _client.PostAsync<AddExportExcelRequest2, AddExportExcelResponse>(APIUrl.ExportInsertForOpen, request);
            return res;
        }

        /// <summary>
        /// 获取Excel(开放平台)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetExportExcelResponse> GetExcelForOpen(GetExportExcelRequest2 request)
        {
            var res = await _client.PostAsync<GetExportExcelRequest2, GetExportExcelResponse>(APIUrl.ExportGetForOpen, request);
            return res;
        }
        #endregion

        /// <summary>
        /// 获取所有商场列表(下拉列表)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMallApplicationResponse> CreateMallApplication(MallApplicationModel request)
        {
            var res = await _client.PostAsync<MallApplicationModel, GetMallApplicationResponse>(APIUrl.CreateMallApplication, request);
            return res;
        }

        /// <summary>
        /// 获取所有商场列表(下拉列表)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMallInfoListResponse> GetMallInfoList(GetMallInfoListRequest request)
        {
            var res = await _client.PostAsync<GetMallInfoListRequest, GetMallInfoListResponse>(APIUrl.GetMallInfoList, request);
            return res;
        }

        /// <summary>
        /// 获取所有集团 返回简略信息
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel<List<MallGroupBriefModel>>> GetAllMallGroup()
        {
            return await _client.PostAsync<RequestModel, ResponseModel<List<MallGroupBriefModel>>>(APIUrl.GetAllMallGroup, new RequestModel());
        }

        /// <summary>
        /// 根据集团ID获取集团下所有商场 返回简略信息
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel<List<MallBriefModel>>> GetAllMallByGroupID(GetAllMallByGroupIDRequest request)
        {
            return await _client.PostAsync<GetAllMallByGroupIDRequest, ResponseModel<List<MallBriefModel>>>(APIUrl.GetAllMallByGroupID, request);
        }

         /// <summary>
        /// 带参二维码-扫码后处理
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PQRLinkResponse> PQRLinkDeal(PQRLinkRequest request)
        {
            var res = await _client.PostAsync<PQRLinkRequest, PQRLinkResponse>(APIUrl.PQRLinkDeal, request);
            return res;
        }


    }
}

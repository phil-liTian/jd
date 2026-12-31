using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Entity.CM;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.Client
{
    /// <summary>
    /// 接口客户端
    /// </summary>
    public partial class APIClient
    {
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
                    throw new Exception("请先执行ContentAPIClient.Init初始化方法");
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

        #region 分类
        /// <summary>
        /// 获取分类列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CategoryListResponse> GetCategoryList(CategoryListRequest request)
        {
            var res = await _client.PostAsync<CategoryListRequest, CategoryListResponse>("/category/GetList", request);

            return res;
        }

        public async Task<CategoryDetailResponse> GetRootCategory(CategoryDetailRequest request)
        {
            return await _client.PostAsync<CategoryDetailRequest, CategoryDetailResponse>("/category/GetRootCategory", request);
        }

        public async Task<ArticleDetailResponse> GetArticleDetail(ArticleDetailRequest request)
        {
            return await _client.PostAsync<ArticleDetailRequest, ArticleDetailResponse>("/article/GetDetail", request);
        }
        #endregion

        #region 问卷
        /// <summary>
        /// 查询问卷地址
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Content.ClientApp.Service.ContractModel.ResponseModel<string>> GetSurveyUrl(SurveyUrlRequest request)
        {
            var res = await _client.PostAsync<SurveyUrlRequest, Mc.Content.ClientApp.Service.ContractModel.ResponseModel<string>>("/Survey/GoToSurvey", request);

            return res;
        }

        /// <summary>
        /// 用户是否已答题
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Content.ClientApp.Service.ContractModel.ResponseModel<bool>> GetAward(GetAwardRequest request)
        {
            var res = await _client.PostAsync<GetAwardRequest, Mc.Content.ClientApp.Service.ContractModel.ResponseModel<bool>>("/Survey/GetAward", request);

            return res;
        }
        #endregion

        #region 销售数据
        public async Task<Mc.Content.ClientApp.Service.ContractModel.ResponseModel<List<SalesCashTypeModel>>> GetSalesCashType(GetSalesCashTypeRequest request)
        {
            var res = await _client.PostAsync<GetSalesCashTypeRequest, Mc.Content.ClientApp.Service.ContractModel.ResponseModel<List<SalesCashTypeModel>>>("/Sales/GetSalesCashType", request);
            return res;
        }

        public async Task<Mc.Content.ClientApp.Service.ContractModel.ResponseModel> AddSalesData(AddSalesDataRequest request)
        {
            var res = await _client.PostAsync<AddSalesDataRequest, Mc.Content.ClientApp.Service.ContractModel.ResponseModel>("/Sales/AddSalesData", request);
            return res;
        }

        public async Task<Mc.Content.ClientApp.Service.ContractModel.ResponseModel<List<GetSalesDataModel>>> GetSalesData(GetSalesDataRequest request)
        {
            var res = await _client.PostAsync<GetSalesDataRequest, Mc.Content.ClientApp.Service.ContractModel.ResponseModel<List<GetSalesDataModel>>>("/Sales/GetSalesData", request);
            return res;
        }

        public async Task<Mc.Content.ClientApp.Service.ContractModel.ResponseModel<Dictionary<string, List<int>>>> GetReportedStatus(GetReportedStatusRequest request)
        {
            var res = await _client.PostAsync<GetReportedStatusRequest, Mc.Content.ClientApp.Service.ContractModel.ResponseModel<Dictionary<string, List<int>>>>("/Sales/GetReportedStatus", request);
            return res;
        }

        #region V2

        public async Task<Mc.Content.ClientApp.Service.ContractModel.ResponseModel<List<SalesCashTypeModel>>> GetSalesCashTypeV2(GetSalesCashTypeRequest request)
        {
            var res = await _client.PostAsync<GetSalesCashTypeRequest, Mc.Content.ClientApp.Service.ContractModel.ResponseModel<List<SalesCashTypeModel>>>("/SalesV2/GetSalesCashType", request);
            return res;
        }

        public async Task<Mc.Content.ClientApp.Service.ContractModel.ResponseModel> AddSalesDataV2(AddSalesDataRequest request)
        {
            var res = await _client.PostAsync<AddSalesDataRequest, Mc.Content.ClientApp.Service.ContractModel.ResponseModel>("/SalesV2/AddSalesData", request);
            return res;
        }

        public async Task<Mc.Content.ClientApp.Service.ContractModel.ResponseModel<List<GetSalesDataModel>>> GetSalesDataV2(GetSalesDataRequest request)
        {
            var res = await _client.PostAsync<GetSalesDataRequest, Mc.Content.ClientApp.Service.ContractModel.ResponseModel<List<GetSalesDataModel>>>("/SalesV2/GetSalesData", request);
            return res;
        }

        public async Task<Mc.Content.ClientApp.Service.ContractModel.ResponseModel<Dictionary<string, List<int>>>> GetReportedStatusV2(GetReportedStatusRequest request)
        {
            var res = await _client.PostAsync<GetReportedStatusRequest, Mc.Content.ClientApp.Service.ContractModel.ResponseModel<Dictionary<string, List<int>>>>("/SalesV2/GetReportedStatus", request);
            return res;
        }

        /// <summary>
        /// 所有商户
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<Mc.Content.ClientApp.Service.ContractModel.ResponseModel<List<ShopInfo>>> GetShopListByMallId(MallIDReq request)
        {
            var res = await _client.PostAsync<MallIDReq, Mc.Content.ClientApp.Service.ContractModel.ResponseModel<List<ShopInfo>>>("/SalesV2/GetShopListByMallId", request);
            return res;
        }
        /// <summary>
        /// 获取配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<Mc.Content.ClientApp.Service.ContractModel.ResponseModel<MallSalesConfig>> GetMallConfig(MallIDReq request)
        {
            var res = await _client.PostAsync<MallIDReq, Mc.Content.ClientApp.Service.ContractModel.ResponseModel<MallSalesConfig>>("/SalesV2/GetMallConfig", request);
            return res;
        }

        /// <summary>
        /// 天统计
        /// </summary>
        /// <param name="t"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>

        public async Task<Mc.Content.ClientApp.Service.ContractModel.ResponseModel<List<GetDaySalesDataRes>>> GetDaySales(GetDaySalesData request)
        {
            var res = await _client.PostAsync<GetDaySalesData, Mc.Content.ClientApp.Service.ContractModel.ResponseModel<List<GetDaySalesDataRes>>>("/SalesV2/GetDaySales", request);
            return res;
        }

        /// <summary>
        /// 详细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
    
        public async Task<Mc.Content.ClientApp.Service.ContractModel.ResponseModel<SalesDetails>> GetSalesDataDetails(GetSalesDetails request)
        {
            var res = await _client.PostAsync<GetSalesDetails, Mc.Content.ClientApp.Service.ContractModel.ResponseModel<SalesDetails>>("/SalesV2/GetSalesDataDetails", request);
            return res;
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
       
        public async Task<Mc.Content.ClientApp.Service.ContractModel.ResponseModel> DeleteByDayAsync(GetSalesDataWhere request)
        {
            var res = await _client.PostAsync<GetSalesDataWhere, Mc.Content.ClientApp.Service.ContractModel.ResponseModel>("/SalesV2/DeleteByDayAsync", request);
            return res;
        }
        /// <summary>
        /// 审核
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Content.ClientApp.Service.ContractModel.ResponseModel> SalesReviewed(SalesReviewedReq request)
        {
            var res = await _client.PostAsync<SalesReviewedReq, Mc.Content.ClientApp.Service.ContractModel.ResponseModel>("/SalesV2/SalesReviewed", request);
            return res;
        }


        /// <summary>
        /// 商户月 日 周数据统计
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public async Task<Mc.Content.ClientApp.Service.ContractModel.ResponseModel<SalesDataMonth>> GetSalesDataMonth(GetSalesDataWhere request)
        {
            var res = await _client.PostAsync<GetSalesDataWhere, Mc.Content.ClientApp.Service.ContractModel.ResponseModel<SalesDataMonth>>("/SalesV2/GetSalesDataMonth", request);
            return res;
        }
        /// <summary>
        /// 获取未上报商户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Content.ClientApp.Service.ContractModel.ResponseModel<List<UnFinishedShop>>> GetUnFinishedShopList(GetDaySalesData request)
        {
            var res = await _client.PostAsync<GetDaySalesData, Mc.Content.ClientApp.Service.ContractModel.ResponseModel<List<UnFinishedShop>>>("/SalesV2/GetUnFinishedShopList", request);
            return res;
        }

        /// <summary>
        /// 获取未上报商户(商户组别分组展示)  
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Content.ClientApp.Service.ContractModel.ResponseModel<List<UnFinishedShopGroup>>> GetUnFinishedShopGroupList(GetDaySalesData request)
        {
            var res = await _client.PostAsync<GetDaySalesData, Mc.Content.ClientApp.Service.ContractModel.ResponseModel<List<UnFinishedShopGroup>>>("/SalesV2/GetUnFinishedShopGroupList", request);
            return res;
        }

        /// <summary>
        /// 通过商户组别ID获取未上报商户 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Content.ClientApp.Service.ContractModel.ResponseModel<List<string>>> GetUnFinishedShopListByShopGroupID(UnFinishedShopByShopGroup request)
        {
            var res = await _client.PostAsync<UnFinishedShopByShopGroup, Mc.Content.ClientApp.Service.ContractModel.ResponseModel<List<string>>>("/SalesV2/GetUnFinishedShopListByShopGroupID", request);
            return res;
        }

        /// <summary>
        /// 获取商户组别
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Content.ClientApp.Service.ContractModel.ResponseModel<List<SalesShopGroupResponse>>> GetShopGroupList(MallIDReq request)
        {
            var res = await _client.PostAsync<MallIDReq, Mc.Content.ClientApp.Service.ContractModel.ResponseModel<List<SalesShopGroupResponse>>>("/SalesV2/GetShopGroupList", request);
            return res;
        }
        

        /// <summary>
        /// 搜索商户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Content.ClientApp.Service.ContractModel.ResponseModel<SearchDataPageRes>> SearchData(GetSearchData request)
        {
            var res = await _client.PostAsync<GetSearchData, Mc.Content.ClientApp.Service.ContractModel.ResponseModel<SearchDataPageRes>>("/SalesV2/SearchData", request);
            return res;
        }


        public async Task<Mc.Content.ClientApp.Service.ContractModel.ResponseModel<ShopInfo>> GetShopById(GetSalesDataWhere request)
        {
            var res = await _client.PostAsync<GetSalesDataWhere, Mc.Content.ClientApp.Service.ContractModel.ResponseModel<ShopInfo>>("/SalesV2/GetShopById", request);
            return res;
        }


        #endregion

        #endregion

        #region 客户经理

        #region 客户 CMCustomer

        /// <summary>
        /// 获取客户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CMCustomerDetialResponse> GetCMCustomerByMobile(CMCustomerDetialRequest request)
        {
            var res = await _client.PostAsync<CMCustomerDetialRequest, CMCustomerDetialResponse>("/CMMPManager/GetCMCustomerByMobile", request);

            return res;
        }

        /// <summary>
        /// 获取客户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CMCustomerResponse> GetCMCustomerList(CMCustomerRequest request)
        {
            var res = await _client.PostAsync<CMCustomerRequest, CMCustomerResponse>("/CMMPManager/GetCMCustomerList", request);

            return res;
        }

        /// <summary>
        /// 获取客户详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CMCustomerDetialResponse> GetCMCustomerDetial(CMCustomerDetialRequest request)
        {
            var res = await _client.PostAsync<CMCustomerDetialRequest, CMCustomerDetialResponse>("/CMMPManager/GetCMCustomerDetial", request);

            return res;
        }

        #endregion

        #region 服务记录  CMService

        /// <summary>
        /// 获取服务记录详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CMServiceDetialResponse> GetCMServiceDetial(CMServiceDetialRequest request)
        {
            var res = await _client.PostAsync<CMServiceDetialRequest, CMServiceDetialResponse>("/CMMPManager/GetCMServiceDetial", request);

            return res;
        }


        /// <summary>
        /// 获取服务记录列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CMServiceResponse> GetCMServiceList(CMServiceRequest request)
        {
            var res = await _client.PostAsync<CMServiceRequest, CMServiceResponse>("/CMMPManager/GetCMServiceList", request);

            return res;
        }

        /// <summary>
        /// 新增服务记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<AddCMServiceResponse> AddCMService(AddCMServiceRequest request)
        {
            var res = await _client.PostAsync<AddCMServiceRequest, AddCMServiceResponse>("/CMMPManager/AddCMService", request);

            return res;
        }

        /// <summary>
        /// 修改服务记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> ModifyCMService(AddCMServiceRequest request)
        {
            var res = await _client.PostAsync<AddCMServiceRequest, ResponseModel>("/CMMPManager/ModifyCMService", request);

            return res;
        }

        #endregion

        #region 服务事项 CMServiceItem

        /// <summary>
        /// 获取服务事项详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CMServiceItemDetialResponse> GetCMServiceItemDetial(CMServiceItemDetialRequest request)
        {
            var res = await _client.PostAsync<CMServiceItemDetialRequest, CMServiceItemDetialResponse>("/CMMPManager/GetCMServiceItemDetial", request);

            return res;
        }

        /// <summary>
        /// 获取服务事项列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CMServiceItemResponse> GetCMServiceItemList(CMServiceItemRequest request)
        {
            var res = await _client.PostAsync<CMServiceItemRequest, CMServiceItemResponse>("/CMMPManager/GetCMServiceItemList", request);

            return res;
        }

        /// <summary>
        /// 获取服务事项列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<ItemConsume>> GetItemConsumeList(ItemConsumeRequest request)
        {
            var res = await _client.PostAsync<ItemConsumeRequest, List<ItemConsume>>("/CMMPManager/GetItemConsumeList", request);

            return res;
        }

        /// <summary>
        /// 新增服务事项
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> AddCMServiceItem(AddCMServiceItemRequest request)
        {
            var res = await _client.PostAsync<AddCMServiceItemRequest, ResponseModel>("/CMMPManager/AddCMServiceItem", request);

            return res;
        }

        /// <summary>
        /// 编辑/修改服务事项
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> ModifyCMServiceItem(AddCMServiceItemRequest request)
        {
            var res = await _client.PostAsync<AddCMServiceItemRequest, ResponseModel>("/CMMPManager/ModifyCMServiceItem", request);

            return res;
        }

        /// <summary>
        /// 删除服务事项
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> DeleteCMServiceItem(DeleteCMServiceItemRequest request)
        {
            var res = await _client.PostAsync<DeleteCMServiceItemRequest, ResponseModel>("/CMMPManager/DeleteCMServiceItem", request);

            return res;
        }

        #endregion

        #region 留言 CMMessage

        /// <summary>
        /// 获取留言列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CMMessageResponse> GetCMMessageList(CMMessageRequest request)
        {
            var res = await _client.PostAsync<CMMessageRequest, CMMessageResponse>("/CMMPManager/GetCMMessageList", request);

            return res;
        }

        /// <summary>
        /// 是否有未读留言
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CMMessageResponse> GetNoReadList(CMMessageRequest request)
        {
            var res = await _client.PostAsync<CMMessageRequest, CMMessageResponse>("/CMMPManager/GetNoReadList", request);

            return res;
        }

        /// <summary>
        /// 留言更新为已读
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CMMessageResponse> UpdateIsRead(CMMessageRequest request)
        {
            var res = await _client.PostAsync<CMMessageRequest, CMMessageResponse>("/CMMPManager/UpdateIsRead", request);

            return res;
        }

        #endregion

        #endregion

        #region 查询
        public Mc.Content.ClientApp.Service.ContractModel.ResponseModel<GetMpShareConfigResponse> GetMPShareConfigData(ShareConfigRequest request)
        {
            var res =  _client.Post<ShareConfigRequest, Mc.Content.ClientApp.Service.ContractModel.ResponseModel<GetMpShareConfigResponse>>("/Survey/GetMPShareConfigData", request);

            return res;
        }
        #endregion
    }
}

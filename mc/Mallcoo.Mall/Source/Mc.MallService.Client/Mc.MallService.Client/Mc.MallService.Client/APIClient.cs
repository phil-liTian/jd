using Mc.MallService.ContractModel;
using Mc.MallService.ContractModel.Request;
using Mc.MallService.ContractModel.DTO;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;

namespace Mc.MallService.Client
{
    public class APIClient
    {
        private static APIClient _instance = null;
        private RpcHttpClient _client;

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

        }


        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static void Init(RpcHttpClient client)
        {
            _instance = new APIClient(client);
        }
        #endregion


        /// <summary>
        /// 获取集团信息
        /// </summary>
        public ResponseModel<MallGroupDTO> GetGroupInfo(GetGroupInfoRequest request)
        {
            var res = _client.Post<GetGroupInfoRequest, ResponseModel<MallGroupDTO>>(APIUrl.GetGroupInfo, request);

            return res;
        }

        /// <summary>
        /// 获取集团列表-用于下拉列表
        /// </summary>
        public ResponseModel<List<MallGroupBriDTO>> GetGroupBriList()
        {
            var res = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<List<MallGroupBriDTO>>>(APIUrl.GetGroupBriList, new Raven.Rpc.IContractModel.RequestModel());

            return res;
        }

        /// <summary>
        /// 获取集团列-分页
        /// </summary>
        public ResponseModel<Pager<MallDTO>> GetGroupList(GetGroupListRequest request)
        {
            var res = _client.Post<GetGroupListRequest, ResponseModel<Pager<MallDTO>>>(APIUrl.GetGroupList, request);

            return res;
        }

        /// <summary>
        /// 商场业态-下拉列表
        /// </summary>
        public ResponseModel<List<MallCategoryBriDTO>> GetCategoryBriList(GetMallCategoryBriListRequest request)
        {
            var res = _client.Post<GetMallCategoryBriListRequest, ResponseModel<List<MallCategoryBriDTO>>>(APIUrl.GetCategoryBriList, request);

            return res;
        }

        /// <summary>
        /// 商场业态-分页
        /// </summary>
        public ResponseModel<Pager<GetMallCategoryListRequest>> GetCategoryList(GetMallCategoryListRequest request)
        {
            var res = _client.Post<GetMallCategoryListRequest, ResponseModel<Pager<GetMallCategoryListRequest>>>(APIUrl.GetCategoryList, request);

            return res;
        }

        /// <summary>
        /// 新增商场业态
        /// </summary>
        public ResponseModel<MallCategorySimDTO> AddCategory(AddMallCategoryRequest request)
        {
            var res = _client.Post<AddMallCategoryRequest, ResponseModel<MallCategorySimDTO>>(APIUrl.AddCategory, request);

            return res;
        }

        /// <summary>
        /// 更新商场业态
        /// </summary>
        public ResponseModel<MallCategorySimDTO> UpdateCategory(UpdateMallCategoryRequest request)
        {
            var res = _client.Post<UpdateMallCategoryRequest, ResponseModel<MallCategorySimDTO>>(APIUrl.UpdateCategory, request);

            return res;
        }

        /// <summary>
        /// 获取商场配置
        /// </summary>
        public ResponseModel<MallConfigDTO> GetMallConfig(GetMallConfigRequest request)
        {
            var res = _client.Post<GetMallConfigRequest, ResponseModel<MallConfigDTO>>(APIUrl.GetMallConfig, request);

            return res;
        }

        /// <summary>
        /// 获取国际手机号代码集合
        /// </summary>
        public ResponseModel<List<InternationalMobileCodeDTO>> GetInterMobileCode(GetInterMobileCodeRequest request)
        {
            var res = _client.Post<GetInterMobileCodeRequest, ResponseModel<List<InternationalMobileCodeDTO>>>(APIUrl.GetInterMobileCode, request);

            return res;
        }

        /// <summary>
        /// 获取商场信息
        /// </summary>
        public ResponseModel<MallDTO> GetMallInfo(GetMallInfoRequest request)
        {
            var res = _client.Post<GetMallInfoRequest, ResponseModel<MallDTO>>(APIUrl.GetMallInfo, request);

            return res;
        }

        /// <summary>
        /// 分页查询商场列表
        /// </summary>
        public ResponseModel<Pager<MallDTO>> GetMallList(GetMallListRequest request)
        {
            var res = _client.Post<GetMallListRequest, ResponseModel<Pager<MallDTO>>>(APIUrl.GetMallList, request);

            return res;
        }

        /// <summary>
        /// 分页查询商场列表-复杂查询
        /// </summary>
        public ResponseModel<Pager<MallDTO>> GetMallFlxList(GetMallFlxListRequest request)
        {
            var res = _client.Post<GetMallFlxListRequest, ResponseModel<Pager<MallDTO>>>(APIUrl.GetMallFlxList, request);

            return res;
        }

        /// <summary>
        /// 查询商场列表（用于下拉列表）
        /// </summary>
        public ResponseModel<List<MallBriDTO>> GetMallBriList()
        {
            var res = _client.Post<Raven.Rpc.IContractModel.RequestModel, ResponseModel<List<MallBriDTO>>>(APIUrl.GetMallBriList, new Raven.Rpc.IContractModel.RequestModel());

            return res;
        }

        /// <summary>
        /// 查询商场列表（不分页，支持ID查询）
        /// </summary>
        public ResponseModel<List<MallSimDTO>> GetMallSimList(GetMallSimListRequest request)
        {
            var res = _client.Post<GetMallSimListRequest, ResponseModel<List<MallSimDTO>>>(APIUrl.GetMallSimList, request);

            return res;
        }

        /// <summary>
        /// 更新商场信息
        /// </summary>
        public ResponseModel<bool> UpdateMallInfo(UpdateMallInfoRequest request)
        {
            var res = _client.Post<UpdateMallInfoRequest, ResponseModel<bool>>(APIUrl.UpdateMallInfo, request);

            return res;
        }

        /// <summary>
        /// 创建商场工单
        /// </summary>
        public ResponseModel<MallApplyDTO> AddMallApplication(AddMallApplicationRequest request)
        {
            var res = _client.Post<AddMallApplicationRequest, ResponseModel<MallApplyDTO>>(APIUrl.AddMallApplication, request);

            return res;
        }

        /// <summary>
        /// 商场街区列表
        /// </summary>
        public ResponseModel<List<BlockDTO>> GetBlockList(GetBlockListRequest request)
        {
            var res = _client.Post<GetBlockListRequest, ResponseModel<List<BlockDTO>>>(APIUrl.GetBlockList, request);

            return res;
        }

        /// <summary>
        /// 商场楼层列表
        /// </summary>
        public ResponseModel<List<FloorDTO>> GetFloorList(GetFloorListRequest request)
        {
            var res = _client.Post<GetFloorListRequest, ResponseModel<List<FloorDTO>>>(APIUrl.GetFloorList, request);

            return res;
        }

        /// <summary>
        /// 商场公共设施列表
        /// </summary>
        public ResponseModel<List<MapFacilityDTO>> GetFacilityList(GetFacilityListRequest request)
        {
            var res = _client.Post<GetFacilityListRequest, ResponseModel<List<MapFacilityDTO>>>(APIUrl.GetFacilityList, request);

            return res;
        }

        /// <summary>
        /// 批量获取商家配置信息
        /// </summary>
        public ResponseModel<List<ShopConfigDTO>> GetShopConfigList(GetShopConfigListRequest request)
        {
            var res = _client.Post<GetShopConfigListRequest, ResponseModel<List<ShopConfigDTO>>>(APIUrl.GetShopConfigList, request);

            return res;
        }

        /// <summary>
        /// 获取商家详情信息
        /// </summary>
        public ResponseModel<ShopDTO> GetShopInfo(GetShopInfoRequest request)
        {
            var res = _client.Post<GetShopInfoRequest, ResponseModel<ShopDTO>>(APIUrl.GetShopInfo, request);

            return res;
        }

        /// <summary>
        /// 分页查询商家列表
        /// </summary>
        public ResponseModel<Pager<ShopDTO>> GetShopList(GetShopListRequest request)
        {
            var res = _client.Post<GetShopListRequest, ResponseModel<Pager<ShopDTO>>>(APIUrl.GetShopList, request);

            return res;
        }

        /// <summary>
        /// 分页查询商家列表-复杂查询
        /// </summary>
        public ResponseModel<Pager<ShopDTO>> GetShopFlxList(GetShopFlxListRequest request)
        {
            var res = _client.Post<GetShopFlxListRequest, ResponseModel<Pager<ShopDTO>>>(APIUrl.GetShopFlxList, request);

            return res;
        }

        /// <summary>
        /// 查询商家列表（下拉列表）
        /// </summary>
        public ResponseModel<List<ShopBriDTO>> GetShopBriList(GetShopBriListRequest request)
        {
            var res = _client.Post<GetShopBriListRequest, ResponseModel<List<ShopBriDTO>>>(APIUrl.GetShopBriList, request);

            return res;
        }

        /// <summary>
        /// 查询商家列表（不分页，支持ID查询）
        /// </summary>
        public ResponseModel<List<ShopSimDTO>> GetShopSimList(GetShopSimListRequest request)
        {
            var res = _client.Post<GetShopSimListRequest, ResponseModel<List<ShopSimDTO>>>(APIUrl.GetShopSimList, request);

            return res;
        }

        /// <summary>
        /// 修改商家信息
        /// </summary>
        public ResponseModel<ShopSimDTO> UpdateShopInfo(UpdateShopInfoRequest request)
        {
            var res = _client.Post<UpdateShopInfoRequest, ResponseModel<ShopSimDTO>>(APIUrl.UpdateShopInfo, request);

            return res;
        }

        /// <summary>
        /// 新增商家
        /// </summary>
        public ResponseModel<ShopSimDTO> AddShop(AddShopRequest request)
        {
            var res = _client.Post<AddShopRequest, ResponseModel<ShopSimDTO>>(APIUrl.AddShop, request);

            return res;
        }

        /// <summary>
        /// 同步商户进件信息【资质信息】
        /// </summary>
        public ResponseModel<bool> UpdateShopQualify(UpdateShopQualifyRequest request)
        {
            var res = _client.Post<UpdateShopQualifyRequest, ResponseModel<bool>>(APIUrl.UpdateShopQualify, request);

            return res;
        }
    }
}

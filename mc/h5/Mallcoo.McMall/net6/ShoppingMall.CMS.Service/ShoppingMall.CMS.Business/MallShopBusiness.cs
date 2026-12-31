using Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Service.ContractModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Api.Request;
using ShoppingMall.CMS.BusinessModel.Api.Response;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity.Other;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.BusinessModel.Request;
using MongoDB.Driver;
using NPOI.SS.Formula.Functions;
using Mc.MallService.ContractModel.DTO;

namespace ShoppingMall.CMS.Business
{
    public class MallShopBusiness
    {
        #region GetInstance

        private static Lazy<MallShopBusiness> _instance = new Lazy<MallShopBusiness>(() => new MallShopBusiness());
        public static MallShopBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        private MallShopBusiness()
        { }

        #region Init
        /// <summary>
        /// 商场配置仓储
        /// </summary>
        MallConfigRepository mallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();

        /// <summary>
        /// 商户信息表
        /// </summary>
        ShopShowConfigRepository shopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();
        #endregion

        /// <summary>
        /// 获取商场下的商家
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public Result<List<Shop>> GetShops(long mallID)
        {
            var response = Mc.Mall.Client.APIClient.GetInstance.GetShopList(new Mc.Mall.Service.ContractModel.GetShopListRequest() { MallID = mallID });
            if (response.Data == null) { response.Data = new List<Mc.Mall.Service.ContractModel.ShopInfoModel>(); }

            var mallconfig = mallConfigRep.GetByMallID(mallID) ?? new Entity.MallConfig();
            #region 兼容虚拟商户
            if (mallconfig.IsUsePCL)
            {
                response.Data.Insert(0, new Mc.Mall.Service.ContractModel.ShopInfoModel()
                {
                    MallID = mallID,
                    ShopID = BusinessConfig.VirtulShopID,
                    ShopName = ShopShowConfigBusiness.GetInstance.GetVirtulShopName(mallID)
                });
            }
            //添加集团虚拟商户
            if (mallconfig.IsUseGroup)
            {
                var shopBaseConfig = ShopBaseConfigBusiness.GetInstance.Get(0, 0, mallconfig.GroupID);
                response.Data.Insert(0, new Mc.Mall.Service.ContractModel.ShopInfoModel()
                {
                    MallID = mallID,
                    ShopID = shopBaseConfig.ShopID,
                    ShopName = shopBaseConfig.ShopName
                });
            }
            #endregion

            Result<List<Shop>> result = new Result<List<Shop>>() { Data = new List<Shop>(response.Data.Count) };
            #region 拼接结果集并返回
            foreach (var shopInfo in response.Data)
            {
                result.Data.Add(new Shop()
                {
                    ID = shopInfo.ShopID,
                    MallID = shopInfo.MallID,
                    Name = shopInfo.ShopName,
                    ShopCode = shopInfo.ShopCode,
                    SecondaryName = shopInfo.SecondaryName,
                    Logo = shopInfo.Logo
                });
            }
            #endregion

            return result;
        }

        /// <summary>
        /// 获取商户信息
        /// </summary>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        public Result<ShopCompact> GetShopCompact(long mallID, long shopID)
        {
            #region 兼容虚拟商户
            if (shopID == BusinessConfig.VirtulShopID)
            {
                var shopName = ShopShowConfigBusiness.GetInstance.GetVirtulShopName(mallID);
                return new Result<ShopCompact>()
                {
                    Data = new ShopCompact()
                    {
                        ID = BusinessConfig.VirtulShopID,
                        Name = shopName
                    }
                };
            }
            #endregion

            var response = Mc.Mall.Client.APIClient.GetInstance.GetShopInfoByID(new Mc.Mall.Service.ContractModel.GetShopInfoByIDRequest() { ShopID = shopID });

            Result<ShopCompact> result = new Result<ShopCompact>() { Code = (CodeEnum)response.Code, Message = response.Message };

            #region 结果集处理
            if (response.Code == (int)CodeEnum.Success && response.Data != null)
            {
                result.Data = new ShopCompact()
                {
                    ID = response.Data.ShopID,
                    Name = response.Data.ShopName,
                    ShopCode = response.Data.ShopCode,
                    MallID = response.Data.MallID,
                    MallName = response.Data.MallName
                };
            }
            #endregion

            return result;
        }


        /// <summary>
        /// 根据商场ID集合，获取对应的商场集合信息
        /// </summary>
        /// <param name="mallIDs">商场ID集合</param>
        /// <returns></returns>
        public Result<List<MallCompact>> GetMallListByIDs(IEnumerable<long> mallIDs)
        {
            var mallListRequest = new GetMallListRequest() { MallIDList = mallIDs.ToList() };
            var mallListResponse = Mc.Mall.Client.APIClient.GetInstance.GetMallList(mallListRequest);

            Result<List<MallCompact>> result = new Result<List<MallCompact>>() { Code = (CodeEnum)mallListResponse.Code, Message = mallListResponse.Message, Data = new List<MallCompact>() };
            if (mallListResponse.Data != null)
            {
                foreach (var mall in mallListResponse.Data)
                {
                    result.Data.Add(new MallCompact()
                    {
                        ID = mall.MallID,
                        Name = mall.MallName,
                        MallLogo = mall.MallLogo
                    });
                }
            }

            return result;
        }

        /// <summary>
        /// 获取商场信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public Result<MallCompact> GetMallCompact(long mallID)
        {
            var mallResponse = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mc.Mall.Service.ContractModel.GetMallInfoRequest() { MallID = mallID });

            Result<MallCompact> result = new Result<MallCompact>() { Code = (CodeEnum)mallResponse.Code, Message = mallResponse.Message };
            if (mallResponse.Data != null)
            {
                result.Data = new MallCompact()
                {
                    ID = mallResponse.Data.MallID,
                    Name = mallResponse.Data.MallName,
                    MallLogo = mallResponse.Data.MallLogo
                };
            }

            return result;
        }


        /// <summary>
        /// 获取商铺下的商家
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopIDs">商户ID集合</param>
        /// <param name="includeDel">是否排除冻结删除的商户</param>
        /// <returns></returns>
        public Result<List<Shop>> GetShopByIDs(long mallID, List<long> shopIDs, bool excludeDel = false, bool includeGroup = false)
        {
            var result = new Result<List<Shop>>();
            result.Data = new List<Shop>();
            var shopListResponse = Mc.Mall.Client.APIClient.GetInstance.GetBatchShops(new GetBatchShopsRequest
            {
                GetBatchShopsReqModel = new List<GetBatchShopsReqModel> {
                new GetBatchShopsReqModel{
                MallID=mallID,
                shopIds=shopIDs
                }
              }
            });
            if (shopListResponse.Code != 1 || shopListResponse.Data == null || shopListResponse.Data.GetBatchShopsResModelList == null || shopListResponse.Data.GetBatchShopsResModelList.Count == 0)
            {
                return result;
            }
            var shopList = shopListResponse.Data.GetBatchShopsResModelList.FirstOrDefault(x => x.MallID == mallID)?.ShopList ?? null;
            if (shopList == null)
            {
                return result;
            }
            var mallconfig = mallConfigRep.GetByMallID(mallID) ?? new Entity.MallConfig();

            #region 兼容虚拟商户
            if (mallconfig.IsUsePCL)
            {
                var virtulShopName = ShopShowConfigBusiness.GetInstance.GetVirtulShopName(mallID);
                result.Data.Insert(0, new Shop
                {
                    ID = BusinessConfig.VirtulShopID,
                    Name = virtulShopName,
                    Status = Status.Normal
                });
            }
            #endregion
            //if (includeGroup && mallconfig.IsUseGroup)
            //{
            //    var virtulShopId = shopIDs?.Where(x => x > BusinessConfig.VirtulShopID)?.FirstOrDefault() ?? 0;
            //    if (virtulShopId > 0)
            //    {
            //        var virtulShopName = ShopShowConfigBusiness.GetInstance.GetGroupVirtulShopName(mallID);
            //        result.Data.Insert(0, new Shop
            //        {
            //            ID = virtulShopId,
            //            Name = virtulShopName,
            //            Status = Status.Normal
            //        });
            //    }

            //}
            if (excludeDel)
            {
                shopList = shopList.Where(x => x.Status == Mc.Mall.Enum.Status.Normal).ToList();
            }
            #region 拼接结果集并返回
            foreach (var shopInfo in shopList)
            {
                result.Data.Add(new Shop()
                {
                    ID = shopInfo.ShopID,
                    MallID = mallID,
                    Name = shopInfo.Name,
                    Logo = shopInfo.ShopLogo,
                    Status = (Status)shopInfo.Status
                });
            }
            #endregion

            return result;
        }

        /// <summary>
        /// 获取商铺下的商家（不包含虚拟商户）
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopIDs">商户ID集合</param>
        /// <param name="includeDel">是否排除冻结删除的商户</param>
        /// <returns></returns>
        public Result<List<Shop>> GetShopByIDsV2(long mallID, List<long> shopIDs, bool excludeDel = false)
        {
            var result = new Result<List<Shop>>();
            result.Data = new List<Shop>();
            var shopListResponse = Mc.Mall.Client.APIClient.GetInstance.GetBatchShops(new GetBatchShopsRequest
            {
                GetBatchShopsReqModel = new List<GetBatchShopsReqModel> {
                new GetBatchShopsReqModel{
                MallID=mallID,
                shopIds=shopIDs
                }
              }
            });
            if (shopListResponse.Code != 1 || shopListResponse.Data == null || shopListResponse.Data.GetBatchShopsResModelList == null || shopListResponse.Data.GetBatchShopsResModelList.Count == 0)
            {
                return result;
            }
            var shopList = shopListResponse.Data.GetBatchShopsResModelList.FirstOrDefault(x => x.MallID == mallID)?.ShopList ?? null;
            if (shopList == null)
            {
                return result;
            }

            if (excludeDel)
            {
                shopList = shopList.Where(x => x.Status == Mc.Mall.Enum.Status.Normal).ToList();
            }
            #region 拼接结果集并返回
            foreach (var shopInfo in shopList)
            {
                result.Data.Add(new Shop()
                {
                    ID = shopInfo.ShopID,
                    MallID = mallID,
                    Name = shopInfo.Name,
                    Logo = shopInfo.ShopLogo,
                    Status = (Status)shopInfo.Status
                });
            }
            #endregion

            return result;
        }

        /// <summary>
        /// 获取商铺下的商家
        /// </summary>
        /// <param name="getBatchShopsReqModel"></param>
        /// <param name="isExport">是否是导出数据</param>
        /// <returns></returns>
        public Result<List<ShopInfoModel>> GetShopByIDs(List<GetBatchShopsReqModel> getBatchShopsReqModel, bool isExport = false)
        {
            var response = Mc.Mall.Client.APIClient.GetInstance.GetBatchShops(new GetBatchShopsRequest() { GetBatchShopsReqModel = getBatchShopsReqModel });

            if (response.Data == null || response.Data.GetBatchShopsResModelList == null)
            {
                response.Data = new GetBatchShopsResponse();
                response.Data.GetBatchShopsResModelList = new List<GetBatchShopsResModel>();
            }

            Result<List<ShopInfoModel>> result = new Result<List<ShopInfoModel>>() { Data = new List<ShopInfoModel>() };
            #region 拼接结果集并返回
            var virtulShopName = ShopShowConfigBusiness.GetInstance.GetVirtulShopName(0);
            if (response.Data.GetBatchShopsResModelList.Count == 0)
            {
                result.Data.Add(new ShopInfoModel()
                {
                    MallID = 0,
                    MallName = "",
                    ShopID = BusinessConfig.VirtulShopID,
                    ShopName = virtulShopName
                });
            }
            foreach (var mallshops in response.Data.GetBatchShopsResModelList)
            {
                #region 兼容虚拟商户
                var mallconfig = mallConfigRep.GetByMallID(mallshops.MallID);
                if (isExport || mallconfig.IsUsePCL)
                {

                    result.Data.Add(new ShopInfoModel()
                    {
                        MallID = mallshops.MallID,
                        MallName = mallshops.MallName,
                        ShopID = BusinessConfig.VirtulShopID,
                        ShopName = virtulShopName
                    });
                }
                #endregion
                var groupShopBaseConfig = ShopBaseConfigBusiness.GetInstance.Get(0, 0, mallconfig.GroupID) ?? new ShopBaseConfig();
                if (isExport || mallconfig.IsUseGroup)
                {
                    result.Data.Add(new ShopInfoModel()
                    {
                        MallID = mallshops.MallID,
                        MallName = mallshops.MallName,
                        ShopID = groupShopBaseConfig.ShopID,
                        ShopName = groupShopBaseConfig.ShopName
                    });
                }
                foreach (var shop in mallshops.ShopList)
                {
                    result.Data.Add(new ShopInfoModel()
                    {
                        MallID = mallshops.MallID,
                        MallName = mallshops.MallName,
                        ShopID = shop.ShopID,
                        ShopName = shop.Name,
                        ShopCode = shop.ShopCode,
                    });
                }
            }
            #endregion

            return result;

        }

        /// <summary>
        /// 获取商场商户信息
        /// </summary>
        /// <param name="mallShopIdDic"></param>
        /// <returns></returns>
        public List<ShopInfoModel> GetShopByIDsFromLocal(Dictionary<long, List<long>> mallShopIdDic)
        {
            var mallIds = mallShopIdDic.Select(o => o.Key);
            var shopIds = mallShopIdDic.SelectMany(o => o.Value);
            var shops = shopShowConfigRep.GetList(o => mallIds.Contains(o.MallID) && shopIds.Contains(o.ShopID));
            var dict = shops.GroupBy(o => new { o.MallID, o.MallName }).ToDictionary(o => o.Key, o => o);
            List<ShopInfoModel> result = new List<ShopInfoModel>();

            #region 拼接结果集并返回
            foreach (var mallshops in dict)
            {
                foreach (var shop in mallshops.Value)
                {
                    result.Add(new ShopInfoModel()
                    {
                        MallID = shop.MallID,
                        MallName = shop.MallName,
                        ShopID = shop.ShopID,
                        ShopName = shop.ShopName,
                        ShopCode = shop.ShopCode,
                        Status = shop.IsShowOnShopList ? ShopStatus.Normal : ShopStatus.Deleted
                    });
                }
            }
            #endregion

            return result;
        }

        #region  接口
        /// <summary>
        /// 获取商场下的商户
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public List<MallShopResponse> GetShops(MallShopRequest param)
        {
            var response = Mc.Mall.Client.APIClient.GetInstance.GetShopList(new Mc.Mall.Service.ContractModel.GetShopListRequest() { MallID = param.MallID });
            if (response.Data == null) { response.Data = new List<Mc.Mall.Service.ContractModel.ShopInfoModel>(); }
            #region 兼容虚拟商户
            if (mallConfigRep.IsUsePCLByMallID(param.MallID))
            {
                var shopName = ShopShowConfigBusiness.GetInstance.GetVirtulShopName(param.MallID);
                response.Data.Insert(0, new Mc.Mall.Service.ContractModel.ShopInfoModel() { MallID = param.MallID, ShopID = BusinessConfig.VirtulShopID, ShopName = shopName });
            }
            #endregion
            List<MallShopResponse> list = new List<MallShopResponse>();
            foreach (var item in response.Data)
            {
                if (item.Status != ShopStatus.Normal)
                {
                    continue;
                }
                list.Add(new MallShopResponse
                {
                    ID = item.ShopID,
                    ShopCode = item.ShopCode,
                    ShopName = item.ShopName
                });
            }
            return list;
        }
        #endregion

        #region 导出获取本地数据库商户信息

        /// <summary>
        /// 从DB 获取 商户信息
        /// </summary>
        /// <param name="getBatchShopsReqModel"></param>
        /// <returns></returns>
        public List<ShopInfoModel> GetShopByDb(List<GetBatchShopsReqModel> getBatchShopsReqModel)
        {
            var mallIds = getBatchShopsReqModel.Select(o => o.MallID);
            mallIds = mallIds.Distinct().ToList();
            var shopIds = getBatchShopsReqModel.SelectMany(o => o.shopIds).ToList() ?? new List<long>();
            var shops = shopShowConfigRep.GetList(o => mallIds.Contains(o.MallID) && shopIds.Contains(o.ShopID));
            List<ShopInfoModel> result = new List<ShopInfoModel>();
            foreach (var shop in shops)
            {
                result.Add(new ShopInfoModel()
                {
                    MallID = shop.MallID,
                    MallName = shop.MallName,
                    ShopID = shop.ShopID,
                    ShopName = shop.ShopName,
                    ShopCode = shop.ShopCode,
                });
            }
            return result;
        }

        /// <summary>
        /// 从DB 获取 商户信息 [退单列表]
        /// </summary>
        /// <param name="mallShopIdDic"></param>
        /// <returns></returns>
        public List<ReturnShopModel> GetShopForReturnOrder(Dictionary<long, List<long>> mallShopIdDic)
        {
            var mallIds = mallShopIdDic.Select(o => o.Key).ToList();
            var shopIds = mallShopIdDic.SelectMany(o => o.Value).ToList() ?? new List<long>();
            var shops = shopShowConfigRep.GetList(o => mallIds.Contains(o.MallID) && shopIds.Contains(o.ShopID));
            List<ReturnShopModel> result = new List<ReturnShopModel>();
            foreach (var shop in shops)
            {
                result.Add(new ReturnShopModel()
                {
                    MallID = shop.MallID,
                    MallName = shop.MallName,
                    ShopID = shop.ShopID,
                    ShopName = shop.ShopName,
                    CanApproveReturn = shop.CanApproveReturn,
                    IsMallShop = shop.IsMallShop
                });
            }
            return result;
        }



        #endregion

        #region 获取商场商户下得账号
        /// <summary>
        /// 获取商户下得账号列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>

        public IEnumerable<ShopCMSUserModel> GetShopAccount(long mallID, long shopID, int pageIndex = 1, int pageSize = 9999)
        {
            var list = new List<ShopCMSUserModel>();
            try
            {
                var request = new Mc.MPUserIdentity.ContractModel.GetUserListByMIDParam()
                {
                    MallID = mallID,
                    ShopID = shopID,
                    PageIndex = pageIndex,
                    PageSize = pageSize,
                    Status = 1
                };
                var response = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetUserListByMID(request);
                if (response.Code == Mc.MPUserIdentity.Code.CodeEnum.Success && response.Data.DataList != null)
                {
                    list = JsonConvert.DeserializeObject<List<ShopCMSUserModel>>(JsonConvert.SerializeObject(response.Data.DataList));
                }
            }
            catch (Exception e)
            {

            }
            return list;
        }

        #endregion

        /// <summary>
        /// 获取商场下的所有商户
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public List<ShopInfoModel> GetShopByMallID(long mallId, List<long> shopIds, Entity.MallConfig mallconfig = null)
        {

            var mallShops = shopShowConfigRep.GetList(o => o.MallID == mallId && shopIds.Contains(o.ShopID));
            List<ShopInfoModel> result = new List<ShopInfoModel>();
            foreach (var shop in mallShops)
            {
                result.Add(new ShopInfoModel()
                {
                    MallID = shop.MallID,
                    MallName = shop.MallName,
                    ShopID = shop.ShopID,
                    ShopName = shop.ShopName,
                    ShopCode = shop.ShopCode,
                });
            }
            var shopIdList = result.Select(x => x.ShopID).ToList();

            //集团从项目中导入的商品
            shopIdList = shopIds.Except(shopIdList).ToList();
            if (shopIdList.Count == 0)
            {
                return result;
            }

            ShopBaseConfig groupShopBaseConfig = null;
            if (mallconfig == null)
            {
                mallconfig = MallConfigBusiness.GetInstance.Get(mallId)?.Data ?? new Entity.MallConfig();
                groupShopBaseConfig = ShopBaseConfigBusiness.GetInstance.Get(0, 0, mallconfig.GroupID);
            }
            if (groupShopBaseConfig == null)
            {
                return result;
            }

            foreach (var shopId in shopIdList)
            {
                result.Add(new ShopInfoModel()
                {
                    MallID = mallId,
                    MallName = "",
                    ShopID = shopId,
                    ShopName = groupShopBaseConfig.ShopName,
                    ShopCode = "",
                });
            }
            return result;
        }

        public List<ShopInfoModel> GetShopByMallID(long mallId)
        {
            var mallShops = shopShowConfigRep.GetList(o => o.MallID == mallId);
            List<ShopInfoModel> result = new List<ShopInfoModel>();

            var mallconfig = mallConfigRep.GetByMallID(mallId) ?? new Entity.MallConfig();
            if (!mallconfig.IsUsePCL)
            {
                mallShops = mallShops.Where(x => x.ShopID != BusinessConfig.VirtulShopID).ToList();
            }
            //添加集团虚拟商户
            //if (!mallconfig.IsUseGroup)
            //{
            //    mallShops = mallShops.Where(x => x.ShopID <= BusinessConfig.VirtulShopID).ToList();
            //}

            var isUsePcl = mallConfigRep.IsUsePCLByMallID(mallId);
            if (!isUsePcl)
            {
                mallShops = mallShops.Where(x => x.ShopID != BusinessConfig.VirtulShopID).ToList();
            }
            foreach (var shop in mallShops)
            {
                result.Add(new ShopInfoModel()
                {
                    MallID = shop.MallID,
                    MallName = shop.MallName,
                    ShopID = shop.ShopID,
                    ShopName = shop.ShopName,
                    ShopCode = shop.ShopCode,
                });
            }
            return result;
        }

        public PageResult<List<ShopInfoModel>> GetShopByMallId(long mallId, long shopId, int pageindex = 1, int pageSize = 20)
        {
            var page = new PageResult<List<ShopInfoModel>>();
            page.Data = new List<ShopInfoModel>();
            var mallShops = new List<ShopShowConfig>();
            var filter = ShopShowConfigRepository.Filter.Where(o => o.MallID == mallId);
            var sort = ShopShowConfigRepository.Sort.Combine(new List<SortDefinition<ShopShowConfig>> {
            ShopShowConfigRepository.Sort.Descending(t=>t.ShowOnShopListSortNum),
            ShopShowConfigRepository.Sort.Descending(t=>t.CreatorTime)
            });
            if (pageindex == 0)
            {
                mallShops = shopShowConfigRep.GetList(filter: filter, sort: sort);
            }
            else
            {
                page.Count = 1;
                if (shopId == 0)
                {
                    mallShops = shopShowConfigRep.GetList(filter: filter, sort: sort, limit: pageSize, skip: pageSize * (pageindex - 1));
                    page.Count = (int)shopShowConfigRep.Count(o => o.MallID == mallId);
                }
                else
                {
                    mallShops = shopShowConfigRep.GetList(o => o.MallID == mallId && o.ShopID == shopId);
                }

            }

            foreach (var shop in mallShops)
            {
                page.Data.Add(new ShopInfoModel()
                {
                    MallID = shop.MallID,
                    MallName = shop.MallName,
                    ShopID = shop.ShopID,
                    ShopName = shop.ShopName,
                    ShopCode = shop.ShopCode,
                });
            }
            return page;

        }

        /// <summary>
        /// 商户入驻
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result ShopSettleIn(ShopSettleInRequest request, CMSUserSModel currentUser)
        {
            var result = new Result();
            if (request.ShopIds.Count == 0)
            {
                result.SetError("请选择商户");
                return result;
            }
            var shopShowConfigs = shopShowConfigRep.GetList(o => o.MallID == request.MallId && request.ShopIds.Contains(o.ShopID));
            if (shopShowConfigs.Count > 0)
            {
                result.SetError($"商户'{string.Join(",", shopShowConfigs.Select(x => x.ShopName).ToList())}'已入驻，请勿重复");
                return result;
            }
            var shopData = new List<ShopShowConfig>();
            try
            {
                var response = Mc.MallService.Client.APIClient.GetInstance.GetShopFlxList(new Mc.MallService.ContractModel.Request.GetShopFlxListRequest
                {
                    MallID = request.MallId,
                    ShopIDList = request.ShopIds,
                    PageIndex = 1,
                    PageSize = request.ShopIds.Count(),
                });
                //var response = Mc.Mall.Client.APIClient.GetInstance.GetBatchShops(new GetBatchShopsRequest
                //{
                //    GetBatchShopsReqModel = new List<GetBatchShopsReqModel> {
                //        new GetBatchShopsReqModel { MallID = request.MallId,
                //            shopIds = request.ShopIds } }
                //});
                if (response.Code != 1)
                {
                    result.SetError($"获取商户信息有误:{response.Message}");
                    return result;
                }
                var mallconfig = MallConfigBusiness.GetInstance.Get(request.MallId)?.Data ?? new Entity.MallConfig();
                var mallShops = response.Data.Data.Data;
                var mallRes = Mc.MallService.Client.APIClient.GetInstance.GetMallInfo(new Mc.MallService.ContractModel.Request.GetMallInfoRequest
                {
                    MallID = request.MallId,
                });
                foreach (var item in mallShops)
                {
                    string doorNo = item.ShopFloorList?.FirstOrDefault()?.DoorNo ?? "";
                    string floorName = item.ShopFloorList?.FirstOrDefault()?.FlorName ?? "";
                    string searchName = item.Name.ToLower();
                    string searchAlias = string.IsNullOrWhiteSpace(item.SecondaryName) ? "" : item.SecondaryName.ToLower();
                    string initial = "";
                    List<string> floors = item.ShopFloorList?.Where(x => !string.IsNullOrWhiteSpace(x.FlorName))?.Select(x => x.FlorName).ToList() ?? new List<string>();
                    if (!string.IsNullOrWhiteSpace(item.PinYin))
                    {
                        initial = item.PinYin.Substring(0, 1).ToUpper();
                    }
                    var entity = new ShopShowConfig();
                    entity.CanApproveReturn = false;
                    entity.ShowOnShopListSortNum = 0;
                    entity.MallID = request.MallId;
                    entity.MallName = mallRes.Data.Data.Name;
                    entity.ShopID = item.ID;
                    entity.ShopCode = item.ShopCode;
                    entity.ShopName = item.Name;
                    entity.SearchShopName = item?.Name.ToLower() ?? "";
                    entity.ShopLogo = item.Logo;
                    entity.ShopAlias = item.SecondaryName;
                    entity.SearchShopAlias = string.IsNullOrWhiteSpace(item.SecondaryName) ? "" : item.SecondaryName.ToLower();
                    entity.DoorNo = doorNo;
                    entity.FloorName = floorName;
                    entity.Floors = floors;
                    entity.SubCommercialTypeName = item.SubCommercialTypeName;
                    entity.PinYin = item.PinYin;
                    entity.Initial = initial;
                    entity.Creator = currentUser.Name;
                    entity.CreatorID = currentUser.ID;
                    entity.Updater = currentUser.Name;
                    entity.UpdaterID = currentUser.ID;
                    entity.CreatorTime = DateTime.Now;
                    entity.UpdaterTime = DateTime.Now;
                    entity.IsProductChangeOnSale = mallconfig.IsProductChangeOnSale ?? false;
                    entity.IsShowOnShopList = false;
                    shopData.Add(entity);
                }
            }
            catch (Exception e)
            {
                result.SetError($"入驻失败:{e.Message}");
                return result;
            }
            if (shopData.Count > 0)
            {
                shopShowConfigRep.InsertBatch(shopData);
            }
            return result;
        }

        /// <summary>
        /// 检查商户是否入驻
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public Result<bool> CheckShopSettleIn(long mallId, long shopId)
        {
            var result = new Result<bool>();
            var entity = shopShowConfigRep.Get(x => x.MallID == mallId && x.ShopID == shopId);
            result.Data = entity != null;
            return result;
        }

        /// <summary>
        /// 按商户名获取电商商户
        /// </summary>
        /// <param name="shopName"></param>
        /// <returns></returns>
        public List<ShopShowConfig> GetShopListByName(string shopName)
        {
            var shopList = shopShowConfigRep.GetListByName(shopName);
            return shopList;
        }

        /// <summary>
        /// 获取商场商户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<List<ShopCompact>> GetShopByIds(GetShopByIdsRequest request)
        {
            var shopShowConfigs = new List<ShopShowConfig>();
            if (request.ShopIDList != null && request.ShopIDList.Count > 0)
            {
                shopShowConfigs = shopShowConfigRep.GetShopConfigByShopIDs(request.MallID, request.ShopIDList);
            }
            else
            {
                shopShowConfigs = shopShowConfigRep.GetList(x => x.MallID == request.MallID && x.IsShowOnShopList);
            }
            var list = new List<ShopCompact>();
            foreach (var item in shopShowConfigs)
            {
                if (item.ShopID == BusinessConfig.VirtulShopID || !item.IsShowOnShopList) { continue; }
                list.Add(new ShopCompact
                {
                    ID = item.ShopID,
                    MallID = item.MallID,
                    MallName = item.MallName,
                    Name = item.ShopName,
                    ShopCode = item.ShopCode
                });
            }
            return Result<List<ShopCompact>>.Success(list);
        }

        /// <summary>
        /// 查询商户信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        internal ShopDTO GetShopById(long mallID, long shopID)
        {

            var request = new Mc.MallService.ContractModel.Request.GetShopInfoRequest();
            request.MallID = mallID;
            request.ShopId = shopID;

            try
            {
                var res = Mc.MallService.Client.APIClient.GetInstance.GetShopInfo(request);
                return res?.Data?.Data ?? new ShopDTO();
            }
            catch (Exception ex)
            {
                return new ShopDTO();
            }

        }
    }
}

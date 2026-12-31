using Mc.Content.ClientApp.Repository;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.ClientApp.Service.ContractModel.Common;
using Mc.Content.Entity;
using Mc.Mall.Code;
using Mc.Mall.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommonRequest = Mc.Content.ClientApp.Service.ContractModel.CommonRequest;
using LocationModel = Mc.Content.ClientApp.Service.ContractModel.Common.LocationModel;

namespace Mc.Content.ClientApp.Service
{
    /// <summary>
    /// 公共服务
    /// </summary>
    public class CommonService
    {
        #region 仓储
        private ServiceModuleRepo serviceModuleRepo = new ServiceModuleRepo();
        /* public CommonService(ServiceModuleRepo serviceModuleRepo)
         {
             this.serviceModuleRepo = serviceModuleRepo;
         }*/
        #endregion

        #region 获取商场的服务列表
        /// <summary>
        /// 获取商场的服务列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMallServiceModulesResponse> GetMallServiceModules(CommonRequest request)
        {
            var result = new GetMallServiceModulesResponse();
            result.Data = new List<GetMallServiceModulesItem>();
            if (request == null || request.MallID < 1)
            {
                result.Code = Code.CodeEnum.Tost.GetValue();
                result.Message = "参数错误";
                return result;
            }
            var moduleList = await serviceModuleRepo.GetModuleList(mallID: request.MallID,searchType:request.SearchType);
            if (moduleList != null && moduleList.Count > 0)
            {
                foreach (var item in moduleList)
                {
                    result.Data.Add(ChangeItem(item));
                }
            }
            return result;
        }
        #endregion

        #region 查询服务详情
        /// <summary>
        /// 查询服务详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMallModuleItemResponse> GetMallModuleItem(GetMallModuleItemRequest request)
        {
            var result = new GetMallModuleItemResponse();
            result.Data = new GetMallServiceModulesItem();
            if (request == null || request.MallID < 1 || request.ItemID < 1)
            {
                result.Code = Code.CodeEnum.Tost.GetValue();
                result.Message = "参数错误";
                return result;
            }
            var moduleItem = await serviceModuleRepo.GetAsync(request.ItemID);
            if (moduleItem == null || moduleItem.ID < 1)
            {
                result.Code = Code.CodeEnum.Tost.GetValue();
                result.Message = "查询服务错误";
                return result;
            }
            if (moduleItem.MallID != request.MallID)
            {
                result.Code = Code.CodeEnum.Tost.GetValue();
                result.Message = "服务商场不匹配";
                return result;
            }
            var isUseBlockMap = false; // 是否使用街区地图 20240704 调整为“街区楼层配置”处，是否存在街区楼层
            var mallModel = new Mc.Mall.Service.ContractModel.MallInfoModel();
            var shopList = new List<Mc.Mall.Service.ContractModel.ShopInfoModel>();
            try
            {
                /*var mallConfigResult = Mc.Mall.Client.APIClient.GetInstance.GetMallConfig(new Mall.Service.ContractModel.GetMallConfigRequest()
                {
                    MallID = request.MallID
                });
                if (mallConfigResult != null && mallConfigResult.Code == 1 && mallConfigResult.Data != null)
                {
                    isUseBlockMap = mallConfigResult.Data.IsUseBlockMap;
                }*/
                var mallResult = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest()
                {
                    MallID = request.MallID
                });
                if (mallResult != null && mallResult.Code == 1 && mallResult.Data != null)
                {
                    mallModel = mallResult.Data;

                    if(mallModel.BlockList != null && mallModel.BlockList.Count > 0)
                    {
                        if(mallModel.BlockList.Exists(x => x.FloorList != null && x.FloorList.Count > 0))
                        {
                            isUseBlockMap = true; // 说明有配置街区，并且存在街区下面有楼层
                        }
                    }
                }
                else
                {
                    result.Code = Code.CodeEnum.Tost.GetValue();
                    result.Message = "获取商场配置错误";
                    return result;
                }
                var shopResult = Mc.Mall.Client.APIClient.GetInstance.GetShopList(new Mall.Service.ContractModel.GetShopListRequest()
                {
                    MallID = request.MallID
                });
                if (shopResult != null && shopResult.Code == 1 && shopResult.Data != null)
                {
                    shopList = shopResult.Data;
                }
            }
            catch
            {
                result.Code = Code.CodeEnum.Tost.GetValue();
                result.Message = "获取商场数据异常";
                return result;
            }
            result.Data = ChangeItem(moduleItem, isDetail: true, isUseBlockMap: isUseBlockMap, mallItem: mallModel, shopList: shopList);
            return result;
        }
        #endregion

        #region 查询服务详情-组件使用
        /// <summary>
        /// 查询服务详情-组件使用
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallModuleItemResponse> GetModule(GetMallModuleItemRequest request)
        {
            var result = new MallModuleItemResponse();
            result.Data = new MallModuleItem();
            #region 参数判断
            if (request == null || request.MallID < 1 || request.ItemID < 1)
            {
                result.Code = Code.CodeEnum.Tost.GetValue();
                result.Message = "参数错误";
                return result;
            }
            var moduleItem = await serviceModuleRepo.GetAsync(request.ItemID);
            if (moduleItem == null || moduleItem.ID < 1)
            {
                result.Code = Code.CodeEnum.Tost.GetValue();
                result.Message = "查询服务错误";
                return result;
            }
            if (moduleItem.MallID != request.MallID)
            {
                result.Code = Code.CodeEnum.Tost.GetValue();
                result.Message = "服务商场不匹配";
                return result;
            }
            #endregion
            var isUseBlockMap = false; // 是否使用街区地图 20240704 调整为“街区楼层配置”处，是否存在街区楼层
            var mallModel = new Mc.Mall.Service.ContractModel.MallInfoModel();
            var shopList = new List<Mc.Mall.Service.ContractModel.ShopInfoModel>();
            #region 通Mall.service获取商场数据
            try
            {
               /* var mallConfigResult = Mc.Mall.Client.APIClient.GetInstance.GetMallConfig(new Mall.Service.ContractModel.GetMallConfigRequest()
                {
                    MallID = request.MallID
                });
                if (mallConfigResult != null && mallConfigResult.Code == 1 && mallConfigResult.Data != null)
                {
                    isUseBlockMap = mallConfigResult.Data.IsUseBlockMap;
                }*/
                var mallResult = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest()
                {
                    MallID = request.MallID
                });
                if (mallResult != null && mallResult.Code == 1 && mallResult.Data != null)
                {
                    mallModel = mallResult.Data;

                    if (mallModel.BlockList != null && mallModel.BlockList.Count > 0)
                    {
                        if (mallModel.BlockList.Exists(x => x.FloorList != null && x.FloorList.Count > 0))
                        {
                            isUseBlockMap = true; // 说明有配置街区，并且存在街区下面有楼层
                        }
                    }
                }
                else
                {
                    result.Code = Code.CodeEnum.Tost.GetValue();
                    result.Message = "获取商场配置错误";
                    return result;
                }
                var shopResult = Mc.Mall.Client.APIClient.GetInstance.GetShopList(new Mall.Service.ContractModel.GetShopListRequest()
                {
                    MallID = request.MallID
                });
                if (shopResult != null && shopResult.Code == 1 && shopResult.Data != null)
                {
                    shopList = shopResult.Data;
                }
            }
            catch
            {
                result.Code = Code.CodeEnum.Tost.GetValue();
                result.Message = "获取商场数据异常";
                return result;
            }
            #endregion

            result.Data = ChangeModuleItem(item: moduleItem, isUseBlockMap: isUseBlockMap, mallItem: mallModel, shopList: shopList);

            return result;
        }
        #endregion

        #region 内部

        #region 组件数据内部转换
        private MallModuleItem ChangeModuleItem(ServiceModule item, bool isUseBlockMap = false, Mc.Mall.Service.ContractModel.MallInfoModel mallItem = null,
            List<Mc.Mall.Service.ContractModel.ShopInfoModel> shopList = null)
        {
            var model = new MallModuleItem()
            {
                ItemID = item.ID,
                Name = item.Title,
                Icon = item.TitleImage,
            };
            #region 获取联系方式
            if (item.ServiceLineList != null && item.ServiceLineList.Count > 0)
            {
                foreach (var lineItem in item.ServiceLineList)
                {
                    model.ServiceLineItems.Add(new ServiceLineItem()
                    {
                        CallNum = lineItem.CallNum
                    });
                }
            }
            #endregion

            #region 拼接位置信息
            if (item.LocationList != null && item.LocationList.Count > 0)
            {
                if (isUseBlockMap)
                {
                    if (item.LocationList.Exists(x => !x.BlockID.HasValue))
                    {
                        return model;
                    }
                    else
                    {
                        // 获取配置位置得街区数据
                        var blockIdList = item.LocationList.Select(o => o.BlockID.Value).ToList();
                        if (mallItem.BlockList != null && mallItem.BlockList.Count > 0)
                        {
                            // 配置的楼层数据
                            var shopFloorIdList = item.LocationList.Select(o => o.FloorID).Distinct().ToList();
                            model.LocationModels = GetModelByBlock(locationItems: item.LocationList, blocks: mallItem.BlockList, shopList: shopList, floorItems: mallItem.FloorList);
                        }
                    }
                }
                else
                {
                    if (mallItem.FloorList != null && mallItem.FloorList.Count > 0)
                    {
                        var shopFloorIdList = item.LocationList.Select(o => o.FloorID).Distinct().ToList();
                        model.LocationModels = GetModelByFloor(locationItems: item.LocationList, floorItems: mallItem.FloorList, shopList: shopList);
                    }
                }
            }
            #endregion

            return model;
        }
        #endregion

        #region 数据转换
        private GetMallServiceModulesItem ChangeItem(ServiceModule item, bool isDetail = false, bool isUseBlockMap = false, Mc.Mall.Service.ContractModel.MallInfoModel mallItem = null,
            List<Mc.Mall.Service.ContractModel.ShopInfoModel> shopList = null)
        {
            var model = new GetMallServiceModulesItem()
            {
                ItemID = item.ID,
                Name = item.Title,
                Icon = item.TitleImage,
                Remark = item.DetailDesc + item.ListDesc,
                Photo = item.DetailImage,
                ServiceLineItems = new List<ServiceLineItem>(),
                LocationItems = new List<LocationItem>(),
                IsUseBlock = false,
                IsUseFloor = false,
                FloorItems = new List<FloorItem>(),
                BlockModels = new List<GetBlockModel>()
            };
            if (isDetail)
            {
                model.RelatedServiceType = item.RelatedServiceType.GetValue();
                if (string.IsNullOrEmpty(item.RelatedServiceContent))
                {
                    model.RelatedServiceType = 0;
                }
                model.RelatedServiceContent = item.RelatedServiceContent;
                if (item.ServiceLineList != null && item.ServiceLineList.Count > 0)
                {
                    foreach (var lineItem in item.ServiceLineList)
                    {
                        model.ServiceLineItems.Add(new ServiceLineItem()
                        {
                            CallNum = lineItem.CallNum
                        });
                    }
                }
                if (item.LocationList != null && item.LocationList.Count > 0)
                {
                    if (isUseBlockMap)
                    {
                        if (item.LocationList.Exists(x => !x.BlockID.HasValue))
                        {
                            return model;
                        }
                        else
                        {
                            model.IsUseBlock = true;
                            model.IsUseFloor = true;
                            var blockIdList = item.LocationList.Select(o => o.BlockID.Value).ToList();
                            if (mallItem.BlockList != null && mallItem.BlockList.Count > 0)
                            {
                                var shopFloorIdList = item.LocationList.Select(o => o.FloorID).Distinct().ToList();
                                model.BlockModels = CombindBlockFloorList(mallItem.BlockList, blockIdList, shopFloorIdList);
                            }
                        }
                    }
                    else
                    {
                        model.IsUseFloor = true;
                        if (mallItem.FloorList != null && mallItem.FloorList.Count > 0)
                        {
                            var shopFloorIdList = item.LocationList.Select(o => o.FloorID).Distinct().ToList();
                            model.FloorItems = CombindFloors(mallItem.FloorList, shopFloorIdList);
                        }
                    }
                    foreach (var locationItem in item.LocationList)
                    {
                        if (model.IsUseBlock)
                        {
                            if (model.BlockModels == null || model.BlockModels.Count < 1)
                            {
                                model.IsUseBlock = false;
                                model.IsUseFloor = false;
                                model.LocationItems = new List<LocationItem>();
                                break;
                            }
                            else
                            {
                                model.LocationItems.Add(CombindFloorLocationInfo(locationItem, model, shopList, true));
                            }
                        }
                        else
                        {
                            if (model.IsUseFloor)
                            {
                                model.LocationItems.Add(CombindFloorLocationInfo(locationItem, model, shopList));
                            }
                        }
                    }
                }
            }
            return model;
        }
        #endregion

        #region 拼接楼层
        /// <summary>
        /// 拼接楼层
        /// </summary>
        /// <param name="floorItems"></param>
        /// <returns></returns>
        private List<FloorItem> CombindFloors(List<Mc.Mall.Service.ContractModel.Floor> floorItems, List<int?> floorsIdList)
        {
            var floors = new List<FloorItem>();
            floorItems = floorItems.OrderBy(x => x.ID).ToList();
            foreach (var floorItem in floorItems)
            {
                if (floorsIdList.Contains(floorItem.ID))
                {
                    floors.Add(new FloorItem()
                    {
                        ID = floorItem.ID,
                        Name = floorItem.Name
                    });
                }
            }
            return floors;
        }
        #endregion

        #region 拼接街区楼层配置
        /// <summary>
        ///拼接街区楼层配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public List<GetBlockModel> CombindBlockFloorList(List<Mc.Mall.Service.ContractModel.Block> blocks, List<int> blockIDList, List<int?> floorsIdList)
        {
            var list = new List<GetBlockModel>();
            blocks = blocks.OrderBy(x => x.ID).ToList();
            foreach (var blockItem in blocks)
            {
                if (blockIDList.Contains(blockItem.ID))
                {
                    var blockModel = new GetBlockModel()
                    {
                        ID = blockItem.ID,
                        Name = blockItem.Name,
                        FloorItems = new List<FloorItem>()
                    };
                    if (blockItem.FloorList != null && blockItem.FloorList.Count > 0)
                    {
                        var blockFloorList = blockItem.FloorList.OrderBy(x => x.ID).ToList();
                        foreach (var blockFloorItem in blockFloorList)
                        {
                            if (floorsIdList.Contains(blockFloorItem.ID))
                            {
                                blockModel.FloorItems.Add(new FloorItem()
                                {
                                    ID = blockFloorItem.ID,
                                    Name = blockFloorItem.Name                                    
                                });
                            }
                        }
                    }
                    list.Add(blockModel);
                }
            }
            return list;
        }

        #endregion

        #region 拼接楼层位置信息
        /// <summary>
        /// 拼接楼层位置信息
        /// </summary>
        /// <param name="locationItem"></param>
        /// <param name="model"></param>
        /// <param name="shopList"></param>
        /// <returns></returns>
        private LocationItem CombindFloorLocationInfo(Location locationItem, GetMallServiceModulesItem model, List<ShopInfoModel> shopList, bool isUseBlock = false)
        {
            var floorName = "";
            if (locationItem.FloorID.HasValue)
            {
                if (!isUseBlock)
                {
                    var floorEn = model.FloorItems.Find(x => x.ID == locationItem.FloorID.Value);
                    if (floorEn != null)
                    {
                        floorName = floorEn.Name;
                    }
                }
                else
                {
                    if (model.BlockModels != null && model.BlockModels.Count > 0)
                    {
                        foreach (var bItem in model.BlockModels)
                        {
                            if (bItem.FloorItems != null && bItem.FloorItems.Count > 0)
                            {
                                var foor = bItem.FloorItems.Find(x => x.ID == locationItem.FloorID);
                                if (foor != null)
                                {
                                    floorName = foor.Name;
                                }
                            }
                        }
                    }
                }
            }
            var locationItemModel = new LocationItem()
            {
                FrontTitle = locationItem.FrontTitle,
                BlockID = !isUseBlock ? "" : (locationItem.BlockID.HasValue ? locationItem.BlockID.Value + "" : ""),
                FloorID = locationItem.FloorID.HasValue ? locationItem.FloorID.Value + "" : "",
                FloorName = floorName,
                Facility = locationItem.Facility
            };
            if (shopList != null && locationItem.SetType == 1 && locationItem.ShopID.HasValue)
            {
                var shopEn = shopList.Find(x => x.ShopID == locationItem.ShopID.Value);
                if (shopEn != null && shopEn.ShopFloorList != null && shopEn.ShopFloorList.Count > 0)
                {
                    var shopFloor = shopEn.ShopFloorList.Find(x => x.InnerLocationX > 0 && x.InnerLocationY > 0);
                    if (shopFloor != null)
                    {
                        locationItemModel.InnerLocationX = shopFloor.InnerLocationX;
                        locationItemModel.InnerLocationY = shopFloor.InnerLocationY;
                        locationItemModel.IsHasLocationInfo = true;
                        locationItemModel.ShopID = shopEn.ShopID;
                    }
                }
            }
            return locationItemModel;
        }
        #endregion


        #region 组件拼接

        #region 有街区
        private List<LocationModel> GetModelByBlock(List<Location> locationItems, List<Mc.Mall.Service.ContractModel.Block> blocks, List<ShopInfoModel> shopList, List<Mc.Mall.Service.ContractModel.Floor> floorItems)
        {
            var list = new List<LocationModel>();
            if (locationItems.Exists(x => !x.BlockID.HasValue) || locationItems.Exists(x => !x.FloorID.HasValue))
            {
                return list;
            }
            locationItems = locationItems.OrderBy(x => x.FloorID).ToList();
            // 由于前端是根据楼层展示 所以用楼层分组
            var locationGroup = locationItems.GroupBy(x => x.FloorID);
            foreach (var item in locationGroup)
            {
                bool isAdd = false;
                var model = new LocationModel()
                {
                    FloorID = item.Key.Value,
                    LocationModelItems = new List<LocationModelItem>()
                };
                var floorName = "";
                if (floorItems != null && floorItems.Count > 0)
                {
                    var floorEn = floorItems.Find(x => x.ID == item.Key.Value);
                    if (floorEn != null)
                    {
                        floorName = floorEn.Name;
                    }
                }
                var groupList = item.ToList().OrderBy(x => x.BlockID).ToList();
                foreach (var block in groupList)
                {
                    var blockModel = blocks.Find(x => x.ID == block.BlockID.Value);
                    if (blockModel == null || blockModel.FloorList == null || blockModel.FloorList.Count < 1)
                        continue;
                    else
                    {
                        if (!string.IsNullOrEmpty(floorName))
                        {
                            model.FloorName = floorName;
                            model.LocationModelItems.Add(GetItemByBlock(blockName: blockModel.Name, locationItem: block, floorID: model.FloorID, floorName: floorName, shopList: shopList));
                            isAdd = true;
                        }
                        else
                        {
                            var floor = blockModel.FloorList.Find(x => x.ID == model.FloorID);
                            if (floor == null)
                                continue;
                            else
                            {
                                model.FloorName = floor.Name;
                                model.LocationModelItems.Add(GetItemByBlock(blockName: blockModel.Name, locationItem: block, floorID: model.FloorID, floorName: floor.Name, shopList: shopList));
                                isAdd = true;
                            }
                        }
                    }
                }
                if (isAdd)
                    list.Add(model);
            }
            return list;
        }
        #endregion

        #region 无街区
        private List<LocationModel> GetModelByFloor(List<Location> locationItems, List<Mc.Mall.Service.ContractModel.Floor> floorItems, List<ShopInfoModel> shopList)
        {
            var list = new List<LocationModel>();
            if (locationItems.Exists(x => !x.FloorID.HasValue))
            {
                return list;
            }
            locationItems = locationItems.OrderBy(x => x.FloorID).ToList();
            // 由于前端是根据楼层展示 所以用楼层分组
            var locationGroup = locationItems.GroupBy(x => x.FloorID);
            foreach (var item in locationGroup)
            {
                bool isAdd = false;
                var model = new LocationModel()
                {
                    FloorID = item.Key.Value,
                    LocationModelItems = new List<LocationModelItem>()
                };
                foreach (var block in item.ToList())
                {
                    var floor = floorItems.Find(x => x.ID == block.FloorID);
                    if (floor == null)
                        continue;
                    else
                    {
                        model.FloorName = floor.Name;
                        model.LocationModelItems.Add(GetItemByBlock(blockName: "", locationItem: block, floorID: model.FloorID, floorName: floor.Name, shopList: shopList));
                        isAdd = true;
                    }
                }
                if (isAdd)
                {
                    list.Add(model);
                }
            }
            return list;
        }
        #endregion

        #endregion

        #region 拼接组件的位置信息
        /// <summary>
        /// 拼接组件的位置信息
        /// </summary>
        /// <param name="blockName">街区</param>
        /// <param name="locationItem">位置信息</param>
        /// <param name="floorID">楼层ID</param>
        /// <param name="floorName">楼层名称</param>
        /// <param name="shopList">商场商户信息集合</param>
        /// <returns></returns>
        private LocationModelItem GetItemByBlock(string blockName, Location locationItem, int floorID, string floorName, List<ShopInfoModel> shopList)
        {
            var model = new LocationModelItem()
            {
                BlockName = blockName,
                FloorID = floorID.ToString(),
                FloorName = floorName,
                FrontTitle = locationItem.FrontTitle,
                Facility = locationItem.Facility
            };
            if (shopList != null && locationItem.SetType == 1 && locationItem.ShopID.HasValue)
            {
                var shopEn = shopList.Find(x => x.ShopID == locationItem.ShopID.Value);
                if (shopEn != null && shopEn.ShopFloorList != null && shopEn.ShopFloorList.Count > 0)
                {
                    var shopFloor = shopEn.ShopFloorList.Find(x => x.InnerLocationX > 0 && x.InnerLocationY > 0);
                    if (shopFloor != null)
                    {
                        model.InnerLocationX = shopFloor.InnerLocationX;
                        model.InnerLocationY = shopFloor.InnerLocationY;
                        model.IsHasLocationInfo = true;
                        model.ShopID = shopEn.ShopID;
                    }
                }
            }
            return model;
        }
        #endregion


        #endregion
    }
}

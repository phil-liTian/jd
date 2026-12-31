using Mc.Content.Entity;
using Mc.Content.MP.Repository;

using Mc.Mall.Enum;
using Mc.Mall.Service.ContractModel;
using Mc.Mall.SharedRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.MP.Business
{
    /// <summary>
    /// 服务业务逻辑
    /// </summary>
    public class ServiceModuleBusiness
    {
        private static ServiceModuleRepo ServiceRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ServiceModuleRepo>();
            }
        }
        private static MapFacilityRepo FacilityRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MapFacilityRepo>();
            }
        }
        /// <summary>
        /// 获取商场的公共设施
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<List<Mc.Mall.Entity.MapFacility>> GetFacilityByMallID(long mallID)
        {
            return await FacilityRepo.GetByMallId(mallID);
        }
        /// <summary>
        /// 获取对象
        /// </summary>
        /// <returns></returns>
        public static async Task<ServiceModule> GetAsync(long id)
        {
            var result = await ServiceRepo.GetAsync(id);

            return result;
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        public static async Task<List<ServiceModule>> GetListAsync(long mallID)
        {
            var result = await ServiceRepo.GetListAsync(mallID);

            return result;
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <returns></returns>
        public static async Task<bool> InsertAsync(ServiceModule model)
        {
            return await ServiceRepo.InsertAsync(model);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <returns></returns>
        public static async Task<bool> UpdateAsync(ServiceModule model)
        {
            return await ServiceRepo.UpdateAsync(model);
        }

        /// <summary>
        /// 更改状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public static async Task<bool> ChangeStatus(long id, Status status)
        {
            var model = await GetAsync(id);
            if (model == null || model.Status == Status.Deleted)
            {
                throw new Exception("该服务模块不存在或已被删除");
            }
            
            var res = await ServiceRepo.ChangeStatus(id, status);
            
            return res;
        }
        /// <summary>
        /// 更改排序
        /// </summary>
        /// <param name="id"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        public static async Task ChangeSort(long id, int sort, string name = "")
        {
            await ServiceRepo.ChangeSort(id: id, mallId: 45, sort: sort,name:name);
        }

        #region 后端接口 -- 返回服务详情数据

        public async Task<Tuple<MallModuleItem, bool,string>> GetMallModuleItem(GetMallModuleItemRequest request)
        {
            if (request == null || request.MallID < 1 || request.ItemID < 1)
            {
                return ErrorMessBack(false, "参数错误");
            }
            var moduleItem = await ServiceRepo.GetAsync(request.ItemID);
            if (moduleItem == null || moduleItem.ID < 1)
            {
                return ErrorMessBack(false, "查询服务错误");
            }
            if (moduleItem.MallID != request.MallID)
            {
                return ErrorMessBack(false, "服务商场不匹配");
            }
            var isUseBlockMap = false; // 是否使用街区地图
            var mallModel = new Mc.Mall.Service.ContractModel.MallInfoModel();
            var shopList = new List<Mc.Mall.Service.ContractModel.ShopInfoModel>();
            try
            {
                var mallConfigResult = Mc.Mall.Client.APIClient.GetInstance.GetMallConfig(new Mall.Service.ContractModel.GetMallConfigRequest()
                {
                    MallID = request.MallID
                });
                if (mallConfigResult != null && mallConfigResult.Code == 1 && mallConfigResult.Data != null)
                {
                    isUseBlockMap = mallConfigResult.Data.IsUseBlockMap;
                }
                var mallResult = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest()
                {
                    MallID = request.MallID
                });
                if (mallResult != null && mallResult.Code == 1 && mallResult.Data != null)
                {
                    mallModel = mallResult.Data;
                }
                else
                {
                    return ErrorMessBack(false, "获取商场配置错误");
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
                return ErrorMessBack(false, "获取商场数据异常");
            }
             var model = ChangeModuleItem(item: moduleItem, isUseBlockMap: isUseBlockMap, mallItem: mallModel, shopList: shopList);
            return new Tuple<MallModuleItem, bool, string>(model, true, "");
        }

        #region 异常
        /// <summary>
        /// 返回错误信息
        /// </summary>
        /// <param name="isSuccess"></param>
        /// <param name="mess"></param>
        /// <returns></returns>
        private Tuple<MallModuleItem, bool,string> ErrorMessBack (bool isSuccess,string mess)
        {
            return new Tuple<MallModuleItem, bool, string>(new MallModuleItem(), isSuccess, mess);
        }

        #endregion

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
                            model.LocationModels = GetModelByBlock(locationItems: item.LocationList, blocks: mallItem.BlockList, shopList: shopList);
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

        #region 组件拼接

        #region 有街区
        private List<LocationModel> GetModelByBlock(List<Location> locationItems, List<Mc.Mall.Service.ContractModel.Block> blocks, List<ShopInfoModel> shopList)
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
                var groupList = item.ToList().OrderBy(x => x.BlockID).ToList();
                foreach (var block in groupList)
                {
                    var blockModel = blocks.Find(x => x.ID == block.BlockID.Value);
                    if (blockModel == null || blockModel.FloorList == null || blockModel.FloorList.Count < 1)
                        continue;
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
                FrontTitle = locationItem.FrontTitle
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

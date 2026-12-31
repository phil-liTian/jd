using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Repository;
using Mc.Mall.Service.ContractModel;
using Mc.Mall.Service.ContractModel.MallGroup;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service
{
    /// <summary>
    /// 标准版商场信息处理
    /// </summary>
    public class MallInfoService
    {
        #region 仓储
        private static MallRepo mallRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<MallRepo>(); }
        }
        private static MallApplyRepo mallApplyRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<MallApplyRepo>(); }
        }
        private static MallConfigRepo mallConfigRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<MallConfigRepo>(); }
        }

        private static ProjectConfigRepo projectConfigRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<ProjectConfigRepo>(); }
        }

        private static MallGroupRepo mallGroupRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<MallGroupRepo>(); }
        }
        private static MallSubGroupRepo mallSubGroupRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<MallSubGroupRepo>(); }
        }
        private static RegionRepo regionRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<RegionRepo>(); }
        }
        private static MaintenanceRepo maintenanceRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<MaintenanceRepo>(); }
        }


        #endregion

        /// <summary>
        /// 获取商场信息
        /// </summary>
        public static async Task<GetMallInfoResponse> GetMallInfo(GetMallInfoRequest request)
        {
            var res = new GetMallInfoResponse();

            //获取商场信息
            var mall = await mallRepo.GetAsync(t => t.ID == request.MallID && t.Status == Enum.Status.Normal);
            if (mall == null)
            {
                res.Code = 0;
                res.Message = "找不到商场信息";
                return res;
            }
            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);

            //组装返回的DTO
            var model = new MallInfoModel();
            model.MallID = request.MallID;
            model.MallName = mall.Name;
            model.MainID = mall.MainID;
            model.MallLogo = mall.Logo;
            model.BlockList = ModelConvertJson.ConvertModel<List<Mc.Mall.Entity.Block>, List<Mc.Mall.Service.ContractModel.Block>>(mall.BlockList);
            model.FloorList = ModelConvertJson.ConvertModel<List<Mc.Mall.Entity.Floor>, List<Mc.Mall.Service.ContractModel.Floor>>(mall.FloorList);
            model.Address = mall.Address;
            model.City = mall.City;

            model.ProvinceID = mall.ProvinceID;
            model.CityID = mall.CityID;
            model.DistrictID = mall.DistrictID;

            model.District = mall.District;
            model.Telphone = mall.Telphone;
            model.Status = (int)mall.Status;
            model.GroupID = mall.GroupID;
            model.CreateTime = mall.CreateTime;
            model.Creator = mall.Creator;
            model.CreatorID = mall.CreatorID;
            model.IsGroup = mallConfig != null ? mallConfig.IsGroup : false;
            model.Location = ModelConvertJson.ConvertModel<Mc.Mall.Entity.Loc, Mc.Mall.Service.ContractModel.Loc>(mall.Location);
            if (mallConfig != null && mallConfig.ProductModuleList != null && mallConfig.ProductModuleList.Count > 0)
            {
                var map = mallConfig.ProductModuleList.Where(x => x.ModuleCode == "Map").FirstOrDefault();
                if (map != null)
                {
                    model.IsSupMap = true;
                    var mapversion = mallConfig.ProductModuleList.Where(x => x.ParentID == map.ID).FirstOrDefault();
                    model.MapVersion = mapversion != null ? mapversion.ModuleCode : "";
                }
                else
                {
                    model.IsSupMap = false;
                    model.MapVersion = "";
                }
                var location = mallConfig.ProductModuleList.Where(x => x.ModuleCode == "Location").FirstOrDefault();
                if (location != null)
                {
                    model.IsSupLocation = true;
                    var locationversion = mallConfig.ProductModuleList.Where(x => x.ParentID == location.ID).FirstOrDefault();
                    model.LocationVersion = locationversion != null ? locationversion.ModuleCode : "";
                }
                else
                {
                    model.IsSupLocation = false;
                    model.LocationVersion = "";
                }
                var navigate = mallConfig.ProductModuleList.Where(x => x.ModuleCode == "Navigate").FirstOrDefault();
                if (navigate != null)
                {
                    model.IsSupNavi = true;
                    var navigateversion = mallConfig.ProductModuleList.Where(x => x.ParentID == navigate.ID).FirstOrDefault();
                    model.NaviVersion = navigateversion != null ? navigateversion.ModuleCode : "";
                }
                else
                {
                    model.IsSupNavi = false;
                    model.NaviVersion = "";
                }
            }
            else
            {
                model.IsSupMap = false;
                model.MapVersion = "";
                model.IsSupLocation = false;
                model.LocationVersion = "";
                model.IsSupNavi = false;
                model.NaviVersion = "";
            }

            var region = await regionRepo.GetAsync(t => t.Name == model.City && (t.Depth == 2) && t.Status == 1);
            if (region != null)
            {
                var provice = await regionRepo.GetAsync(t => t.ID == region.ParentID && t.Status == 1);
                if (provice != null)
                {
                    model.Province = provice.Name;
                }
            }

            //var model = new MallInfoModel()
            //{
            //    MallID = request.MallID,
            //    MallName = mall.Name,
            //    BlockList = ModelConvertJson.ConvertModel<List<Mc.Mall.Entity.Block>, List<Mc.Mall.Service.ContractModel.Block>>(mall.BlockList),
            //    FloorList = ModelConvertJson.ConvertModel<List<Mc.Mall.Entity.Floor>, List<Mc.Mall.Service.ContractModel.Floor>>(mall.FloorList),
            //    Address = mall.Address,
            //    City = mall.City,
            //    District = mall.District,
            //    Telphone = mall.Telphone,
            //    Status = (int)mall.Status,
            //    CreateTime = mall.CreateTime,
            //    Creator = mall.Creator,
            //    CreatorID = mall.CreatorID,
            //    IsGroup = mallConfig != null ? mallConfig.IsGroup : false,
            //    IsHaveMapRoute = mallConfig != null ? mallConfig.IsHaveMapRoute : false,
            //    IsSupWebNavi = mallConfig != null ? mallConfig.IsSupWebNavi : false,
            //};

            res.Data = model;

            return res;
        }

        /// <summary>
        /// 更新商场信息
        /// </summary>
        public static async Task<ResponseModel> UpdateMallInfo(UpdateMallInfoRequest request)
        {
            var res = new ResponseModel();

            var floorList = ModelConvertJson.ConvertModel<List<Mc.Mall.Service.ContractModel.Floor>, List<Mc.Mall.Entity.Floor>>(request.MallInfo.FloorList);
            await mallRepo.UpdateFloorList(request.MallInfo.MallID, floorList);

            return res;
        }

        /// <summary>
        /// 获取商场信息列表
        /// </summary>
        public static async Task<GetMallListResponse> GetMallList(GetMallListRequest request)
        {
            var res = new GetMallListResponse();

            //获取商场信息
            Enum.Status? status = null;
            if (request.Status.HasValue)
            {
                Enum.Status status0 = Enum.Status.Deleted;
                if (System.Enum.TryParse(request.Status.Value.ToString(), out status0))
                {
                    status = status0;
                }
            }
            var mallList = await mallRepo.GetList(request.MallIDList, request.City, status, request.Keywords, request.PageIndex, request.PageSize);

            //组装返回的DTO
            var modelList = new List<Mc.Mall.Service.ContractModel.MallInfoModel>();
            if (mallList != null)
            {
                List<long> mallIDList = new List<long>();
                mallIDList = mallList.Select(t => t.ID).ToList();
                var mallConfigList = await mallConfigRepo.GetListAsync(t => mallIDList.Contains(t.MallID));


                foreach (var t in mallList)
                {
                    var model = ModelConvertJson.ConvertModel<Mc.Mall.Entity.Mall, Mc.Mall.Service.ContractModel.MallInfoModel>(t);
                    model.MallID = t.ID;
                    model.MallName = t.Name;
                    if (mallConfigList != null)
                    {
                        var mallConfig = mallConfigList.FirstOrDefault(c => c.MallID == model.MallID);
                        if (mallConfig != null)
                        {
                            model.IsGroup = mallConfig.IsGroup;
                            model.IsHaveMapRoute = mallConfig.IsHaveMapRoute;
                            model.IsSupWebNavi = mallConfig.IsSupWebNavi;
                        }
                    }


                    if (!string.IsNullOrEmpty(t.Province))
                    {
                        model.Province = t.Province;
                    }
                    else
                    {
                        var region = await regionRepo.GetAsync(s => s.Name == model.City && s.Depth == 2 && s.Status == 1);
                        if (region != null)
                        {
                            var provice = await regionRepo.GetAsync(s => s.ID == region.ParentID && s.Status == 1);
                            if (provice != null)
                            {
                                model.Province = provice.Name;
                            }
                        }
                    }

                    modelList.Add(model);
                };
            }
            res.Data = modelList;

            return res;
        }

        /// <summary>
        /// 获取商场信息列表
        /// </summary>
        public static async Task<GetMallListExtResponse> GetMallListExt(GetMallListRequest request)
        {
            var res = new GetMallListExtResponse() { Data = new GetMallListModel() };
            var resList = await GetMallList(request);

            if (resList.Code != 1)
            {
                res.Code = resList.Code;
                res.Message = resList.Message;
                return res;
            }
            res.Data.List = resList.Data;

            Enum.Status? status = null;
            if (request.Status.HasValue)
            {
                Enum.Status status0 = Enum.Status.Deleted;
                if (System.Enum.TryParse(request.Status.Value.ToString(), out status0))
                {
                    status = status0;
                }
            }
            var count = await mallRepo.GetCount(request.MallIDList, request.City, status, request.Keywords, request.PageIndex, request.PageSize);
            res.Data.Count = count;

            return res;
        }
        /// <summary>
        /// 获取集团商场列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetGroupMallResponse> GetGroupMallList(GetGroupMallRequest request)
        {
            GetGroupMallResponse res = new GetGroupMallResponse();
            res.Data = new MallInfoSimpleModelList() { List = new List<MallInfoSimpleModel>() };
            if (request == null || (request.MallID == 0 && request.GroupID == 0))
            {
                return res;
            }
            List<Entity.Mall> malllist = new List<Entity.Mall>();
            if (request.GroupID != 0)
            {
                malllist = await mallRepo.GetListAsync(t => t.GroupID == request.GroupID && t.Status == Enum.Status.Normal, includeFieldExp: s => new { s.ID, s.GroupID, s.GroupName, s.Name, s.SubGroupID, s.SubGroupName, s.City, s.CityID, s.Location, s.Province, s.ProvinceID, s.District, s.DistrictID, s.Address });
            }
            else if (request.MallID != 0)
            {
                var mall = await mallRepo.GetAsync(t => t.ID == request.MallID && t.Status == Enum.Status.Normal);
                if (mall != null)
                {
                    malllist = await mallRepo.GetListAsync(t => t.GroupID == mall.GroupID && t.Status == Enum.Status.Normal, includeFieldExp: s => new { s.ID, s.GroupID, s.GroupName, s.Name, s.SubGroupID, s.SubGroupName, s.City, s.CityID, s.Location, s.Province, s.ProvinceID, s.District, s.DistrictID, s.Address });
                }
            }
            if (malllist != null && malllist.Count > 0)
            {
                res.Data.Count = malllist.Count;
                malllist.ForEach(t => res.Data.List.Add(new MallInfoSimpleModel() { GroupID = t.GroupID ?? 0, GroupName = t.GroupName, MallID = t.ID, SubGroupID = t.SubGroupID ?? 0, SubGroupName = t.SubGroupName, MallName = t.Name, City = t.City, CityID = t.CityID, Address = t.Address, Location = ModelConvertJson.ConvertModel<Mc.Mall.Entity.Loc, Mc.Mall.Service.ContractModel.Loc>(t.Location) }));
            }
            return res;
        }

        #region 根据商场ID获取ProjectConfigID
        /// <summary>
        /// 根据商场ID获取ProjectConfigID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<long>> GetProjectConfigID(GetProjectConfigIDRequest request)
        {
            var res = new ResponseModel<long>();
            var entity = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID));
            if (entity == null)
            {
                res.Code = 0;
                res.Message = "找不到配置信息";
                return res;
            }
            res.Data = entity.ID;
            return res;
        }

        /// <summary>
        /// 根据商场ID获取ProjectConfigID及MallIDList
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<GetProjectConfigModel>> GetProjectConfig(GetProjectConfigRequest request)
        {
            var res = new ResponseModel<GetProjectConfigModel>();
            var entity = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID));
            if (entity == null)
            {
                res.Code = 0;
                res.Message = "找不到配置信息";
                return res;
            }

            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
            res.Data = new GetProjectConfigModel()
            {
                IsGroup = mallConfig != null ? mallConfig.IsGroup : false,
                ProjectConfigID = entity.ID,
                MallIDList = entity.IDList
            };
            return res;
        }
        #endregion

        /// <summary>
        /// 获取所有集团列表及其下的商场列表
        /// </summary>
        /// <returns></returns>
        public static async Task<AllGroupMallModel> GetAllGroupMallList()
        {
            AllGroupMallModel res = new AllGroupMallModel();
            var groupList = new List<GroupModel>();
            var allMallList = await mallRepo.GetListAsync(t => t.Status == Status.Normal && t.MallType == 1);
            var mallGroupList = await mallGroupRepo.GetListAsync(x => x.Status == Status.Normal);
            if (mallGroupList != null && mallGroupList.Count > 0)
            {
                foreach (var mallGroup in mallGroupList)
                {
                    var groupMallList = new List<GroupMallModel>();
                    var mallList = allMallList.Where(t => t.GroupID == mallGroup.ID).ToList();
                    if (mallList != null && mallList.Count > 0)
                    {
                        mallList.ForEach(t => groupMallList.Add(new GroupMallModel()
                        {
                            MallID = t.ID,
                            MallName = t.Name
                        }));

                        var groupModel = new GroupModel()
                        {
                            GroupID = mallGroup.ID,
                            GroupName = mallGroup.Name,
                            GroupMallList = groupMallList
                        };
                        groupList.Add(groupModel);
                    }
                }

            }
            //取不是集团的商场 为“其他”分组
            var list = await mallRepo.GetListAsync(t => (t.GroupID == null || t.GroupID == 0) && t.Status == Status.Normal);
            if (list != null && list.Count > 0)
            {
                var groupMallList = new List<GroupMallModel>();
                list.ForEach(t => groupMallList.Add(new GroupMallModel()
                {
                    MallID = t.ID,
                    MallName = t.Name
                }));

                var groupModel = new GroupModel()
                {
                    GroupID = -1,
                    GroupName = "其他",
                    GroupMallList = groupMallList
                };
                groupList.Add(groupModel);

            }
            res.GroupList = groupList;

            return res;
        }

        /// <summary>
		/// 获取所有商场列表(下拉列表)
		/// </summary>
		/// <returns></returns>
		public static async Task<GetAllMallListResponse> GetAllMallList(int getMallType = 0)
        {
            GetAllMallListResponse res = new GetAllMallListResponse();
            var mallListModel = new List<AllMallListModel>();

            var mallList = await mallRepo.GetAllMallList(getMallType);
            mallList.ForEach(t => mallListModel.Add(
                new AllMallListModel()
                {
                    MallID = t.ID,
                    MallName = t.Name,
                    Status = t.Status
                }));

            res.Data = mallListModel;

            return res;
        }

        /// <summary>
        /// 创建商场工单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetMallApplicationResponse> CreateMallApplication(MallApplicationModel request)
        {
            var res = new GetMallApplicationResponse();
            res.Data = new GetMallApplication();
            if (string.IsNullOrEmpty(request.MallName))
            {
                res.Code = -1;
                res.Message = "商场名称不能为空";
                return res;
            }
            var oldmall = await mallRepo.GetAsync(t => t.Name == request.MallName);
            if (oldmall != null && oldmall.ID > 0)
            {
                res.Code = 3;
                res.Message = "该商场名称已存在";
                res.Data.MallID = oldmall.ID;
                return res;
            }
            //1.创建商场(删除状态)
            Entity.Mall mall = new Entity.Mall()
            {
                Name = request.MallName,
                Status = Status.Deleted,
                PrivateCRMMallID = request.PrivateCRMMallID,
                MainID = request.MainID,
                MallType = 1,
                Creator = request.Creator,
                CreatorID = request.CreatorID,
            };
            await mallRepo.InsertAsync(mall);

            //2.创建商场申请表
            MallApply apply = new MallApply()
            {
                MallID = mall.ID,
                MallName = mall.Name,
                MallType = 1,
                ApplyState = ApplyState.Reject,
                ApplyTime = DateTime.Now,
                Applyer = request.Creator,
                ApplyerID = request.CreatorID,
            };
            await mallApplyRepo.InsertAsync(apply);
            res.Data.MallID = mall.ID;

            return res;
        }

        /// <summary>
        /// 同步维保信息
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> UpdateMaintenanceInfo()
        {
            var res = new ResponseModel();

            var maintenance = await maintenanceRepo.GetListAsync(t => t.MallType == 1);
            if (maintenance != null && maintenance.Count > 0)
            {
                foreach (var item in maintenance)
                {
                    await mallRepo.UpdateMaintenanceInfo(item);

                }
            }

            return res;
        }


        /// <summary>
        /// 获取商场基础信息
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel<List<MallSimpleModel>>> GetMallSimpleListByIds(List<long> IdList)
        {
            var result = new ResponseModel<List<MallSimpleModel>>
            {
                Code = 1,
                Data = new List<MallSimpleModel>()
            };
            if (IdList != null && IdList.Count > 0)
            {
                try
                {
                    var mallList = await mallRepo.GetMallSimpleListByIds(IdList);
                    foreach (var mall in mallList)
                    {

                        result.Data.Add(new MallSimpleModel
                        {
                            City = mall.City,
                            ENName = mall.ENName,
                            ID = mall.ID,
                            Logo = mall.Logo,
                            Name = mall.Name,
                            PrivateCRMMallID = mall.PrivateCRMMallID,
                            Telphone = mall.Telphone,
                            //MainID = mall.MainID
                        });
                    }
                }
                catch (Exception ex)
                {
                    Log.Log4Helper.GetInstance.Error_Sys(ex.Message, ex);
                    result.Code = -1;
                    result.Message = ex.Message;
                    return result;
                }
            }
            return result;
        }

        /// <summary>
        /// 获取集团基础信息
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel<List<MallGroupSimpleModel>>> GetMallGroupSimpleListByIds(List<long> IdList)
        {
            var result = new ResponseModel<List<MallGroupSimpleModel>>
            {
                Code = 1,
                Data = new List<MallGroupSimpleModel>()
            };
            if (IdList != null || IdList.Count > 0)
            {
                try
                {
                    var mallList = await mallGroupRepo.GetMallGroupSimpleListByIds(IdList);
                    result.Data = Mc.Util.ModelConverter.ConvertObject<List<Entity.MallGroup>, List<MallGroupSimpleModel>>(mallList);
                }
                catch (Exception ex)
                {
                    Log.Log4Helper.GetInstance.Error_Sys(ex.Message, ex);
                    result.Code = -1;
                    result.Message = ex.Message;
                    return result;
                }
            }
            return result;
        }

        public static async Task<GetMallInfoListResponse> GetMallInfoList(GetMallInfoListRequest request)
        {
            var res = new GetMallInfoListResponse();

            if (string.IsNullOrEmpty(request.MainID) && !request.GroupID.HasValue && !request.PrivateCRMMallID.HasValue)
            {
                res.Code = 0;
                res.Message = "请输入入参，入参三选一";
                return res;
            }
            var modelList = new List<Mc.Mall.Service.ContractModel.MallModel>();

            var mallList = await mallRepo.GetListByID(request.GroupID, request.MainID, request.PrivateCRMMallID);
            if (mallList != null && mallList.Count > 0)
            {
                foreach (var item in mallList)
                {
                    var model = new Mc.Mall.Service.ContractModel.MallModel()
                    {
                        MallID = item.ID,
                        MallName = item.Name,
                        GroupID = item.GroupID,
                        PrivateCRMMallID = item.PrivateCRMMallID,
                        Status = item.Status
                    };
                    modelList.Add(model);
                }
            }

            res.Data = modelList;

            return res;
        }

        /// <summary>
        /// 获取所有集团 返回简略信息
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel<List<MallGroupBriefModel>>> GetAllMallGroup()
        {
            var list = await mallGroupRepo.GetAllMallGroup();
            var data = Mc.Util.ModelConverter.ConvertObject<List<Entity.MallGroup>, List<MallGroupBriefModel>>(list);
            return new ResponseModel<List<MallGroupBriefModel>>
            {
                Code = 1,
                Data = data
            };
        }
        /// <summary>
        /// 根据集团ID获取集团下所有商场
        /// </summary>
        /// <param name="groupIds">集团ID列表</param>
        /// <returns></returns>
        public static async Task<ResponseModel<List<MallBriefModel>>> GetAllMallByGroupID(GetAllMallByGroupIDRequest request)
        {
            if (request == null || request.GroupIDList == null || request.GroupIDList.Count == 0)
            {
                return new ResponseModel<List<MallBriefModel>>
                {
                    Code = (int)Code.CodeEnum.ParamsError,
                    Message = Code.CodeEnum.ParamsError.Description()
                };
            }
            var list = await mallRepo.GetAllMallByGroupID(request.GroupIDList);
            var data = Mc.Util.ModelConverter.ConvertObject<List<Entity.Mall>, List<MallBriefModel>>(list);
            return new ResponseModel<List<MallBriefModel>>
            {
                Code = 1,
                Data = data
            };
        }
    }
}

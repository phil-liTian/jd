using Mc.Promotion.Repository;
using Mc.Promotion.Service.ContractModel;
using System.Collections.Generic;
using System.Linq;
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
        private static MallConfigRepo mallConfigRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<MallConfigRepo>(); }
        }

        private static ProjectConfigRepo projectConfigRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<ProjectConfigRepo>(); }
        }
        #endregion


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
            var modelList = new List<MallInfoModel>();
            if (mallList != null)
            {
                List<long> mallIDList = new List<long>();
                mallIDList = mallList.Select(t => t.ID).ToList();
                var mallConfigList = await mallConfigRepo.GetListAsync(t => mallIDList.Contains(t.MallID));

                mallList.ForEach(t =>
                {
                    var model = ModelConvertJson.ConvertModel<Entity.Mall, MallInfoModel>(t);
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
                    modelList.Add(model);
                });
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

            if(resList.Code!=1)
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

        #region 根据商场ID获取ProjectConfigID
        /// <summary>
        /// 根据商场ID获取ProjectConfigID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<long>> GetProjectConfigID(GetProjectConfigIDRequest request)
        {
            var res = new ResponseModel<long>();
            var entity = await projectConfigRepo.GetAsync(t=>t.IDList.Contains(request.MallID));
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
    }
}

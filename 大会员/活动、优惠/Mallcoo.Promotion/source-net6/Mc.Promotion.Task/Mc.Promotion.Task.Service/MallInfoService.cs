using Mc.Promotion.Service.ContractModel;
using Mc.Promotion.TaskCore.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Service
{
    /// <summary>
    /// 商场信息
    /// </summary>
    public class MallInfoService
    {
        #region 仓储与构造
        private MallRepo mallRepo;
        private MallConfigRepo mallConfigRepo;
        public MallInfoService(MallRepo mallRepo, MallConfigRepo mallConfigRepo)
        {
            this.mallRepo = mallRepo;
            this.mallConfigRepo = mallConfigRepo;
        }
        #endregion

        public async Task<GetMallListResponse> GetMallList(GetMallListRequest request)
        {
            var res = new GetMallListResponse();

            //获取商场信息
            Mc.Mall.Enum.Status? status = null;
            
            if (request.Status.HasValue)
            {
                Mc.Mall.Enum.Status status0 = Mc.Mall.Enum.Status.Deleted;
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
                    var model = ModelConvertJson.ConvertModel<Mc.Mall.Entity.Mall, MallInfoModel>(t);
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
    }
}

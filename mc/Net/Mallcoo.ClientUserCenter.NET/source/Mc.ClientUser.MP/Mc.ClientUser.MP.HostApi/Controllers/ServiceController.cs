using Mc.ClientUser.Repository.MallBase;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.Mall.Entity;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using MongoDB.Repository;

namespace Mc.ClientUser.MP.HostApi.Controllers
{
    public class ServiceController : Controller
    {

        private RegionRepo regionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RegionRepo>();
            }
        }


        /// <summary>
        /// 根据上一级获取指定的区域列表
        /// </summary>     
        /// <param name="parentId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetRegionListByParentIDReponse> GetRegionListByParentId(GetRegionListByParentIDRequest request)
        {
            List<RegionMPModel> mpList = new List<RegionMPModel>();
            if (request.ParentID> 0)
            {
                var slist = await regionRepo.GetListAsync(x => x.ParentID == request.ParentID && x.Status == 1, null, t => t.ID);
                var list = slist.ToList();

                mpList = ModelConverter.ConvertObject<List<Region>, List<RegionMPModel>>(list);
            }

            return new GetRegionListByParentIDReponse() { Data=new RegionMPModelList() { List = mpList, TotalCount = mpList.Count } };
        }

        /// <summary>
        /// 获取会员开卡字段
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallCardFieldsSettingResponse> MallCardFieldsSettingGetAll()
        {
            return await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardFieldsSettingAsync();
        }

    }
}
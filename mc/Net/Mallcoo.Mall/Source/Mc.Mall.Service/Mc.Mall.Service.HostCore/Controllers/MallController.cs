using Mc.Mall.Service.ContractModel;
using Mc.Mall.Service.ContractModel.MallGroup;
using Mc.Mall.Service.HostCore.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Mall.Service.HostCore.Controllers
{
    [TracingLog]
    public class MallController : BaseApiController
    {
        /// <summary>
        /// 获取商场信息
        /// </summary>
        [HttpPost]
        public Task<GetMallInfoResponse> GetMallInfo(GetMallInfoRequest request)
        {
            return MallInfoService.GetMallInfo(request);
        }

        /// <summary>
        /// 更新商场信息
        /// </summary>
        [HttpPost]
        public Task<ResponseModel> UpdateMallInfo(UpdateMallInfoRequest request)
        {
            return MallInfoService.UpdateMallInfo(request);
        }
        /// <summary>
        /// 获取商场信息列表
        /// </summary>
        [HttpPost]
        public Task<GetMallListResponse> GetMallList(GetMallListRequest request)
        {
            return MallInfoService.GetMallList(request);
        }

        /// <summary>
        /// 获取商场信息列表
        /// </summary>
        [HttpPost]
        public Task<GetMallListExtResponse> GetMallListExt(GetMallListRequest request)
        {
            return MallInfoService.GetMallListExt(request);
        }

        /// <summary>
        /// 获取集团商场列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetGroupMallResponse> GetGroupMallList(GetGroupMallRequest request)
        {
            return await MallInfoService.GetGroupMallList(request);
        }

        /// <summary>
        /// 获取所有集团商场及集团下的商场列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<AllGroupMallModel> GetAllGroupMallList()
        {
            return await MallInfoService.GetAllGroupMallList();
        }

        /// <summary>
        /// 获取所有商场列表(下拉列表)
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetAllMallListResponse> GetAllMallList(int getMallType = 0)
        {
            return await MallInfoService.GetAllMallList(getMallType);
        }

        /// <summary>
        /// 商场ID列表获取商场基础信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<MallSimpleModel>>> GetMallSimpleListByIds(List<long> IdList)
        {
            return await MallInfoService.GetMallSimpleListByIds(IdList);
        }

        /// <summary>
        /// 集团ID列表获取集团基础信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<MallGroupSimpleModel>>> GetMallGroupSimpleListByIds(List<long> IdList)
        {
            return await MallInfoService.GetMallGroupSimpleListByIds(IdList);
        }

        /// <summary>
        /// 获取所有集团 返回简略信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<MallGroupBriefModel>>> GetAllMallGroup()
        {
            return await MallInfoService.GetAllMallGroup();
        }

        /// <summary>
        /// 根据集团ID获取集团下所有商场 返回简略信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<MallBriefModel>>> GetAllMallByGroupID(GetAllMallByGroupIDRequest request)
        {
            return await MallInfoService.GetAllMallByGroupID(request);
        }

        #region 根据商场ID获取ProjectConfigID
        /// <summary>
        /// 根据商场ID获取ProjectConfigID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<ResponseModel<long>> GetProjectConfigID(GetProjectConfigIDRequest request)
        {
            return MallInfoService.GetProjectConfigID(request);
        }

        /// <summary>
        /// 根据商场ID获取ProjectConfigID及MallIDList
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<ResponseModel<GetProjectConfigModel>> GetProjectConfig(GetProjectConfigRequest request)
        {
            return MallInfoService.GetProjectConfig(request);
        }
        #endregion

        #region 业态列表

        /// <summary>
        /// 业态列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<GetMallCateListResponse> GetMallCategoryList(GetMallCateListRequest request)
        {
            return MallCategoryService.GetList(request);
        }
        /// <summary>
        /// 更新业态
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UpdateMallCategoryList(UpdateMallCategoryListRequest request)
        {
            return await MallCategoryService.UpdateMallCategoryList(request);
        }

        /// <summary>
        /// 获取业态列表V2
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetMallCateListV2Response> GetMallCategoryListV2(GetMallCateListV2Request request)
        {
            return await MallCategoryService.GetMallCategoryList(request);
        }

        /// <summary>
        /// 新增业态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns
        [HttpPost]
        public async Task<InsertMallCateResponse> InsertMallCategory(InsertMallCateRequest request)
        {
            HangMoment();//防止并发新增的时候取同样的code
            return await MallCategoryService.InsertMallCategory(request);
        }

        /// <summary>
        /// 编辑业态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UpdateMallCateResponse> UpdateMallCategory(UpdateMallCateRequest request)
        {
            return await MallCategoryService.UpdateMallCategory(request);
        }

        #endregion

        /// <summary>
        /// 创建商场申请工单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetMallApplicationResponse> CreateMallApplication(MallApplicationModel request)
        {
            return await MallInfoService.CreateMallApplication(request);
        }

        /// <summary>
        /// 获取商场信息列表(根据主数据系统ID、集团ID、私有化CRM系统项目ID)
        /// </summary>
        [HttpPost]
        public Task<GetMallInfoListResponse> GetMallInfoList(GetMallInfoListRequest request)
        {
            return MallInfoService.GetMallInfoList(request);
        }

    }
}

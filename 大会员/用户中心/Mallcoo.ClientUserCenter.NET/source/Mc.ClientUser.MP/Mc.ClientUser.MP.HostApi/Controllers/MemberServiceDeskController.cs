using Mallcoo.PMS.Client;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.HostApi.Filters;
using Microsoft.AspNetCore.Mvc;
using Mc.ClientUser.MP.Service;
using Mc.ClientUser.Service.ContractModel.MPAPI;
using Mc.ClientUser.Service.ContractModel;

namespace Mc.ClientUser.MP.HostApi.Controllers
{
    [CheckMaint("XTSCOMS")]
    [MallPermission]
    public class MemberServiceDeskController : BaseApiController
    {
        [HttpPost]
        [CheckPermission(PermissionList.MemberServiceDeskShow)]
        public async Task<MemberSearchResponse> MemberSearch(MemberSearchRequest request)
        {
            return await MSDService.MemberSearch(request);
        }

        [HttpPost]
        [CheckPermission(PermissionList.MemberServiceDeskShow)]
        public async Task<TableSearchResponse> TableSearch(TableSearchRequest request)
        {
            return await MSDService.TableSearch(request);
        }

        #region 查询相关配置

        /// <summary>
        ///  获取【MallConfig】[含是否支持国际手机号，以及当前配置的国际手机号格式]
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MemberServiceDeskShow)]
        public async Task<MallConfigGetResponse> MallConfigGet(MallConfigGetRequest request)
        {
            return await MSDService.MallConfigGet(request);
        }

        /// <summary>
        /// 获取【积分调整】预设的备注
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MemberServiceDeskShow)]
        public async Task<BonusRemarkConfigGetResponse> BonusRemarkConfigGet(MallConfigGetRequest request)
        {
            return await MSDService.BonusRemarkConfigGet(request);
        }

        /// <summary>
        /// 获取项目下全部的【会员卡等级】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MemberServiceDeskShow)]
        public async Task<MemberCardConfigMPGetResponse> MemberCardConfigGet(MallConfigGetRequest request)
        {
            return await MSDService.MemberCardConfigGet(request);
        }

        /// <summary>
        /// 默认【升降级备注】获取接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MemberServiceDeskShow)]
        public async Task<GetGradeCommentConfigResponse> GetGradeCommentConfig(MallConfigGetRequest request)
        {
            return await MSDService.GetGradeCommentConfig(request);
        }


        #endregion

        /// <summary>
        /// 获取升级进度、降保级进度
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MemberServiceDeskShow)]
        public  async Task<GetMallCardUpDeConditionReponse> GetMallCardUpDeCondition(GetMallCardUpDeConditionRequest request)
        {
            return await MSDService.GetMallCardUpDeCondition(request);
        }

    }
}
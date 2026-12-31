using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Filters;
using Mallcoo.LiteApp.MP.Models;
using Mallcoo.LiteApp.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers.Api
{
    public class MemberApiController : BasicApiController
    {
        private MemberService memberService = new MemberService();

        /// <summary>
        /// 体验者管理
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<ExperienceManageModel>> ExperienceManage(ExperienceManageRequest request)
        {
            ResponseModel<ExperienceManageModel> result = new ResponseModel<ExperienceManageModel>()
            {
                Code = 1
            };
            await memberService.ExpManage(request.BindWechatId, request.UnBindWechatId, await GetMiniToken(request.AppId));
            return result;
        }

        /// <summary>
        /// 体验者管理
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<ExperienceManageModel>> AliExperienceManage(AliExperienceManageRequest request)
        {
            ResponseModel<ExperienceManageModel> result = new ResponseModel<ExperienceManageModel>()
            {
                Code = 1
            };
            await memberService.AliExpManage(request.BindAliId, request.Role, await GetAlipayMiniToken(request.AppId));
            return result;
        }

        /// <summary>
        /// 查询体验者列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<ExperienceListModel>> ExperienceList(ExperienceListRequest request)
        {
            ResponseModel<ExperienceListModel> result = new Models.ResponseModel<Models.ExperienceListModel>()
            {
                Code = 1,
                Data = new ExperienceListModel() { UserStrs = new List<string>() }
            };
            var list = await memberService.ExpList(await GetMiniToken(request.AppId));
            list.ForEach(l =>
            {
                result.Data.UserStrs.Add(l);
            });
            return result;
        }
    }
}
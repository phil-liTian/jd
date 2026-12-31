using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.MPUser;
using Mc.OpenPlatform.ClientApp.Service;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.MPUser.Controllers.V1
{
    /// <summary>
    /// 一年没有访问
    /// </summary>
    [Route("MpUser/v1")]
    public class MpUserController : BaseController
    {
        /// <summary>
        /// 后台用户服务
        /// </summary>
        //private static MpUserService _mpuserService = new MpUserService();

        ///// <summary>
        ///// 通过商场查询所有用户
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("GetList/ByMall/")]
        //public APIResponse<BasePageModel<MpUserModel>> GetListByMallAsync([FromBody] GetMpUserByMIDParam request)
        //{
        //    //获取基础信息
        //    var BasicInfo = GetBasicInfo();
        //    if (BasicInfo == null)
        //    {
        //        return ResponseBuilder.Create<BasePageModel<MpUserModel>>(Code.ClientCode.BasicInfoIsNull);
        //    }
        //    if (request == null || request.MallID <= 0)
        //    {
        //        return ResponseBuilder.Create<BasePageModel<MpUserModel>>(Code.ClientCode.ParamsError);
        //    }
        //    return _mpuserService.GetListByMallAsync(request.MallID, request.PageIndex, request.PageSize);
        //}
        ///// <summary>
        ///// 模糊搜索用户
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("Search")]
        //public APIResponse<List<MpUserSearchModel>> SearchUser([FromBody] SearchUserParam request)
        //{
        //    //获取基础信息
        //    var BasicInfo = GetBasicInfo();
        //    if (BasicInfo == null)
        //    {
        //        return ResponseBuilder.Create<List<MpUserSearchModel>>(Code.ClientCode.BasicInfoIsNull);
        //    }
        //    if (request == null || string.IsNullOrWhiteSpace(request.Key))
        //    {
        //        return ResponseBuilder.Create<List<MpUserSearchModel>>(Code.ClientCode.ParamsError);
        //    }
        //    return _mpuserService.SearchUser(request);
        //}
    }
}

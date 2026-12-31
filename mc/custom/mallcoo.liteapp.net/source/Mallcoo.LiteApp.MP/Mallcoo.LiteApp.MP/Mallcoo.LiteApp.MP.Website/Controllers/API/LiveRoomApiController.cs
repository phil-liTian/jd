using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Filters;
using Mallcoo.LiteApp.MP.Models;
using Mallcoo.LiteApp.Service;
using Mallcoo.LiteApp.Service.Model.Dto;
using Mallcoo.LiteApp.Service.Model.Query;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers.API
{
    /// <summary>
    /// 相关小程序调用的接口
    /// </summary>
    public class LiveRoomApiController : BasicApiController
    {
        private LiveInfoService _liveInfoSrv = new LiveInfoService();
        /// <summary>
        /// 直播间分页列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(permission: LiteAppPermissionList.LiveRoomList)]
        public async Task<ResponseModel<Pager<LiveInfoPageResponse>>> PageList(LiveInfoPageRequest request)
        {
            var result = new ResponseModel<Pager<LiveInfoPageResponse>>()
            {
                Code = 1,
                Data = new Pager<LiveInfoPageResponse>()
            };
            result.Data = await _liveInfoSrv.GetPageList(request);
            return result;
        }

        /// <summary>
        /// 创建直播间
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(permission: LiteAppPermissionList.LiveRoomManage)]
        public async Task<ResponseModel<int>> AddLiveInfo(LiveInfo request)
        {
            var result = new ResponseModel<int>()
            {
                Code = 1,
                Data = 1
            };

            try
            {
                await _liveInfoSrv.AddLiveInfo(request);
            }
            catch (Exception e)
            {
                result.Code = 0;
                result.Message = e.Message;
            }
            return result;
        }



    }


}
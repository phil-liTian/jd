using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Home;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class HomeController : BaseApiController
    {

        #region 标签
        /// <summary>
        /// 获取标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<InterestTagResponse> GetInterestTag(TagRequest request)
        {
            var res = await HomeService.GetInterestTag(request);
            return res;
        }
        /// <summary>
        /// 获取个人标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<InterestTagResponse> GetPersonalTag(TagRequest request)
        {

            request.UID = UID;
            return await HomeService.GetPersonalTag(request);
        }
        /// <summary>
        /// 保存个人兴趣标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> SavePersonalTag(SaveTagRequest request)
        {
            request.UID = UID;
            return await HomeService.SavePersonalTag(request);
        }
        #endregion
        #region 内容
        /// <summary>
        /// 根据个人标签获取模块内容
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<HomeControlResponse> GetContentListByTag(HomeControlRequest request)
        {
            var res = await HomeService.GetContentListByTag(request);
            return res;
        }
        /// <summary>
        /// 根据用户ID获取模块内容
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<HomeControlResponse> GetContentListByUID(HomeControlRequest request)
        {
            request.UID = UID;
            var res = await HomeService.GetContentListByTag(request);
            return res;
        }
        #endregion
    }
}

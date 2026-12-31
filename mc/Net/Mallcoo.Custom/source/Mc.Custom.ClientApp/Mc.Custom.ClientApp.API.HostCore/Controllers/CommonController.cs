using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Activity;
using Mc.Custom.Entity;
using Mc.Custom.Util;
using Mc.Mall.Code;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class CommonController : BaseApiController
    {
        private CommonService commonService => new CommonService();

        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> SendVCode(CheckCodeRequest request)
        {
            return await commonService.SendVCode(request);
        }

        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> VerifyVCode(CheckCodeRequest request)
        {
            return await commonService.VerifyVCode(request);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<MallCardGetResponse> GetMallCard(GetMallCardRequest request)
        {
            request.UID = UID;
            return await commonService.GetMallCard(request);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<UserGetResponse> GetUserInfo(UserGetRequest request)
        {
            request.UID = UID;
            return await commonService.GetUserinfo(request);
        }

        /// <summary>
        /// 获取关键字列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<KeywordResponse> GetKeywordList(CommonRequest request)
        {
            return await commonService.GetKeywordList(request);
        }

        /// <summary>
        /// icon图标管理
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IconResponse> GetIconList(IconRequest request)
        {
            return await commonService.GetIconList(request);
        }


        /// <summary>
        ///  获取用户信息及卡数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetUserAndMallCardResponse> GetUserAndMallCard(CommonRequest request)
        {
            request.UID = UID;
            return await commonService.GetUserAndMallCard(request);
        }

        /// <summary>
        ///  我的券数量查询（支持多种组合条件，查询某个用户的券数量）【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<long>> GetMyCouponCount(CommonRequest request)
        {
            return await commonService.GetMyCouponCount(request);
        }

        /// <summary>
        ///  获取用户信息，根据手机号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UserGetResponse> GetUserInfoByMobile(UserGetRequest request)
        {
            return await commonService.GetUserInfoByMobile(request);
        }

        /// <summary>
        /// 添加会员标签标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ClientUser.Service.ContractModel.ResponseModel> AddMemberTag(XTDValidateRequest request)
        {
            return await commonService.AddMemberTag(request);
        }

        /// <summary>
        ///  获取用户手机号-带星号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetUserMobileHide(UserGetRequest request)
        {
            request.UID = UID;
            return await commonService.GetUserMobileHide(request);
        }
    }
}

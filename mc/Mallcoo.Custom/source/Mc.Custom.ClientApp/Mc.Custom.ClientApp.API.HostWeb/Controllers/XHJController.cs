using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Threading.Tasks;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.XHJ;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    public class XHJController : BaseApiController
    {
        #region 会员审核
        /// <summary>
        /// 提交用户信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> PostUserInfo(PostUserInfoRequest request)
        {
            request.UID = UID;
            if (!string.IsNullOrEmpty(request.mcSetting))
            {
                request.mcSetting = request.mcSetting.Replace("Remark", "remark").Replace("CarNO", "CarNo");
            }
            return await XHJService.PostUserInfo(request);
        }
        /// <summary>
        /// 验证用户是否提交过用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<ResponseModel> CheckPost(CheckPostRequest request)
        {
            request.UID = UID;
            return await XHJService.CheckPost(request);
        }
        /// <summary>
        /// 获取商场会员资料配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallCardSettingResponse> GetMallCardSetting(BaseMallIdRequest request)
        {
            return await XHJService.GetMallCardSetting(request);
        }
        /// <summary>
        /// 提交特邀会员信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> PostInviteUserInfo(PostUserInfoRequest request)
        {
            if (!string.IsNullOrEmpty(request.mcSetting))
            {
                request.mcSetting = request.mcSetting.Replace("Remark", "remark").Replace("CarNO", "CarNo");
            }
            return await XHJService.PostInviteUserInfo(request);
        }
        #endregion


        #region 更新 用户 remark 
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> UpdateUserRemark(UpdateUserRemarkRequest request)
        {
            request.UID = UID;
            return await XHJService.UpdateUserRemark(request);
        }
        #endregion


        #region 商品列表 
        /// <summary>
        /// 商品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IapmGiftResponse> QueryGoodsList(IapmGiftRequest request)
        {
            return await XHJService.QueryGoodsList(request);
        }
        #endregion





        #region 会员权益列表
        /// <summary>
        /// 获取会员权益列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        //[CheckUserToken]
        public async Task<MemberRightsResponse> GetMemberRightsByUID(MemberRightsRequest request)
        {
            //request.UID = UID;
            return await XHJService.GetMemberRightsByMallID(request);
        }

        /// <summary>
        /// 获取商户礼遇可用商户
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        //[CheckUserToken]
        public async Task<ShopCategoryResponse> GetShopListByCardLevel(MemberRightsRequest request)
        {
            //request.UID = UID;
            return await XHJService.GetShopListByCardLevel(request);
        }


        #endregion

        #region 新鸿基 查询 指定标签
        /// <summary>
        /// 任意两笔内消费自动升级标签
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<bool>> GetMemberUpgradeTag(MemberRightsRequest request)
        {
            request.UID = UID;
            return await XHJService.GetMemberUpgradeTag(request);
        }
        #endregion


        [HttpPost]
        public async Task<ResponseModel> bushengrijifen(MQConsumeRequest<SubMQConsumeBonus> request)
        {
            return await XHJService.bushengrijifen(request);
        }

        //[HttpPost]
        //public async Task<Mc.Custom.ClientApp.Service.ContractModel.MQ.MQNoResultResponse> MQIMSAddMemberTag(Mc.Custom.ClientApp.Service.ContractModel.MQ.MQMarketingRuleActiveModel requestData)
        //{
        //    return await XHJService.MQIMSAddMemberTag(requestData);

        //}

        /// <summary>
        /// 会员消费信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PageResponseModel<List<MemberConsumeModel>>> QueryConsumeList(MemberConsumeRequest request)
        {
            return await XHJService.QueryConsumeList(request);
        }
    }
}

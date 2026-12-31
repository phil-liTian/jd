using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.ClientApp.Service;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 意见反馈
    /// </summary>
    [ApiController]
    [Route("[controller]/[action]")]
    public class FeedbackController : BaseApiController
    {
        private readonly FeedbackService feedbackService;

        public FeedbackController(FeedbackService feedbackService)
        {
            this.feedbackService = feedbackService;
        }

        /// <summary>
        /// 意见反馈列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetFeedbackListResponse> GetList(GetFeedbackListRequest request)
        {
            //GetFeedbackListResponse res = new GetFeedbackListResponse();
            request.UID = UID;
            var res= await feedbackService.GetList(request);
            return res;
        }

        [HttpPost]
        public Task<GetFeedbackCountResponse> GetNotReadCount(GetFeedbackListRequest request)
        {
            request.UID = UID;
            return feedbackService.GetNotReadCount(request);
        }

        #region 发布反馈
        /// <summary>
        /// 发布反馈
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel> PostFeedback(PostFeedbackRequest request)
        {
            #region XSS处理
            Util.XSSHelperExt.XSSFilter<PostFeedbackRequest>(request);
            #endregion

            Service.ContractModel.ResponseModel result = new Service.ContractModel.ResponseModel();

            //获取会员信息
            var reqUser = new UserGetRequest()
            {
                MallID = request.MallID,
                UID = UID
            };
            var resUser = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(reqUser);
            if (resUser.Code != CodeEnum.Success.GetValue())
            {
                //result.Code = resUser.Code;
                //result.Message = resUser.Message;
                //return result;
            }
            else
            {

                request.UserName = resUser.Data.UserName;
                request.UID = UID;
                request.UserNickName = resUser.Data.NickName;
                request.UserAvatar = resUser.Data.Avatar;
                request.UserMobile = resUser.Data.Mobile;
            }

            //获取会员卡信息
            MallCardGetRequest reqMallCard = new MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = UID,
            };
            MallCardGetResponse resMallCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(reqMallCard);
            if (resMallCard.Code != CodeEnum.Success.GetValue())
            {
                //result.Code = resMallCard.Code;
                //result.Message = resMallCard.Message;
                //return result;
            }
            else
            {
                request.UserCardNo = resMallCard.Data.CardNo;
            }

            return await feedbackService.PostFeedback(request);
        }

        #endregion
    }
}

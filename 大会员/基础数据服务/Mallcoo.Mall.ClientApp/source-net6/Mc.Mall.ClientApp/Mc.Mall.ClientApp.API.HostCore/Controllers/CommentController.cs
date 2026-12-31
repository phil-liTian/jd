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
    /// 评论
    /// </summary>
    [ApiController]
    [Route("[controller]/[action]")]
    public class CommentController : BaseApiController
    {
        private readonly CommentService commService;

        public CommentController(CommentService commService)
        {
            this.commService = commService;
        }

        /// <summary>
        /// 评论列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<GetCommentListResponse> GetList(GetCommentListRequest request)
        {
            return commService.GetList(request);
        }

        /// <summary>
        /// 发布评论
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel> PostComment(PostCommentRequest request)
        {
            #region XSS处理
            Util.XSSHelperExt.XSSFilter<PostCommentRequest>(request);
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
                result.Code = resUser.Code;
                result.Message = resUser.Message;
                return result;
            }
            else
            {
                request.UID = UID;
                request.UserName = resUser.Data.NickName;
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
                
            }
            else
            {
                request.UserCardNo = resMallCard.Data.CardNo;
            }

            return await commService.PostComment(request);
        }
    }
}

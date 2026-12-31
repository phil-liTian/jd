using Mc.Content.ClientApp.Service;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.ClientApp.WebApi.Util;
using Mc.Content.Entity;
using Mc.Mall.Code;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Content.ClientApp.WebApi.Controllers
{
    public class CommentController : BaseApiController
    {
        private static CommentService commentService = new CommentService();
        private static Lazy<BadWordParse> badWordParse = new Lazy<BadWordParse>(() => { return new BadWordParse(AppDomain.CurrentDomain.BaseDirectory + "badwords.txt", "\r\n"); }, true);

        /// <summary>
        /// 添加评论
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> AddComment(AddCommentRequest request)
        {
            var result = new ResponseModel();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if (await Task.FromResult(badWordParse.Value.HasBadWord(request.C)))
            {
                request.C = await Task.FromResult(badWordParse.Value.ReplaceBadWord(request.C));
            }
            result = await commentService.Add(request, UID);
            return result;
        }

        /// <summary>
        /// 获取评论列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<CommentList>>> GetCommentList(CommentListRequest request)
        {
            var result = new ResponseModel<List<CommentList>>();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await commentService.GetCommentList(request);
            return result;
        }

        /// <summary>
        /// 获取精选评论列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<CommentList>>> GetSelectionCommentList(CommentListRequest request)
        {
            var result = new ResponseModel<List<CommentList>>();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await commentService.GetSelectionCommentList(request);
            return result;
        }

        /// <summary>
        /// 获取评论详情
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<CommentDetail>> GetCommentDetail(CommentDetailRequest request)
        {
            var result = new ResponseModel<CommentDetail>();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await commentService.GetDetail(request);
            return result;
        }

        /// <summary>
        /// 获取回复列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<CommentDetail>>> GetRevertList(RevertListRequest request)
        {
            var result = new ResponseModel<List<CommentDetail>>();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await commentService.GetRevertList(request);
            return result;
        }

        /// <summary>
        /// 获取回复列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> Like(CommentLikeRequest request)
        {
            var result = new ResponseModel();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await commentService.Like(request);
            return result;
        }
    }
}

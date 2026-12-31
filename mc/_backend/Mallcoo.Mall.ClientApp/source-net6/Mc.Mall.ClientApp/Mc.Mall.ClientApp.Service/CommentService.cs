using Mc.Mall.ClientApp.Repository;
//using Mc.Mall.ClientApp.Service.Code;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 评论
    /// </summary>
    public class CommentService
    {
        private readonly CommentRepo commRepo;
        private readonly UserRepo userRepo;
        private readonly ShopRepo shopRepo;
        private readonly MallConfigService mcService;

        public CommentService(CommentRepo commRepo, UserRepo userRepo, ShopRepo shopRepo, MallConfigService mcService)
        {
            this.commRepo = commRepo;
            this.userRepo = userRepo;
            this.shopRepo = shopRepo;
            this.mcService = mcService;
        }

        #region 评论列表
        /// <summary>
        /// 评论列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetCommentListResponse> GetList(GetCommentListRequest request)
        {
            GetCommentListResponse result = new GetCommentListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //评论列表
            var list = await commRepo.GetList(request.MallID, (CommentType)request.CommentType, request.RID, request.pageIndex, request.pageSize);
            long comentCount = await commRepo.GetCount(request.MallID, (CommentType)request.CommentType, request.RID);
            var uidlist = list.Select(t => t.UID).Distinct().ToList();

            var ulist = await userRepo.GetListAsync(t => uidlist.Contains(t.ID), includeFieldExp: s => new { s.ID, s.NickName, s.Avatar });

            List<CommentModel> commList = new List<CommentModel>();
            if (list != null && list.Count > 0)
            {
                list.ForEach(t =>
                {
                    var u = ulist.FirstOrDefault(s => s.ID == t.UID);
                    commList.Add(new CommentModel()
                    {
                        UID = u != null ? u.ID : 0,
                        UserName = u != null ? u.NickName : "",
                        UserAvatar = u != null ? u.Avatar : "",
                        ID = t.ID,
                        Content = t.Content,
                        CommentTime = t.CommentTime,
                        IsReply = t.IsReply,
                        ReplyContent = t.ReplyContent,
                        Photo = t.Photo//可上传多张图片，以“，”分隔
                    });
                });
            }
            //是否有评论配置
            var IsComment = true;
            var resMC = await mcService.Get(request.MallID);
            if (resMC != null){
                IsComment = resMC.IsComment;
            }
            result.Data = new GetCommentListModel()
            {
                List = commList,
                Count = comentCount,
                IsComment= IsComment
            };
            return result;
        }

        private Task<User> GetUserByID(long uid)
        {
            return userRepo.GetAsync(uid);
        }
        #endregion

        #region 评论详情
        /// <summary>
        /// 评论详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetCommentResponse> Get(GetCommentRequest request)
        {
            GetCommentResponse result = new GetCommentResponse();
            if (request == null)
            {
                //result.Code = CodeEnum.ParamsError.GetValue();
                //result.Message = CodeEnum.ParamsError.GetDesc();
                //return result;
            }
            var item = await commRepo.GetAsync(request.ID);
            if (item != null)
            {
                result.Data = GetData(item);
            }
            else
            {
                //result.Code = CodeEnum.Fail.GetValue();
                //result.Message = CodeEnum.Fail.GetDesc();
            }
            return result;
        }
        #endregion

        #region 发布评论
        /// <summary>
        /// 发布评论
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> PostComment(PostCommentRequest request)
        {
            ResponseModel result = new ResponseModel();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            Comment commRequest = new Comment();
            if (request.ID > 0)
            {
                commRequest = await commRepo.GetAsync(request.ID);
            }
            commRequest.CommentTime = DateTime.Now;
            commRequest.CommentType = Enum.CommentType.ShopComment;
            commRequest.Content = request.Content;
            commRequest.MallID = request.MallID;
            commRequest.RID = request.RID;
            if(request.RID.HasValue && commRequest.CommentType == Enum.CommentType.ShopComment)
            {
                var shop = await shopRepo.GetAsync(request.RID.Value);
                if (shop != null)
                {
                    commRequest.RName = shop.Name;
                }
            }
            commRequest.UID = request.UID;
            commRequest.UserAvatar = request.UserAvatar;
            commRequest.UserName = request.UserName;
            commRequest.UserMobile = request.UserMobile;
            commRequest.UserCardNo = request.UserCardNo;
            commRequest.Photo = request.Photo;

            if (request.ID > 0)
            {
                await commRepo.UpdateOneAsync(x => x.ID == request.ID, commRequest);
            }
            else
            {
                await commRepo.InsertAsync(commRequest);
            }

            return result;
        }
        #endregion

        private CommentModel GetData(Comment comment)
        {
            return new CommentModel()
            {
                ID = comment.ID,
                Content = comment.Content
            };
        }
    }
}

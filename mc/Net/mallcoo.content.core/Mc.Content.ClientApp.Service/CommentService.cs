using EmitMapper;
using Mc.ClientUser.Service.ContractModel;
using Mc.Content.ClientApp.Repository;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Service
{
    public class CommentService
    {
        private CommentRepo commentRepo = new CommentRepo();
        private ArticleRepo articleRepo = new ArticleRepo();
        public async Task<ContractModel.ResponseModel> Add(AddCommentRequest request, long uid)
        {
            //文章不处于发布状态
            var article = await articleRepo.GetDetail(new ArticleDetailRequest { ID = request.AID, MallID = request.MallID });
            if (article == null)
                return new ContractModel.ResponseModel() { Message = "文章当前状态为不可查看" };

            //评论已关闭
            if (!article.EnableComment)
                return new ContractModel.ResponseModel() { Message = "评论功能已关闭" };

            var userReq = new UserGetRequest() { MallID = request.MallID, UID = uid };
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(userReq);

            //用户不合法
            if (userRes.Code != 1)
                return new ContractModel.ResponseModel() { Message = userRes.Message };

            var user = userRes.Data;

            var c = new ArticleComment();
            c.ArticleID = request.AID;
            if (string.IsNullOrWhiteSpace(user.Avatar))
            {
                c.Avatar = "mc/56/46/5f/b0-7d5f-4940-bb9e-a09cb3002f0b.png";
            }
            else
            {
                c.Avatar = user.Avatar;
            }
            c.Content = request.C;
            c.IsSelection = false;
            c.MallID = request.MallID;
            c.NickName = user.NickName;
            c.ParentID = request.PID;
            c.PhotoList = request.PL ?? new List<string>();
            c.ToName = request.TN;
            c.UserID = uid;
            c.UserName = user.Name ?? "";
            if (request.PID != 0)
            {
                c.Type = 2;
            }
            await commentRepo.AddComment(c);
            //计算评论数
            if (c.Type == 1)
            {
                await articleRepo.CommentCount(request.MallID, request.AID);
            }
            return new ContractModel.ResponseModel() { Code = 1 };
        }

        public async Task<ContractModel.ResponseModel<List<CommentList>>> GetCommentList(CommentListRequest request)
        {
            //文章不处于发布状态
            var article = await articleRepo.GetDetail(new ArticleDetailRequest { ID = request.AID, MallID = request.MallID });
            if (article == null)
                return new ContractModel.ResponseModel<List<CommentList>> { Message = "文章当前状态为不可查看" };

            //评论已关闭
            if (!article.EnableComment)
                return new ContractModel.ResponseModel<List<CommentList>> { Message = "评论功能已关闭" };

            //在获取第一页时加上加精的文章
            List<ArticleComment> selectList = new List<ArticleComment>();
            if (request.PI == 1)
            {
                selectList = await commentRepo.GetCommentList(request, true);
            }

            var cList = await commentRepo.GetCommentList(request);

            selectList.AddRange(cList);


            var mapcList = ObjectMapperManager.DefaultInstance.GetMapper<List<ArticleComment>, List<CommentList>>().Map(selectList);
            foreach (var c in mapcList)
            {
                var req = new RevertListRequest();
                req.AID = request.AID;
                req.PI = 1;
                req.PS = 2;
                req.PID = c.ID;
                req.MallID = request.MallID;
                var rList = await commentRepo.GetRevertList(req);
                var mapRlist = ObjectMapperManager.DefaultInstance.GetMapper<List<ArticleComment>, List<CommentDetail>>().Map(rList);
                c.Revert = mapRlist ?? new List<CommentDetail>();
                c.RevertCount = await commentRepo.GetRevertCount(req);
            }
            return new ContractModel.ResponseModel<List<CommentList>> { Data = mapcList };
        }

        public async Task<ContractModel.ResponseModel<CommentDetail>> GetDetail(CommentDetailRequest request)
        {
            //文章不处于发布状态
            var article = await articleRepo.GetDetail(new ArticleDetailRequest { ID = request.AID, MallID = request.MallID });
            if (article == null)
                return new ContractModel.ResponseModel<CommentDetail> { Message = "文章当前状态为不可查看" };

            //评论已关闭
            if (!article.EnableComment)
                return new ContractModel.ResponseModel<CommentDetail> { Message = "评论功能已关闭" };

            var comment = await commentRepo.GetCommentDetail(request);
            if (comment == null)
                return new ContractModel.ResponseModel<CommentDetail> { Code = 0, Message = "评论当前状态为不可用" };
            var mapComment = ObjectMapperManager.DefaultInstance.GetMapper<ArticleComment, CommentDetail>().Map(comment);
            return new ContractModel.ResponseModel<CommentDetail> { Data = mapComment };
        }

        public async Task<ContractModel.ResponseModel<List<CommentDetail>>> GetRevertList(RevertListRequest request)
        {
            //文章不处于发布状态
            var article = await articleRepo.GetDetail(new ArticleDetailRequest { ID = request.AID, MallID = request.MallID });
            if (article == null)
                return new ContractModel.ResponseModel<List<CommentDetail>> { Message = "文章当前状态为不可查看" };

            //评论已关闭
            if (!article.EnableComment)
                return new ContractModel.ResponseModel<List<CommentDetail>> { Message = "评论功能已关闭" };
            var list = await commentRepo.GetRevertList(request);
            var mapList = ObjectMapperManager.DefaultInstance.GetMapper<List<ArticleComment>, List<CommentDetail>>().Map(list);
            return new ContractModel.ResponseModel<List<CommentDetail>> { Data = mapList };
        }

        public async Task<ContractModel.ResponseModel> Like(CommentLikeRequest request)
        {
            await commentRepo.Like(request);

            //文章不处于发布状态
            var article = await articleRepo.GetDetail(new ArticleDetailRequest { ID = request.AID, MallID = request.MallID });
            if (!(article.Status == Enum.ArticleStatus.Published))
                return new ContractModel.ResponseModel() { Message = "文章不处于已发布状态" };

            //评论状态判断
            var comment = await commentRepo.GetCommentDetail(new CommentDetailRequest { AID = request.AID, MallID = request.MallID, ID = request.ID });
            if (comment.Status != Mall.Enum.Status.Normal)
                return new ContractModel.ResponseModel { Message = "该评论已禁用或删除" };

            return new ContractModel.ResponseModel { Code = 1 };
        }

        /// <summary>
        /// 获取精选评论列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<List<CommentList>>> GetSelectionCommentList(CommentListRequest request)
        {
            //文章不处于发布状态
            var article = await articleRepo.GetDetail(new ArticleDetailRequest { ID = request.AID, MallID = request.MallID });
            if (article == null)
                return new ContractModel.ResponseModel<List<CommentList>> { Message = "文章当前状态为不可查看" };

            //评论已关闭
            if (!article.EnableComment)
                return new ContractModel.ResponseModel<List<CommentList>> { Message = "评论功能已关闭" };

            var selectList = await commentRepo.GetSelectionCommentList(request);
            var mapcList = ObjectMapperManager.DefaultInstance.GetMapper<List<ArticleComment>, List<CommentList>>().Map(selectList);
            foreach (var c in mapcList)
            {
                var req = new RevertListRequest();
                req.AID = request.AID;
                req.PI = 1;
                req.PS = 2;
                req.PID = c.ID;
                req.MallID = request.MallID;
                var rList = await commentRepo.GetRevertList(req);
                var mapRlist = ObjectMapperManager.DefaultInstance.GetMapper<List<ArticleComment>, List<CommentDetail>>().Map(rList);
                c.Revert = mapRlist ?? new List<CommentDetail>();
                c.RevertCount = await commentRepo.GetRevertCount(req);
            }
            return new ContractModel.ResponseModel<List<CommentList>> { Data = mapcList };
        }
    }
}

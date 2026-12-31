using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Community;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    /// <summary>
    /// 社群
    /// </summary>
    public class CommunityController : BaseApiController
    {
        /// <summary>
        /// 获取广场配置
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<CommunityConfigResponse> GetCommunityConfig(CommunityConfigRequest request)
        {
            return await CommunityService.GetCommunityConfig(request);

        }

        /// <summary>
        /// 获取发布按钮配置
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<BtnConfigModel>> GetBtnConfig(BtnIconRequest request)
        {

            return await CommunityService.GetBtnConfig(request);
        }

        /// <summary>
        /// 获取按钮图标配置
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> GetBtnIcon(BtnIconRequest request)
        {

            return await CommunityService.GetBtnIcon(request);
        }
        /// <summary>
        /// 获取我的圈子
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<RecommendCircleResponse> GetRecommendCircle(RecommendCircleRequest request)
        {

            return await CommunityService.GetRecommendCircle(request);
        }
        /// <summary>
        /// 分页获取圈子列表
        /// </summary>
        /// <typeparam name=""></typeparam>
        /// <returns></returns>
        [HttpPost]
        public async Task<CircleListResponse> GetCircleList(CircleListRequest request)
        {
            return await CommunityService.GetCircleList(request);
        }
        /// <summary>
        /// 加入圈子
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> JoinCircle(JoinCircleRequest request)
        {
            request.UID = UID;
            return await CommunityService.JoinCircle(request);
        }
        /// <summary>
        /// 领取圈子券
        /// </summary>
        [HttpPost]
        [CheckUserToken]
        public async Task<CollectCircleCouponResponse<long>> CollectCircleCoupon(CollectCircleCouponRequest request)
        {
            request.UID = UID;
            return await CommunityService.CollectCircleCoupon(request);

        }
        /// <summary>
        /// 获取圈子选择列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<SelectCircleResponse> GetSelectCircleList(SelectCircleRequest request)
        {
            return await CommunityService.GetSelectCircleList(request);
        }
        /// <summary>
        /// 获取圈子详情
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<CircleResponse> GetCircle(CircleRequest request)
        {
            return await CommunityService.GetCircle(request);
        }
        /// <summary>
        /// 获取圈子详情的券
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<CircleCouponListResponse> GetCircleCoupon(CircleRequest request)
        {
            return await CommunityService.GetCircleCoupon(request);
        }
        /// <summary>
        /// 获取话题详情
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<TopicResponse> GetTopic(TopicRequest request)
        {
            return await CommunityService.GetTopic(request);
        }
        /// <summary>
        /// 获取选择话题列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<SelectTopicResponse> GetSelectTopicList(SelectTopicRequest request)
        {
            return await CommunityService.GetSelectTopicList(request);
        }
        /// <summary>
        ///获取动态列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<CommunityContentListResponse> GetCommunityContentList(CommunityContentListRequest request)
        {
            return await CommunityService.GetCommunityContentList(request, UID);
        }
        /// <summary>
        /// 获取动态详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<CommunityContentResponse> GetCommunityContent(CommunityContentRequest request)
        {
            request.UID = UID;
            return await CommunityService.GetCommunityContent(request);
        }
        /// <summary>
        /// 发布内容
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<long>> PublishContent(PublishContentRequest request)
        {
            request.UID = UID;
            return await CommunityService.PublishContent(request);
        }
        /// <summary>
        /// 获取券列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CircleCouponListResponse> GetCircleCouponList(CircleCouponListRequest request)
        {
            return await CommunityService.GetCircleCouponList(request);
        }
        /// <summary>
        ///点赞内容
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> LaudContent(LaudContentRequest request)
        {
            request.UID = UID;
            return await CommunityService.LaudContent(request);
        }
        /// <summary>
        ///退出圈子
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> SecedeCircle(SecedeCircleRequest request)
        {
            request.UID = UID;
            return await CommunityService.SecedeCircle(request);
        }
        /// <summary>
        ///检测图片
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ALiGreenImageScan(ALiGreenImageScanRequest request)
        {
            return await CommunityService.ALiGreenImageScan(request);
        }
        /// <summary>
        ///检测文字
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ALiGreenTextScan(ALiGreenTextScanRequest request)
        {
            return await CommunityService.ALiGreenTextScan(request);
        }
        /// <summary>
        ///评论
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> AddComment(AddCommentRequest request)
        {
            request.UID = UID;
            return await CommunityService.AddComment(request);
        }
        /// <summary>
        ///评论点赞
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> LaudComment(LaudCommentRequest request)
        {
            request.UID = UID;
            return await CommunityService.LaudComment(request);
        }
        /// <summary>
        ///获取全部评论
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<CommentResponse> GetCommentsByContentId(CommentRequest request)
        {
            return await CommunityService.GetCommentsByContentId(request);

        }
        /// <summary>
        ///获取全部评论
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> DelCommunityContent(DelCommunityContentResquest request)
        {
            request.UID = UID;
            return await CommunityService.DelCommunityContent(request);
        }
        /// <summary>
        /// 处理圈子数据（内部使用,用于刷数据）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> HandleCircle()
        {
            return await CommunityService.HandleCircle();
        }
        /// <summary>
        /// 处理圈子数据（内部使用,用于刷数据）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> HandleTopic()
        {
            return await CommunityService.HandleTopic();
        }
        /// <summary>
        /// 处理内容数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> HandleContent(BaseMallIdRequest request)
        {
            return await CommunityService.HandleContent(request);

        }
        /// <summary>
        /// 处理加入圈子的记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> HandleCircleJoinRecord(BaseMallIdRequest request)
        {
            return await CommunityService.HandleCircleJoinRecord(request);

        }
        /// <summary>
        /// 获取贴纸
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<WatermarkModel>>> GetWatermarks(BaseMallIdRequest request)
        {
            return await CommunityService.GetWatermarks(request);
        }

        #region 用户&主理人
        /// <summary>
        ///  验证用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<CheckUserModel>> CheckUser(BaseMallIdUIDRequest request)
        {
            request.UID = UID;
            return await CommunityService.CheckUser(request);
        }
        /// <summary>
        /// 处理用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> HandleUser(BaseMallIdRequest request)
        {
            return await CommunityService.HandleUser(request);
        }
        #endregion
        /// <summary>
        ///  获取分享数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<ResponseModel<ShareModel>> GetShareContent(BaseMallIdRequest request)
        {
            return await CommunityService.GetShareContent(request, UID);
        }
        #region 获取当前登录人发布的帖子
        /// <summary>
        ///获取我的文章
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<List<PublishContentModel>>> GetPublishContentList(PublishContentListRequest request)
        {
            return await CommunityService.GetPublishContentList(request, UID);
        }
        #endregion

        /// <summary>
        /// 处理文章的评论数
        /// </summary>
        /// <returns></returns>
        /// 
        [HttpPost]
        public async Task<ResponseModel<long>> HandleContentComment(IdRequest request)
        {
            return await CommunityService.HandleContentComment(request);
        }

        /// <summary>
        /// 我的赞列表
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<LikeContentListResponse> GetListContentList(LikeContentListRequest request)
        {
            return await CommunityService.GetListContentList(request, UID);
        }

        /// <summary>
        /// 获取社群用户详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public  async Task<CommunityUserResponse> GetCommunityUser(CommunityUserRequest request)
        {
            return await CommunityService.GetCommunityUser(request);
        }
    }
}

package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.community.*;
import com.jd.mallcoo.custom.contract.dto.community.scan.ImageScanCallbackRequest;
import com.jd.mallcoo.custom.contract.request.community.*;
import com.jd.mallcoo.custom.core.service.custom.CommunityService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-17
 */
@RestController
@Api(tags = "社群")
@RequestMapping("Community")
public class CommunityController extends BaseController {
    @Autowired
    private CommunityService communityService;

    //region 首页Banner
    /**
     * 获取首页Banner
     * @param request
     * @return
     */
    @ApiOperation("获取首页Banner")
    @PostMapping(value = "/GetBanner")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<BannerDto> getBanner(@RequestBody  BaseMallIDRequest request){
        return communityService.getBanner(request);
    }
    //endregion

    //region 兴趣标签
    /**
     * 获取商场兴趣标签
     * @param request
     * @return
     */
    @ApiOperation("获取商场兴趣标签")
    @PostMapping(value = "/GetCommunityTags")
    @Deprecated
    public BizResult<List<CommunityTagDto>> getCommunityTags(@RequestBody BasePageRequest request){
        return communityService.getCommunityTags(request);
    }

    /**
     * 选择兴趣标签
     * @return
     */
    @ApiOperation("选择兴趣标签")
    @PostMapping(value = "/SelectTag")
    @Deprecated
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult selectTag(@RequestBody SelectTagRequest request)
    {
        return communityService.selectTag(request);
    }
    //endregion

    //region 塘相关接口

    /**
     * 获取推荐塘(用于注册流程)
     * @return
     */
    @ApiOperation("获取推荐塘(用于注册流程)")
    @PostMapping(value = "/GetRecommendCircle")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<CommunityCircleDto>> getRecommendCircle(@RequestBody BaseMallIDRequest request){
        return communityService.getRecommendCircle(request);
    }
    /**
     * 新增/编辑塘
     * @return
     */
    @ApiOperation("新增/编辑塘")
    @PostMapping(value = "/NewCircle")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<NewCircleDto> newCircle(@RequestBody NewCircleRequest request) {
        return communityService.newCircle(request);
    }
    /**
     * 获取塘详情
     * @return
     */
    @ApiOperation("获取塘详情")
    @PostMapping(value = "/GetCircle")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<CommunityCircleDto> getCircle(@RequestBody CircleRequest request){
        return communityService.getCircle(request);
    }

    /**
     * 获取当前用户创建的塘
     * @return
     */
    @ApiOperation("获取当前用户创建的塘")
    @PostMapping(value = "/GetCreatedCircle")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<List<CommunityCircleDto>> getCreatedCircle(@RequestBody CreatedCirclePageRequest request){
        return communityService.getCreatedCircle(request);
    }

    /**
     * 获取当前用户加入的塘
     * @param request
     * @return
     */
    @ApiOperation("获取当前用户加入的塘")
    @PostMapping(value = "/GetJoinCircle")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<List<CommunityCircleDto>> getJoinCircle(@RequestBody JoinCirclePageRequest request){
        return communityService.getJoinCircle(request);
    }

    /**
     * 获取所有塘
     * @return
     */
    @ApiOperation("获取所有塘")
    @PostMapping(value = "/GetAllCircle")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<Pager<CommunityCircleDto>> getAllCircle(@RequestBody AllCircleRequest request){
        return communityService.getAllCircle(request);
    }

    /**
     *加入塘
     * @return
     */
    @ApiOperation("加入塘")
    @PostMapping(value = "/JoinCircle")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult joinCircle(@RequestBody  JoinCircleRequest request){
        return communityService.joinCircle(request);
    }
    /**
     * 获取商场推荐塘
     * @return
     */
    @ApiOperation("获取商场推荐塘")
    @PostMapping(value = "/GetMallRecommendCircle")
    public BizResult<List<CommunityCircleDto>> getMallRecommendCircle(@RequestBody BaseMallIDRequest request){
        return communityService.getMallRecommendCircle(request);
    }

    /**
     * 获取塘或者审核塘的的详情
     * 用于编辑
     * @param request
     * @return
     */
    @ApiOperation("获取塘或者审核塘的的详情 (用于编辑)")
    @PostMapping(value = "/GetCircleOrDraftCircle")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<CircleOrDraftCircleDto> getCircleOrDraftCircle(@RequestBody CircleOrDraftCircleRequest request) {
        return communityService.getCircleOrDraftCircle(request);
    }

    /**
     * 获取塘推荐
     * @param request
     * @return
     */
    @ApiOperation("推荐塘")
    @PostMapping(value = "/GetCircleRecommend")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<CircleRecommendDto> getCircleRecommend(@RequestBody  BaseMallIDRequest request) {
        return communityService.getCircleRecommend(request);
    }
    /**
     * 撤销塘
     * @return
     */
    @ApiOperation("撤销塘")
    @PostMapping(value = "/CancelDraftCircle")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult cancelDraftCircle(@RequestBody  CircleRequest request){
        return communityService.cancelDraftCircle(request);
    }
    //endregion

    //region 帖子

    /**
     * 发布帖子
     * @param request
     * @return
     */
    @ApiOperation("发布帖子")
    @PostMapping(value = "/PublishArticle")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<PublishArticleDto> publishArticle(@RequestBody PublishArticleRequest request) {
        return communityService.publishArticle(request);
    }

    /**
     * 获取草稿
     * @return
     */
    @ApiOperation("获取草稿")
    @PostMapping(value = "/GetDraftArticle")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<ArticleDto> getDraftArticle(@RequestBody BaseMallIDRequest request){
        return communityService.getDraftArticle(request);
    }
    /**
     * 获取所有帖子
     * @param request
     * @return
     */
    @ApiOperation("获取所有帖子")
    @PostMapping(value = "/GetAllArticle")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<Pager<BaseArticleDto>> getAllArticle(@RequestBody AllArticleRequest request)
    {
        return communityService.getAllArticle(request);
    }

    /**
     * 获取帖子详情
     * @return
     */
    @ApiOperation("获取帖子详情")
    @PostMapping(value = "/GetArticle")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<ArticleDto> getArticle(@RequestBody ArticleRequest request){
        return communityService.getArticle(request);
    }

    /**
     * 点赞帖子/取消点赞帖子
     * @param request
     * @return
     */
    @ApiOperation("点赞帖子/取消点赞帖子")
    @PostMapping(value = "/LikeArticle")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult likeArticle(@RequestBody LikeArticleRequest request)
    {
        return communityService.likeArticle(request);
    }

    /**
     * 收藏帖子/取消收藏帖子
     * @param request
     * @return
     */
    @ApiOperation("收藏帖子/取消收藏帖子")
    @PostMapping(value = "/CollectionArticle")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult collectionArticle(@RequestBody CollectionArticleRequest request)
    {
        return communityService.collectionArticle(request);
    }

    /**
     * 获取当前用户的相册
     * @return
     */
    @ApiOperation("获取当前用户的相册")
    @PostMapping(value = "/GetAlbums")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Pager<CommunityAppendixDto>> getAlbums(@RequestBody BasePageRequest request){
        return communityService.getAlbums(request);
    }

    /**
     * 获取相册
     * @return
     */
    @ApiOperation("获取相册")
    @PostMapping(value = "/GetAlbumsPage")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Pager<CommunityAppendixDto>> getAlbumsPage(@RequestBody AlbumsPageRequest request){
        return communityService.getAlbumsPage(request);
    }
    /**
     * 获取当前用户发布的帖子列表
     * 即：我的动态-帖子
     * @return
     */
    @ApiOperation("获取当前用户发布的帖子列表(即：我的动态-帖子)")
    @PostMapping(value = "/GetPublishArticle")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Pager<BaseArticleDto>> getPublishArticle(@RequestBody AllArticleRequest request)
    {
        return communityService.getPublishArticle(request);
    }
    /**
     * 获取当前用户收藏的帖子列表
     * 即：我的动态-收藏
     * @param request
     * @return
     */
    @ApiOperation("获取当前用户收藏的帖子列表(即：我的动态-收藏)")
    @PostMapping(value = "/GetCollectionArticle")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Pager<BaseArticleDto>> getCollectionArticle(@RequestBody AllArticleRequest request){
        return communityService.getCollectionArticle(request);
    }

    /**
     * 更新帖子状态
     * @return
     */
    @ApiOperation("更新帖子状态")
    @PostMapping(value = "/UpdateArticleStatus")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult updateArticleStatus(@RequestBody UpdateArticleStatusRequest request){
        return communityService.updateArticleStatus(request);
    }
    /**
     * 推荐帖子
     * @return
     */
    @ApiOperation("获取推荐帖子")
    @PostMapping(value = "/GetRecommendArticle")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<List<BaseArticleDto>> getRecommendArticle(@RequestBody RecommendArticleRequest request) {
        return communityService.getRecommendArticle(request);
    }
    /**
     * 分享
     *
     * @param request
     * @return
     */
    @ApiOperation("分享")
    @PostMapping(value = "/ShareArticle")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult shareArticle(@RequestBody ShareArticleRequest request) {
        return communityService.shareArticle(request);
    }

    /**
     * 分享
     *
     * @param request
     * @return
     */
    @ApiOperation("阅读")
    @PostMapping(value = "/ReadArticle")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult readArticle(@RequestBody ReadArticleRequest request) {
        return communityService.readArticle(request);
    }
    //endregion

    //region 评论相关接口
    /**
     * 评论帖子/评论评论
     * @return
     */
    @ApiOperation("评论帖子/评论评论")
    @PostMapping(value = "/CommentArticle")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult commentArticle(@RequestBody CommentArticleRequest request){
        return communityService.commentArticle(request);
    }

    /**
     * 获取评论
     * @return
     */
    @ApiOperation("获取评论列表")
    @PostMapping(value = "/GetCommentArticlePage")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<Pager<CommunityCommentDto>> getCommentArticlePage(@RequestBody CommentArticlePageRequest request){
        return communityService.getCommentArticlePage(request);
    }

    /**
     * 点赞评论/取消点赞评论
     * @return
     */
    @ApiOperation("点赞评论/取消点赞评论")
    @PostMapping(value = "/LikeComment")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult likeComment(@RequestBody LikeCommentRequest request)
    {
        return communityService.likeComment(request);
    }

    /**
     *变更评论状态
     * @return
     */
    @ApiOperation("变更评论状态")
    @PostMapping(value = "/UpdateCommentStatus")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult updateCommentStatus(@RequestBody UpdateCommentStatusRequest request){
        return communityService.updateCommentStatus(request);
    }
    //endregion

    //region 第三方链接

    /**
     * 获取第三方链接
     * @param request
     * @return
     */
    @ApiOperation("获取第三方链接")
    @PostMapping(value = "/GetCommunityExternalLinks")
    public BizResult<List<CommunityExternalLinkDto>> getCommunityExternalLinks(@RequestBody ExternalLinksRequest request) {
        return communityService.getCommunityExternalLinks(request);
    }
    //endregion

    //region 用户
    /**
     * 获取用户信息
     * @param request
     * @return
     */
    @ApiOperation("获取用户信息")
    @PostMapping(value = "/GetCommunityUser")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<CommunityUserDto> getCommunityUser(@RequestBody CommunityUserRequest request){
        return communityService.getCommunityUser(request);
    }
    //endregion

    //region 检测图片回调
    @ApiOperation("检测图片回调")
    @PostMapping(value = "/ImageScanCallback")
    public BizResult ImageScanCallback(@RequestParam(value = "checksum") String checksum, @RequestParam(value = "content") String content){
        ImageScanCallbackRequest request=new ImageScanCallbackRequest();
        request.setContent(content);
        request.setChecksum(checksum);
        return communityService.imageScanCallback(request);
    }
    //endregion

    //region 频道
    /**
     * 分页获取频道
     * @return
     */
    @ApiOperation("分页获取频道")
    @PostMapping(value = "/GetChannel")
    public BizResult<List<ChannelDto>> getChannel(@RequestBody BasePageRequest request){
        return communityService.getChannel(request);
    }
    //endregion

    //region 关注

    /**
     * 获取关注帖子
     * @return
     */
    @ApiOperation("首页关注")
    @PostMapping(value = "/GetFollowArticle")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public  BizResult<Pager<BaseArticleDto>>  getFollowArticle(@RequestBody BasePageRequest request){
        return communityService.getFollowArticle(request);
    }
    //endregion

    //region  获取全局配置的单图

    /**
     * 获取全局配置的占位图
     * @param request
     * @return
     */
    @ApiOperation("获取全局配置的占位图")
    @PostMapping(value = "/GetPlaceholderPicture")
    public BizResult<PlaceholderPictureDto> getPlaceholderPicture(@RequestBody BaseMallIDRequest request){
        return  communityService.getPlaceholderPicture(request);
    }
    //endregion

    //region  话题

    /**
     * 获取话题列表
     * @param request
     * @return
     */
    @ApiOperation("获取话题列表")
    @PostMapping(value = "/GetTopicList")
    public BizResult<List<TopicDto>> getTopicList(@RequestBody TopicListRequest request){
        return  communityService.getTopicList(request);
    }
    //endregion


}

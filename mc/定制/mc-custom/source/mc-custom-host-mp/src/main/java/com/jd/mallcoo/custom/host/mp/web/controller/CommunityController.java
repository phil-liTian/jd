package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.dto.community.*;
import com.jd.mallcoo.custom.mp.contract.request.community.*;
import com.jd.mallcoo.custom.mpcore.service.custom.CommunityService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-19
 */
@RestController
@RequestMapping("Community")
@Api(tags = "社群")
public class CommunityController extends BaseController {
    @Autowired
    private CommunityService communityService;
    //region 标签(废弃)旧标签，已不在使用

    /**
     * 获取标签列表
     *
     * @param request
     * @return
     */
    @ApiOperation("获取标签列表")
    @RequestMapping(value = "/GetTagList", method = RequestMethod.POST)
    public BizResult<Pager<TagDto>> getTagList(@RequestBody TagListRequest request) {
        return communityService.getTagList(request);
    }

    /**
     * 更新标签信息
     *
     * @param request
     * @return
     */
    @ApiOperation("更新标签信息")
    @RequestMapping(value = "/UpdateTag", method = RequestMethod.POST)
    public BizResult updateTag(@RequestBody UpdateTagRequest request) {
        return communityService.updateTag(request);
    }

    /**
     * 获取标签
     *
     * @return
     */
    @ApiOperation("获取标签")
    @RequestMapping(value = "/GetTag", method = RequestMethod.POST)
    public BizResult<TagDto> getTag(@RequestBody IdRequest request) {
        return communityService.getTag(request);
    }

    /**
     * 获取选择标签
     *
     * @param request
     * @return
     */
    @ApiOperation("获取选择标签")
    @RequestMapping(value = "/GetSelectTag", method = RequestMethod.POST)
    public BizResult<List<CommunityTagInfoDto>> getSelectTag(@RequestBody BaseMallIDRequest request) {
        return communityService.getSelectTag(request);
    }
    //endregion

    //region 全局配置

    /**
     * 获取全局配置
     *
     * @return
     */
    @ApiOperation("获取标签列表")
    @PostMapping(value = "/GetConfig")
    public BizResult<CommunityConfigDto> getConfig(@RequestBody BaseMallIDRequest request) {
        return communityService.getConfig(request);
    }

    /**
     * 更新基础信息(
     * 包含热力值&占位图)
     *
     * @return
     */
    @ApiOperation("获取标签列表")
    @PostMapping(value = "/UpdateThermalValue")
    public BizResult updateThermalValue(@RequestBody  CommunityConfigRequest request) {
        return communityService.updateThermalValue(request);
    }
    /**
     * 更新Banner
     *
     * @return
     */
    @ApiOperation("更新Banner")
    @PostMapping(value = "/UpdateBanner")
    public BizResult updateBanner(@RequestBody CommunityConfigRequest request) {
        return communityService.updateBanner(request);
    }

    /**
     * 更新推荐塘
     *
     * @param request
     * @return
     */
    @ApiOperation("更新推荐塘")
    @PostMapping(value = "/UpdateRecommendCircles")
    public BizResult updateRecommendCircles(@RequestBody UpdateRecommendCircleRequest request) {
        return communityService.updateRecommendCircles(request);
    }
    /**
     * 更新自动推荐帖热力值取值范围
     * @return
     */
    @ApiOperation("更新推荐塘")
    @PostMapping(value = "/UpdateThermalValueRange")
    public BizResult updateThermalValueRange(@RequestBody UpdateThermalValueRangeRequest request){
        return communityService.updateThermalValueRange(request);
    }
    //endregion

    //region 跳转链接

    /**
     * 获取标签列表
     *
     * @return
     */
    @ApiOperation("更新推荐塘")
    @PostMapping(value = "/GetExternalLinkList")
    public BizResult<Pager<CommunityExternalLinkDto>> getExternalLinkList(@RequestBody ExternalLinkListRequest request) {
        return communityService.getExternalLinkList(request);
    }

    /**
     * 更新链接
     *
     * @param request
     * @return
     */
    @ApiOperation("更新链接")
    @PostMapping(value = "/UpdateExternalLink")
    public BizResult updateExternalLink(@RequestBody UpdateExternalLinkRequest request) {
        return communityService.updateExternalLink(request);
    }

    /**
     * 获取链接详情
     *
     * @param request
     * @return
     */
    @ApiOperation("获取链接详情")
    @PostMapping(value = "/GetExternalLink")
    public BizResult<CommunityExternalLinkDto> getExternalLink(@RequestBody IdRequest request) {
        return communityService.getExternalLink(request);
    }

    /**
     * 删除链接
     *
     * @param request
     * @return
     */
    @ApiOperation("删除链接")
    @PostMapping(value = "/DeleteExternalLink")
    public BizResult deleteExternalLink(@RequestBody IdRequest request) {
        return communityService.deleteExternalLink(request);
    }
    //endregion

    //region 塘审核

    /**
     * 分页获取需要审核的塘
     *
     * @param request
     * @return
     */
    @ApiOperation("分页获取需要审核的塘")
    @PostMapping(value = "/GetDraftCirclePage")
    public BizResult<Pager<CommunityDraftCircleDto>> getDraftCirclePage(@RequestBody DraftCirclePageRequest request) {
        return communityService.getDraftCirclePage(request);
    }

    /**
     * 审核塘
     *
     * @return
     */
    @ApiOperation("审核塘")
    @PostMapping(value = "/AuditDraftCircle")
    public BizResult auditDraftCircle(@RequestBody AuditDraftCircleRequest request) {
        return communityService.auditDraftCircle(request);
    }

    /**
     * 待审核塘的详情
     *
     * @param request
     * @return
     */
    @ApiOperation("待审核塘的详情")
    @PostMapping(value = "/GetDraftCircle")
    public BizResult<CommunityDraftCircleDto> getDraftCircle(@RequestBody IdRequest request) {
        return communityService.getDraftCircle(request);
    }
    //endregion

    //region 塘

    /**
     * 分页获取塘信息
     *
     * @param request
     * @return
     */
    @ApiOperation("分页获取塘信息")
    @PostMapping(value = "/GetCirclePage")
    public BizResult<Pager<CommunityCircleDto>> getCirclePage(@RequestBody CirclePageRequest request) {
        return communityService.getCirclePage(request);
    }

    /**
     * 根据ID获取详情
     *
     * @param request
     * @return
     */
    @ApiOperation("分页获取塘信息")
    @PostMapping(value = "/GetCircle")
    public BizResult<CommunityCircleDto> getCircle(@RequestBody IdRequest request) {
        return communityService.getCircle(request);
    }

    /**
     * 模糊查询塘
     *
     * @return
     */
    @ApiOperation("模糊查询塘")
    @PostMapping(value = "/GetSelectCircle")
    public BizResult<RecommendCircleDto> getSelectCircle(@RequestBody SelectCircleRequest request) {
        return communityService.getSelectCircle(request);
    }

    /**
     * 删除塘
     *
     * @param request
     * @return
     */
    @ApiOperation("删除塘")
    @PostMapping(value = "/DelCircle")
    public BizResult delCircle(@RequestBody UpdateStatusRequest request) {
        return communityService.delCircle(request);
    }

    /**
     * 更新是否视频上传权限
     *
     * @return
     */
    @ApiOperation("更新是否视频上传权限")
    @PostMapping(value = "/UpdateHasUploadVideo")
    public BizResult updateHasUploadVideo(@RequestBody HasUploadVideoRequest request) {
        return communityService.updateHasUploadVideo(request);
    }

    /**
     * 变更塘商户
     *
     * @param request
     * @return
     */
    @ApiOperation("变更塘商户")
    @PostMapping(value = "/ChangeCircleShop")
    public BizResult changeCircleShop(@RequestBody ChangeCircleShopRequest request) {
        return communityService.changeCircleShop(request);
    }

    /**
     * 更新评论管理
     * @param request
     * @return
     */
    @ApiOperation("更新评论管理")
    @PostMapping(value = "/UpdateManageComment")
    public BizResult updateManageComment(@RequestBody UpdateManageCommentRequest request){
        return communityService.updateManageComment(request);
    }
    /**
     * 获取塘的关系
     * @param request
     * @return
     */
    @ApiOperation("获取塘的关系")
    @PostMapping(value = "/GetCircleRelationship")
    public BizResult<List<CircleRelationshipDto>> getCircleRelationship(@RequestBody  IdRequest request){
        return communityService.getCircleRelationship(request);
    }
    //endregion

    //region 帖子

    /**
     * 分页获取帖子
     *
     * @param request
     * @return
     */
    @ApiOperation("分页获取帖子")
    @PostMapping(value = "/GetArticlePage")
    public BizResult<Pager<CommunityArticleDto>> getArticlePage(@RequestBody ArticlePageRequest request) {
        return communityService.getArticlePage(request);
    }


    /**
     * 获取帖子详情
     *
     * @return
     */
    @ApiOperation("获取帖子详情")
    @PostMapping(value = "/GetArticle")
    public BizResult<CommunityArticleDto> getArticle(@RequestBody IdRequest request) {
        return communityService.getArticle(request);
    }

    /**
     * 删除帖子
     *
     * @param request
     * @return
     */
    @ApiOperation("分页获取帖子")
    @PostMapping(value = "/DelArticle")
    public BizResult delArticle(@RequestBody UpdateStatusRequest request) {
        return communityService.delArticle(request);
    }

    /**
     * 审核
     *
     * @return
     */
    @ApiOperation("审核")
    @PostMapping(value = "/AuditArticle")
    public BizResult<Long> auditArticle(@RequestBody AuditArticleRequest request) {
        return communityService.auditArticle(request);
    }
    /**
     * 分页获取推荐帖子
     *
     * @param request
     * @return
     */
    @ApiOperation("分页获取推荐帖子")
    @PostMapping(value = "/GetRecommendArticlePage")
    public BizResult<Pager<RecommendArticleDto>> getRecommendArticlePage(@RequestBody RecommendArticlePageRequest request) {
        return communityService.getRecommendArticlePage(request);
    }


    /**
     * 添加推荐帖子
     * @return
     */
    @ApiOperation("添加推荐帖子")
    @PostMapping(value = "/AddRecommendArticle")
    public BizResult  addRecommendArticle(@RequestBody AddRecommendArticleRequest request) {
        return communityService.addRecommendArticle(request);
    }

    /**
     * 更新推荐帖子状态
     * 删除
     * @return
     */
    @ApiOperation("添加推荐帖子")
    @PostMapping(value = "/UpdateRecommendArticleStatus")
    public  BizResult updateRecommendArticleStatus(@RequestBody UpdateStatusRequest request){
        return communityService.updateRecommendArticleStatus(request);
    }

    /**
     * 更新权重
     * @param request
     * @return
     */
    @ApiOperation("更新推荐贴权重")
    @PostMapping(value = "/UpdateRecommendArticleRank")
    public BizResult  updateRecommendArticleRank(@RequestBody UpdateRankRequest request){
        return communityService.updateRecommendArticleRank(request);
    }

    /**
     * 更新贴的增量点赞数
     * @return
     */
    @ApiOperation("更新贴的增量点赞数")
    @PostMapping(value = "/UpdateArticleBaseLikeCount")
    public  BizResult updateArticleBaseLikeCount(@RequestBody UpdateArticleBaseLikeCountRequest request){
        return communityService.updateArticleBaseLikeCount(request);
    }
    //endregion

    //region 评论

    /**
     * 分页获取评论
     *
     * @param request
     * @return
     */
    @ApiOperation("分页获取评论")
    @PostMapping(value = "/GetCommentPage")
    public BizResult<Pager<CommunityCommentDto>> getCommentPage(@RequestBody CommentPageRequest request) {
        return communityService.getCommentPage(request);
    }

    /**
     * 删除评论
     *
     * @param request
     * @return
     */
    @ApiOperation("删除评论")
    @PostMapping(value = "/DelComment")
    public BizResult delComment(@RequestBody UpdateStatusRequest request) {
        return communityService.delComment(request);
    }
    //endregion

    //region 研发配置

    /**
     * 获取研发配置
     *
     * @param request
     * @return
     */
    @ApiOperation("获取研发配置")
    @PostMapping(value = "/GetExtendConfig")
    public BizResult<ExtendConfigDto> getExtendConfig(@RequestBody BaseMallIDRequest request) {
        return communityService.getExtendConfig(request);
    }

    /**
     * 更新研发配置
     *
     * @param request
     * @return
     */
    @ApiOperation("更新研发配置")
    @PostMapping(value = "/UpdateExtendConfig")
    public BizResult updateExtendConfig(@RequestBody UpdateExtendConfigRequest request) {
        return communityService.updateExtendConfig(request);
    }
    //endregion

    //region 频道

    /**
     * 获取
     *
     * @return
     */
    @ApiOperation("获取频道列表")
    @PostMapping(value = "/GetCommunityChannelList")
    public BizResult<Pager<CommunityChannelDto>> getCommunityChannelList(@RequestBody CommunityChannelListRequest request) {
        return communityService.getCommunityChannelList(request);
    }

    /**
     * 添加渠道
     *
     * @return
     */
    @ApiOperation("添加频道")
    @PostMapping(value = "/AddCommunityChannel")
    public BizResult addCommunityChannel(@RequestBody AddCommunityChannelRequest request) {
        return communityService.addCommunityChannel(request);
    }

    /**
     * 查询频道详情
     * @param request
     * @return
     */
    @ApiOperation("查询频道详情")
    @PostMapping(value = "/GetCommunityChannel")
    public BizResult getCommunityChannel(@RequestBody IdRequest request){
        return communityService.getCommunityChannel(request);
    }

    /**
     *更新权重
     * @param request
     * @return
     */
    @ApiOperation("更新频道权重")
    @PostMapping(value = "/UpdateChannelRank")
    public BizResult  updateChannelRank(@RequestBody AddCommunityChannelRequest request){
        return communityService.updateChannelRank(request);
    }

    /**
     * 更新详情
     * @param request
     * @return
     */
    @ApiOperation("更新频道")
    @PostMapping(value = "/UpdateCommunityChannel")
    public BizResult updateCommunityChannel(@RequestBody AddCommunityChannelRequest request)
    {
        return communityService.updateCommunityChannel(request);
    }
    /**
     * 变更渠道状态
     * @return
     */
    @ApiOperation("查询频道详情")
    @PostMapping(value = "/UpdateChannelStatus")
    public BizResult updateChannelStatus(@RequestBody UpdateStatusRequest request){
        return communityService.updateChannelStatus(request);
    }

    /**
     * 获取频道用于选择
     * @return
     */
    @ApiOperation("查询频道详情")
    @PostMapping(value = "/GetSelectChannel")
    public BizResult<List<SelectChannelDto>>  getSelectChannel(@RequestBody  BaseMallIDRequest request){
        return communityService.getSelectChannel(request);
    }
    //endregion

    //region  大标签，小标签

    /**
     * 获取标签
     *
     * @return
     */
    @ApiOperation("获取标签")
    @PostMapping(value = "/GetCommunityLabelList")
    public BizResult<Pager<CommunityLabelDto>> getCommunityLabelList(@RequestBody CommunityLabelListRequest request) {
        return communityService.getCommunityLabelList(request);
    }

    /**
     * 添加标签
     *
     * @return
     */
    @ApiOperation("添加标签")
    @PostMapping(value = "/AddCommunityLabel")
    public BizResult addCommunityLabel(@RequestBody AddCommunityLabelRequest request) {
        return communityService.addCommunityLabel(request);
    }

    /**
     * 获取选择标签
     *
     * @return
     */
    @ApiOperation("添加标签")
    @PostMapping(value = "/GetSelectLabel")
    public BizResult<List<SelectLabelDto>> getSelectLabel(@RequestBody SelectLabelRequest request) {
        return communityService.getSelectLabel(request);
    }

    /**
     * 变更标签状态
     *
     * @return
     */
    @ApiOperation("变更标签状态")
    @PostMapping(value = "/UpdateLabelStatus")
    public BizResult updateLabelStatus(@RequestBody UpdateStatusRequest request) {
        return communityService.updateLabelStatus(request);
    }
    //endregion

    //region 话题

    /**
     * 获取话题
     *
     * @return
     */
    @ApiOperation("获取话题")
    @PostMapping(value = "/GetTopicList")
    public BizResult<Pager<CommunityTopicDto>> getTopicList(@RequestBody TopicListRequest request) {
        return communityService.getTopicList(request);
    }

    /**
     * 获取标签
     *
     * @return
     */
    @ApiOperation("获取话题")
    @PostMapping(value = "/AddTopic")
    public BizResult addTopic(@RequestBody AddTopicRequest request) {
        return communityService.addTopic(request);
    }


    /**
     * 绑定小标签
     *
     * @param request
     * @return
     */
    @ApiOperation("绑定小标签")
    @PostMapping(value = "/BindLabel")
    public BizResult bindLabel(@RequestBody BindLabelRequest request) {
        return communityService.bindLabel(request);
    }

    /**
     * 根据id获取话题详情
     *
     * @return
     */
    @ApiOperation("根据id获取话题详情")
    @PostMapping(value = "/GetTopic")
    public BizResult<CommunityTopicDto> getTopic(@RequestBody IdRequest request) {
        return communityService.getTopic(request);
    }

    /**
     * 更新话题状态
     *
     * @return
     */
    @ApiOperation("根据id获取话题详情")
    @PostMapping(value = "/UpdateTopicStatus")
    public BizResult updateTopicStatus(@RequestBody UpdateStatusRequest request) {
        return communityService.updateTopicStatus(request);
    }
    //endregion
}

package com.jd.mallcoo.custom.core.service.custom;

import com.alibaba.fastjson.JSONObject;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.*;
import com.jd.mallcoo.custom.contract.dto.community.*;
import com.jd.mallcoo.custom.contract.dto.community.scan.*;
import com.jd.mallcoo.custom.contract.request.community.*;
import com.jd.mallcoo.custom.core.client.promotion.PromotionClient;
import com.jd.mallcoo.custom.core.client.promotion.dto.GetInformationListRequest;
import com.jd.mallcoo.custom.core.client.shopping.ShoppingClient;
import com.jd.mallcoo.custom.core.client.shopping.dto.GetDetailListRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.tuan.ClientTuan;
import com.jd.mallcoo.custom.core.client.tuan.dto.GetTuanListByIdsRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.GetUserRequest;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.core.repository.mongo.community.*;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.BaseRequest;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.scheduling.annotation.Async;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import reactor.util.function.Tuple3;
import reactor.util.function.Tuples;

import java.time.Duration;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.concurrent.*;
import java.util.regex.Pattern;
import java.util.stream.Collectors;
import java.util.stream.IntStream;

/**
 * 社群
 * @author liuxiaoqing45
 * @date 2022-09-16
 */
@Service
public class CommunityService extends ServiceBase {

    @Autowired
    private CommunityConfigRepository communityConfigRepository;

    @Autowired
    private CommunityTagRecordRepository communityTagRecordRepository;

    @Autowired
    private CommunityTagRepository communityTagRepository;

    @Autowired
    private CommunityCircleRepository communityCircleRepository;

    @Autowired
    private CommunityDraftCircleRepository communityDraftCircleRepository;

    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;

    @Autowired
    private CommunityCircleRecordRepository communityCircleRecordRepository;

    @Autowired
    private CommunityExternalLinkRepository communityExternalLinkRepository;

    @Autowired
    private CommunityArticleRepository communityArticleRepository;

    @Autowired
    private CommunityAppendixRepository communityAppendixRepository;

    @Autowired
    private CommunityArticleRecordRepository communityArticleRecordRepository;

    @Autowired
    private CommunityCommentRepository communityCommentRepository;

    @Autowired
    private CommunityCommentRecordRepository communityCommentRecordRepository;

    @Autowired
    private ClientTuan clientTuan;

    @Autowired
    private PromotionClient promotionClient;

    @Autowired
    private ShoppingClient shoppingClient;

    @Autowired
    private CommunityUserRepository communityUserRepository;

    @Autowired
    private ClientUser clientuser;

    @Autowired
    private CommunityArticleViewRecordRepository communityArticleViewRecordRepository;

    @Autowired
    private AsyncService asyncService;

    @Autowired
    private  CommunityTopicRepository communityTopicRepository;
    @Autowired
    private CommunityChannelRepository communityChannelRepository;
    @Autowired
    private CommunityCircleRelationshipRepository communityCircleRelationshipRepository;
    //region 首页Banner

    /**
     * 获取首页Banner
     *
     * @param request
     * @return
     */
    public BizResult<BannerDto> getBanner(BaseMallIDRequest request) {
        var config = communityConfigRepository.getConfigByMallId(request.getMallID());
        if (config != null) {
            List<BannerDto.BannerItem> banners = new ArrayList<>();
            //if (!CollectionUtils.isEmpty(config.getTagBanners())) {
            //    List<Long> tagIds = communityTagRepository.getTagIdByThermalValue(request.getMallID(), config.getTagBanners().stream().map(CommunityConfig.TagBanner::getTagId).collect(Collectors.toList()));
            //    if (tagIds != null && tagIds.size() > 0) {
            //        var tagId = tagIds.get(0);
            //        //region  判断用户标签
            //        if (LoginUtil.getUserId() != null && LoginUtil.getUserId() > 0) {
            //            var userTagIds = communityTagRecordRepository.getInterestTagByUserId(request.getMallID()
            //                    , LoginUtil.getUserId());
            //            tagIds = tagIds.stream().filter(
            //                    x -> userTagIds.contains(x)).collect(Collectors.toList());
            //            if (!CollectionUtils.isEmpty(tagIds)) {
            //                tagId = tagIds.get(0);
            //            }
            //        }
            //        //endregion
            //        //region 取第一屏Banner
            //        var selectTagId = tagId;
            //        var banner = config.getTagBanners().stream().filter(
            //                x -> selectTagId.equals(x.getTagId())).findFirst().orElse(null);
            //        if (banner != null) {
            //            BannerDto.BannerItem bannerItem = new BannerDto.BannerItem();
            //            bannerItem.setUrl(banner.getUrl());
            //            bannerItem.setPicture(banner.getPicture());
            //            bannerItem.setTitle(banner.getTitle());
            //            banners.add(bannerItem);
            //        }
            //        //endregion
            //    }
            //}
            if (!CollectionUtils.isEmpty(config.getBanners())) {
                banners.addAll(
                        config.getBanners().stream().map(x -> {
                            BannerDto.BannerItem banner = new BannerDto.BannerItem();
                            banner.setUrl(x.getUrl());
                            banner.setPicture(x.getPicture());
                            banner.setTitle(x.getTitle());
                            return banner;
                        }).collect(Collectors.toList()));
            }
            var result = new BannerDto();
            result.setBannerHeight(config.getBannerHeight() <= 0 ? 750 : config.getBannerHeight());
            result.setBanners(banners);
            return new BizResult(result);
        }
        return new BizResult();
    }
    //endregion

    //region 兴趣标签 废弃

    /**
     * 获取商场兴趣标签
     *
     * @param request
     * @return
     */
    @Deprecated
    public BizResult<List<CommunityTagDto>> getCommunityTags(BasePageRequest request) {
        var where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var list = communityTagRepository.getPage(request.getPageIndex(), request.getPageSize(), where, CommunityTagDto.class, "ThermalValue", null);
        return new BizResult<>(list.getData());
    }

    /**
     * 选择兴趣标签
     *
     * @return
     */
    @Deprecated
    public BizResult selectTag(SelectTagRequest request) {
        if (CollectionUtils.isEmpty(request.getTagIds())) {
            return new BizResult(0, "至少选择一个标签ID");
        }
        for (var tagId :
                request.getTagIds()) {
            communityTagRecordRepository.selectTag(request.getMallID(), LoginUtil.getUserId(), tagId);
        }
        var communityUser = communityUserRepository.getCommunityUser(request.getMallID(), LoginUtil.getUserId());
        var tags = communityTagRepository.getTagsByTagIds(request.getMallID(), request.getTagIds());
        if (!CollectionUtils.isEmpty(tags)) {
            List<CommunityTagInfo> tagInfos = tags.stream().map(item -> {
                CommunityTagInfo info = new CommunityTagInfo();
                info.setId(item.getId());
                info.setTagNo(item.getTagNo());
                info.setName(item.getName());
                return info;
            }).collect(Collectors.toList());
            communityUserRepository.updateTagIds(communityUser.getId(), tagInfos);
        }
        return new BizResult();
    }

    /**
     * 获取推荐塘
     *
     * @return
     */
    public BizResult<List<CommunityCircleDto>> getRecommendCircle(BaseMallIDRequest request) {
        var tagIds = communityTagRecordRepository.getInterestTagByUserId(request.getMallID(), LoginUtil.getUserId());
        return new BizResult(communityTagRepository.getCommunityCircleByTagIds(request.getMallID(), tagIds));
    }
    //endregion

    //region 塘相关接口
    //region 新增&编辑塘
    /**
     * 新增塘
     * GetBanner
     *
     * @return
     */
    public BizResult<NewCircleDto> newCircle(NewCircleRequest request) {
        //region 参数验证
        if (!request.getType().equals(1)  && request.getType().equals(2) && request.getType().equals(3)) {
            return new BizResult(0, "参数异样");
        }
        //if (request.getTagId() == 0) {
        //    return new BizResult(0, "请选择塘标签");
        //}
        if (StringUtils.isEmpty(request.getName())) {
            return new BizResult(0, "请填写塘名称");
        }
        if (StringUtils.isEmpty(request.getBriefIntro())) {
            return new BizResult(0, "请填写塘简介");
        }
        if (StringUtils.isEmpty(request.getBackground())) {
            return new BizResult(0, "请选择塘背景图");
        }
        if(request.getId()>0) {
            if (request.getAuditStatus().equals(1)) {
                return updateCircle(request);
            } else if (request.getAuditStatus().equals(0) || request.getAuditStatus().equals(-1)) {
                return updateDraftCircle(request);
            } else {
                return new BizResult(0, "参数异常");
            }
        }
        //endregion
        if(request.getType().equals(2)){
            if(communityCircleRepository.getExistsShopCircleByUserId(request.getMallID(), LoginUtil.getUserId())){
                return new BizResult(0, "已有审核通过的店铺塘");
            }else  if (communityDraftCircleRepository.getExistsShopCircleByUserId(request.getMallID(), LoginUtil.getUserId())) {
                return new BizResult(0, "已有审核中的店铺塘");
            }
        }
        //var tag = communityTagRepository.getCommunityTagById(request.getMallID(), request.getTagId());
        //if (tag == null) {
        //    return new BizResult(0, "请选择塘标签");
        //}
        var userInfo = getCurrUser(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
        //var communityTagInfo = new CommunityTagInfo(tag.getId(), tag.getName(), tag.getTagNo());
        CommunityDraftCircle communityDraftCircle = CommunityDraftCircle.CreateEntity(CommunityDraftCircle.class);
        communityDraftCircle.setMallid(request.getMallID());
        communityDraftCircle.setCircleNo(autoIncrementedStringRepository.getNextCode("TT", request.getMallID(), CommunityCircle.class.getName(),
                "CircleNo", "000000"));
        communityDraftCircle.setApplyType(1);
        communityDraftCircle.setType(request.getType());
       // communityDraftCircle.setTagInfo(communityTagInfo);
        communityDraftCircle.setShopData(request.getShopData());
        communityDraftCircle.setHasShowShopInfo(request.isHasShowShopInfo());
        //region 用户信息
        communityDraftCircle.setAvatar(userInfo.getAvatar());
        communityDraftCircle.setUserId(LoginUtil.getUserId());
        communityDraftCircle.setNickName(userInfo.getNickName());
        communityDraftCircle.setMobile(userInfo.getMobile());
        communityDraftCircle.setName(request.getName());
        communityDraftCircle.setBriefIntro(request.getBriefIntro());
        communityDraftCircle.setBackground(request.getBackground());
        communityDraftCircle.setAuditStatus(0);
        communityDraftCircle.setLogs(new ArrayList<>());
        communityDraftCircle.getLogs().add(new OperateLog(LoginUtil.getUserId(),
                userInfo.getNickName(), LocalDateTime.now(),
                "提交创建塘申请"));
        if (communityDraftCircle.getType().equals(1)) {
            return newPersonalCircle(communityDraftCircle);
        }
        communityDraftCircle = communityDraftCircleRepository.saveEntity(communityDraftCircle);
        //endregion
        if (communityDraftCircle.getId() > 0) {
            var result = new NewCircleDto();
            result.setType(communityDraftCircle.getType());
            result.setAuditStatus(0);
            return new BizResult(result);
        } else {
            return new BizResult(0, "申请塘失败");
        }
    }

    /**
     * 更新塘信息
     * @param request
     * @return
     */
    public BizResult<NewCircleDto> updateCircle(NewCircleRequest request) {
        var circle = communityCircleRepository.getCommunityCircleById(request.getMallID(), request.getId());
        if (circle == null) {
            return new BizResult(0, "塘不存在");
        }
        if(circle.getType().equals(1)&&!request.getType().equals(1)){
            var draftCircle=communityDraftCircleRepository.getDraftCircleByCircleNo(request.getMallID(),circle.getCircleNo());
            if(draftCircle!=null&&(draftCircle.getAuditStatus()==-1||draftCircle.getAuditStatus()==0)){//表示之前提交过，且正在审核
                if(draftCircle.getType().equals(3)&&request.getType().equals(2)){
                    if(communityCircleRepository.getExistsShopCircleByUserId(request.getMallID(), LoginUtil.getUserId())){
                        return new BizResult(0, "已有审核通过的店铺塘");
                    }else  if (communityDraftCircleRepository.getExistsShopCircleByUserId(request.getMallID(), LoginUtil.getUserId())) {
                        return new BizResult(0, "已有审核中的店铺塘");
                    }
                }
                draftCircle=draftCircle.CreateEntity();
                draftCircle=ModelConverterUtil.toVo(request,CommunityDraftCircle.class);
                draftCircle.setAuditStatus(0);
                draftCircle=communityDraftCircleRepository.updateDraftCircle(draftCircle,true);
                if(draftCircle==null){
                    return new BizResult(0, "编辑塘失败");
                }else{
                    var result = new NewCircleDto();
                    result.setId(draftCircle.getId());
                    result.setType(draftCircle.getType());
                    result.setAuditStatus(request.getAuditStatus());
                    return new BizResult(result);
                }
            }
            if(request.getType().equals(2)){
                if(communityCircleRepository.getExistsShopCircleByUserId(request.getMallID(), LoginUtil.getUserId())){
                    return new BizResult(0, "已有审核通过的店铺塘");
                }else  if (communityDraftCircleRepository.getExistsShopCircleByUserId(request.getMallID(), LoginUtil.getUserId())) {
                    return new BizResult(0, "已有审核中的店铺塘");
                }
            }
            CommunityDraftCircle communityDraftCircle =ModelConverterUtil.toVo(circle,CommunityDraftCircle.class);
            communityDraftCircle.setApplyType(2);
            communityDraftCircle.setType(request.getType());
            // communityDraftCircle.setTagInfo(communityTagInfo);
            communityDraftCircle.setShopData(request.getShopData());
            communityDraftCircle.setHasShowShopInfo(request.isHasShowShopInfo());
            //region 用户信息
            communityDraftCircle.setAvatar(circle.getAvatar());
            communityDraftCircle.setUserId(LoginUtil.getUserId());
            communityDraftCircle.setNickName(circle.getNickName());
            communityDraftCircle.setMobile(circle.getMobile());
            communityDraftCircle.setName(request.getName());
            communityDraftCircle.setBriefIntro(request.getBriefIntro());
            communityDraftCircle.setBackground(request.getBackground());
            communityDraftCircle.setAuditStatus(0);
            communityDraftCircle.setLogs(new ArrayList<>());
            communityDraftCircle.setUpdateTime(LocalDateTime.now());
            communityDraftCircle.setCreateTime(LocalDateTime.now());
            communityDraftCircle.getLogs().add(new OperateLog(LoginUtil.getUserId(),
                    circle.getNickName(), LocalDateTime.now(),
                    "提交变更塘申请"));
            communityDraftCircle.setId(0);
            communityDraftCircle = communityDraftCircleRepository.saveEntity(communityDraftCircle);
            if (communityDraftCircle.getId() > 0) {
                var result = new NewCircleDto();
                result.setType(communityDraftCircle.getType());
                result.setAuditStatus(0);
                return new BizResult(result);
            } else {
                return new BizResult(0, "变更塘分类失败");
            }

        }else if(!circle.getType().equals(request.getType())){
            return new BizResult(0, "参数异常");
        }
        circle=circle.CreateEntity();
        circle=ModelConverterUtil.toVo(request,CommunityCircle.class);
        circle=communityCircleRepository.updateCommunityCircle(circle);
        if(circle==null){
            return new BizResult(0, "编辑塘失败");
        }else{
            var result = new NewCircleDto();
            result.setId(circle.getId());
            result.setType(circle.getType());
            result.setAuditStatus(1);
            return new BizResult(result);
        }
    }

    /**
     * 更新审核塘的信息
     * @param request
     * @return
     */
    public BizResult<NewCircleDto> updateDraftCircle(NewCircleRequest request){
        var draftCircle = communityDraftCircleRepository.getDraftCircleById(request.getMallID(), request.getId(),request.getAuditStatus());
        if (draftCircle == null) {
            return new BizResult(0, "塘不存在");
        }
        if(!draftCircle.getAuditStatus().equals(0)&&!draftCircle.getAuditStatus().equals(-1)){
            return new BizResult(0, "该塘的状态不支持塘编辑");
        }
        if((request.getType().equals(2)&&draftCircle.getType().equals(2)&&draftCircle.getAuditStatus().equals(-1))||(draftCircle.getType().equals(3)&&request.getType().equals(2))){
            if(communityCircleRepository.getExistsShopCircleByUserId(request.getMallID(), LoginUtil.getUserId())){
                return new BizResult(0, "已有审核通过的店铺塘");
            }else  if (communityDraftCircleRepository.getExistsShopCircleByUserId(request.getMallID(), LoginUtil.getUserId())) {
                return new BizResult(0, "已有审核中的店铺塘");
            }
        }
        draftCircle=draftCircle.CreateEntity();
        draftCircle=ModelConverterUtil.toVo(request,CommunityDraftCircle.class);
        draftCircle.setAuditStatus(0);
        draftCircle=communityDraftCircleRepository.updateDraftCircle(draftCircle,true);
        if(draftCircle==null){
            return new BizResult(0, "编辑塘失败");
        }else{
            var result = new NewCircleDto();
            result.setId(draftCircle.getId());
            result.setType(draftCircle.getType());
            result.setAuditStatus(request.getAuditStatus());
            return new BizResult(result);
        }
    }
    //endregion
    /**
     * 添加个人塘
     *
     * @return
     */
    public BizResult<NewCircleDto> newPersonalCircle(CommunityDraftCircle communityDraftCircle) {
        var result = new NewCircleDto();
        CommunityCircle communityCircle = CommunityCircle.CreateEntity(CommunityCircle.class);
        communityCircle = ModelConverterUtil.toVo(communityDraftCircle, CommunityCircle.class);
        communityCircle.setCreateTime(LocalDateTime.now());
        communityCircle.setCreatorId(communityDraftCircle.getUserId());
        communityCircle.setCreator(communityDraftCircle.getNickName());
        communityCircle.setUpdateTime(LocalDateTime.now());
        communityCircle.setUpdatorId(communityDraftCircle.getUserId());
        communityCircle.setUpdator(communityDraftCircle.getNickName());
        communityCircle.setStatus(1);
        communityCircleRepository.saveEntity(communityCircle);
        result.setId(communityCircle.getId());
        result.setType(communityCircle.getType());
        result.setAuditStatus(1);
        return new BizResult(result);
    }

    /**
     * 获取塘详情
     *
     * @return
     */
    public BizResult<CommunityCircleDto> getCircle(CircleRequest request) {
        var circle = communityCircleRepository.getCommunityCircleById(request.getMallID(), request.getId());
        if (circle == null) {
            return new BizResult(0, "塘不存在");
        }
        if (circle.getUpdateUserInfoTime() == null ||
                Duration.between(circle.getUpdateUserInfoTime(), LocalDateTime.now()).toMinutes() >= 30) {
            asyncService.asyncDo(() -> {
                updateCircleUserData(circle);
            });
        }
        if (!circle.getStatus().equals(1)) {
            return new BizResult(0, "该塘已删除");
        }
        var result = ModelConverterUtil.toVo(circle, CommunityCircleDto.class);
        result.setCircleMain(circle.getUserId() == LoginUtil.getUserId());
        //region 判断创建塘/加入
        if (LoginUtil.getUserId() != null && LoginUtil.getUserId() > 0) {
            var record = communityCircleRecordRepository.getCircleIdByUserId(request.getMallID(), LoginUtil.getUserId(), new ArrayList<Long>() {
                {
                    add(result.getId());
                }
            }, null);
            result.setCircleMain(LoginUtil.getUserId() == result.getUserId());
            if (!CollectionUtils.isEmpty(record)) {
                result.setHasJoin(record.stream().filter(m -> m.getCircleId() == result.getId() && m.getType() == 1).findAny().isPresent());
            }
        }
        //endregion
        //region 用户简介
        var userData = clientuser.getUser(
                new GetUserRequest(request.getMallID(), "", result.getUserId()));
        if (userData.getCode() == 1 && userData.getData() != null) {
            result.setUserBriefIntro(userData.getData().Remark1);
        }
        //endregion
        return new BizResult<>(result);
    }

    /**
     * 获取当前用户创建的塘
     *
     * @return
     */
    public BizResult<List<CommunityCircleDto>> getCreatedCircle(CreatedCirclePageRequest request) {
        var isCircle=false;
        if (request.getUserId() == null || request.getUserId() <= 0) {
            request.setUserId(LoginUtil.getUserId());
            isCircle=true;
        }
        List<CommunityCircleDto> result=new ArrayList<>();
        var where = Criteria.where(DBConsts.MAll_ID)
                .is(request.getMallID()).and("Status").is(1)
                .and("UserId").is(request.getUserId());
        var list = communityCircleRepository.getPage(request.getPageIndex(), request.getPageSize(),
                where, CommunityCircleDto.class, DBConsts.CREATE_TIME, null);
        //region 判断创建塘/加入
        if (LoginUtil.getUserId() != null && LoginUtil.getUserId() > 0 && !CollectionUtils.isEmpty(list.getData())) {
            List<Long> circleIds = list.getData().stream().map(CommunityCircleDto::getId).collect(Collectors.toList());
            var record = communityCircleRecordRepository.getCircleIdByUserId(request.getMallID(), LoginUtil.getUserId(), circleIds, null);
            if (!CollectionUtils.isEmpty(record)) {
                list.getData().forEach(item -> {
                    item.setCircleMain(LoginUtil.getUserId() == item.getUserId());
                    item.setHasJoin(record.stream().filter(m -> m.getCircleId() == item.getId() && m.getType() == 1).findAny().isPresent());
                });
            } else {
                list.getData().forEach(item -> {
                    item.setCircleMain(LoginUtil.getUserId() == item.getUserId());
                });
            }
        }
        //endregion
        if(!CollectionUtils.isEmpty(list.getData())){
            result.addAll(list.getData());
        }
        //region 获取审核中或者审核不通过的塘
        if(isCircle){
            long skip=0;
            int pageSize=0;
            if(!CollectionUtils.isEmpty(list.getData())){
                if(list.getData().size()<request.getPageSize())
                {
                    skip=0;
                    pageSize=request.getPageSize()-list.getData().size();
                }
            }else
            {
                var  circlePage=list.getTotalCount()/request.getPageSize();
                if(request.getPageIndex()>circlePage){
                    int firstPageSkip=request.getPageSize()-((int)(list.getTotalCount()%request.getPageSize()));
                    if(firstPageSkip==request.getPageSize()){
                        skip=(request.getPageIndex()-circlePage-1)*request.getPageSize();
                    }else{
                        skip=(request.getPageIndex()-circlePage-1-1)*request.getPageSize()+firstPageSkip;
                    }
                    pageSize=request.getPageSize();
                }
            }
            if(pageSize>0){
                var  circles=communityDraftCircleRepository.getDraftCircleList(skip,pageSize,LoginUtil.getUserId(),request.getMallID());
                if(!CollectionUtils.isEmpty(circles)){
                    result.addAll(ModelConverterUtil.toVos(circles,CommunityCircleDto.class));
                }
            }
        }
        //endregion
        return new BizResult(result);
    }

    /**
     * 获取当前用户加入的塘
     *
     * @param request
     * @return
     */
    public BizResult<List<CommunityCircleDto>> getJoinCircle(JoinCirclePageRequest request) {
        //var joinCircleIds = communityCircleRecordRepository.getJoinCircleByUserId(request.getMallID(), LoginUtil.getUserId());
        //if (CollectionUtils.isEmpty(joinCircleIds)) {
        //    return new BizResult(new ArrayList<>());
        //}
        if (request.getUserId() == null || request.getUserId() <= 0) {
            request.setUserId(LoginUtil.getUserId());
        }
        var result = communityCircleRecordRepository.getJoinCircle(request);
        //region 判断创建塘/加入
        if (LoginUtil.getUserId() != null && LoginUtil.getUserId() > 0 && !CollectionUtils.isEmpty(result)) {
            List<Long> circleIds = result.stream().map(CommunityCircleDto::getId).collect(Collectors.toList());
            var record = communityCircleRecordRepository.getCircleIdByUserId(request.getMallID(), LoginUtil.getUserId(), circleIds, null);
            if (!CollectionUtils.isEmpty(record)) {
                result.forEach(item -> {
                    item.setCircleMain(LoginUtil.getUserId() == item.getUserId());
                    item.setHasJoin(record.stream().filter(m -> m.getCircleId() == item.getId() && m.getType() == 1).findAny().isPresent());
                });
            } else {
                result.forEach(item -> {
                    item.setCircleMain(LoginUtil.getUserId() == item.getUserId());
                });
            }
        }
        //endregion
        return new BizResult(result);
        //var joinCircleIds = communityCircleRecordRepository.getJoinCircleByUserId(request.getMallID(), LoginUtil.getUserId());
        //if (CollectionUtils.isEmpty(joinCircleIds)) {
        //    return new BizResult(new ArrayList<>());
        //}
        //var where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("Status").is(1).and(DBConsts.ID).in(joinCircleIds);
        //var list = communityCircleRepository.getPage(request.getPageIndex(), request.getPageSize(), where, CommunityCircleDto.class, "ThermalValue", null);
        ////region 判断创建塘/加入
        //if(LoginUtil.getUserId()!=null&&LoginUtil.getUserId()>0&&!CollectionUtils.isEmpty(list.getData())){
        //    List<Long> circleIds=list.getData().stream().map(CommunityCircleDto::getId).collect(Collectors.toList());
        //    var record=communityCircleRecordRepository.getCircleIdByUserId(request.getMallID(),LoginUtil.getUserId(),circleIds,null);
        //    if(!CollectionUtils.isEmpty(record)) {
        //        list.getData().forEach(item -> {
        //            item.setCircleMain(LoginUtil.getUserId() == item.getUserId());
        //            item.setHasJoin(record.stream().filter(m -> m.getCircleId() == item.getId() && m.getType() == 1).findAny().isPresent());
        //        });
        //    }else{
        //        list.getData().forEach(item -> {
        //            item.setCircleMain(LoginUtil.getUserId() == item.getUserId());
        //        });
        //    }
        //}
        ////endregion
        //return new BizResult(list.getData());
    }

    /**
     * 获取所有塘
     *
     * @return
     */
    public BizResult<Pager<CommunityCircleDto>> getAllCircle(AllCircleRequest request) {
        var where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("Status").is(1);
        if (request.getTagId() != null && request.getTagId() != 0) {
            where = where.and("TagInfo.Id").is(request.getTagId());
        }
        if (!StringUtils.isEmpty(request.getName())) {
            Pattern pattern = Pattern.compile("^.*" + request.getName() + ".*$", Pattern.CASE_INSENSITIVE);
            where = where.and("Name").regex(pattern);
        }
        if (request.getUserId() != null && request.getUserId() > 0) {
            where = where.and("UserId").is(request.getUserId());
        }
        if (request.getType() != null && request.getType() > 0) {
            where = where.and("Type").is(request.getType());
        }
        if(request.getChannelId()!=null&&request.getChannelId().longValue()>0){
            List<Long> circleIds=communityCircleRelationshipRepository.getCircleIdsByChannelId(request.getMallID(),request.getChannelId());
            where = where.and(DBConsts.ID).in(circleIds);
        }
        ISortFunction sort = x -> x.with(Sort.by(Sort.Direction.DESC, "Status"))
                .with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
        if (request.getSortType() != null) {
            if (request.getSortType() == 1) {
                sort = x -> x.with(Sort.by(Sort.Direction.DESC, "YearThermalValue"));
            } else if (request.getSortType() == 2) {
                sort = x -> x.with(Sort.by(Sort.Direction.DESC, "MonthlyThermalValue"));
            }
            else if (request.getSortType() == 3) {
                sort = x -> x.with(Sort.by(Sort.Direction.DESC, "Type"));
            }
        }
        var result = communityCircleRepository.getPage(request.getPageIndex(), request.getPageSize(), where, CommunityCircleDto.class, sort, null);
        //region 判断创建塘/加入
        if (LoginUtil.getUserId() != null && LoginUtil.getUserId() > 0 && !CollectionUtils.isEmpty(result.getData())) {
            List<Long> circleIds = result.getData().stream().map(CommunityCircleDto::getId).collect(Collectors.toList());
            var record = communityCircleRecordRepository.getCircleIdByUserId(request.getMallID(), LoginUtil.getUserId(), circleIds, null);
            if (!CollectionUtils.isEmpty(record)) {
                result.getData().forEach(item -> {
                    item.setCircleMain(LoginUtil.getUserId() == item.getUserId());
                    item.setHasJoin(record.stream().filter(m -> m.getCircleId() == item.getId() && m.getType() == 1).findAny().isPresent());
                });
            } else {
                result.getData().forEach(item -> {
                    item.setCircleMain(LoginUtil.getUserId() == item.getUserId());
                });
            }
        }
        //endregion
        return new BizResult(result);
    }

    /**
     * 加入塘
     *
     * @return
     */
    public BizResult joinCircle(JoinCircleRequest request) {
        var circle = communityCircleRepository.getCommunityCircleById(request.getMallID(), request.getCircleId());
        if (circle == null) {
            return new BizResult(0, "您选择的塘不存在");
        }
        if (!circle.getStatus().equals(1)) {
            return new BizResult(0, "您选择的塘已下线");
        }
        var hasJoinCircle = communityCircleRecordRepository.hasJoinCircle(request.getMallID(), LoginUtil.getUserId(), request.getCircleId());
        if (request.getType() == 1) {//订阅
            if (hasJoinCircle) {
                return new BizResult(0, "已订阅，请勿重复操作");
            }
            var userInfo = getCurrUser(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
            CommunityCircleRecord communityCircleRecord = CommunityCircleRecord.CreateEntity(CommunityCircleRecord.class);
            communityCircleRecord.setCircleId(request.getCircleId());
            communityCircleRecord.setUserId(LoginUtil.getUserId());
            communityCircleRecord.setAvatar(userInfo.getAvatar());
            communityCircleRecord.setNickName(userInfo.getNickName());
            communityCircleRecord.setMallid(request.getMallID());
            communityCircleRecord.setType(1);
            communityCircleRecordRepository.saveEntity(communityCircleRecord);
            asyncService.asyncDo(() -> {
                //region 计算
                //region 加标签
                var communityUser = communityUserRepository.getCommunityUser(request.getMallID(),
                        communityCircleRecord.getUserId());
                communityTagRecordRepository.selectTag(request.getMallID(), communityCircleRecord.getUserId(),
                        circle.getTagInfo().getId());
                if (CollectionUtils.isEmpty(communityUser.getTagInfos()) || !communityUser.getTagInfos().stream().filter(x -> x.getId() == circle.getTagInfo().getId()).findAny().isPresent()) {
                    communityUserRepository.addTagIds(communityUser.getId(), circle.getTagInfo());
                }
                //endregion

                communityUser = communityUserRepository.getCommunityUser(request.getMallID(),
                        circle.getUserId());
                communityCircleRepository.updateSubscriptionCount(circle.getId(), 1);
                communityUserRepository.updateSubscriptionCount(communityUser.getId(), 1);
                //endregion
            });
        } else if (request.getType() == 2) {
            if (!hasJoinCircle) {
                return new BizResult(0, "您未订阅此塘");
            }
            communityCircleRecordRepository.deleteCircleRecord(request.getMallID(), LoginUtil.getUserId(), request.getCircleId());
            asyncService.asyncDo(() -> {
                //region 计算
                var user = communityUserRepository.getCommunityUser(request.getMallID(), circle.getUserId());
                communityCircleRepository.updateSubscriptionCount(circle.getId(), -1);
                communityUserRepository.updateSubscriptionCount(user.getId(), -1);
                //endregion
            });
        } else {
            return new BizResult(0, "参数异常");
        }
        return new BizResult();
    }

    /**
     * 获取商场推荐塘
     *
     * @return
     */
    public BizResult<List<CommunityCircleDto>> getMallRecommendCircle(BaseMallIDRequest request) {
        var config = communityConfigRepository.getConfigByMallId(request.getMallID());
        if (config == null || CollectionUtils.isEmpty(config.getRecommendCircles())) {
            return new BizResult<>();
        }
        return new BizResult<>(communityCircleRepository.getCommunityCircleByCircleIds(request.getMallID(), config.getRecommendCircles().stream().map(CommunityConfig.RecommendCircle::getCircleId).collect(Collectors.toList())));
    }

    /**
     * 获取塘推荐
     * @param request
     * @return
     */
    public BizResult<CircleRecommendDto> getCircleRecommend(BaseMallIDRequest request) {
        var config = communityConfigRepository.getConfigByMallId(request.getMallID());
        CircleRecommendDto result = new CircleRecommendDto();
        result.setRecommendCircleTitle(config.getRecommendCircleTitle());
        result.setRedCircleListTitle(config.getRedCircleListTitle());
        result.setWhiteCircleListTitle(config.getWhiteCircleListTitle());
        //获取订阅的塘
        var joinCircles = communityCircleRecordRepository.getCircleIdByUserId(request.getMallID(), LoginUtil.getUserId(), null, 1);
        List<Long> joinCircleIds = joinCircles.stream().map(x -> x.getCircleId()).collect(Collectors.toList());
        //红榜&白榜
        if (config.isHasManualCircleList() && !CollectionUtils.isEmpty(config.getManualCircleList())) {//是否开启人工推荐
            List<Long> redCircleIds = config.getManualCircleList().stream().filter(x -> x.getType().equals(4)).map(x -> x.getCircleId()).collect(Collectors.toList());
            if (!CollectionUtils.isEmpty(redCircleIds)) {
                var redCircles = communityCircleRepository.getCommunityCircleByCircleIds(
                        request.getMallID(),
                        redCircleIds
                );
                if (!CollectionUtils.isEmpty(redCircles)) {
                    result.setRedCircleList(redCircles);
                }
            }
            List<Long> whiteCircleIds = config.getManualCircleList().stream().filter(x -> x.getType().equals(5)).map(x -> x.getCircleId()).collect(Collectors.toList());
            if (!CollectionUtils.isEmpty(redCircleIds)) {
                var whiteCircles = communityCircleRepository.getCommunityCircleByCircleIds(
                        request.getMallID(),
                        whiteCircleIds
                );
                if (!CollectionUtils.isEmpty(whiteCircles)) {
                    result.setWhiteCircleList(whiteCircles);
                }
            }
        } else {
            var redDataWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("Status").is(1);
            ISortFunction redDataSort = x ->
                    x.with(Sort.by(Sort.Direction.DESC, "MonthlyThermalValue"));
            var redDataPage = communityCircleRepository.getPage(1, 3, redDataWhere, CommunityCircleDto.class, redDataSort, null);
            result.setRedCircleList(redDataPage.getData());

            var whiteWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("Status").is(1);
            if (!CollectionUtils.isEmpty(result.getRedCircleList())) {
                whiteWhere = whiteWhere.and(DBConsts.ID).nin(result.getRedCircleList().stream().map(x -> x.getId()).collect(Collectors.toList()));
            }
            ISortFunction whiteSort = x ->
                    x.with(Sort.by(Sort.Direction.DESC, "SevenDaysThermalValue"));
            var whiteDataPage = communityCircleRepository.getPage(1, 3, whiteWhere, CommunityCircleDto.class, whiteSort, null);
            result.setWhiteCircleList(whiteDataPage.getData());
        }
        //推荐
        List<CommunityCircleDto> recommendCircle = new ArrayList<>();
        if (CollectionUtils.isEmpty(config.getRecommendCircle())) {
            List<CommunityConfig.RecommendCircle> recommendCircleConfig = new ArrayList<>();
            CommunityConfig.RecommendCircle circleConfig = new CommunityConfig.RecommendCircle();
            circleConfig.setType(1);
            recommendCircleConfig.add(circleConfig);
            CommunityConfig.RecommendCircle circleConfigTwo = new CommunityConfig.RecommendCircle();
            circleConfigTwo.setType(2);
            recommendCircleConfig.add(circleConfigTwo);
            config.setRecommendCircle(recommendCircleConfig);
        }
        var bigChannelIds = getChannelIdsByUserId(request.getMallID(), LoginUtil.getUserId(), 1);
        var smallChannelIds = getChannelIdsByUserId(request.getMallID(), LoginUtil.getUserId(), 2);
        var bigCircleIds = communityCircleRelationshipRepository.getCircleIdsByChannelId(request.getMallID(), bigChannelIds);
        var smallCircleIds = communityCircleRelationshipRepository.getCircleIdsByChannelId(request.getMallID(), smallChannelIds);
        var manualCircle = config.getRecommendCircle().stream().filter(x -> x.getType().equals(1)).findFirst().orElse(null);
        if (manualCircle != null) {
            joinCircleIds.add(manualCircle.getCircleId());
        }
        for (var circleConfig : config.getRecommendCircle()) {
            if (circleConfig.getType().equals(1)) {
                if (!CollectionUtils.isEmpty(bigCircleIds)) {
                    bigCircleIds = bigCircleIds.stream().filter(x -> !joinCircleIds.contains(x)).collect(Collectors.toList());
                    if (!CollectionUtils.isEmpty(bigCircleIds)) {
                        var bigCircle = communityCircleRepository.getCommunityCircleByCircleIdsOrderThermalValue(request.getMallID(), bigCircleIds);
                        if (bigCircle != null) {
                            joinCircleIds.add(bigCircle.getId());
                            recommendCircle.add(ModelConverterUtil.toVo(bigCircle, CommunityCircleDto.class));
                        }

                    }
                }
            } else if (circleConfig.getType().equals(2)) {
                if (!CollectionUtils.isEmpty(smallCircleIds)) {
                    smallCircleIds = smallCircleIds.stream().filter(x -> !joinCircleIds.contains(x)).collect(Collectors.toList());
                    if (!CollectionUtils.isEmpty(smallCircleIds)) {
                        var smallCircle = communityCircleRepository.getCommunityCircleByCircleIdsOrderThermalValue(request.getMallID(), smallCircleIds);
                        if (smallCircle != null) {
                            joinCircleIds.add(smallCircle.getId());
                            recommendCircle.add(ModelConverterUtil.toVo(smallCircle, CommunityCircleDto.class));
                        }
                    }
                }
            } else if (circleConfig.getType().equals(3)) {
                var circle = communityCircleRepository.getCommunityCircleById(request.getMallID(), circleConfig.getCircleId());
                recommendCircle.add(ModelConverterUtil.toVo(circle, CommunityCircleDto.class));
            }
        }
        if(!CollectionUtils.isEmpty(recommendCircle)){
            result.setRecommendCircle(recommendCircle);
        }

        //region 判断创建塘/加入
        List<Long> resultIds=new ArrayList<>();
        if(!CollectionUtils.isEmpty(result.getRedCircleList())){
            resultIds.addAll(result.getRedCircleList().stream().map(x->x.getId()).collect(Collectors.toList()));
        }
        if(!CollectionUtils.isEmpty(result.getWhiteCircleList())){
            resultIds.addAll(result.getWhiteCircleList().stream().map(x->x.getId()).collect(Collectors.toList()));
        }
        if(!CollectionUtils.isEmpty(result.getRecommendCircle())){
            resultIds.addAll(result.getRecommendCircle().stream().map(x->x.getId()).collect(Collectors.toList()));
        }
        if (LoginUtil.getUserId() != null && LoginUtil.getUserId() > 0 && !CollectionUtils.isEmpty(resultIds)) {
            var record = communityCircleRecordRepository.getCircleIdByUserId(request.getMallID(), LoginUtil.getUserId(), resultIds, null);
            if(!CollectionUtils.isEmpty(result.getRedCircleList())){
                result.getRedCircleList().forEach(item -> {
                    item.setCircleMain(LoginUtil.getUserId() == item.getUserId());
                    item.setHasJoin(record.stream().filter(m -> m.getCircleId() == item.getId() && m.getType() == 1).findAny().isPresent());
                });
            }
            if(!CollectionUtils.isEmpty(result.getWhiteCircleList())){
                result.getWhiteCircleList().forEach(item -> {
                    item.setCircleMain(LoginUtil.getUserId() == item.getUserId());
                    item.setHasJoin(record.stream().filter(m -> m.getCircleId() == item.getId() && m.getType() == 1).findAny().isPresent());
                });
            }
            if(!CollectionUtils.isEmpty(result.getRecommendCircle())){
                result.getRecommendCircle().forEach(item -> {
                    item.setCircleMain(LoginUtil.getUserId() == item.getUserId());
                    item.setHasJoin(record.stream().filter(m -> m.getCircleId() == item.getId() && m.getType() == 1).findAny().isPresent());
                });
            }
        }
        return new BizResult<>(result);
    }

    /**
     * 获取塘或者审核塘的的详情
     * 用于编辑
     * @param request
     * @return
     */
    public BizResult<CircleOrDraftCircleDto> getCircleOrDraftCircle(CircleOrDraftCircleRequest request) {
       if(request.getAuditStatus().equals(1))
       {
           var circle = communityCircleRepository.getCommunityCircleById(request.getMallID(), request.getId());
           if (circle == null) {
               return new BizResult(0, "塘不存在");
           }
           var result=ModelConverterUtil.toVo(circle,CircleOrDraftCircleDto.class);
           if(circle.getType().equals(2)||circle.getType().equals(3)){
               var draftCircle=communityDraftCircleRepository.getDraftCircleByNo(request.getMallID(),circle.getCircleNo());
               result.setShopData(draftCircle.getShopData());
           }
           return new BizResult<>(result);
       }else if(request.getAuditStatus().equals(0)||request.getAuditStatus().equals(-1)){
          var draftCircle=communityDraftCircleRepository.getDraftCircleById(request.getMallID(), request.getId(),request.getAuditStatus());
           if (draftCircle == null) {
               return new BizResult(0, "塘不存在");
           }
           var result=ModelConverterUtil.toVo(draftCircle,CircleOrDraftCircleDto.class);
           if(draftCircle.getAuditStatus().equals(-1)&&draftCircle.getAuditInfo()!=null){
               result.setAuditRemarks(draftCircle.getAuditInfo().getRemarks());
           }
           return new BizResult<>(result);
       }else{
           return new BizResult(0, "参数异常");
       }
    }

    /**
     * 撤销审核的塘
     * @return
     */
    public BizResult cancelDraftCircle(CircleRequest request){
        var draftCircle = communityDraftCircleRepository.getDraftCircleById(request.getMallID(), request.getId());
        if (draftCircle == null) {
            return new BizResult(0, "塘不存在");
        }
        if(!draftCircle.getAuditStatus().equals(0)&&!draftCircle.getAuditStatus().equals(-1)){
            return new BizResult(0, "该塘的状态不支持撤销");
        }
        draftCircle=communityDraftCircleRepository.updateAuditStatus(draftCircle.getMallid(),draftCircle.getId(),-2,draftCircle.getUserId(),draftCircle.getNickName());
        if(draftCircle==null){
            return new BizResult(0,"撤销失败");
        }
        return new BizResult();
    }
    //endregion

    //region 帖子
    //region 帖子新增&编辑
    /**
     * 发布文章
     */
    public BizResult<PublishArticleDto> publishArticle(PublishArticleRequest request) {
        if (request.getId() > 0) {//编辑
            return updateArticle(request);
        }
        if (request.isDraft()) {//草稿
            return publishDraftArticle(request);
        }
        //region  判断参数
        if (request.getCircleId() <= 0) {
            return new BizResult(0, "请选择塘");
        }
        // endregion
        var result = new PublishArticleDto();
        CommunityArticle communityArticle = CommunityArticle.CreateEntity(CommunityArticle.class);
        var channel = communityChannelRepository.getCommunityChannelById(request.getMallID(), request.getChannelId());
        if (channel == null) {
            return new BizResult(0, "您选择的频道不存在");
        }
        if (channel.getStatus() != 1) {
            return new BizResult(0, "您选择的频道已下线");
        }
        var circle = communityCircleRepository.getCommunityCircleById(request.getMallID(), request.getCircleId());
        if (circle == null) {
            return new BizResult(0, "您选择的塘不存在");
        }
        if (!circle.getStatus().equals(1)) {
            return new BizResult(0, "您选择的塘已下线");
        }
        var communityUser = communityUserRepository.getCommunityUser(request.getMallID(), LoginUtil.getUserId());
        if (communityUser == null) {
            return new BizResult(0, "查询用户信息失败");
        }
        var userInfo = getCurrUser(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
        List<Long> newTopicIds = new ArrayList<>();
        //region 处理话题
        if (!CollectionUtils.isEmpty(request.getTopics())) {
            for (var item : request.getTopics()) {
                if (item.getId() <= 0) {
                    CommunityTopic topic = CommunityTopic.CreateEntity(CommunityTopic.class);
                    topic.setCreatorId(userInfo.getID());
                    topic.setCreator(userInfo.getNickName());
                    topic.setUpdatorId(userInfo.getID());
                    topic.setUpdator(userInfo.getNickName());
                    topic.setUpdateTime(LocalDateTime.now());
                    topic.setName(item.getName());
                    topic.setMallid(request.getMallID());
                    topic.setStatus(1);
                    topic = communityTopicRepository.saveEntity(topic);
                    if (topic.getId() <= 0) {
                        if (!CollectionUtils.isEmpty(newTopicIds)) {
                            communityTopicRepository.deleteTopic(newTopicIds);
                        }
                        return new BizResult(0, "查询用户信息失败");
                    }
                    item.setId(topic.getId());
                    newTopicIds.add(topic.getId());
                }
            }
            communityArticle.setTopics(ModelConverterUtil.toVos(request.getTopics(), CommunityArticle.TopicInfo.class));
        }
        //endregion
        communityArticle.setCommunityUserId(communityUser.getId());
        communityArticle.setMallid(request.getMallID());
        //region 用户信息
        communityArticle.setUserId(LoginUtil.getUserId());
        communityArticle.setMobile(userInfo.getMobile());
        communityArticle.setNickName(userInfo.getNickName());
        communityArticle.setAvatar(userInfo.getAvatar());
        //endregion
        communityArticle.setArticleNo(autoIncrementedStringRepository.getNextCode("T", request.getMallID(),
                CommunityArticle.class.getName(),
                "ArticleNo", "00000000"));
        communityArticle.setTitle(request.getTitle());
        communityArticle.setContent(request.getContent());
        communityArticle.setPictures(request.getPictures());
        communityArticle.setCircleInfo(new CommunityCircleInfo(circle.getId(), circle.getName(), circle.getCircleNo()));
        communityArticle.setExternalLinks(ModelConverterUtil.toVos(request.getExternalLinks(), ExternalLinkInfo.class));
        if (channel != null) {
            communityArticle.setChannelId(channel.getId());
            communityArticle.setChannelName(channel.getName());
        }
        //region 状态
        communityArticle.setStatus(1);
        communityArticle.setAutoReviewStatus(0);
        communityArticle.setManualReviewStatus(0);
        communityArticle.setUpdateArticleTime(LocalDateTime.now());
        communityArticle.setCreateTime(LocalDateTime.now());
        //endregion
        //region 日志
        communityArticle.setLogs(new ArrayList<>());
        communityArticle.getLogs().add(new OperateLog(LoginUtil.getUserId(),
                userInfo.getNickName(), LocalDateTime.now(),
                "发布帖子"));
        //endregion
        var newArticle = communityArticleRepository.saveEntity(communityArticle);
        if (newArticle.getId() <= 0) {
            if (!CollectionUtils.isEmpty(newTopicIds)) {
                communityTopicRepository.deleteTopic(newTopicIds);
            }
            return new BizResult(0, "发布帖子失败");
        }
        //region 删除草稿
        communityArticleRepository.deleteDraft(request.getMallID(), LoginUtil.getUserId());
        //endregion
        result.setId(communityArticle.getId());
        result.setStatus(communityArticle.getStatus());
        //region 计算
        asyncService.asyncDo(() -> {
            //添加标签
            updateUserLabel(newArticle,1,newArticle.getUserId());
            //添加附件
            addAppendixes(newArticle);
            //文章数量
            updateArticleCount(newArticle, 1);
            //塘和频道和话题的关系
            if(newArticle.getCircleInfo()!=null){
                updateCircleRelationshipRepository(newArticle.getMallid(), newArticle.getCircleInfo().getId(), newArticle.getChannelId(), newArticle.getChannelName());
                if (!CollectionUtils.isEmpty(newArticle.getTopics())) {
                    updateCircleRelationshipRepository(newArticle.getMallid(), newArticle.getCircleInfo().getId(), newArticle.getTopics());
                }
            }

        });
        //endregion
        return new BizResult(result);
    }

    /**
     * 添加附件表
     */
    @Async
    public void addAppendixes(CommunityArticle article)
    {
         if(!CollectionUtils.isEmpty(article.getPictures())){
             article.setPictures(new ArrayList<>());
         }
         //获取附件列表
         var appendixes=communityAppendixRepository.getAppendixes(article.getMallid(),article.getId());
         var deletePictures=appendixes.stream().filter(x->(x.getType()==0||x.getType()==1||((x.getType()==3||x.getType()==4)&&!article.getPictures().contains(x.getContent())))).collect(Collectors.toList());
         if(!CollectionUtils.isEmpty(deletePictures)){
             communityAppendixRepository.deleteAppendix(deletePictures.stream().map(x->x.getId()).collect(Collectors.toList()), -2);
         }
         List<CommunityAppendix> addAppendixes=new ArrayList<>();
         if(!StringUtils.isEmpty(article.getTitle())){
             CommunityAppendix appendix = new CommunityAppendix();
             appendix.setIsDel(false);
             appendix.setMallid(article.getMallid());
             appendix.setCreateTime(LocalDateTime.now());
             appendix.setUpdateTime(LocalDateTime.now());
             appendix.setUserId(article.getUserId());
             appendix.setArticleId(article.getId());
             if (article.getCircleInfo() != null) {
                 appendix.setCircleId(article.getCircleInfo().getId());
             }
             appendix.setChannelId(article.getChannelId());
             appendix.setArticleTime(article.getCreateTime());
             appendix.setType(0);
             appendix.setContent(article.getContent());
             appendix.setDataId(UUID.randomUUID().toString());
             addAppendixes.add(appendix);
         }
        if(!StringUtils.isEmpty(article.getTitle())){
            CommunityAppendix appendix = new CommunityAppendix();
            appendix.setIsDel(false);
            appendix.setMallid(article.getMallid());
            appendix.setCreateTime(LocalDateTime.now());
            appendix.setUpdateTime(LocalDateTime.now());
            appendix.setUserId(article.getUserId());
            appendix.setArticleId(article.getId());
            if (article.getCircleInfo() != null) {
                appendix.setCircleId(article.getCircleInfo().getId());
            }
            appendix.setChannelId(article.getChannelId());
            appendix.setArticleTime(article.getCreateTime());
            appendix.setType(0);
            appendix.setContent(article.getContent());
            appendix.setDataId(UUID.randomUUID().toString());
            addAppendixes.add(appendix);
        }
        if(!CollectionUtils.isEmpty(article.getPictures())) {
            List<String> videoFolder=new ArrayList<>(){{add("mp4");add("webm");add("ogg");}};
            var picturesAppendixes=article.getPictures().stream().filter(x -> !appendixes.contains(x)&&!StringUtils.isEmpty(x)).map(x -> {
                CommunityAppendix appendix = new CommunityAppendix();
                appendix.setIsDel(false);
                appendix.setMallid(article.getMallid());
                appendix.setCreateTime(LocalDateTime.now());
                appendix.setUpdateTime(LocalDateTime.now());
                appendix.setUserId(article.getUserId());
                appendix.setArticleId(article.getId());
                if (article.getCircleInfo() != null) {
                    appendix.setCircleId(article.getCircleInfo().getId());
                }
                appendix.setChannelId(article.getChannelId());
                appendix.setArticleTime(article.getCreateTime());
                var folder=x.substring(x.lastIndexOf(".")+1).toLowerCase();
                if(videoFolder.contains(folder)){
                    appendix.setType(3);
                }else{
                    appendix.setType(2);
                }
                appendix.setContent(x);
                appendix.setDataId(UUID.randomUUID().toString());
               return appendix;
            }).collect(Collectors.toList());
            if(!CollectionUtils.isEmpty(picturesAppendixes)){
                addAppendixes.addAll(picturesAppendixes);
            }
        }
        communityAppendixRepository.addAppendixes(addAppendixes);
    }
    /**
     * 编辑文章
     * @param request
     * @return
     */
    public BizResult<PublishArticleDto> updateArticle(PublishArticleRequest request) {
        var article = communityArticleRepository.getCommunityArticleById(request.getMallID(), request.getId());
        if (article == null) {
            return new BizResult(0, "帖子不存在");
        }
        var userInfo = getCurrUser(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
        CommunityArticle communityArticle = ModelConverterUtil.toVo(request, CommunityArticle.class);
        communityArticle.setId(request.getId());
        //region 处理话题
        List<Long> newTopicIds = new ArrayList<>();
        if (!CollectionUtils.isEmpty(request.getTopics())) {
            for (var item : request.getTopics()) {
                if (item.getId() <= 0) {
                    CommunityTopic topic = CommunityTopic.CreateEntity(CommunityTopic.class);
                    topic.setCreatorId(userInfo.getID());
                    topic.setCreator(userInfo.getNickName());
                    topic.setUpdatorId(userInfo.getID());
                    topic.setUpdator(userInfo.getNickName());
                    topic.setUpdateTime(LocalDateTime.now());
                    topic.setName(item.getName());
                    topic.setMallid(request.getMallID());
                    topic.setStatus(1);
                    topic = communityTopicRepository.saveEntity(topic);
                    if (topic.getId() <= 0) {
                        if (!CollectionUtils.isEmpty(newTopicIds)) {
                            communityTopicRepository.deleteTopic(newTopicIds);
                        }
                        return new BizResult(0, "查询用户信息失败");
                    }
                    item.setId(topic.getId());
                    newTopicIds.add(topic.getId());
                }
            }
            communityArticle.setTopics(ModelConverterUtil.toVos(request.getTopics(), CommunityArticle.TopicInfo.class));
        }
        //endregion
        var newArticle = communityArticleRepository.updateArticle(communityArticle);
        if(newArticle==null){//编辑失败
            if (!CollectionUtils.isEmpty(newTopicIds)) {
                communityTopicRepository.deleteTopic(newTopicIds);
            }
            return new BizResult(0, "编辑失败");
        }
        //region 计算
        asyncService.asyncDo(() -> {
            //region 添加附件
            addAppendixes(newArticle);
            //endregion
            //塘和频道和话题的关系
            if(newArticle.getCircleInfo()!=null){
                updateCircleRelationshipRepository(newArticle.getMallid(), newArticle.getCircleInfo().getId(), newArticle.getChannelId(), article.getChannelName());
                if (!CollectionUtils.isEmpty(newArticle.getTopics())) {
                    updateCircleRelationshipRepository(newArticle.getMallid(), newArticle.getCircleInfo().getId(), article.getTopics());
                }
            }

        });
        return new BizResult<>();
    }

    /**
     *存草稿
     * @return
     */
    public BizResult<PublishArticleDto> publishDraftArticle(PublishArticleRequest request){
        var userInfo = getCurrUser(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
        var communityUser = communityUserRepository.getCommunityUser(request.getMallID(), LoginUtil.getUserId());
        if (communityUser == null) {
            return new BizResult(0, "查询用户信息失败");
        }
        CommunityArticle communityArticle = CommunityArticle.CreateEntity(CommunityArticle.class);
        communityArticle.setCommunityUserId(communityUser.getId());
        communityArticle.setMallid(request.getMallID());
        //region 用户信息
        communityArticle.setUserId(LoginUtil.getUserId());
        communityArticle.setMobile(userInfo.getMobile());
        communityArticle.setNickName(userInfo.getNickName());
        communityArticle.setAvatar(userInfo.getAvatar());
        //endregion
        communityArticle.setArticleNo(autoIncrementedStringRepository.getNextCode("T", request.getMallID(),
                CommunityArticle.class.getName(),
                "ArticleNo", "00000000"));
        communityArticle.setTitle(request.getTitle());
        communityArticle.setContent(request.getContent());
        communityArticle.setPictures(request.getPictures());

        communityArticle.setExternalLinks(ModelConverterUtil.toVos(request.getExternalLinks(), ExternalLinkInfo.class));
        //region 状态
        communityArticle.setStatus(-3);
        communityArticle.setAutoReviewStatus(1);
        communityArticle.setManualReviewStatus(0);
        //endregion
        //region
        communityArticle.setLogs(new ArrayList<>());
        communityArticle.getLogs().add(new OperateLog(LoginUtil.getUserId(),
                userInfo.getNickName(), LocalDateTime.now(),
                "存草稿"));
        communityArticle.setTopics(ModelConverterUtil.toVos(request.getTopics(), CommunityArticle.TopicInfo.class));
        if(request.getChannelId()>0){
            var channel=communityChannelRepository.getCommunityChannelById(request.getMallID(), request.getChannelId());
            if(channel==null){
                return new BizResult(0, "您选择的频道不存在");
            }
            if (channel.getStatus()!=1) {
                return new BizResult(0, "您选择的频道已下线");
            }
            communityArticle.setChannelId(channel.getId());
            communityArticle.setChannelName(channel.getName());
        }
        if(request.getCircleId()>0){
            var circle = communityCircleRepository.getCommunityCircleById(request.getMallID(), request.getCircleId());
            if (circle == null) {
                return new BizResult(0, "您选择的塘不存在");
            }
            if (!circle.getStatus().equals(1)) {
                return new BizResult(0, "您选择的塘已下线");
            }
            communityArticle.setCircleInfo(new CommunityCircleInfo(circle.getId(), circle.getName(), circle.getCircleNo()));
        }

        //endregion
        communityArticle = communityArticleRepository.saveEntity(communityArticle);
        var newArticle=communityArticle;
        if (communityArticle.getId() <= 0) {
            return new BizResult(0, "保存草稿失败");
        }
        //endregion
        var result = new PublishArticleDto();
        result.setId(communityArticle.getId());
        result.setStatus(communityArticle.getStatus());
        return new BizResult<>();
    }

    /**
     * 获取草稿
     * @return
     */
    public BizResult<ArticleDto> getDraftArticle(BaseMallIDRequest request){
        var article = communityArticleRepository.getDraftArticle(request.getMallID(), LoginUtil.getUserId());
        if (article == null) {
            return new BizResult(0, "帖子不存在");
        }else{
            return new BizResult(ModelConverterUtil.toVo(article,ArticleDto.class));
        }
    }
    //endregion

    /**
     * 获取帖子详情
     *
     * @return
     */
    public BizResult<ArticleDto> getArticle(ArticleRequest request) {
        var article = communityArticleRepository.getCommunityArticleById(request.getMallID(), request.getId());
        if (article == null) {
            return new BizResult(0, "帖子不存在");
        }
        var circle = communityCircleRepository.getCommunityCircleById(request.getMallID(),
                article.getCircleInfo()==null?0:article.getCircleInfo().getId());
        //if (circle == null) {
        //    return new BizResult(0, "塘不存在");
        //}
        if (article.getUpdateUserInfoTime() == null ||
                Duration.between(article.getUpdateUserInfoTime(), LocalDateTime.now()).toMinutes() >= 30) {
            asyncService.asyncDo(() -> {
                updateArticleUserData(article);
            });
        }
        var result = ModelConverterUtil.toVo(article, ArticleDto.class);
        if(circle!=null){
            result.setCircleType(circle.getType());
            result.setCircleBackground(circle.getBackground());
            if (LoginUtil.getUserId() != null && LoginUtil.getUserId() > 0) {
                result.setHasManageComment(circle.isHasManageComment() &&LoginUtil.getUserId() == result.getUserId());
            }
        }
        //region 判断收藏\点赞\自发布
        if (LoginUtil.getUserId() != null && LoginUtil.getUserId() > 0) {
            var record = communityArticleRecordRepository.getArticleIdByUserId(request.getMallID(), LoginUtil.getUserId(), new ArrayList<Long>() {
                {
                    add(result.getId());
                }
            }, null);
            result.setHasPublish(LoginUtil.getUserId() == result.getUserId());
            if (!CollectionUtils.isEmpty(record)) {
                result.setHasLike(record.stream().filter(m -> m.getArticleId() == result.getId() && m.getType() == 1).findAny().isPresent());
                result.setHasCollection(record.stream().filter(m -> m.getArticleId() == result.getId() && m.getType() == 2).findAny().isPresent());
            }
        }
        //endregion
        //region 获取链接
        if (!CollectionUtils.isEmpty(result.getExternalLinks())) {
            try {
                //region 第三方链接
                List<Long> ids = result.getExternalLinks().stream()
                        .filter(x -> x.getType() == 0).map(x -> Long.valueOf(x.getId()))
                        .collect(Collectors.toList());
                if (!CollectionUtils.isEmpty(ids)) {
                    var links = communityExternalLinkRepository.getExternalLinkByIds(article.getMallid(), ids);
                    if (!CollectionUtils.isEmpty(links)) {
                        result.getExternalLinks().forEach(item -> {
                            if (item.getType() == 0) {
                                var link = links.stream().filter(x -> String.valueOf(x.getId()).equals(item.getId())).findFirst().orElse(null);
                                if (link != null) {
                                    item.setPhoto(link.getThumbnail());
                                    item.setTitle(link.getTitle());
                                    if (!link.getIsDel()) {
                                        item.setUrl(link.getUrl());
                                    }
                                }
                            }

                        });
                    }
                }
                //endregion
                //region 团购
                ids = result.getExternalLinks().stream()
                        .filter(x -> x.getType() == 4).map(x -> Long.valueOf(x.getId()))
                        .collect(Collectors.toList());
                if (!CollectionUtils.isEmpty(ids)) {
                    var tuanRes = clientTuan.
                            GetTuanListByIds(new GetTuanListByIdsRequest(ids));
                    if (tuanRes.getCode() == 1 && !CollectionUtils.isEmpty(tuanRes.getData().Tuans)) {
                        if (!CollectionUtils.isEmpty(tuanRes.getData().Tuans)) {
                            result.getExternalLinks().forEach(item -> {
                                if (item.getType() == 4) {
                                    var tuan = tuanRes.getData().Tuans.stream().filter(x -> String.valueOf(x.ID).equals(item.getId())).findFirst().orElse(null);
                                    if (tuan != null) {
                                        item.setPhoto(StringUtils.isEmpty(tuan.SmallImage) ? tuan.BigImage : tuan.SmallImage);
                                        item.setTitle(tuan.Name);
                                        item.setPrice(tuan.Price);
                                    }
                                }
                            });
                        }
                    }
                }
                //endregion
                //region 活动&优惠
                ids = result.getExternalLinks().stream()
                        .filter(x -> x.getType() == 2 || x.getType() == 3).map(x -> Long.valueOf(x.getId()))
                        .collect(Collectors.toList());
                if (!CollectionUtils.isEmpty(ids)) {
                    var promotionRes = promotionClient.GetInformationList(new GetInformationListRequest(request.getMallID(), ids));
                    if (promotionRes.getCode() == 1 && !CollectionUtils.isEmpty(promotionRes.getData())) {
                        result.getExternalLinks().forEach(item -> {
                            if (item.getType() == 2 || item.getType() == 3) {
                                var promotion = promotionRes.getData().stream().filter(x -> String.valueOf(x.ID).equals(item.getId())).findFirst().orElse(null);
                                if (promotion != null) {
                                    item.setPhoto(promotion.Photo);
                                    item.setTitle(promotion.Name);
                                    item.setPrice(promotion.PayAmount);
                                    item.setBonus(new Double(promotion.DeductionBonus).longValue());
                                    item.setRemarks(String.valueOf(promotion.TotalCount));
                                }
                            }
                        });
                    }
                }
                //endregion
                //region 电商
                ids = result.getExternalLinks().stream()
                        .filter(x -> x.getType() == 1).map(x -> Long.valueOf(x.getId()))
                        .collect(Collectors.toList());
                if (!CollectionUtils.isEmpty(ids)) {
                    var shoppingRes = shoppingClient.GetDetailList(new GetDetailListRequest(request.getMallID(), ids));
                    if (shoppingRes.getCode() == 1 && !CollectionUtils.isEmpty(shoppingRes.getData())) {
                        result.getExternalLinks().forEach(item -> {
                            if (item.getType() == 1) {
                                var shopping = shoppingRes.getData().stream().filter(x -> String.valueOf(x.ID).equals(item.getId())).findFirst().orElse(null);
                                if (shopping != null) {
                                    item.setPhoto(shopping.Photo);
                                    item.setTitle(shopping.Name);
                                    item.setPrice(shopping.SumPrice);
                                }
                            }
                        });
                    }
                }
                //endregion
            } catch (Exception e) {
                // throw  e;
            }
        }
        //endregion
        return new BizResult<>(result);
    }
    //region 帖的点赞，收藏，转发，阅读
    /**
     * 点赞/取消点赞
     *
     * @param request
     * @return
     */
    public BizResult likeArticle(LikeArticleRequest request) {
        ArticleRecordRequest recordRequest = ModelConverterUtil.toVo(request, ArticleRecordRequest.class);
        recordRequest.setBusinessType(1);
        return ArticleRecord(recordRequest);
    }

    /**
     * 收藏/取消收藏
     *
     * @param request
     * @return
     */
    public BizResult collectionArticle(CollectionArticleRequest request) {
        ArticleRecordRequest recordRequest = ModelConverterUtil.toVo(request, ArticleRecordRequest.class);
        recordRequest.setBusinessType(2);
        return ArticleRecord(recordRequest);
    }
    /**
     *分享
     *
     * @param request
     * @return
     */
    public BizResult shareArticle(ShareArticleRequest request) {
        ArticleRecordRequest recordRequest = ModelConverterUtil.toVo(request, ArticleRecordRequest.class);
        recordRequest.setBusinessType(3);
        recordRequest.setType(1);
        return ArticleRecord(recordRequest);
    }

    /**
     * 阅读
     * @param request
     * @return
     */
    public BizResult readArticle(ReadArticleRequest request) {
        ArticleRecordRequest recordRequest = ModelConverterUtil.toVo(request, ArticleRecordRequest.class);
        recordRequest.setBusinessType(4);
        recordRequest.setType(1);
        return ArticleRecord(recordRequest);
    }
    /**
     * 添加帖子相关记录
     *
     * @param request
     * @return
     */
    public BizResult ArticleRecord(ArticleRecordRequest request) {
        var article = communityArticleRepository.getCommunityArticleById(request.getMallID(), request.getArticleId());
        if (article == null) {
            return new BizResult(0, "帖子不存在");
        }
        boolean hasArticleRecord =false;
        if(request.getBusinessType()!=3){
             hasArticleRecord = communityArticleRecordRepository.hasArticleRecord(request.getMallID(), LoginUtil.getUserId(), request.getArticleId(), request.getBusinessType());
        }
        var userInfo = getCurrUser(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
        CommunityArticleRecord communityArticleRecord = CommunityArticleRecord.CreateEntity(CommunityArticleRecord.class);
        communityArticleRecord.setArticleId(article.getId());
        communityArticleRecord.setArticleUserId(article.getUserId());
        communityArticleRecord.setUserId(LoginUtil.getUserId());
        communityArticleRecord.setAvatar(userInfo.getAvatar());
        communityArticleRecord.setNickName(userInfo.getNickName());
        communityArticleRecord.setMallid(request.getMallID());
        communityArticleRecord.setType(request.getBusinessType());
        communityArticleRecord.setChannelId(article.getChannelId());
        communityArticleRecord.setTopicIds
                (
                        CollectionUtils.isEmpty(article.getTopics()) ? new ArrayList<>() : article.getTopics().stream().map(x -> x.getId()).collect(Collectors.toList())
                );
        communityArticleRecord.setCircleId(article.getCircleInfo() != null ? article.getCircleInfo().getId() : 0);
        if (request.getType() == 1) {
            //收藏
            if (hasArticleRecord) {
                return new BizResult(0, "已" + request.getBusinessTypeStr() + "，请勿重复操作");
            }
            communityArticleRecordRepository.saveEntity(communityArticleRecord);
            //region 计算
            asyncService.asyncDo(() -> {
                if (request.getBusinessType() == 1) {
                    updateArticleRelationCount(communityArticleRecord, 1,"LikeCount");
                } else if (request.getBusinessType() == 2) {
                    updateArticleRelationCount(communityArticleRecord, 1,"CollectionCount");
                } else if (request.getBusinessType() == 3) {
                    updateArticleRelationCount(communityArticleRecord, 1,"ShareCount");
                } else if (request.getBusinessType() == 4) {
                    updateArticleRelationCount(communityArticleRecord, 1,"ReadCount");
                    //添加标签
                    updateUserLabel(article,2,communityArticleRecord.getUserId());
                }
            });
            //endregion
        } else if (request.getType() == 2) {
            if(request.getBusinessType()!=1&&request.getBusinessType()!=2){
                return new BizResult(0, "参数异常");
            }
            if (!hasArticleRecord) {
                return new BizResult(0, "您未" + request.getBusinessTypeStr() + "此帖子");
            }
            var record=communityArticleRecordRepository.deleteArticleRecord(communityArticleRecord);
            //region 计算
            asyncService.asyncDo(() -> {
                if (request.getBusinessType() == 1) {
                    updateArticleRelationCount(record, -1,"LikeCount");
                } else if (request.getBusinessType() == 2) {
                    updateArticleRelationCount(record, -1,"CollectionCount");
                }
            });
            //endregion
        } else {
            return new BizResult(0, "参数异常");
        }
        return new BizResult();
    }
    //endregion
    /**
     * 获取相册
     *
     * @return
     */
    public BizResult<Pager<CommunityAppendixDto>> getAlbumsPage(AlbumsPageRequest request) {
        var where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("Type").in(2, 3);
        if (request.getCircleId() != null && request.getCircleId() > 0) {
            where = where.and("CircleId").is(request.getCircleId());
        }
        if (request.getUserId() != null && request.getUserId() > 0) {
            where = where.and("UserId").is(request.getUserId());
        }
        ISortFunction sort = x ->
                x.with(Sort.by(Sort.Direction.DESC, "ArticleTime")).with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
        var result = communityAppendixRepository.getPage(request.getPageIndex(),
                request.getPageSize(), where, CommunityAppendixDto.class, sort);
        return new BizResult<>(result);
    }

    /**
     * 获取当前用户的相册
     *
     * @return
     */
    public BizResult<Pager<CommunityAppendixDto>> getAlbums(BasePageRequest request) {
        var where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("Type").in(2, 3).and("UserId").is(LoginUtil.getUserId());
        ISortFunction sort = x ->
                x.with(Sort.by(Sort.Direction.DESC, "ArticleTime")).with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
        var result = communityAppendixRepository.getPage(request.getPageIndex(),
                request.getPageSize(), where, CommunityAppendixDto.class, sort);
        return new BizResult<>(result);
    }

    //region 帖子列表查询
    /**
     * 获取所有帖子
     *
     * @return
     */
    public BizResult<Pager<BaseArticleDto>> getAllArticle(AllArticleRequest request) {
        ArticlePageRequest pageRequest = ModelConverterUtil.toVo(request, ArticlePageRequest.class);
        return getArticlePage(pageRequest);
    }
    /**
     * 获取当前用户发布的帖子列表
     * 即：我的动态-帖子
     *
     * @return
     */
    public BizResult<Pager<BaseArticleDto>> getPublishArticle(AllArticleRequest request) {
        ArticlePageRequest pageRequest = ModelConverterUtil.toVo(request, ArticlePageRequest.class);
        pageRequest.setUserId(LoginUtil.getUserId());
        return getArticlePage(pageRequest);
    }

    /**
     * 获取当前用户收藏的帖子列表
     * 即：我的动态-收藏
     *
     * @param request
     * @return
     */
    public BizResult<Pager<BaseArticleDto>> getCollectionArticle(AllArticleRequest request) {
        ArticlePageRequest pageRequest = ModelConverterUtil.toVo(request, ArticlePageRequest.class);
        pageRequest.setUserId(LoginUtil.getUserId());
        var record = communityArticleRecordRepository.getArticleIdByUserId(request.getMallID(), LoginUtil.getUserId(), null, 2);
        if (CollectionUtils.isEmpty(record)) {
            return new BizResult<>();
        }
        pageRequest.setArticleIds(record.stream().map(CommunityArticleRecord::getArticleId).collect(Collectors.toList()));
        return getArticlePage(pageRequest);
    }

    /**
     * 获取我关注的帖子
     * @param request
     * @return
     */
    public  BizResult<Pager<BaseArticleDto>>  getFollowArticle(BasePageRequest request) {
        if(LoginUtil.getUserId()==null||LoginUtil.getUserId()==0){
            return new BizResult<>();
        }
        var circleIds = communityCircleRecordRepository.getJoinCircleByUserId(request.getMallID(), LoginUtil.getUserId());
        if (CollectionUtils.isEmpty(circleIds)) {
            return new BizResult<>();
        }
        ArticlePageRequest pageRequest = ModelConverterUtil.toVo(request, ArticlePageRequest.class);
        pageRequest.setCircleIds(circleIds);
        return getArticlePage(pageRequest);
    }

    /**
     * 获取帖子
     *
     * @param request
     * @return
     */
    public BizResult<Pager<BaseArticleDto>> getArticlePage(ArticlePageRequest request) {
        ISortFunction sort = null;
        var where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                .and("Status").in(1, 2);
        if (!StringUtils.isEmpty(request.getTitle())) {
            Pattern pattern = Pattern.compile("^.*" + request.getTitle() + ".*$", Pattern.CASE_INSENSITIVE);
            where = where.orOperator(Criteria.where("Title").regex(pattern),Criteria.where("Topics").elemMatch(
                         Criteria.where("Name").regex(pattern)));
            //where = where.and("Title").regex(pattern).where("Topics").elemMatch(
            //        Criteria.where("Name").regex(pattern));
        }
        if(!CollectionUtils.isEmpty(request.getCircleIds())){
            where = where.and("CircleInfo.Id").in(request.getCircleIds());
            sort = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
        }
        if (request.getCircleId() != null && request.getCircleId() > 0) {
            where = where.and("CircleInfo.Id").is(request.getCircleId());
            sort = x -> x.with(Sort.by(Sort.Direction.DESC, "Status"))
                    .with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
        }
        if (request.getTagId() != null && request.getTagId() > 0) {
            where = where.and("TagInfo.Id").is(request.getTagId());
        }
        if (request.getUserId() != null && request.getUserId() > 0) {
            where = where.and("UserId").is(request.getUserId());
            sort = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
        }
        if (!CollectionUtils.isEmpty(request.getArticleIds())) {
            where = where.and(DBConsts.ID).in(request.getArticleIds());
        }
        if (!CollectionUtils.isEmpty(request.getIgnoreIds())) {
            where = where.and(DBConsts.ID).nin(request.getIgnoreIds());
        }
        if (request.getChannelId() != null && request.getChannelId() > 0) {
            where = where.and("ChannelId").is(request.getChannelId());
            sort = x -> x.with(Sort.by(Sort.Direction.DESC, "Status"))
                    .with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
        }
        if (sort == null) {
            sort = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.UPDATE_TIME));
        }
        var result = communityArticleRepository.getPage(request.getPageIndex(), request.getPageSize(), where, BaseArticleDto.class, sort);
        //region 判断收藏\点赞\自发布
        if (LoginUtil.getUserId() != null && LoginUtil.getUserId() > 0 && !CollectionUtils.isEmpty(result.getData())) {
            List<Long> articleIds = result.getData().stream().map(BaseArticleDto::getId).collect(Collectors.toList());
            var record = communityArticleRecordRepository.getArticleIdByUserId(request.getMallID(), LoginUtil.getUserId(), articleIds, null);
            if (!CollectionUtils.isEmpty(record)) {
                result.getData().forEach(item -> {
                    item.setHasPublish(LoginUtil.getUserId() == item.getUserId());
                    item.setHasLike(record.stream().filter(m -> m.getArticleId() == item.getId() && m.getType() == 1).findAny().isPresent());
                    item.setHasCollection(record.stream().filter(m -> m.getArticleId() == item.getId() && m.getType() == 2).findAny().isPresent());
                });
            } else {
                result.getData().forEach(item -> {
                    item.setHasPublish(LoginUtil.getUserId() == item.getUserId());
                });
            }
        }
        //endregion
        //region 背景图
        if (!CollectionUtils.isEmpty(result.getData())) {
            List<Long> circleIds = result.getData().stream().map(BaseArticleDto::getCircleId).collect(Collectors.toList());
            var circleList = communityCircleRepository
                    .getCommunityCircleByCircleIds(request.getMallID(), circleIds);
            if (!CollectionUtils.isEmpty(circleList)) {
                result.getData().forEach(item -> {
                    var circle = circleList.stream().filter(m -> m.getId() == item.getCircleId()).findFirst().orElse(null);
                    if (circle != null)
                    {
                        item.setCircleBackground(circle.getBackground());
                        item.setCircleType(circle.getType());
                    }
                });
            }

        }
        //endregion
        return new BizResult<>(result);
    }
    //endregion
    /**
     * 更新帖子状态
     *
     * @return
     */
    public BizResult updateArticleStatus(UpdateArticleStatusRequest request) {
        if (request.getType() == null || request.getArticleId() <= 0) {
            return new BizResult(0, "参数异常");
        }
        var article = communityArticleRepository.getCommunityArticleById(request.getMallID(), request.getArticleId());
        if (article == null) {
            return new BizResult(0, "帖子不存在");
        }
        if (!article.getStatus().equals(1) && !article.getStatus().equals(2)) {
            return new BizResult(0, "该贴不支持此操作，请刷新重试");
        }
        if (!LoginUtil.getUserId().equals(article.getUserId())) {
            return new BizResult(0, "非法操作");
        }

        var userInfo = getCurrUser(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
        OperateLog operateLog = null;
        int status = 0;
        if (request.getType() == 1) {
            //置顶
            status = 2;
            operateLog = new OperateLog(userInfo.getID(), userInfo.getNickName(), LocalDateTime.now(), "置顶");
        } else if (request.getType() == 2) {
            //删除
            status = -2;
            operateLog = new OperateLog(userInfo.getID(), userInfo.getNickName(), LocalDateTime.now(), "删除");
        }else if(request.getType() == 0){
            status = 1;
            operateLog = new OperateLog(userInfo.getID(), userInfo.getNickName(), LocalDateTime.now(), "取消置顶");
        }
        else {
            return new BizResult(0, "参数异常");
        }
        article = communityArticleRepository.updateStatus(request.getMallID(), article.getId(), status, operateLog);
        if (article == null) {
            return new BizResult(0, "操作失败");
        }
        if(status==2){
            operateLog = new OperateLog(userInfo.getID(), userInfo.getNickName(), LocalDateTime.now(), "取消置顶");
            communityArticleRepository.batchCancelTopping(request.getMallID(),article.getCircleInfo().getId(),article.getId(),operateLog);
        }
        return new BizResult();
    }

    //region 推荐帖子
    @Autowired
    private CommunityRecommendArticleRepository communityRecommendArticleRepository;
    /**
     * 推荐帖子
     *
     * @return
     */
    public BizResult<List<BaseArticleDto>> getRecommendArticle(RecommendArticleRequest request) {
        if (LoginUtil.getUserId() == null || LoginUtil.getUserId() <= 0) {
            return new BizResult<>();
        }
        List<CommunityArticle> communityArticles=new ArrayList<>();
        List<Long> resultIds=new ArrayList<>();
        var pagesIndex=0;
        var pageCount=6;
        List<Long> withinTopicIds=new ArrayList<>();
        List<Long> agoTopicIds=new ArrayList<>();
        //获取订阅的塘
        var joinCircles=communityCircleRecordRepository.getCircleIdByUserId(request.getMallID(),LoginUtil.getUserId(),null,1);
        List<Long> joinCircleIds=joinCircles.stream().map(x->x.getCircleId()).collect(Collectors.toList());
        if(request.getChannelId()==null||request.getChannelId()<=0){
            var endTime=LocalDate.now();
            var startTime=endTime.plusDays(-9);
            var withinUserRead=getUserReadChannelAndCircle(request.getMallID(),2,LoginUtil.getUserId(),startTime,endTime);
            withinTopicIds=withinUserRead.getT3();
            var agoUserRead=getUserReadChannelAndCircle(request.getMallID(),2,LoginUtil.getUserId(),LocalDate.of(2022,9,1),startTime.plusDays(-1));
            agoTopicIds=agoUserRead.getT3();
        }
        List<CommunityRecommendArticle> recommendArticles=communityRecommendArticleRepository.getRecommendArticle(request.getMallID(),request.getChannelId());
        var config=communityConfigRepository.getConfigByMallId(request.getMallID());
        //获取第一条
        do {
            if(!CollectionUtils.isEmpty(joinCircles))
            {
                var firstArticle = communityArticleRepository.getRecommendArticle(request.getMallID(),
                        joinCircleIds, resultIds, request.getChannelId(),null,Sort.Direction.DESC, DBConsts.CREATE_TIME);
                if (firstArticle != null)
                {
                    communityArticles.add(firstArticle);
                    resultIds.add(firstArticle.getId());
                }
            }

            if(request.getChannelId()!=null&&request.getChannelId()>0)
            {
                var secondArticle = communityArticleRepository.getRecommendArticle(request.getMallID(),
                        null, resultIds, request.getChannelId(),null,Sort.Direction.DESC, "MonthlyThermalValue");
                if (secondArticle != null) {
                    communityArticles.add(secondArticle);
                    resultIds.add(secondArticle.getId());
                }
            }else
                {
                    if(!CollectionUtils.isEmpty(withinTopicIds)) {
                        var secondArticle = communityArticleRepository.getRecommendArticle(request.getMallID(),
                                null, resultIds, request.getChannelId(), withinTopicIds, Sort.Direction.DESC, "ThermalValue");
                        if (secondArticle != null) {
                            communityArticles.add(secondArticle);
                            resultIds.add(secondArticle.getId());
                        }
                    }
            }
            if(!CollectionUtils.isEmpty(recommendArticles)){
                var recommendArticle=recommendArticles.stream().filter(x->!resultIds.contains(x.getArticleId())).findFirst().orElse(null);
                if(recommendArticle!=null){
                    var thirdArticle=communityArticleRepository.getCommunityArticleById(request.getMallID(),recommendArticle.getArticleId());
                    if (thirdArticle != null) {
                        communityArticles.add(thirdArticle);
                        resultIds.add(thirdArticle.getId());
                    }
                }
            }
            if(request.getChannelId()==null||request.getChannelId()<=0){
                if(!CollectionUtils.isEmpty(agoTopicIds)) {
                    var fourthArticle = communityArticleRepository.getRecommendArticle(request.getMallID(),
                            null, resultIds, request.getChannelId(), agoTopicIds, Sort.Direction.DESC, "ThermalValue");
                    if (fourthArticle != null) {
                        communityArticles.add(fourthArticle);
                        resultIds.add(fourthArticle.getId());
                    }
                }

                var fifthArticle=communityArticleRepository.getRecommendArticle(request.getMallID(),
                        null, resultIds, request.getChannelId(),null,Sort.Direction.DESC, "MonthlyThermalValue");
                if (fifthArticle != null) {
                    communityArticles.add(fifthArticle);
                    resultIds.add(fifthArticle.getId());
                }
            }
            if(config!=null&&config.getThermalValueRange()>=0&&(config.getThermalValueRange()==3||config.getThermalValueRange()==2||config.getThermalValueRange()==1)){
               var sortName="ThreeDaysThermalValue";
               switch (config.getThermalValueRange())
               {
                   case 1:
                       sortName="OneDayThermalValue";
                       break;
                   case 2:
                       sortName="TwoDaysThermalValue";
                       break;
                   case 3:
                       sortName="ThreeDaysThermalValue";
                       break;
               }
                var sixthArticle=communityArticleRepository.getRecommendArticle(request.getMallID(),
                        null, resultIds, request.getChannelId(),null,Sort.Direction.DESC,
                        sortName);
                if (sixthArticle != null) {
                    communityArticles.add(sixthArticle);
                    resultIds.add(sixthArticle.getId());
                }
            }
            pagesIndex++;
        }while (pagesIndex<pageCount);
        //region 判断收藏\点赞\自发布
        var result=ModelConverterUtil.toVos(communityArticles,BaseArticleDto.class);
        if (LoginUtil.getUserId() != null && LoginUtil.getUserId() > 0 && !CollectionUtils.isEmpty(result)) {
            List<Long> articleIds = result.stream().map(BaseArticleDto::getId).collect(Collectors.toList());
            var record = communityArticleRecordRepository.getArticleIdByUserId(request.getMallID(), LoginUtil.getUserId(), articleIds, null);
            if (!CollectionUtils.isEmpty(record)) {
                result.forEach(item -> {
                    item.setHasPublish(LoginUtil.getUserId() == item.getUserId());
                    item.setHasLike(record.stream().filter(m -> m.getArticleId() == item.getId() && m.getType() == 1).findAny().isPresent());
                    item.setHasCollection(record.stream().filter(m -> m.getArticleId() == item.getId() && m.getType() == 2).findAny().isPresent());
                });
            } else {
                result.forEach(item -> {
                    item.setHasPublish(LoginUtil.getUserId() == item.getUserId());
                });
            }
        }
        //endregion
        //region 背景图
        if (!CollectionUtils.isEmpty(result)) {
            List<Long> circleIds = result.stream().map(BaseArticleDto::getCircleId).collect(Collectors.toList());
            var circleList = communityCircleRepository
                    .getCommunityCircleByCircleIds(request.getMallID(), circleIds);
            if (!CollectionUtils.isEmpty(circleList)) {
                result.forEach(item -> {
                    var circle = circleList.stream().filter(m -> m.getId() == item.getCircleId()).findFirst().orElse(null);
                    if (circle != null)
                    {
                        item.setCircleBackground(circle.getBackground());
                        item.setCircleType(circle.getType());
                    }
                });
            }

        }
        //endregion
        return new BizResult<>(result);
    }
    //endregion
    //endregion

    //region 评论相关接口

    /**
     * 评论帖子/评论评论
     *
     * @return
     */
    public BizResult commentArticle(CommentArticleRequest request) {
        if (request.getArticleId() <= 0) {
            return new BizResult(0, "参数异常：帖子ID不能为空");
        }
        if (StringUtils.isEmpty(request.getContent())) {
            return new BizResult(0, "请填写评论内容");
        }
        var userInfo = getCurrUser(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
        var article = communityArticleRepository.getCommunityArticleById(request.getMallID(), request.getArticleId());
        if (article == null) {
            return new BizResult(0, "帖子不存在");
        }
        CommunityComment comment = null;
        if (request.getCommentId() != null && request.getCommentId() >= 0) {
            comment = communityCommentRepository.getCommunityCommentById(request.getMallID(), request.getCommentId(), request.getArticleId());
            if (comment == null) {
                return new BizResult(0, "评论不存在");
            }
        }
        CommunityComment communityComment = CommunityComment.CreateEntity(CommunityComment.class);
        communityComment.setMallid(request.getMallID());
        communityComment.setArticleNo(article.getArticleNo());
        communityComment.setArticleId(article.getId());
        communityComment.setStatus(1);
        communityComment.setLikeCount(0);
        communityComment.setContent(request.getContent());
        //region logs
        List<OperateLog> logs = new ArrayList<>();
        logs.add(new OperateLog(LoginUtil.getUserId(),
                userInfo.getNickName(), LocalDateTime.now(),
                "添加评论"));
        communityComment.setLogs(logs);
        //endregion
        //region 用户信息
        communityComment.setUserId(LoginUtil.getUserId());
        communityComment.setMobile(userInfo.getMobile());
        communityComment.setNickName(userInfo.getNickName());
        communityComment.setAvatar(userInfo.getAvatar());
        //endregion
        if (request.getCommentId() != null && request.getCommentId() >= 0) {
            communityComment.setCommentId(request.getCommentId());
            communityComment.setBeCommentAvatar(comment.getAvatar());
            communityComment.setBeCommentMobile(comment.getMobile());
            communityComment.setBeCommentNickName(comment.getNickName());
            communityComment.setBeCommentUserId(comment.getUserId());
        }
        communityComment = communityCommentRepository.saveEntity(communityComment);
        if (communityComment.getId() <= 0) {
            return new BizResult(0, "评论失败");
        }
        //region 计算数量
        asyncService.asyncDo(() -> {
            updateCommentCount(article, 1);
        });
        //endregion
        return new BizResult();
    }

    /**
     * 点赞评论
     *
     * @return
     */
    public BizResult likeComment(LikeCommentRequest request) {
        var comment = communityCommentRepository.getCommunityCommentById(request.getMallID(), request.getCommentId(), null);
        if (comment == null) {
            return new BizResult(0, "评论不存在");
        }
        var article = communityArticleRepository.getCommunityArticleById(request.getMallID(), comment.getArticleId());
        if (article == null) {
            return new BizResult(0, "帖子不存在");
        }
        boolean hasRecord = communityCommentRecordRepository.hasCommentRecord(request.getMallID(), LoginUtil.getUserId(), request.getCommentId());
        if (request.getType() == 1) {
            //点赞
            if (hasRecord) {
                return new BizResult(0, "已点赞，请勿重复操作");
            }
            var userInfo = getCurrUser(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
            CommunityCommentRecord communityCommentRecord = CommunityCommentRecord.CreateEntity(CommunityCommentRecord.class);
            communityCommentRecord.setCommentId(request.getCommentId());
            communityCommentRecord.setArticleId(article.getId());
            //communityCommentRecord.setTagId(article.getTagInfo().getId());
            communityCommentRecord.setCircleId(article.getCircleInfo().getId());
            communityCommentRecord.setUserId(LoginUtil.getUserId());
            communityCommentRecord.setMallid(request.getMallID());
            communityCommentRecord.setType(1);
            communityCommentRecord.setBeCommentUserId(comment.getBeCommentUserId());
            var record=communityCommentRecordRepository.saveEntity(communityCommentRecord);
            asyncService.asyncDo(()->{
                updateCommentRelationCount(record,1,"LikeCount");
            });
        } else if (request.getType() == 2) {
            if (!hasRecord) {
                return new BizResult(0, "您未点赞此评论");
            }
            var record=communityCommentRecordRepository.deleteCommentRecord(request.getMallID(), LoginUtil.getUserId(), request.getCommentId());
            asyncService.asyncDo(()->{
                updateCommentRelationCount(record,-1,"LikeCount");
            });
        } else {
            return new BizResult(0, "参数异常");
        }
        return new BizResult();
    }

    /**
     * 获取评论
     *
     * @return
     */
    public BizResult<Pager<CommunityCommentDto>> getCommentArticlePage(CommentArticlePageRequest request) {
        var where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                .and("Status").in(1,2).and("ArticleId").is(request.getArticleId()).and("IsDel").ne(true);
        ;
        ISortFunction sort = x -> x.with(Sort.by(Sort.Direction.DESC, "Status")).with(Sort.by(Sort.Direction.ASC, DBConsts.CREATE_TIME));
        var commentResult = communityCommentRepository.getPage(
                request.getPageIndex(), request.getPageSize(), where, sort);
        if (!CollectionUtils.isEmpty(commentResult.getData())) {
            asyncService.asyncDo(() -> {
                updateCommentUserData(commentResult.getData());
            });
        }
        var result = new Pager<>(commentResult.getPageIndex(), commentResult.getPageSize(), commentResult.getTotalCount(), ModelConverterUtil.toVos(commentResult.getData(), CommunityCommentDto.class));
        //region 判断收藏\点赞\自发布
        if (LoginUtil.getUserId() != null && LoginUtil.getUserId() > 0 && !CollectionUtils.isEmpty(result.getData())) {
            List<Long> commentIds = result.getData().stream().map(CommunityCommentDto::getId).collect(Collectors.toList());
            var record = communityCommentRecordRepository.getCommentIdByUserId(request.getMallID(), LoginUtil.getUserId(), commentIds);
            if (!CollectionUtils.isEmpty(record)) {
                result.getData().forEach(item -> {
                    item.setHasLike(record.stream().filter(m -> m.getCommentId() == item.getId() && m.getType() == 1).findAny().isPresent());
                });
            }
        }
        return new BizResult<>(result);
    }

    /**
     *变更评论状态
     * @return
     */
    public BizResult updateCommentStatus(UpdateCommentStatusRequest request){
        if (request.getType() == null || request.getCommentId() <= 0) {
            return new BizResult(0, "参数异常");
        }
        var comment = communityCommentRepository.getCommunityCommentById(request.getMallID(), request.getCommentId(), null);
        if (comment == null) {
            return new BizResult(0, "评论不存在");
        }
        var article = communityArticleRepository.getCommunityArticleById(request.getMallID(), comment.getArticleId());
        if (article == null) {
            return new BizResult(0, "帖子不存在");
        }
        if(!LoginUtil.getUserId().equals(article.getUserId())){
            return new BizResult(0, "置顶评论只能帖子发布者可操作");
        }
        var userInfo = getCurrUser(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
        OperateLog operateLog = null;
        int status = 0;
        if (request.getType() == 1) {
            //置顶
            var count=communityCommentRepository.getToppingCount(request.getMallID(),comment.getArticleId());
            if(count>=3){
                return new BizResult(0, "当前已有3条置顶评论");
            }
            status = 2;
            operateLog = new OperateLog(userInfo.getID(), userInfo.getNickName(), LocalDateTime.now(), "置顶");
        }
        else if (request.getType() == 2) {
            //取消置顶
            status = 1;
            operateLog = new OperateLog(userInfo.getID(), userInfo.getNickName(), LocalDateTime.now(), "取消置顶");
        }
        else {
            return new BizResult(0, "参数异常");
        }
        comment = communityCommentRepository.updateStatus(request.getMallID(), comment.getId(), status, operateLog);
        if (comment == null) {
            return new BizResult(0, "操作失败");
        }
//        if(status==2){
//            operateLog = new OperateLog(userInfo.getID(), userInfo.getNickName(), LocalDateTime.now(), "取消置顶");
//            communityArticleRepository.batchCancelTopping(request.getMallID(),article.getCircleInfo().getId(),article.getId(),operateLog);
//        }
        return new BizResult();
    }
    //endregion

    //region 第三方链接

    /**
     * 获取第三方链接
     *
     * @param request
     * @return
     */
    public BizResult<List<CommunityExternalLinkDto>> getCommunityExternalLinks(ExternalLinksRequest request) {
        var circle = communityCircleRepository.getCommunityCircleById(request.getMallID(), request.getCircleId());
        if (circle == null) {
            return new BizResult(0, "您选择的塘不存在");
        }
        if (!circle.getStatus().equals(1)) {
            return new BizResult(0, "您选择的塘已下线");
        }
        var where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("Status").is(1);
        if (!circle.getType().equals(1)) {
            where = where.and("ShopInfo.Id").is(circle.getShopInfo().getId());
        }
        if (!StringUtils.isEmpty(request.getTitle())) {
            Pattern pattern = Pattern.compile("^.*" + request.getTitle() + ".*$", Pattern.CASE_INSENSITIVE);
            where = where.and("Title").regex(pattern);
        }
        ISortFunction sort = x -> x.with(Sort.by(Sort.Direction.ASC, "Type")).with(Sort.by(Sort.Direction.DESC, "Rank"));
        var result = communityExternalLinkRepository.getPage(request.getPageIndex(), request.getPageSize(), where, CommunityExternalLinkDto.class, sort, null);
        return new BizResult(result.getData());
    }
    //endregion

    //region  用户

    /**
     * 获取用户信息
     *
     * @param request
     * @return
     */
    public BizResult<CommunityUserDto> getCommunityUser(CommunityUserRequest request) {
        if (request.getUserId() == null || request.getUserId() <= 0) {
            request.setUserId(LoginUtil.getUserId());
        }
        var user = communityUserRepository.getCommunityUser(
                request.getMallID(), request.getUserId());
        var result = ModelConverterUtil.toVo(user, CommunityUserDto.class);
        var userData = clientuser.getUser(
                new GetUserRequest(request.getMallID(), "", request.getUserId()));
        if (userData.getCode() == 1 && userData.getData() != null) {
            result.setBriefIntro(userData.getData().Remark1);
            result.setAvatar(userData.getData().Avatar);
            result.setNickName(userData.getData().NickName);
            result.setGender(userData.getData().Gender_New);
            result.setBackground(userData.getData().Remark3);
            result.setContactInfo(userData.getData().Remark2);
        }
        return new BizResult<>(result);
    }
    //endregion

    //region 频道
    /**
     * 分页获取频道
     * @return
     */
    public BizResult<List<ChannelDto>> getChannel(BasePageRequest request){
        var where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.STATUS).is(1);
        ISortFunction sort = x -> x.with(Sort.by(Sort.Direction.DESC, "Rank"))
                .with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
        var list = communityChannelRepository.getPage(request.getPageIndex(), request.getPageSize(), where, ChannelDto.class, sort, null);
        return new BizResult<>(list.getData());
    }
    //endregion

    //region  获取全局配置的单图

    /**
     * 获取全局配置的单图
     * @param request
     * @return
     */
    public BizResult<PlaceholderPictureDto> getPlaceholderPicture(BaseMallIDRequest request){
        var config=communityConfigRepository.getConfigByMallId(request.getMallID());
        if(config==null){
            return  new BizResult<>(0,"未配置");
        }
        return  new BizResult<>(ModelConverterUtil.toVo(config,PlaceholderPictureDto.class));
    }
   //endregion

    //region  话题
    public BizResult<List<TopicDto>> getTopicList(TopicListRequest request){
        var where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.STATUS).is(1);
        ISortFunction sort = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
        if (!StringUtils.isEmpty(request.getName())) {
            Pattern pattern = Pattern.compile("^.*" + request.getName() + ".*$", Pattern.CASE_INSENSITIVE);
            where = where.and("Name").regex(pattern);
        }
        var list = communityTopicRepository.getPage(request.getPageIndex(), request.getPageSize(), where, TopicDto.class, sort, null);
        return new BizResult<>(list.getData());
    }
    //endregion

    //region 刷数据

    /**
     * 刷数据
     *
     * @return
     */
    public BizResult BrushData(BaseRequest request) {
        var pageIndex = 0;
        var pageSize = 100;
        var count = 0;
        do {
            pageIndex++;
            var listData = communityCircleRepository.getCommunityCircleList(pageIndex, pageSize);
            if (CollectionUtils.isEmpty(listData)) {
                count = 0;
            } else {
                count = listData.size();
                for (var id :
                        listData) {
                    var articleIds = communityArticleRepository.getArticleIdsByCircleId(id);
                    var likeCount = communityArticleRecordRepository.getCountByArticleIds(articleIds, 1);
                    var collectionCount = communityArticleRecordRepository.getCountByArticleIds(articleIds, 2);
                    var shareCount = communityArticleRecordRepository.getCountByArticleIds(articleIds, 3);
                    var readCount = communityArticleRecordRepository.getCountByArticleIds(articleIds, 4);
                    var subscriptionCount = communityCircleRecordRepository.getCountByCircleId(id);
                    var commentCount = communityCommentRepository.getCountByArticleIds(articleIds);
                    communityCircleRepository.updateCommunityCircleData(id,articleIds.size(), subscriptionCount, likeCount, collectionCount, shareCount,readCount, commentCount);
                }
            }
        } while (count >= pageSize);
        BrushUserData();
        return new BizResult();
    }

    /**
     * 刷用户数据
     *
     * @return
     */
    private BizResult BrushUserData() {
        var pageIndex = 0;
        var pageSize = 100;
        var count = 0;
        do {
            pageIndex++;
            var listData = communityUserRepository.getCommunityUserList(pageIndex, pageSize);
            if (CollectionUtils.isEmpty(listData)) {
                count = 0;
            } else {
                count = listData.size();
                for (var user :
                        listData) {
                    var circles = communityCircleRepository.getCircleIdsByUserId(user.getMallid(), user.getUserId());
                    var likeCount = 0L;
                    var collectionCount = 0L;
                    var shareCount=0L;
                    var readCount=0L;
                    var subscriptionCount = 0L;
                    var articleCount=0L;
                    if (!CollectionUtils.isEmpty(circles)) {
                        likeCount = circles.stream().mapToLong(CommunityCircle::getLikeCount).sum();
                        collectionCount = circles.stream().mapToLong(CommunityCircle::getCollectionCount).sum();
                        shareCount = circles.stream().mapToLong(CommunityCircle::getShareCount).sum();
                        readCount = circles.stream().mapToLong(CommunityCircle::getReadCount).sum();
                        subscriptionCount = circles.stream().mapToLong(CommunityCircle::getSubscriptionCount).sum();
                        articleCount=circles.stream().mapToLong(CommunityCircle::getArticleCount).sum();
                    }
                    communityUserRepository.updateCommunityUserData(user.getId(),articleCount, subscriptionCount, likeCount, collectionCount, shareCount,readCount);
                }
            }
        } while (count >= pageSize);
        return new BizResult();
    }


    //region 一次性刷数据方法

    /**
     * 刷新塘管理中评论管理的字段
     * @param request
     * @return
     */
    public BizResult<Long> BrushManageCommentField( BaseRequest request){
        var count=communityCircleRepository.BrushManageCommentField(1,false);
        var count1=communityCircleRepository.BrushManageCommentField(2,true);
        var count2=communityCircleRepository.BrushManageCommentField(3,true);
        return new BizResult(count+count1+count2);
    }

    /**
     * 批量刷新UpdateArticleTime字段
     * @param request
     * @return
     */
    public BizResult BrushUpdateArticleTimeFile(BaseMallIDRequest request){
         var list=communityArticleRepository.getCommunityArticleList();
         if(!CollectionUtils.isEmpty(list)){
             for (var item:
                     list) {
                 communityArticleRepository.updateFieldUpdateArticleTime(item.getId(),item.getCreateTime());
             }
         }
         return new BizResult();
    }
    /**
     * 第一次批量刷新频道数据
     * 将旧的标签刷成频道
     * @return
     */
    public BizResult BrushRefreshChannel(BaseRequest request){
        var tags=communityTagRepository.getTags();
        for (var item: tags) {
            var channel=ModelConverterUtil.toVo(item,CommunityChannel.class);
            channel.setId(0);
            channel.setStatus(1);
            channel=communityChannelRepository.saveEntity(channel);
            if(channel!=null){//更新帖子表
                communityArticleRepository.brushRefreshChannel(item.getId(),channel.getId(),channel.getName());
            }
        }
        return new BizResult();
    }
    //endregion

    //region  重算方法
    /**
     * 重算塘和频道和话题的管理
     * @return
     */
    public BizResult BrushCircleRelationship(BaseRequest request){
        var circleIds=communityCircleRepository.getCircleIds();
        for (var item: circleIds){
            var articles=communityArticleRepository.getChannelsAndTopicsByCircleId(item);
            for (var article: articles) {
                asyncService.asyncDo(() -> {
                    updateCircleRelationshipRepository(article.getMallid(), item, article.getChannelId(), article.getChannelName());
                    if (!CollectionUtils.isEmpty(article.getTopics())) {
                        updateCircleRelationshipRepository(article.getMallid(), item, article.getTopics());
                    }
                });
            }
        }
        return new BizResult();
    }

    /**
     * 刷新帖子数据
     * @return
     */
    public BizResult rerunArticleCount(IdRequest request){
        var article = communityArticleRepository.getCommunityArticleById(request.getMallID(), request.getId());
        if (article == null) {
            return new BizResult(0, "帖子不存在");
        }
        List<Long> articleIds=new ArrayList<>(){{add(article.getId());}};
        var likeCount = communityArticleRecordRepository.getCountByArticleIds(articleIds, 1);
        var collectionCount = communityArticleRecordRepository.getCountByArticleIds(articleIds, 2);
        var shareCount = communityArticleRecordRepository.getCountByArticleIds(articleIds,3);
        var readCount = communityArticleRecordRepository.getCountByArticleIds(articleIds,4);
        var commentCount = communityCommentRepository.getCountByArticleIds(articleIds);
        communityArticleRepository.updateArticleCountData(article.getId(),  likeCount, collectionCount, shareCount,readCount, commentCount);
        return new BizResult();
    }

    /**
     * 刷新塘数据
     * @return
     */
    public BizResult rerunCircleCount(IdRequest request){
        var circle = communityCircleRepository.getCommunityCircleById(request.getMallID(), request.getId());
        if (circle == null) {
            return new BizResult(0, "塘数据不存在不存在");
        }
        var articleIds = communityArticleRepository.getArticleIdsByCircleId(circle.getId());
        if(!CollectionUtils.isEmpty(articleIds)){
            var likeCount = communityArticleRecordRepository.getCountByArticleIds(articleIds, 1);
            var collectionCount = communityArticleRecordRepository.getCountByArticleIds(articleIds, 2);
            var shareCount = communityArticleRecordRepository.getCountByArticleIds(articleIds, 3);
            var readCount = communityArticleRecordRepository.getCountByArticleIds(articleIds, 4);
            var subscriptionCount = communityCircleRecordRepository.getCountByCircleId(circle.getId());
            var commentCount = communityCommentRepository.getCountByArticleIds(articleIds);
            communityCircleRepository.updateCommunityCircleData(circle.getId(),articleIds.size(), subscriptionCount, likeCount, collectionCount, shareCount,readCount, commentCount);
            communityCircleRelationshipRepository.deleteRelationshipByCircleId(circle.getMallid(),circle.getId());
            var articles=communityArticleRepository.getChannelsAndTopicsByCircleId(circle.getId());
            for (var article: articles) {
                asyncService.asyncDo(() -> {
                    updateCircleRelationshipRepository(article.getMallid(), circle.getId(), article.getChannelId(), article.getChannelName());
                    if (!CollectionUtils.isEmpty(article.getTopics())) {
                        updateCircleRelationshipRepository(article.getMallid(), circle.getId(), article.getTopics());
                    }
                });
            }
        }
        return new BizResult();
    }

    /**
     * 刷新频道数据
     * @param request
     * @return
     */
    public BizResult rerunChannelCount(IdRequest request){
        var channel = communityChannelRepository.getCommunityChannelById(request.getMallID(), request.getId());
        if (channel == null) {
            return new BizResult(0, "塘数据不存在不存在");
        }
        var articleIds = communityArticleRepository.getArticleIdsByChannelId(channel.getId());
        if(!CollectionUtils.isEmpty(articleIds)) {
            var likeCount = communityArticleRecordRepository.getCountByArticleIds(articleIds, 1);
            var collectionCount = communityArticleRecordRepository.getCountByArticleIds(articleIds, 2);
            var shareCount = communityArticleRecordRepository.getCountByArticleIds(articleIds, 3);
            var readCount = communityArticleRecordRepository.getCountByArticleIds(articleIds, 4);
            var commentCount = communityCommentRepository.getCountByArticleIds(articleIds);
            communityChannelRepository.updateCommunityChannelData(channel.getId(), articleIds.size(), likeCount, collectionCount, shareCount, readCount, commentCount);
        }
        return new BizResult();
    }

    /**
     * 刷新话题数据
     * @param request
     * @return
     */
    public BizResult rerunTopicCount(IdRequest request){
        var topic = communityTopicRepository.getCommunityTopicById(request.getMallID(), request.getId());
        if (topic == null) {
            return new BizResult(0, "话题不存在");
        }
        var articleIds = communityArticleRepository.getArticleIdsByTopicId(topic.getId());
        if(!CollectionUtils.isEmpty(articleIds)) {
            var likeCount = communityArticleRecordRepository.getCountByArticleIds(articleIds, 1);
            var collectionCount = communityArticleRecordRepository.getCountByArticleIds(articleIds, 2);
            var shareCount = communityArticleRecordRepository.getCountByArticleIds(articleIds, 3);
            var readCount = communityArticleRecordRepository.getCountByArticleIds(articleIds, 4);
            var commentCount = communityCommentRepository.getCountByArticleIds(articleIds);
            communityTopicRepository.updateCommunityTopicData(topic.getId(), articleIds.size(), likeCount, collectionCount, shareCount, readCount, commentCount);
        }
        return new BizResult();
    }

    /**
     * 更新用户信息
     * @param request
     * @return
     */
    public BizResult rerunUserCount(IdRequest request){
        var user = communityUserRepository.getCommunityUser(request.getMallID(), request.getId());
        var circles = communityCircleRepository.getCircleIdsByUserId(user.getMallid(), user.getUserId());
        var likeCount = 0L;
        var collectionCount = 0L;
        var shareCount=0L;
        var readCount=0L;
        var subscriptionCount = 0L;
        var articleCount=0L;
        if (!CollectionUtils.isEmpty(circles)) {
            likeCount = circles.stream().mapToLong(CommunityCircle::getLikeCount).sum();
            collectionCount = circles.stream().mapToLong(CommunityCircle::getCollectionCount).sum();
            shareCount = circles.stream().mapToLong(CommunityCircle::getShareCount).sum();
            readCount = circles.stream().mapToLong(CommunityCircle::getReadCount).sum();
            subscriptionCount = circles.stream().mapToLong(CommunityCircle::getSubscriptionCount).sum();
            articleCount=circles.stream().mapToLong(CommunityCircle::getArticleCount).sum();
        }
        communityUserRepository.updateCommunityUserData(user.getId(),articleCount, subscriptionCount, likeCount, collectionCount, shareCount,readCount);
        return new BizResult();
    }

    /**
     * 首次计算热力值
     * @return
     */
    public BizResult calculationThermalValue(CalculationThermalValueRequest request)
    {
        var configs = communityConfigRepository.getConfigs();
        for (var config : configs) {
            asyncService.asyncDo(() ->{
                LocalDateTime yesterday=LocalDateTime.now().plusDays(-1);
              do {
                  thermalValueJobByMallId(config,yesterday);
                  yesterday=yesterday.plusDays(-1);
              }while (yesterday.isBefore(request.getCalculationTime()));

            });
        }
        return new BizResult();
    }
    //endregion


    //endregion

    //region  内部方法
    //region  更新表数据冗余的用户信息字段
    /**
     * 更新帖子用户信息
     *
     * @param article
     */
    @Async
    public void updateArticleUserData(CommunityArticle article) {
        var userData = clientuser.getUser(
                new GetUserRequest(article.getMallid(), "", article.getUserId()));
        if (userData.getCode() == 1 && userData.getData() != null) {
            article.setAvatar(userData.getData().Avatar);
            article.setNickName(userData.getData().NickName);
        }
        communityArticleRepository.updateArticleUserData(article);
    }

    /**
     * 更新塘用户信息
     *
     * @param circle
     */
    @Async
    public void updateCircleUserData(CommunityCircle circle) {
        var userData = clientuser.getUser(
                new GetUserRequest(circle.getMallid(), "", circle.getUserId()));
        if (userData.getCode() == 1 && userData.getData() != null) {
            circle.setAvatar(userData.getData().Avatar);
            circle.setNickName(userData.getData().NickName);
            communityCircleRepository.updateCircleUserData(circle);
        }
    }

    /**
     * 更新评论信息
     *
     * @param Comments
     */
    @Async
    public void updateCommentUserData(List<CommunityComment> Comments) {
        for (var Comment : Comments) {
            if (Comment.getUpdateUserInfoTime() == null ||
                    Duration.between(Comment.getUpdateUserInfoTime(), LocalDateTime.now()).toMinutes() >= 30) {
                var userData = clientuser.getUser(
                        new GetUserRequest(Comment.getMallid(), "", Comment.getUserId()));
                if (userData.getCode() == 1 && userData.getData() != null) {
                    Comment.setAvatar(userData.getData().Avatar);
                    Comment.setNickName(userData.getData().NickName);
                    communityCommentRepository.updateCommentUserData(Comment);
                }
            }
        }
    }
    //endregion

    //region  更新塘和频道和话题的关系
    /**
     * 更新塘和频道的关系
     * @param circleId
     * @param channelId
     * @param channelName
     */
    @Async
    public void updateCircleRelationshipRepository(long mallId,long circleId, long channelId,String channelName){
        var relationship=communityCircleRelationshipRepository.getRelationship(mallId,circleId,1,channelId);
        if(relationship==null){
            CommunityCircleRelationship communityCircleRelationship=CommunityCircleRelationship.CreateEntity(CommunityCircleRelationship.class);
            communityCircleRelationship.setCircleId(circleId);
            communityCircleRelationship.setExternalId(channelId);
            communityCircleRelationship.setExternalName(channelName);
            communityCircleRelationship.setMallid(mallId);
            communityCircleRelationship.setCreateTime(LocalDateTime.now());
            communityCircleRelationship.setType(1);
            communityCircleRelationshipRepository.saveEntity(communityCircleRelationship);
        }
    }

    /**
     *
     * @param topics
     */
    @Async
    public void  updateCircleRelationshipRepository(long mallId,long circleId, List<CommunityArticle.TopicInfo> topics){
        for (var topic:
                topics) {
            var relationship=communityCircleRelationshipRepository.getRelationship(mallId,circleId,
                    2,topic.getId());
            if(relationship==null){
                CommunityCircleRelationship communityCircleRelationship=CommunityCircleRelationship.CreateEntity(CommunityCircleRelationship.class);
                communityCircleRelationship.setCircleId(circleId);
                communityCircleRelationship.setExternalId(topic.getId());
                communityCircleRelationship.setExternalName(topic.getName());
                communityCircleRelationship.setMallid(mallId);
                communityCircleRelationship.setCreateTime(LocalDateTime.now());
                communityCircleRelationship.setType(2);
                communityCircleRelationshipRepository.saveEntity(communityCircleRelationship);
            }
        }
    }
    //endregion

    //region  更新帖子相关的数量
    /**
     *更新帖子相关数量
     * 包括：帖子的点赞量
     * 收藏量
     * 阅读量
     * 转发量
     */
    @Async
    public void updateArticleRelationCount(CommunityArticleRecord record,long count, String field) {
        //帖子主表
        communityArticleRepository.updateCount(record.getArticleId(), count, field);
        if (record.getCircleId() > 0) {
            //塘表
            communityCircleRepository.updateCount(record.getCircleId(), count, field);
        }
        if (record.getArticleUserId() > 0) {
            //用户
            var user = communityUserRepository.getCommunityUser(record.getMallid(), record.getArticleUserId());
            if (user != null) {
                communityUserRepository.updateCount(user.getId(), count, field);
            }
        }
        if (record.getChannelId() > 0) {
            //频道表
            communityChannelRepository.updateCount(record.getChannelId(), count, field);
        }
        //话题表
        if (!CollectionUtils.isEmpty(record.getTopicIds())) {
            communityTopicRepository.updateCount(record.getTopicIds(), count, field);
        }
    }

    /**
     * 评论量
     */
    @Async
    public void  updateCommentCount(CommunityArticle article,long count) {
        //帖子主表
        communityArticleRepository.updateCount(article.getId(), count, "CommentCount");
        if (article.getCircleInfo() != null) {
            //塘表
            communityCircleRepository.updateCount(article.getCircleInfo().getId(), count, "CommentCount");
        }
        if (article.getUserId() > 0) {
            //用户
            var user = communityUserRepository.getCommunityUser(article.getMallid(), article.getUserId());
            communityUserRepository.updateCount(user.getId(), count, "CommentCount");
        }
        if (article.getChannelId() > 0) {
            //频道表
            communityChannelRepository.updateCount(article.getChannelId(), count, "CommentCount");
        }
        //话题表
        if (!CollectionUtils.isEmpty(article.getTopics())) {
            communityTopicRepository.updateCount(article.getTopics().stream().map(x -> x.getId()).collect(Collectors.toList()), count, "CommentCount");
        }
    }

    /**
     * 更新帖子数量
     * @param article
     * @param count
     */
    @Async
    public void updateArticleCount(CommunityArticle article,long count){
        if (article.getCircleInfo() != null) {
            //塘表
            communityCircleRepository.updateCount(article.getCircleInfo().getId(), count, "ArticleCount");
        }
        if (article.getUserId() > 0) {
            //用户
            var user = communityUserRepository.getCommunityUser(article.getMallid(), article.getUserId());
            communityUserRepository.updateCount(user.getId(), count, "ArticleCount");
        }
        if (article.getChannelId() > 0) {
            //频道表
            communityChannelRepository.updateCount(article.getChannelId(), count, "ArticleCount");
        }
        //话题表
        if (!CollectionUtils.isEmpty(article.getTopics())) {
            communityTopicRepository.updateCount(article.getTopics().stream().map(x -> x.getId()).collect(Collectors.toList()), count, "ArticleCount");
        }
    }
    //endregion

    //region 更新评论相关的数量
    /**
     * 更新评论相关数量
     * 包括：评论的点赞量
     */
    @Async
    public void updateCommentRelationCount(CommunityCommentRecord record,long count, String field) {
        if(record.getCommentId()>0){
            communityCommentRepository.updateCount(record.getCommentId(),count,field);
        }
    }
    //endregion
    //region 大标签、小标签
    @Autowired
    private CommunityLabelRecordRepository communityLabelRecordRepository;
    @Autowired
    private CommunityLabelRepository communityLabelRepository;
    /**
     * 更新用户标签
     * @param article 帖子
     * @param type 类型 1：创建者，阅读者
     */
    @Async
    public void updateUserLabel(CommunityArticle article,int type,long userId){
        List<Long> labels=new ArrayList<>();
        if(article.getChannelId()>0){
            var channel=communityChannelRepository.getCommunityChannelById(article.getMallid(),article.getChannelId());
            if(channel!=null&&channel.getLabelId()>0){
                labels.add(channel.getLabelId());
            }
        }
        if(!CollectionUtils.isEmpty(article.getTopics())){
            var topics=communityTopicRepository.getCommunityTopicByIds(article.getMallid(),article.getTopics().stream().map(x->x.getId()).collect(Collectors.toList())) ;
             List<Long> topicLabels=topics.stream().filter(x->x.getLabelId()>0).map(x->x.getLabelId()).collect(Collectors.toList());
             if(!CollectionUtils.isEmpty(topicLabels)){
                 labels.addAll(topicLabels);
             }
        }
        LocalDate labelTime=LocalDate.now();
        if(!CollectionUtils.isEmpty(labels)){
            for (long id: labels) {
                updateUserLabel(article.getMallid(),labelTime,id,userId,type);
            }
        }

    }

    /**
     *
     * @param mallId
     * @param labelTime
     * @param labelId
     * @param userId
     */
    public void updateUserLabel(long mallId,LocalDate labelTime,long labelId,long userId,int type)
    {
        try {
            var label=communityLabelRepository.getCommunityLabelById(mallId,labelId);
            if(label==null){
                return;
            }
            var record=communityLabelRecordRepository.getLabelRecord(mallId,labelId,type,userId);
            var expirationTime=labelTime.plusDays(label.getValidity());
            if(record!=null){
                if(record.getExpirationTime().isBefore(LocalDate.now())){
                    communityLabelRecordRepository.updateTime(record.getId(),labelTime,expirationTime,true);
                }else{
                    communityLabelRecordRepository.updateTime(record.getId(),labelTime,expirationTime,null);
                }

            }else{
                CommunityLabelRecord communityLabelRecord= CommunityLabelRecord.CreateEntity( CommunityLabelRecord.class);
                communityLabelRecord.setLabelId(label.getId());
                communityLabelRecord.setLabelName(label.getName());
                communityLabelRecord.setLabelType(label.getType());
                communityLabelRecord.setUserId(userId);
                communityLabelRecord.setType(type);
                communityLabelRecord.setLabelTime(labelTime);
                communityLabelRecord.setExpirationTime(expirationTime);
                communityLabelRecord.setHasHitBILabel(false);
                communityLabelRecordRepository.saveEntity(communityLabelRecord);
            }
        }catch (Exception ex)
        {

        }

    }
    /**
     *
     * @return
     */
    public Tuple3<List<Long>,List<Long>,List<Long>> getUserReadChannelAndCircle(long mallId,
                                                                                int type,
                                                                                long userId,
                                                                                LocalDate startTime,
                                                                                LocalDate endTime){
        var labelIds=communityLabelRecordRepository.getLabelRecords(mallId,type,userId,startTime,endTime);
        var channelIds=communityChannelRepository.getChannelIdsByLabelIds(mallId,labelIds);
        var topicIds=communityTopicRepository.getTopicIdsByLabelIds(mallId,labelIds);
        return Tuples.of(labelIds, channelIds, topicIds);
    }

    /**
     *在标签关系表中间接获取频道Id
     * @param mallId
     * @param userId
     * @param labelType
     * @return
     */
    public List<Long> getChannelIdsByUserId(long mallId, long userId,int labelType){
        var labelIds=communityLabelRecordRepository.getLabelRecords(mallId,labelType,userId);
        var channelIds=communityChannelRepository.getChannelIdsByLabelIds(mallId,labelIds);
        return channelIds;
    }
    //endregion
    //endregion

    //region 京东云检测
    @Autowired
    private CommunityExtendConfigRepository communityExtendConfigRepository;

    @Autowired
    private ThirdApi thirdApi;

    @Autowired
    private ThreadPoolExecutor threadPoolExecutor;
    /**
     * 京东云检测内容
     *
     * @return
     */
    public Tuple3<Boolean, String, List<CommunityAppendix>> scanContent(
            long mallId,List<CommunityAppendix> appendixes,String title) {
        var config = communityExtendConfigRepository.getConfigByMallId(mallId);
        Vector<Future<List<CommunityAppendix>>> futureList = new Vector<>();
//        ThreadPoolExecutor threadPoolExecutor = new ThreadPoolExecutor(4, 10, 10L, TimeUnit.SECONDS, new LinkedBlockingDeque<>());
        if (config.isHasScanImage()) {
            List<CommunityAppendix> imageAppendixes = appendixes.stream().filter(x -> x.getType() == 2).collect(Collectors.toList());
            if (!CollectionUtils.isEmpty(imageAppendixes)) {
                var size = 9;
                List<CommunityAppendix> scanItem = new ArrayList<>();
                for (var idx = 0; idx < imageAppendixes.size(); idx++) {
                    if (idx % size == 0 && idx != 0) {
                        var scanItemRequest = scanItem;
                        futureList.add(threadPoolExecutor.submit(new Callable() {
                            @Override
                            public List<CommunityAppendix> call() throws Exception {
                                return scanImageResult(mallId, scanItemRequest);
                            }
                        }));
                        scanItem = new ArrayList<>();
                        scanItem.add(imageAppendixes.get(idx));
                    } else {
                        scanItem.add(imageAppendixes.get(idx));
                    }
                }
                if(scanItem.size()>0){
                    var scanItemRequest = scanItem;
                    futureList.add(threadPoolExecutor.submit(new Callable() {
                        @Override
                        public List<CommunityAppendix> call() throws Exception {
                            return scanImageResult(mallId, scanItemRequest);
                        }
                    }));
                }
            }
        }
        if (config.isHasScanText()) {
            List<CommunityAppendix> textAppendixes = appendixes.stream().filter(x -> x.getType() == 1).collect(Collectors.toList());
            if (!CollectionUtils.isEmpty(textAppendixes)) {
                futureList.add(threadPoolExecutor.submit(new Callable() {
                    @Override
                    public List<CommunityAppendix> call() throws Exception {
                        return scanTextResult(mallId, textAppendixes,title);
                    }
                }));
            }
        }
        List<CommunityAppendix> result = new ArrayList<>();
        if (futureList.size() > 0) {
            for (Future<List<CommunityAppendix>> future :
                    futureList) {
                try {
                    result.addAll(future.get());
                } catch (BizException e) {
                    throw new BizException(0, e.getMessage());
                } catch (Exception e) {
                    var msg= e.getMessage().replaceAll("com.jd.mallcoo.custom.common.exception.BizException:","");
                    throw new BizException(0, msg);
                }

            }
            for (CommunityAppendix item : result) {
                int index = IntStream.range(0, appendixes.size())

                        .filter(i -> appendixes.get(i).getDataId().equals(item.getDataId()))

                        .findFirst().orElse(-1);
                if (index > -1) {
                    appendixes.set(index, item);//修改对应的元素
                }
            }
        }
        return Tuples.of(true, "", appendixes);
    }
    public List<CommunityAppendix> scanTextResult(
            long mallId,List<CommunityAppendix> appendixes,String title) {
        TextScanDto textScanDto= new TextScanDto();
        textScanDto.setScenes(
                new ArrayList<>(){
                    { add("antispam");}
                }
        );
        List<TextScanDto.TaskItem> tasks=new ArrayList<>();
        for (CommunityAppendix item : appendixes){
            if(tasks.size()>=9){
                break;
            }
            TextScanDto.TaskItem taskItem=new TextScanDto.TaskItem();
            taskItem.setDataId(item.getDataId());
            taskItem.setContent(item.getContent());
            tasks.add(taskItem);
        }
        TextScanDto.TaskItem titleTaskItem=new TextScanDto.TaskItem();
        titleTaskItem.setDataId(UUID.randomUUID().toString());
        titleTaskItem.setContent(title);
        tasks.add(titleTaskItem);
        textScanDto.setTasks(tasks);
        var anyRequest=new AnyRequest("JDCloud_TextScan",
                new ArrayList<String>(){
                    { add(String.valueOf(mallId));}
                    { add(JSONObject.toJSON(textScanDto).toString());}
                },
                777
        );
        var  anyResult=thirdApi.AnyMallCard(anyRequest);
        if(anyResult.getCode()!=1){
            throw new BizException(anyResult.getCode(), anyResult.getMessage());
        }
        if(StringUtils.isEmpty(anyResult.getData())){
            throw new BizException(0, "检测正文失败");
        }
        var result= JSONObject.parseArray(anyResult.getData(), TextScanResultDto.class);
        for (TextScanResultDto item : result){
            if(!item.getCode().equals(200)){
                throw new BizException(0, "检测文本异常：".concat(item.getMsg()));
            }
            if(CollectionUtils.isEmpty(item.getResults())){
                throw new BizException(0, "检测文本异常：".concat("未检测出结果"));
            }
            if(item.getResults().stream().filter(m->m.getSuggestion().equals("block")).findAny().isPresent()){
                throw new BizException(0, "检测文本异常：".concat("含有违规文字"));
            }
            int index = IntStream.range(0, appendixes.size())

                    .filter(i -> appendixes.get(i).getDataId().equals(item.getDataId()))

                    .findFirst().orElse(-1);
            if(index>-1){
                var appendix=appendixes.get(index);
                appendix.setTaskId(item.getTaskId());
                appendix.setScanResult(ModelConverterUtil.toVos(item.getResults(),CommunityAppendix.ScanItem.class));
            }

        }
        return appendixes;
    }
    public  List<CommunityAppendix> scanImageResult(long mallId,List<CommunityAppendix> appendixes) {
        ImageScanDto imageScanDto= new ImageScanDto();
        imageScanDto.setScenes(
                new ArrayList<>(){
                    { add("porn");}
                    { add("terrorism");}
                }
        );
        List<ImageScanDto.TaskItem> tasks=new ArrayList<>();
        for (CommunityAppendix item : appendixes){
            ImageScanDto.TaskItem taskItem=new ImageScanDto.TaskItem();
            taskItem.setDataId(item.getDataId());
            taskItem.setUrl(formatImgUrl(item.getContent()));
            tasks.add(taskItem);
        }
        imageScanDto.setTasks(tasks);
        imageScanDto.setCallback("https://m.mallcoo.cn/api/customv3/Community/ImageScanCallback");
        imageScanDto.setSeed("MallCoo");
        var anyRequest=new AnyRequest("JDCloud_ImageAsyncScan",
                new ArrayList<String>(){
                    { add(String.valueOf(mallId));}
                    { add(JSONObject.toJSON(imageScanDto).toString());}
                },
                777
        );
        var  anyResult=thirdApi.AnyMallCard(anyRequest);
        if(anyResult.getCode()!=1){
            throw new BizException(anyResult.getCode(), anyResult.getMessage());
        }
        if(StringUtils.isEmpty(anyResult.getData())){
            throw new BizException(0, "检测图片失败");
        }
        var result= JSONObject.parseArray(anyResult.getData(), TextScanResultDto.class);
        for (TextScanResultDto item : result){
            if(!item.getCode().equals(200)){
                throw new BizException(0, "检测图片异常：".concat(item.getMsg()));
            }
            if(StringUtils.isEmpty(item.getTaskId())){
                throw new BizException(0, "检测图片异常：".concat("未检测出结果"));
            }
            //if(item.getResults().stream().filter(m->m.getSuggestion().equals("block")).findAny().isPresent()){
            //    throw new BizException(0, "检测图片异常：".concat("含有违规图片"));
            //}
            int index = IntStream.range(0, appendixes.size())

                    .filter(i -> appendixes.get(i).getDataId().equals(item.getDataId()))

                    .findFirst().orElse(-1);
            if(index>-1){
                var appendix=appendixes.get(index);
                appendix.setTaskId(item.getTaskId());
            }

        }
        return appendixes;
    }
//    private String dynamicImagePath;
//
//    public String getDynamicImagePath() {
//        return this.dynamicImagePath;
//    }
//
//    @Value("${dynamicImagePath:}")
//    public void setDynamicImagePath(String dynamicImagePath) {
//        this.dynamicImagePath = dynamicImagePath;
//    }
//
//    /**
//     * 格式化图片Url
//     * @param value 图片地址
//     */
//    private String formatImgUrl(String value) {
//        if(StringUtils.isEmpty(value)){
//            return value;
//        }
//        if(value.indexOf("http") == 0 || value.indexOf("https") == 0){
//            return value;
//        }
//        var $DynamicImagePath = getDynamicImagePath();
//        var _imgUrl = "";
//        var arr = (value+"").toString().split("/");
//        var folders = StringUtils.split(arr[arr.length - 1],'.');
//        var _folder = folders[folders.length - 1];
//        folders= Arrays.copyOf(folders, folders.length - 1);
//        arr[arr.length - 1] = StringUtils.join(folders,"");
//
//        for (var i = arr.length - 1; i >= 0; i--) {
//            if (i >= arr.length - 4) {
//                _imgUrl = arr[i] + _imgUrl;
//            } else {
//                _imgUrl = arr[i] + "/" + _imgUrl;
//            }
//        }
//        _imgUrl=String.format("%s%s.%s", $DynamicImagePath ,_imgUrl, _folder);
//        return _imgUrl;
//    }


    /**
     * 检测图片回调
     * @return
     */
    public BizResult imageScanCallback(ImageScanCallbackRequest request) {
        if (StringUtils.isEmpty(request.getContent())) {
            return new BizResult(0, "参数异常");
        }
        var content = JSONObject.parseObject(request.getContent(), ImageScanCallbackDto.class);
        if (content == null || content.getResult() == null) {
            return new BizResult(0, "参数异常");
        }
        var item = content.getResult();
        if (!item.getCode().equals(200)) {
            throw new BizException(0, "检测图片异常：".concat(item.getMsg()));
        }
        if (StringUtils.isEmpty(item.getTaskId())) {
            throw new BizException(0, "检测图片异常：".concat("未检测出结果"));
        }
        //if(item.getResults().stream().filter(m->m.getSuggestion().equals("block")).findAny().isPresent()){
        //    throw new BizException(0, "检测图片异常：".concat("含有违规图片"));
        //}
        var scanResult=  ModelConverterUtil.toVos(item.getResults(),CommunityAppendix.ScanItem.class);
        var appendix=communityAppendixRepository.updateAppendixes(item.getTaskId(),item.getDataId(),scanResult);
        if(appendix!=null){
            if(item.getResults().stream().filter(m->m.getSuggestion().equals("block")).findAny().isPresent()){
                communityArticleRepository.updateStatus(appendix.getMallid(), appendix.getId(), 0, new OperateLog(0,"图片检测回调", LocalDateTime.now(), "图片检测异常"));
            }
        }
        return  new BizResult();
    }
    //endregion

    //region 定时程序
    @Autowired
    private CommunityArticleDayDataRepository communityArticleDayDataRepository;
    /**
     * 计算热力值的定时程序
     * @return
     */
    public BizResult thermalValueJob(BaseRequest request) {
        var configs = communityConfigRepository.getConfigs();
        for (var config : configs) {
            asyncService.asyncDo(() ->{
                thermalValueJobByMallId(config,LocalDateTime.now().plusDays(-1));
                thermalValueByChannelJob(config.getMallid());
                thermalValueByCircleJob(config.getMallid());
            });
        }
        return new BizResult();
    }

    /**
     * 定时刷新频道的热力值
     * @return
     */
    @Async
    public BizResult thermalValueByChannelJob(long mallId){
        var pageIndex = 0;
        var pageSize = 100;
        var count = 0;
        do {
            pageIndex++;
            var listData = communityChannelRepository.getCommunityChannelList(mallId,pageIndex, pageSize);
            if (CollectionUtils.isEmpty(listData)) {
                count = 0;
            } else {
                count = listData.size();
                for (var id :
                        listData) {
                    var articles = communityArticleRepository.getArticlesThermalValue(mallId,null,id);
                    if(CollectionUtils.isEmpty(articles)){
                        var thermalValue = articles.stream().mapToLong(CommunityArticle::getThermalValue).sum();
                        var yearThermalValue = articles.stream().mapToLong(CommunityArticle::getYearThermalValue).sum();
                        var monthlyThermalValue = articles.stream().mapToLong(CommunityArticle::getMonthlyThermalValue).sum();
                        var sevenDaysThermalValue=articles.stream().mapToLong(CommunityArticle::getSevenDaysThermalValue).sum();
                        var threeDaysThermalValue = articles.stream().mapToLong(CommunityArticle::getThreeDaysThermalValue).sum();
                        var twoDaysThermalValue = articles.stream().mapToLong(CommunityArticle::getTwoDaysThermalValue).sum();
                        var oneDayThermalValue=articles.stream().mapToLong(CommunityArticle::getOneDayThermalValue).sum();
                        communityChannelRepository.updateThermalValue(mallId,id,thermalValue,yearThermalValue,monthlyThermalValue,sevenDaysThermalValue,
                                threeDaysThermalValue,twoDaysThermalValue,oneDayThermalValue);
                    }else{
                        communityChannelRepository.updateThermalValue(mallId,id,0,0,0,0,0,0,0);
                    }

                }
            }
        } while (count >= pageSize);
        return new BizResult();
    }
    /**
     * 定时刷新塘的热力值
     * @return
     */
    @Async
    public BizResult thermalValueByCircleJob(long mallId){
        var pageIndex = 0;
        var pageSize = 100;
        var count = 0;
        do {
            pageIndex++;
            var listData = communityCircleRepository.getCommunityCircleList(mallId,pageIndex, pageSize);
            if (CollectionUtils.isEmpty(listData)) {
                count = 0;
            } else {
                count = listData.size();
                for (var id :
                        listData) {
                    var articles = communityArticleRepository.getArticlesThermalValue(mallId,id,null);
                    if(CollectionUtils.isEmpty(articles)){
                        var thermalValue = articles.stream().mapToLong(CommunityArticle::getThermalValue).sum();
                        var yearThermalValue = articles.stream().mapToLong(CommunityArticle::getYearThermalValue).sum();
                        var monthlyThermalValue = articles.stream().mapToLong(CommunityArticle::getMonthlyThermalValue).sum();
                        var sevenDaysThermalValue=articles.stream().mapToLong(CommunityArticle::getSevenDaysThermalValue).sum();
                        var threeDaysThermalValue = articles.stream().mapToLong(CommunityArticle::getThreeDaysThermalValue).sum();
                        var twoDaysThermalValue = articles.stream().mapToLong(CommunityArticle::getTwoDaysThermalValue).sum();
                        var oneDayThermalValue=articles.stream().mapToLong(CommunityArticle::getOneDayThermalValue).sum();
                        communityCircleRepository.updateThermalValue(mallId,id,thermalValue,yearThermalValue,monthlyThermalValue,
                                sevenDaysThermalValue,threeDaysThermalValue,twoDaysThermalValue,oneDayThermalValue);
                    }else{
                        communityCircleRepository.updateThermalValue(mallId,id,0,0,0,0,0,0,0);
                    }

                }
            }
        } while (count >= pageSize);
        return new BizResult();
    }
    @Async
    public void thermalValueJobByMallId(CommunityConfig config,LocalDateTime yesterday){
        var pageIndex = 0;
        var pageSize = 100;
        var count = 0;
        do {
            pageIndex++;
            var listData = communityArticleRepository.getCommunityArticleIds(pageIndex, pageSize, config.getMallid());
            if (CollectionUtils.isEmpty(listData)) {
                count = 0;
            } else {
                count = listData.size();
                for (var item :
                        listData) {
                    var time=LocalDate.of(yesterday.getYear(),
                            yesterday.getMonth(), yesterday.getDayOfMonth());
                    //计算昨天的数据
                    var data = calculationDayDataByTime(item.getMallid(), item.getId(),time );
                    //计算热力值
                    calculationThermalValue(item.getMallid(), item.getId(),config.getArticleThermalValue());
                }
            }
        } while (count >= pageSize);
    }
    /**
     *
     * @return
     */
    public CommunityArticleDayData calculationDayDataByTime(long mallId,long articleId,LocalDate time){
        try {
            LocalDateTime startTime=LocalDateTime.of(time.getYear(),
                    time.getMonth(),time.getDayOfMonth(),0,0,0);
            LocalDateTime endTime=startTime.plusDays(1);
            var likeCount = communityArticleRecordRepository.getCountByArticleId(articleId, 1,startTime,endTime);
            var collectionCount = communityArticleRecordRepository.getCountByArticleId(articleId, 2,startTime,endTime);
            var shareCount = communityArticleRecordRepository.getCountByArticleId(articleId, 3,startTime,endTime);
            var readCount = communityArticleRecordRepository.getCountByArticleId(articleId, 4,startTime,endTime);
            var commentCount = communityCommentRepository.getCountByArticleId(articleId,startTime,endTime);
            CommunityArticleDayData data=CommunityArticleDayData.CreateEntity(CommunityArticleDayData.class);
            data.setId(mallId+"_"+articleId+"_"+time.format( DateTimeFormatter.ofPattern("yyyy-MM-dd")));
            data.setArticleId(articleId);
            data.setMallId(mallId);
            data.setTime(time);
            data.setLikeCount(likeCount);
            data.setCollectionCount(collectionCount);
            data.setCommentCount(commentCount);
            data.setShareCount(shareCount);
            data.setReadCount(readCount);
            return communityArticleDayDataRepository.addDayData(data);
        }catch (Exception ex){
            return null;
        }

    }

    /**
     *只计算昨天以前的数据
     * 计算热力值
     * @return
     */
    public  CommunityArticle calculationThermalValue(long mallId, long articleId, CommunityConfig.ArticleThermalValue articleThermalValue)
    {
        try {
            var article = communityArticleRepository.getCommunityArticleById(mallId, articleId);
            if (article == null) {
                return null;
            }
            LocalDateTime yesterday=LocalDateTime.now().plusDays(-1);
            LocalDate endTime=LocalDate.of(yesterday.getYear(),
                    yesterday.getMonth(),yesterday.getDayOfMonth());
            LocalDate startTime=endTime.plusDays(-364);
            //计算所有的；
            var dataList=communityArticleDayDataRepository.getDayDataList(mallId,articleId,startTime,endTime);
            var yearThermalValue=getThermalValue(dataList,articleThermalValue);
            //30
            var monthlyStartTime=endTime.plusDays(-29);
            List<CommunityArticleDayData> monthlyDataList=
                    dataList.stream()
                            .filter(item->item.getTime().isAfter(monthlyStartTime)&&item.getTime()
                                    .isBefore(endTime)).collect(Collectors.toList());
            var monthlyThermalValue=getThermalValue(monthlyDataList,articleThermalValue);
            //7
            var sevenDaysStartTime=endTime.plusDays(-6);
            List<CommunityArticleDayData> sevenDaysDataList=
                    dataList.stream()
                            .filter(item->item.getTime().isAfter(sevenDaysStartTime)&&item.getTime()
                                    .isBefore(endTime)).collect(Collectors.toList());
            var sevenDaysThermalValue=getThermalValue(sevenDaysDataList,articleThermalValue);
            //3
            var threeDaysStartTime=endTime.plusDays(-2);
            List<CommunityArticleDayData> threeDaysDataList=
                    dataList.stream()
                            .filter(item->item.getTime().isAfter(threeDaysStartTime)&&item.getTime()
                                    .isBefore(endTime)).collect(Collectors.toList());
            var threeDaysThermalValue=getThermalValue(threeDaysDataList,articleThermalValue);
            //2
            var twoDaysStartTime=endTime.plusDays(-1);
            List<CommunityArticleDayData> twoDaysDataList=
                    dataList.stream()
                            .filter(item->item.getTime().isAfter(twoDaysStartTime)&&item.getTime()
                                    .isBefore(endTime)).collect(Collectors.toList());
            var twoDaysThermalValue=getThermalValue(twoDaysDataList,articleThermalValue);
            //1
            List<CommunityArticleDayData> oneDataList=
                    dataList.stream()
                            .filter(item->item.getTime().equals(endTime)).collect(Collectors.toList());
            var oneDayThermalValue=getThermalValue(oneDataList,articleThermalValue);
            var thermalValue=0L;
            if(articleThermalValue==null){
                thermalValue= article.getLikeCount()+article.getCollectionCount()+article.getShareCount()+
                        article.getReadCount()+article.getCommentCount();
            }else{
                thermalValue= article.getLikeCount()*articleThermalValue.getLikeCount()+article.getCollectionCount()*articleThermalValue.getCollectionCount()+
                        article.getShareCount()*articleThermalValue.getShareCount()+article.getReadCount()*articleThermalValue.getReadCount()+
                        article.getCommentCount()*articleThermalValue.getCommentCount();
            }
            return communityArticleRepository.updateThermalValue(article.getMallid(),
                    article.getId(),thermalValue,yearThermalValue,monthlyThermalValue,sevenDaysThermalValue,
                    threeDaysThermalValue,twoDaysThermalValue,oneDayThermalValue);

        }catch(Exception ex)
        {
              return null;
        }
    }

    /**
     * 获取热力值
     * @return
     */
    public long getThermalValue(List<CommunityArticleDayData> dataList,CommunityConfig.ArticleThermalValue articleThermalValue)
    {
        var likeCount = dataList.stream().mapToLong(CommunityArticleDayData::getLikeCount).sum();
        var collectionCount = dataList.stream().mapToLong(CommunityArticleDayData::getCollectionCount).sum();
        var shareCount = dataList.stream().mapToLong(CommunityArticleDayData::getShareCount).sum();
        var readCount = dataList.stream().mapToLong(CommunityArticleDayData::getReadCount).sum();
        var commentCount=dataList.stream().mapToLong(CommunityArticleDayData::getCommentCount).sum();
        if(articleThermalValue==null){
            return likeCount+collectionCount+shareCount+readCount+commentCount;
        }else{
            return likeCount*articleThermalValue.getLikeCount()+collectionCount*articleThermalValue.getCollectionCount()+
                    shareCount*articleThermalValue.getShareCount()+readCount*articleThermalValue.getReadCount()+
                    commentCount*articleThermalValue.getCommentCount();
        }
    }
    //endregion
}

package com.jd.mallcoo.custom.mpcore.service.custom;

import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.dto.community.*;
import com.jd.mallcoo.custom.mp.contract.request.community.*;
import com.jd.mallcoo.custom.mpcore.client.promotion.PromotionClient;
import com.jd.mallcoo.custom.mpcore.client.promotion.dto.GetInformationListRequest;
import com.jd.mallcoo.custom.mpcore.client.shopping.ShoppingClient;
import com.jd.mallcoo.custom.mpcore.client.shopping.dto.GetDetailListRequest;
import com.jd.mallcoo.custom.mpcore.client.tuan.ClientTuan;
import com.jd.mallcoo.custom.mpcore.client.tuan.dto.GetTuanListByIdsRequest;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.GetMallCardRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.community.*;
import com.jd.mallcoo.custom.mpcore.service.AsyncService;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.ImageTextInfo;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.*;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.web.bind.annotation.RequestBody;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;
import java.util.stream.Collectors;

/**
 * @author liuxiaoqing45
 * @date 2022-09-19
 */
@Service
public class CommunityService extends ServiceBase {

    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;

    //region 标签
    @Autowired
    private CommunityTagRepository communityTagRepository;

    @Autowired
    private ClientUser clientUser;

    @Autowired
    private AsyncService asyncService;
    /**
     * 获取标签列表
     *
     * @return
     */
    public BizResult<Pager<TagDto>> getTagList(TagListRequest request) {
        var where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var list = communityTagRepository.getPage(request.getPageIndex(), request.getPageSize(), where, TagDto.class, DBConsts.CREATE_TIME, null);
        return new BizResult<>(list);
    }

    /**
     * 更新标签信息
     *
     * @param request
     * @return
     */
    public BizResult updateTag(UpdateTagRequest request) {
        CommunityTag tag = CommunityTag.CreateEntity(CommunityTag.class);
        tag.setMallid(request.getMallID());
        tag.setTagNo(autoIncrementedStringRepository.getNextCode("BQ", request.getMallID(), CommunityTag.class.getName(),
                "TagNo", "00"));
        tag.setName(request.getName());
        tag.setThumbnail(request.getThumbnail());
        defaualVal(tag);
        if (request.getId() <= 0) {
            tag = communityTagRepository.saveEntity(tag);
            if (tag.getId() <= 0) {
                return new BizResult(0, "添加标签失败");
            }
        } else {
            tag.setId(request.getId());
            tag = communityTagRepository.updateTag(tag);
            if (tag == null || tag.getId() <= 0) {
                return new BizResult(0, "编辑标签失败");
            }
        }
        return new BizResult();
    }

    /**
     * 获取标签
     *
     * @return
     */
    public BizResult<TagDto> getTag(IdRequest request) {
        var tag = communityTagRepository.getCommunityTagById(request.getMallID(), request.getId());
        if (tag == null) {
            return new BizResult<>(0, "标签不存在");
        }
        return new BizResult<>(ModelConverterUtil.toVo(tag, TagDto.class));
    }

    /**
     * 获取选择标签
     *
     * @param request
     * @return
     */
    public BizResult<List<CommunityTagInfoDto>> getSelectTag(BaseMallIDRequest request) {
        var list = communityTagRepository.getCommunityTagsByMallId(request.getMallID());
        return new BizResult(ModelConverterUtil.toVos(list, CommunityTagInfoDto.class));
    }
    //endregion

    //region 全局配置
    @Autowired
    private CommunityConfigRepository communityConfigRepository;

    /**
     * 获取全局配置
     *
     * @return
     */
    public BizResult<CommunityConfigDto> getConfig(BaseMallIDRequest request) {
        var config = communityConfigRepository.getConfig(request.getMallID());
        if (config == null) {
            return new BizResult<>();
        } else {
            return new BizResult<>(ModelConverterUtil.toVo(config, CommunityConfigDto.class));
        }
    }

    /**
     * 更新基础信息
     *
     * @return
     */
    public BizResult updateThermalValue(CommunityConfigRequest request) {
        var config = communityConfigRepository.getConfig(request.getMallID());
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        if (config != null) {//更新
            config.setApplyCircleTip(request.getApplyCircleTip());
            config.setArticleThermalValue(ModelConverterUtil.toVo(request.getArticleThermalValue(), CommunityConfig.ArticleThermalValue.class));
            config.setActivityPlaceholder(ModelConverterUtil.toVo(request.getActivityPlaceholder(), ImageTextInfo.class));
            config.setPromotionPlaceholder(ModelConverterUtil.toVo(request.getPromotionPlaceholder(), ImageTextInfo.class));
            config.setTuanPlaceholder(ModelConverterUtil.toVo(request.getTuanPlaceholder(), ImageTextInfo.class));
            config = communityConfigRepository.updateThermalValue(config);
            if (config == null) {
                return new BizResult(0, "更新失败");
            }
        } else {
            config = CommunityConfig.CreateEntity(CommunityConfig.class);
            config.setApplyCircleTip(request.getApplyCircleTip());
            config.setArticleThermalValue(ModelConverterUtil.toVo(request.getArticleThermalValue(), CommunityConfig.ArticleThermalValue.class));
            config.setActivityPlaceholder(ModelConverterUtil.toVo(request.getActivityPlaceholder(), ImageTextInfo.class));
            config.setPromotionPlaceholder(ModelConverterUtil.toVo(request.getPromotionPlaceholder(), ImageTextInfo.class));
            config.setTuanPlaceholder(ModelConverterUtil.toVo(request.getTuanPlaceholder(), ImageTextInfo.class));
            config.setLogs(new ArrayList<>() {
                {
                    add(new OperateLog(
                            currentUser.getId(),
                            currentUser.getName(),
                            LocalDateTime.now(), "添加基本信息配置：".concat(JSON.toJSONString(request))));
                }
            });
            config = communityConfigRepository.saveEntity(config);
            if (config.getId() <= 0) {
                return new BizResult(0, "添加失败");
            }
        }
        return new BizResult();
    }

    /**
     * 更新Banner
     *
     * @return
     */
    public BizResult updateBanner(CommunityConfigRequest request) {
        var config = communityConfigRepository.getConfig(request.getMallID());
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        if (config != null) {//更新
            config.setBanners(ModelConverterUtil.toVos(request.getBanners(), ImageTextInfo.class));
            config.setTagBanners(ModelConverterUtil.toVos(request.getTagBanners(), CommunityConfig.TagBanner.class));
            config = communityConfigRepository.updateBanner(config);
            if (config == null) {
                return new BizResult(0, "更新失败");
            }
        } else {
            config = CommunityConfig.CreateEntity(CommunityConfig.class);
            config.setMallid(request.getMallID());
            config.setBanners(ModelConverterUtil.toVos(request.getBanners(), ImageTextInfo.class));
            config.setTagBanners(ModelConverterUtil.toVos(request.getTagBanners(), CommunityConfig.TagBanner.class));
            config.setLogs(new ArrayList<>() {
                {
                    add(new OperateLog(
                            currentUser.getId(),
                            currentUser.getName(),
                            LocalDateTime.now(), "添加Banner：".concat(JSON.toJSONString(request))));
                }
            });
            config = communityConfigRepository.saveEntity(config);
            if (config.getId() <= 0) {
                return new BizResult(0, "添加失败");
            }
        }
        return new BizResult();
    }

    /**
     * 更新推荐塘
     *
     * @param request
     * @return
     */
    public BizResult updateRecommendCircles(UpdateRecommendCircleRequest request) {
        var config = communityConfigRepository.getConfig(request.getMallID());
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        if (config != null) {//更新
            config.setRecommendCircle(ModelConverterUtil.toVos(request.getRecommendCircle(), CommunityConfig.RecommendCircle.class));
            config.setRecommendCircleTitle(request.getRecommendCircleTitle());
            config.setRedCircleListTitle(request.getRedCircleListTitle());
            config.setWhiteCircleListTitle(request.getWhiteCircleListTitle());
            config.setHasManualCircleList(request.isHasManualCircleList());
            if(request.isHasManualCircleList()){
                config.setManualCircleList(ModelConverterUtil.toVos(request.getManualCircleList(), CommunityConfig.RecommendCircle.class));
            }else{
                config.setManualCircleList(new ArrayList<>());
            }
            config = communityConfigRepository.updateRecommendCircles(config);
            if (config == null) {
                return new BizResult(0, "更新失败");
            }
        } else {
            config = CommunityConfig.CreateEntity(CommunityConfig.class);
            config.setRecommendCircle(ModelConverterUtil.toVos(request.getRecommendCircle(), CommunityConfig.RecommendCircle.class));
            config.setRecommendCircleTitle(request.getRecommendCircleTitle());
            config.setRedCircleListTitle(request.getRedCircleListTitle());
            config.setWhiteCircleListTitle(request.getWhiteCircleListTitle());
            config.setHasManualCircleList(request.isHasManualCircleList());
            if(request.isHasManualCircleList()){
                config.setManualCircleList(ModelConverterUtil.toVos(request.getManualCircleList(), CommunityConfig.RecommendCircle.class));
            }else{
                config.setManualCircleList(new ArrayList<>());
            }
            config.setLogs(new ArrayList<>() {
                {
                    add(new OperateLog(
                            currentUser.getId(),
                            currentUser.getName(),
                            LocalDateTime.now(), "添加推荐塘：".concat(JSON.toJSONString(request))));
                }
            });
            config.setMallid(request.getMallID());
            defaualVal(config);
            config = communityConfigRepository.saveEntity(config);
            if (config.getId() <= 0) {
                return new BizResult(0, "添加失败");
            }
        }
        return new BizResult();
    }

    /**
     * 更新
     *
     * @return
     */
    public BizResult updateExtendConfig(CommunityConfigRequest request) {
        var config = communityConfigRepository.getConfig(request.getMallID());
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        if (config != null) {//更新
            config.setRecommendCircles(ModelConverterUtil.toVos(request.getRecommendCircles(), CommunityConfig.RecommendCircle.class));
            config = communityConfigRepository.updateExtendConfig(config);
            if (config == null) {
                return new BizResult(0, "更新失败");
            }
        } else {
            config = CommunityConfig.CreateEntity(CommunityConfig.class);
            config.setMallid(request.getMallID());
            config.setBannerHeight(request.getBannerHeight());
            config.setLogs(new ArrayList<>() {
                {
                    add(new OperateLog(
                            currentUser.getId(),
                            currentUser.getName(),
                            LocalDateTime.now(), "添加内部运营配置：".concat(JSON.toJSONString(request))));
                }
            });
            config = communityConfigRepository.saveEntity(config);
            if (config.getId() <= 0) {
                return new BizResult(0, "添加失败");
            }
        }
        return new BizResult();
    }

    /**
     * 更新自动推荐帖热力值取值范围
     * @return
     */
    public BizResult updateThermalValueRange(UpdateThermalValueRangeRequest request){
        var config = communityConfigRepository.getConfig(request.getMallID());
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        if (config != null) {//更新
            config.setThermalValueRange(request.getThermalValueRange());
            config = communityConfigRepository.updateThermalValueRange(config);
            if (config == null) {
                return new BizResult(0, "更新失败");
            }
        } else {
            config = CommunityConfig.CreateEntity(CommunityConfig.class);
            config.setMallid(request.getMallID());
            config.setThermalValueRange(request.getThermalValueRange());
            config.setLogs(new ArrayList<>() {
                {
                    add(new OperateLog(
                            currentUser.getId(),
                            currentUser.getName(),
                            LocalDateTime.now(), "添加\n" +
                            "自动推荐帖热力值取值范围"));
                }
            });
            config = communityConfigRepository.saveEntity(config);
            if (config.getId() <= 0) {
                return new BizResult(0, "添加失败");
            }
        }
        return new BizResult();
    }
    //endregion

    //region 跳转链接
    @Autowired
    private CommunityExternalLinkRepository communityExternalLinkRepository;

    /**
     * 获取标签列表
     *
     * @return
     */
    public BizResult<Pager<CommunityExternalLinkDto>> getExternalLinkList(ExternalLinkListRequest request) {
        var where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        if (request.getType() != null) {
            where = where.and("Type").is(request.getType());
        }
        var list = communityExternalLinkRepository.getPage(request.getPageIndex(),
                request.getPageSize(), where, CommunityExternalLinkDto.class, "Rank", null);
        return new BizResult<>(list);
    }

    /**
     * 更新链接
     *
     * @param request
     * @return
     */
    public BizResult updateExternalLink(UpdateExternalLinkRequest request) {
        CommunityExternalLink link = CommunityExternalLink.CreateEntity(CommunityExternalLink.class);
        link = ModelConverterUtil.toVo(request, CommunityExternalLink.class);
        link.setMallid(request.getMallID());
        if (link.getId() > 0) {
            //更新
            link = communityExternalLinkRepository.updateExternalLink(link);
            if (link == null) {
                return new BizResult(0, "更新失败");
            }
        } else {
            link.setStatus(1);
            link = communityExternalLinkRepository.saveEntity(link);
            if (link.getId() <= 0) {
                return new BizResult(0, "添加失败");
            }
        }
        return new BizResult();
    }

    /**
     * 获取链接详情
     *
     * @param request
     * @return
     */
    public BizResult<CommunityExternalLinkDto> getExternalLink(IdRequest request) {
        var link = communityExternalLinkRepository.getExternalLink(request.getMallID(), request.getId());
        if (link == null) {
            return new BizResult<>(0, "链接不存在");
        }
        return new BizResult<>(ModelConverterUtil.toVo(link, CommunityExternalLinkDto.class));
    }

    /**
     * 删除链接
     *
     * @param request
     * @return
     */
    public BizResult deleteExternalLink(IdRequest request) {
        var link = communityExternalLinkRepository.getExternalLink(request.getMallID(), request.getId());
        if (link == null) {
            return new BizResult<>(0, "链接不存在");
        }
        link = communityExternalLinkRepository.deleteExternalLinkStatus(request.getId());
        if (link == null) {
            return new BizResult(0, "删除失败");
        }
        return new BizResult();
    }
    //endregion

    //region 塘审核管理
    @Autowired
    private CommunityDraftCircleRepository communityDraftCircleRepository;

    @Autowired
    private CommunityCircleRepository communityCircleRepository;

    /**
     * 分页获取需要审核的塘
     *
     * @param request
     * @return
     */
    public BizResult<Pager<CommunityDraftCircleDto>> getDraftCirclePage(DraftCirclePageRequest request) {
        var where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        if (!StringUtils.isEmpty(request.getCircleNo())) {
            where = where.and("CircleNo").is(request.getCircleNo());
        }
        if (!StringUtils.isEmpty(request.getCircleName())) {
            Pattern pattern = Pattern.compile("^.*" + request.getCircleName() + ".*$", Pattern.CASE_INSENSITIVE);
            where = where.and("Name").regex(pattern);
        }
        if (request.getTagId() != null) {
            where = where.and("TagInfo.Id").is(request.getTagId());
        }
        if (request.getAuditStatus() != null) {
            where = where.and("AuditStatus").is(request.getAuditStatus());
        }
        if(request.getType()!=null){
            where = where.and("Type").is(request.getType());
        }
        var list = communityDraftCircleRepository.getPage(request.getPageIndex(), request.getPageSize(), where, CommunityDraftCircleDto.class, DBConsts.CREATE_TIME, null);
        return new BizResult<>(list);
    }

    /**
     * 塘的详情
     *
     * @param request
     * @return
     */
    public BizResult<CommunityDraftCircleDto> getDraftCircle(IdRequest request) {
        var draftCircle = communityDraftCircleRepository.getDraftCircle(request.getMallID(), request.getId());
        if (draftCircle == null) {
            return new BizResult<>(0, "塘不存在");
        }
        var result = ModelConverterUtil.toVo(draftCircle, CommunityDraftCircleDto.class);
        //region 获取用户会员信息
        var cardRes = clientUser.getMallCard(
                new GetMallCardRequest(request.getMallID(), draftCircle.getUserId(), "", ""));
        if (cardRes.getCode() == 1 && cardRes.getData() != null) {
            result.setCardNo(cardRes.getData().getCardNo());
            result.setCardTitle(cardRes.getData().getCardTitle());
        }
        //endregion
        return new BizResult<>(result);
    }

    /**
     * 审核塘
     *
     * @return
     */
    public BizResult auditDraftCircle(AuditDraftCircleRequest request) {
        var draftCircle = communityDraftCircleRepository.getDraftCircle(request.getMallID(), request.getId());
        if (draftCircle == null) {
            return new BizResult<>(0, "塘不存在");
        }
        if (draftCircle.getType() == 2 && request.getShopInfo() != null && request.getShopInfo().getId() > 0)
        {
            var isExists = communityCircleRepository.existsShop(request.getMallID(),
                    request.getShopInfo().getId(), null);
            if (isExists) {
                return new BizResult<>(0, "该店铺已被其他店铺塘绑定，请重新选择");
            }
        }
        draftCircle = communityDraftCircleRepository.updateDraftCircleStatus(request);
        if (draftCircle == null) {
            return new BizResult<>(0, "审核失败");
        }
        if (draftCircle.getAuditStatus() == 1) {
            CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
            var communityCircle=communityCircleRepository.getCircle(draftCircle.getMallid(),draftCircle.getCircleNo());
            if(communityCircle==null&&draftCircle.getApplyType().equals(1))
            {
                communityCircle = CommunityCircle.CreateEntity(CommunityCircle.class);
                communityCircle = ModelConverterUtil.toVo(draftCircle, CommunityCircle.class);

                communityCircle.setCreateTime(LocalDateTime.now());
                communityCircle.setCreatorId(currentUser.getId());
                communityCircle.setCreator(currentUser.getName());
                communityCircle.setUpdateTime(LocalDateTime.now());
                communityCircle.setUpdatorId(currentUser.getId());
                communityCircle.setUpdator(currentUser.getName());
                communityCircle.setStatus(1);
                communityCircle.setHasManageComment(true);
                communityCircle.setId(0);
                var log = new OperateLog(currentUser.getId(),
                        currentUser.getName(), LocalDateTime.now(),
                        "审核通过");
                communityCircle.setLogs(new ArrayList<>() {
                    {
                        add(log);
                    }
                });
                communityCircle.setManualLog(log);
                communityCircle = communityCircleRepository.saveEntity(communityCircle);
                if (communityCircle.getId() <= 0) {
                    return new BizResult<>(0, "创建塘失败");
                }
            }else if(communityCircle.getType().equals(1)&&draftCircle.getApplyType().equals(2)){
                communityCircle=communityCircle.CreateEntity();
                communityCircle.setType(draftCircle.getType());
                communityCircle.setHasManageComment(true);
                communityCircle.setName(draftCircle.getName());
                communityCircle.setBriefIntro(draftCircle.getBriefIntro());
                communityCircle.setShopInfo(draftCircle.getShopInfo());
                communityCircle.setHasShowShopInfo(draftCircle.isHasShowShopInfo());
                communityCircle.setBackground(draftCircle.getBackground());
                communityCircle.setLogs(new ArrayList<>(){{add(new OperateLog(currentUser.getId(),
                        currentUser.getName(), LocalDateTime.now(),
                        "变更塘审核通过"));}});
                communityCircle.setManualLog(new OperateLog(currentUser.getId(),
                        currentUser.getName(), LocalDateTime.now(),
                        "变更塘审核通过"));
                communityCircle = communityCircleRepository.findAndUpdate(communityCircle);
                if (communityCircle== null) {
                    return new BizResult<>(0, "创建塘失败");
                }
            }else{
                return new BizResult<>(0, "创建塘失败,请刷新后重试");
            }

        }
        return new BizResult();
    }
    //endregion

    //region 塘

    @Autowired
    private  CommunityCircleRelationshipRepository communityCircleRelationshipRepository;
    /**
     * 分页获取塘信息
     *
     * @param request
     * @return
     */
    public BizResult<Pager<CommunityCircleDto>> getCirclePage(CirclePageRequest request) {
        var where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        if (!StringUtils.isEmpty(request.getCircleNo())) {
            try {
                where = where.orOperator(Criteria.where("CircleNo").is(request.getCircleNo())
                        ,Criteria.where(DBConsts.ID).is(Long.valueOf(request.getCircleNo())));
            }catch (Exception e){
                where = where.and("CircleNo").is(request.getCircleNo());
            }
        }
        if (!StringUtils.isEmpty(request.getShopName())) {
            Pattern pattern = Pattern.compile("^.*" + request.getShopName() + ".*$", Pattern.CASE_INSENSITIVE);
            try {
                where = where.orOperator(Criteria.where("ShopInfo.Name").regex(pattern)
                        ,Criteria.where("ShopInfo.Id").is(Long.valueOf(request.getShopName())));
            }catch (Exception e){
                where = where.and("ShopInfo.Name").is(pattern);
            }
        }
        if (!StringUtils.isEmpty(request.getCircleName())) {
            Pattern pattern = Pattern.compile("^.*" + request.getCircleName() + ".*$", Pattern.CASE_INSENSITIVE);
            where = where.and("Name").regex(pattern);
        }
        if (request.getTagId() != null) {
            where = where.and("TagInfo.Id").is(request.getTagId());
        }
        if (request.getStatus() != null) {
            where = where.and("Status").is(request.getStatus());
        }
        if (request.getType() != null) {
            where = where.and("Type").is(request.getType());
        }
        var list = communityCircleRepository.getPage(request.getPageIndex(), request.getPageSize(), where, CommunityCircleDto.class, DBConsts.CREATE_TIME, null);
        return new BizResult<>(list);
    }

    /**
     * 根据ID获取详情
     *
     * @param request
     * @return
     */
    public BizResult<CommunityCircleDto> getCircle(IdRequest request) {
        var circle = communityCircleRepository.getCircle(request.getMallID(), request.getId());
        if (circle == null) {
            return new BizResult<>(0, "塘不存在");
        }
        var result=ModelConverterUtil.toVo(circle, CommunityCircleDto.class);
        //region 获取用户会员信息
        var cardRes = clientUser.getMallCard(
                new GetMallCardRequest(request.getMallID(), circle.getUserId(), "", ""));
        if (cardRes.getCode() == 1 && cardRes.getData() != null) {
            result.setCardNo(cardRes.getData().getCardNo());
            result.setCardTitle(cardRes.getData().getCardTitle());
            result.setCardId(cardRes.getData().getID());
        }
        //endregion
        return new BizResult(result);
    }

    /**
     * 模糊查询塘
     *
     * @return
     */
    public BizResult<RecommendCircleDto> getSelectCircle(SelectCircleRequest request) {
        var where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("Status").is(1);
        if (!StringUtils.isEmpty(request.getKeyword())) {
            Pattern pattern = Pattern.compile("^.*" + request.getKeyword() + ".*$", Pattern.CASE_INSENSITIVE);
            where = where.orOperator(
                    Criteria.where("Name").regex(pattern),
                    Criteria.where("CircleNo").is(request.getKeyword()));
        }
        if (request.getType() != null) {
            where = where.and("Type").is(request.getType());
        }
        var list = communityCircleRepository.getPage(1, 100, where, RecommendCircleDto.class, DBConsts.CREATE_TIME, null);
        return new BizResult(list);
    }

    /**
     * 删除塘
     *
     * @param request
     * @return
     */
    public BizResult delCircle(UpdateStatusRequest request) {
        if (request.getId() > 0) {//单个删除
            var circle = communityCircleRepository.getCircle(request.getMallID(), request.getId());
            if (circle == null) {
                return new BizResult<>(0, "塘不存在");
            }
            if (circle.getStatus() != 1) {
                return new BizResult<>(0, "该塘状态异常，不支持删除操作");
            }
            circle = communityCircleRepository.delCircle(request.getMallID(), request.getId());
            if (circle == null) {
                return new BizResult<>(0, "操作失败");
            }
            asyncService.asyncDo(() -> {
                communityArticleRepository.batchDelArticleByCircleId(request.getMallID(),request.getId());
            });
        } else if (!CollectionUtils.isEmpty(request.getIds())) {
            var count = communityCircleRepository.batchDelCircle(request.getMallID(), request.getIds());
            if (count <= 0) {
                return new BizResult<>(0, "批量删除失败");
            }
            if (count < request.getIds().size()) {
                return new BizResult<>(0, "部分删除成功，请刷新查看");
            }
            asyncService.asyncDo(() -> {
                communityArticleRepository.batchDelArticleByCircleIds(request.getMallID(),request.getIds());
            });
        }
        return new BizResult();
    }

    /**
     * 更新是否视频上传权限
     *
     * @return
     */
    public BizResult updateHasUploadVideo(HasUploadVideoRequest request) {
        var circle = communityCircleRepository.getCircle(request.getMallID(), request.getId());
        if (circle == null) {
            return new BizResult<>(0, "塘不存在");
        }
        if (circle.getStatus() != 1) {
            return new BizResult<>(0, "该塘状态异常，不支持删除操作");
        }
        if (circle.getType() != 1) {
            return new BizResult<>(0, "该塘不是个人塘，不支持修改");
        }
        circle = communityCircleRepository.updateHasUploadVideo(request.getMallID(), request.getId(), request.isHasUploadVideo());
        if (circle == null) {
            return new BizResult(0, "操作异常");
        }
        return new BizResult();
    }

    /**
     * 变更塘商户
     * @param request
     * @return
     */
    public BizResult changeCircleShop(ChangeCircleShopRequest request) {
        var circle = communityCircleRepository.getCircle(request.getMallID(), request.getId());
        if (circle == null) {
            return new BizResult<>(0, "塘不存在");
        }
        if (circle.getType() == 1) {
            return new BizResult<>(0, "不支持此操作");
        }
        if (circle.getType() == 2 && request.getShopInfo() != null && request.getShopInfo().getId() > 0) {
            var isExists = communityCircleRepository.existsShop(request.getMallID(), request.getShopInfo().getId(), request.getId());
            if (isExists) {
                return new BizResult<>(0, "该店铺已被其他店铺塘绑定，请重新选择");
            }
        }
        circle = communityCircleRepository.updateShop(request, request.getShopInfo() == null||circle.getShopInfo().getId()==0);
        if (circle == null) {
            return new BizResult<>(0, "变更失败");
        }
        return new BizResult();
    }

    /**
     * 更新评论管理
     * @param request
     * @return
     */
    public BizResult updateManageComment(UpdateManageCommentRequest request){
        var circle = communityCircleRepository.getCircle(request.getMallID(), request.getId());
        if (circle == null) {
            return new BizResult<>(0, "塘不存在");
        }
        if (circle.getStatus() != 1) {
            return new BizResult<>(0, "该塘状态异常，不支持删除操作");
        }
        if (circle.getType() != 1) {
            return new BizResult<>(0, "该塘不是个人塘，不支持修改");
        }
        circle = communityCircleRepository.UpdateManageComment(request.getMallID(), request.getId(), request.isHasManageComment());
        if (circle == null) {
            return new BizResult(0, "操作异常");
        }
        return new BizResult();
    }

    /**
     * 获取塘的关系
     * @param request
     * @return
     */
    public BizResult<List<CircleRelationshipDto>> getCircleRelationship(IdRequest request){
        var relationship=communityCircleRelationshipRepository.getRelationship(request.getId());
        return new BizResult<>(ModelConverterUtil.toVos(relationship,CircleRelationshipDto.class));
    }
    //endregion

    //region 帖子
    @Autowired
    private CommunityArticleRepository communityArticleRepository;

    @Autowired
    private ClientTuan clientTuan;

    @Autowired
    private PromotionClient promotionClient;

    @Autowired
    private ShoppingClient shoppingClient;

    @Autowired
    private CommunityRecommendArticleRepository communityRecommendArticleRepository;

    /**
     * 分页获取帖子
     *
     * @param request
     * @return
     */
    public BizResult<Pager<CommunityArticleDto>> getArticlePage(ArticlePageRequest request) {
        var where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        if (!StringUtils.isEmpty(request.getArticleNo())) {
            Pattern pattern = Pattern.compile("^.*" + request.getArticleNo() + ".*$", Pattern.CASE_INSENSITIVE);
            try {

                where = where.orOperator(Criteria.where("Title").regex(pattern),Criteria.where("ArticleNo").is(request.getArticleNo())
                        ,Criteria.where(DBConsts.ID).is(Long.valueOf(request.getArticleNo())));
            }catch (Exception e){
                where = where.orOperator(Criteria.where("Title").regex(pattern),Criteria.where("ArticleNo").is(request.getArticleNo()));
            }
        }
        if (!StringUtils.isEmpty(request.getCircleName())) {
            Pattern pattern = Pattern.compile("^.*" + request.getCircleName() + ".*$", Pattern.CASE_INSENSITIVE);
            try {
                where = where.orOperator(Criteria.where("CircleInfo.Name")
                        .regex(pattern), Criteria.where("CircleInfo.CircleNo")
                        .is(request.getCircleName()),Criteria.where("CircleInfo.Id")
                        .is(Long.valueOf(request.getCircleName())));
            }catch (Exception e){
                where = where.orOperator(Criteria.where("CircleInfo.Name")
                        .regex(pattern), Criteria.where("CircleInfo.CircleNo")
                        .is(request.getCircleName()));
            }

        }
        if (request.getTagId() != null) {
            where = where.and("TagInfo.Id").is(request.getTagId());
        }
        if(!StringUtils.isEmpty(request.getTitle())){
            Pattern pattern = Pattern.compile("^.*" + request.getTitle() + ".*$", Pattern.CASE_INSENSITIVE);
            where = where.and("Title").regex(pattern);
        }
        List<Criteria> criteriaList=new ArrayList<>();
        Criteria createTimeCri = null;
        if (request.getCreateTimeStart() != null) {
            createTimeCri = Criteria.where(DBConsts.CREATE_TIME).gte(request.getCreateTimeStart());
        }
        if (request.getCreateTimeEnd() != null) {
            if (createTimeCri == null) {
                createTimeCri = Criteria.where(DBConsts.CREATE_TIME).lt(request.getCreateTimeEnd());
            } else {
                createTimeCri.lt(request.getCreateTimeEnd());
            }
        }
        if (createTimeCri != null) {
            criteriaList.add(createTimeCri);
        }
        Criteria updateTimeCri = null;
        if (request.getUpdateTimeStart() != null) {
            updateTimeCri = Criteria.where(DBConsts.UPDATE_TIME).gte(request.getUpdateTimeStart());
        }
        if (request.getUpdateTimeEnd() != null) {
            if (updateTimeCri == null) {
                updateTimeCri = Criteria.where(DBConsts.UPDATE_TIME).lt(request.getUpdateTimeEnd());
            } else {
                updateTimeCri.lt(request.getUpdateTimeEnd());
            }
        }
        if (updateTimeCri != null) {
            criteriaList.add(updateTimeCri);
        }
        Criteria updateArticleTimeCri = null;
        if (request.getUpdateArticleTimeStart() != null) {
            updateArticleTimeCri = Criteria.where("UpdateArticleTime")
                    .gte(request.getUpdateArticleTimeStart());
        }
        if (request.getUpdateArticleTimeEnd() != null) {
            if (updateArticleTimeCri == null) {
                updateArticleTimeCri = Criteria.where("UpdateArticleTime").lt(request.getUpdateArticleTimeEnd());
            } else {
                updateArticleTimeCri.lt(request.getUpdateArticleTimeEnd());
            }
        }
        if (updateArticleTimeCri != null) {

            criteriaList.add(updateArticleTimeCri);
        }
        if(!CollectionUtils.isEmpty(criteriaList)){
            where.andOperator(criteriaList);
        }
        if (request.getStatus() != null) {
            where = where.and("Status").is(request.getStatus());
        }else{
            where = where.and("Status").in(1,2,-1,-2);
        }
        if (request.getAutoReviewStatus() != null) {
            where = where.and("AutoReviewStatus").is(request.getAutoReviewStatus());
        }
        if (request.getManualReviewStatus() != null) {
            where = where.and("ManualReviewStatus").is(request.getManualReviewStatus());
        }
        var list = communityArticleRepository.getPage(request.getPageIndex(), request.getPageSize(), where, CommunityArticleDto.class, DBConsts.ID, null);
        return new BizResult<>(list);
    }

    /**
     * 获取帖子详情
     *
     * @return
     */
    public BizResult<CommunityArticleDto> getArticle(IdRequest request) {
        var article = communityArticleRepository.getArticle(request.getMallID(), request.getId());
        if (article == null) {
            return new BizResult<>(0, "帖子不存在");
        }
        var result = ModelConverterUtil.toVo(article, CommunityArticleDto.class);
        //region 获取用户会员信息
        var cardRes = clientUser.getMallCard(
                new GetMallCardRequest(request.getMallID(), result.getUserId(), "", ""));
        if (cardRes.getCode() == 1 && cardRes.getData() != null) {
            result.setCardNo(cardRes.getData().getCardNo());
            result.setCardTitle(cardRes.getData().getCardTitle());
            result.setCardId(cardRes.getData().getID());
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
                                    item.setTitle(link.getTitle());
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
                                        item.setTitle(tuan.Name);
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
                                    item.setTitle(promotion.Name);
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
                                    item.setTitle(shopping.Name);
                                }
                            }
                        });
                    }
                }
                //endregion
            } catch (Exception e) {
               throw new BizException(0,e.getMessage());
            }
        }
        //endregion
        //region 下一贴
        result.setNextId(communityArticleRepository.getNextId(request.getMallID(),article.getId(),false));
        //endregion
        return new BizResult<>(result);
    }

    /**
     * 删除帖子
     *
     * @param request
     * @return
     */
    public BizResult delArticle(UpdateStatusRequest request) {
        if (request.getId() > 0) {//单个删除
            var article = communityArticleRepository.getArticle(request.getMallID(), request.getId());
            if (article == null) {
                return new BizResult<>(0, "帖子不存在");
            }
            if (article.getStatus() ==- 2) {
                return new BizResult<>(0, "该帖子状态异常，不支持删除操作");
            }
            article = communityArticleRepository.delArticle(request.getMallID(), request.getId());
            if (article == null) {
                return new BizResult<>(0, "操作失败");
            }
        } else if (!CollectionUtils.isEmpty(request.getIds())) {
            var count = communityArticleRepository.batchDelArticle(request.getMallID(), request.getIds());
            if (count <= 0) {
                return new BizResult<>(0, "批量删除失败");
            }
            if (count < request.getIds().size()) {
                return new BizResult<>(0, "部分删除成功，请刷新查看");
            }
        }
        return new BizResult();
    }

    /**
     * 审核
     * @return
     */
    public BizResult<Long> auditArticle(AuditArticleRequest request) {
        if (request.getId() <= 0) {
            return new BizResult(0, "参数异常");
        }
        if (request.getStatus() != 2 && request.getStatus() != 3) {
            return new BizResult(0, "参数异常");
        }
        var article = communityArticleRepository.getArticle(request.getMallID(), request.getId());
        if (article == null) {
            return new BizResult<>(0, "帖子不存在");
        }
        if (article.getStatus() != 0 && article.getStatus() != 1) {
            return new BizResult<>(0, "该帖子状态异常，不支持审核操作");
        }
        article= communityArticleRepository.updateArticleStatus(request);
        if (article == null) {
            return new BizResult<>(0, "审核失败");
        }
        if(request.getType()!=null&&request.getType().equals(2)){
            return  new BizResult(communityArticleRepository.getNextId(article.getMallid(), article.getId(), true));
        }else{
            return new BizResult<>();
        }
    }

    /**
     * 分页获取帖子
     *
     * @param request
     * @return
     */
    public BizResult<Pager<RecommendArticleDto>> getRecommendArticlePage(RecommendArticlePageRequest request) {
        var where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        if (!StringUtils.isEmpty(request.getArticleTitle())) {
            Pattern pattern = Pattern.compile("^.*" + request.getArticleTitle() + ".*$", Pattern.CASE_INSENSITIVE);
            try {
                where = where.orOperator(Criteria.where("ArticleTitle")
                        .regex(pattern), Criteria.where("ArticleNo")
                        .is(request.getArticleTitle()),Criteria.where("ArticleId")
                        .is(Long.valueOf(request.getArticleTitle())));
            }catch (Exception e){
                where = where.orOperator(Criteria.where("ArticleTitle")
                        .regex(pattern), Criteria.where("ArticleNo")
                        .is(request.getArticleTitle()));
            }

        }
        if (request.getRecommendedType() != null) {
            where = where.and("RecommendedType").is(request.getRecommendedType());
        }
        if (request.getChannelId() != null) {
            where = where.and("ChannelId").is(request.getChannelId());
        }
        var list = communityRecommendArticleRepository.getPage(request.getPageIndex(), request.getPageSize(), where, RecommendArticleDto.class, DBConsts.ID, null);
        return new BizResult<>(list);
    }

    /**
     * 添加推荐帖子
     * @return
     */
    public BizResult  addRecommendArticle(AddRecommendArticleRequest request) {
        if (request.getArticleId() <= 0) {//
            return new BizResult(0, "参数异常：帖子id异常");
        }
        var article = communityArticleRepository.getArticle(request.getMallID(), request.getArticleId());
        if (article == null) {
            return new BizResult(0, "帖子不存在请重新选择");
        }
        var recommendArticle=communityRecommendArticleRepository.getRecommendArticleByArticleId(request.getMallID(),request.getArticleId());
        if(recommendArticle!=null)
        {
            return new BizResult(0, "贴【"+article.getTitle()+"】已被推荐，不能重复推荐");
        }
        CommunityRecommendArticle communityRecommendArticle = CommunityRecommendArticle.CreateEntity(CommunityRecommendArticle.class);
        communityRecommendArticle.setMallid(request.getMallID());
        communityRecommendArticle.setArticleId(article.getId());
        communityRecommendArticle.setArticleNo(article.getArticleNo());
        communityRecommendArticle.setArticleTitle(article.getTitle());
        communityRecommendArticle.setUserId(article.getUserId());
        communityRecommendArticle.setNickName(article.getNickName());
        communityRecommendArticle.setAvatar(article.getAvatar());
        communityRecommendArticle.setRecommendedType(request.getRecommendedType());
        communityRecommendArticle.setRank(request.getRank());
        if(communityRecommendArticle.getRecommendedType()==2){
            if(request.getChannelId()<=0){
                return new BizResult(0, "参数异常：频道id异常");
            }
            var channel=communityChannelRepository.getCommunityChannelById(request.getMallID(),request.getChannelId());
            if(channel==null){
                return new BizResult(0, "频道不存在请重新选择");
            }
            communityRecommendArticle.setChannelId(channel.getId());
            communityRecommendArticle.setChannelName(channel.getName());
        }
        if(communityRecommendArticleRepository.getRecommendCount(request.getMallID(),request.getRecommendedType(),request.getChannelId())>=6){
            return new BizResult(0, "各类目最多可配置6条推荐");
        }
        defaualVal(communityRecommendArticle);
        communityRecommendArticle=communityRecommendArticleRepository.saveEntity(communityRecommendArticle);
        if(communityRecommendArticle.getId()<=0){
            return new BizResult(0, "添加失败");
        }
        return new BizResult();
    }

    /**
     * 更新推荐帖子状态
     * 删除
     * @return
     */
    public  BizResult updateRecommendArticleStatus(UpdateStatusRequest request){
        if (request.getId() > 0) {//单个删除
            var recommendArticle = communityRecommendArticleRepository.getRecommendArticle(request.getMallID(), request.getId());
            if (recommendArticle == null) {
                return new BizResult<>(0, "推荐帖不存在");
            }
            recommendArticle = communityRecommendArticleRepository.delRecommendArticle(request.getMallID(), request.getId());
            if (recommendArticle == null) {
                return new BizResult<>(0, "操作失败");
            }
        } else if (!CollectionUtils.isEmpty(request.getIds())) {
            var count = communityRecommendArticleRepository.batchDelRecommendArticle(request.getMallID(), request.getIds());
            if (count <= 0) {
                return new BizResult<>(0, "批量删除失败");
            }
            if (count < request.getIds().size()) {
                return new BizResult<>(0, "部分删除成功，请刷新查看");
            }
        }
        return new BizResult();
    }
    /**
     * 更新权重
     * @param request
     * @return
     */
    public BizResult  updateRecommendArticleRank(UpdateRankRequest request){
        var recommendArticle=communityRecommendArticleRepository.getRecommendArticle(request.getMallID(), request.getId());
        if (recommendArticle == null) {
            return new BizResult(0, "推荐不存在");
        }
        recommendArticle=communityRecommendArticleRepository.updateRank(request.getId(), request.getRank());
        if(recommendArticle==null){
            return new BizResult(0,"操作失败");
        }
        return  new BizResult();
    }

    /**
     *
     * @param request
     * @return
     */
    public  BizResult updateArticleBaseLikeCount(UpdateArticleBaseLikeCountRequest request){
        var article = communityArticleRepository.getArticle(request.getMallID(), request.getId());
        if (article == null) {
            return new BizResult<>(0, "帖子不存在");
        }
        if (article.getStatus() ==- 2) {
            return new BizResult<>(0, "该帖子状态异常，不支持删除操作");
        }
        article = communityArticleRepository.updateArticleBaseLikeCount(request.getMallID(), request.getId(),request.getBaseLikeCount());
        if (article == null) {
            return new BizResult<>(0, "操作失败");
        }
        return new BizResult();
    }
    //endregion

    //region 评论
    @Autowired
    private CommunityCommentRepository communityCommentRepository;

    /**
     * 分页获取评论
     *
     * @param request
     * @return
     */
    public BizResult<Pager<CommunityCommentDto>> getCommentPage(CommentPageRequest request) {
        var where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        if (!StringUtils.isEmpty(request.getArticleNo())) {
            where = where.and("ArticleNo").is(request.getArticleNo());
        }
        if (request.getArticleId() != null) {
            where = where.and("ArticleId").is(request.getArticleId());
        }
        Criteria createTimeCri = null;
        if (request.getCreateTimeStart() != null) {
            createTimeCri = Criteria.where(DBConsts.CREATE_TIME).gte(request.getCreateTimeStart());
        }
        if (request.getCreateTimeEnd() != null) {
            if (createTimeCri == null) {
                createTimeCri = Criteria.where(DBConsts.CREATE_TIME).lt(request.getCreateTimeEnd());
            } else {
                createTimeCri.lt(request.getCreateTimeEnd());
            }
        }
        if (createTimeCri != null) {
            where.andOperator(createTimeCri);
        }
        if (request.getStatus() != null) {
            where = where.and("Status").is(request.getStatus());
        }
        var list = communityCommentRepository.getPage(request.getPageIndex(), request.getPageSize(), where, CommunityCommentDto.class, DBConsts.CREATE_TIME, null);
        return new BizResult<>(list);
    }


    /**
     * 删除评论
     *
     * @param request
     * @return
     */
    public BizResult delComment(UpdateStatusRequest request) {
        if (request.getId() > 0) {//单个删除
            var comment = communityCommentRepository.getComment(request.getMallID(), request.getId());
            if (comment == null) {
                return new BizResult<>(0, "评论不存在");
            }
            if (!comment.getStatus().equals(1) && !comment.getStatus().equals(2)) {
                return new BizResult<>(0, "该评论状态异常，不支持删除操作");
            }
            comment = communityCommentRepository.delComment(request.getMallID(), request.getId());
            if (comment == null) {
                return new BizResult<>(0, "操作失败");
            }
        } else if (!CollectionUtils.isEmpty(request.getIds())) {
            var count = communityCommentRepository.batchDelComment(request.getMallID(), request.getIds());
            if (count <= 0) {
                return new BizResult<>(0, "批量删除失败");
            }
            if (count < request.getIds().size()) {
                return new BizResult<>(0, "部分删除成功，请刷新查看");
            }
        }
        return new BizResult();
    }
    //endregion

    //region 研发配置
    @Autowired
    private CommunityExtendConfigRepository communityExtendConfigRepository;

    /**
     * 获取研发配置
     * @param request
     * @return
     */
    public BizResult<ExtendConfigDto> getExtendConfig(BaseMallIDRequest request){
        var config = communityExtendConfigRepository.getConfigByMallId(request.getMallID());
        if(config==null){
            config=new CommunityExtendConfig();
            config.setHasScanImage(false);
            config.setHasScanText(false);
        }
        return new BizResult<>(ModelConverterUtil.toVo(config, ExtendConfigDto.class));
    }

    /**
     * 更新研发配置
     * @param request
     * @return
     */
    public BizResult updateExtendConfig(UpdateExtendConfigRequest request){
        var config = communityExtendConfigRepository.getConfigByMallId(request.getMallID());
        if (config == null) {//新增
            config=CommunityExtendConfig.CreateEntity(CommunityExtendConfig.class);
            config.setMallid(request.getMallID());
            config.setHasScanImage(request.isHasScanImage());
            config.setHasScanText(request.isHasScanText());
            communityExtendConfigRepository.saveEntity(config);
        }else{
            config.setHasScanImage(request.isHasScanImage());
            config.setHasScanText(request.isHasScanText());
            config = communityExtendConfigRepository.updateConfig(config);
        }
        if (config == null) {
            return new BizResult(0, "操作失败");
        }
        return new BizResult();
    }
    //endregion

    //region 大标签，小标签
    @Autowired
    private CommunityLabelRepository communityLabelRepository;
    /**
     * 获取标签
     * @return
     */
    public BizResult<Pager<CommunityLabelDto>> getCommunityLabelList(CommunityLabelListRequest request){
        var where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        if (!StringUtils.isEmpty(request.getName())) {
            try {
                where = where.orOperator(Criteria.where("Name").is(request.getName()),Criteria.where(DBConsts.ID).is(Long.valueOf(request.getName())));
            }catch (Exception ex){
                where = where.and("Name").is(request.getName());
            }
        }
        if (request.getType()!=null) {
            where = where.and("Type").is(request.getType());
        }
        if(request.getStatus()!=null){
            where = where.and("Status").is(request.getStatus());
        }
        var pager = communityLabelRepository.getPage(
                request.getPageIndex(), request.getPageSize(), where, CommunityLabelDto.class,
                DBConsts.CREATE_TIME, null);
        return new BizResult<>(pager);
    }

    /**
     * 添加标签
     * @return
     */
    public BizResult addCommunityLabel(AddCommunityLabelRequest request){
        CommunityLabel Label = CommunityLabel.CreateEntity(CommunityLabel.class);
        Label=ModelConverterUtil.toVo(request,CommunityLabel.class);
        Label.setMallid(request.getMallID());
        Label.setStatus(1);
        defaualVal(Label);
        if(communityLabelRepository.existsLabelName(request.getMallID(),request.getName())){
            return new BizResult(0, "标签名已存在，请勿重复添加");
        }
        Label = communityLabelRepository.saveEntity(Label);
        if (Label.getId() <= 0) {
            return new BizResult(0, "添加标签失败");
        }
        return new BizResult();
    }

    /**
     * 获取选择标签
     * @return
     */
    public BizResult<List<SelectLabelDto>>  getSelectLabel(SelectLabelRequest request){
        var list=communityLabelRepository.getLabelsByMallId(request);
        return new BizResult<>(ModelConverterUtil.toVos(list,SelectLabelDto.class));
    }

    /**
     * 变更标签状态
     * @return
     */
    public BizResult  updateLabelStatus(UpdateStatusRequest request){
        if(request.getStatus()!=0&&request.getStatus()!=1){
            return new BizResult(0,"参数异常");
        }
        var label=communityLabelRepository.getLabelById(request.getId());
        if(label==null){
            return new BizResult(0,"标签不存在");
        }
        label=communityLabelRepository.updateStatus(request.getMallID(),request.getId(), request.getStatus());
        if(label==null){
            return new BizResult(0,"变更状态不存在");
        }
        return new BizResult();
    }
    //endregion

    //region  频道
    @Autowired
    private  CommunityChannelRepository communityChannelRepository;

    /**
     *获取
     * @return
     */
    public BizResult<Pager<CommunityChannelDto>>  getCommunityChannelList(CommunityChannelListRequest request){
        var where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        if (!StringUtils.isEmpty(request.getName())) {
            Pattern pattern = Pattern.compile("^.*" + request.getName() + ".*$", Pattern.CASE_INSENSITIVE);
            try {
                where = where.orOperator(Criteria.where("Name").regex(pattern)
                        ,Criteria.where(DBConsts.ID).is(Long.valueOf(request.getName())));
            }catch (Exception e){
                where = where.and("Name").regex(pattern);
            }
        }
        if (!StringUtils.isEmpty(request.getLabelName())) {
            Pattern pattern = Pattern.compile("^.*" + request.getLabelName() + ".*$", Pattern.CASE_INSENSITIVE);
            try {
                where = where.orOperator(Criteria.where("LabelName").regex(pattern)
                        ,Criteria.where("LabelId").is(Long.valueOf(request.getLabelName())));
            }catch (Exception e){
                where = where.and("LabelName").is(request.getLabelName());
            }
        }
        if(request.getStatus()!=null){
            where = where.and("Status").is(request.getStatus());
        }
        var pager = communityChannelRepository.getPage(
                request.getPageIndex(), request.getPageSize(), where, CommunityChannelDto.class,
                DBConsts.CREATE_TIME, null);
        return new BizResult<>(pager);
    }

    /**
     * 添加渠道
     * @return
     */
    public BizResult addCommunityChannel(AddCommunityChannelRequest request){
        CommunityChannel channel = CommunityChannel.CreateEntity(CommunityChannel.class);
        channel=ModelConverterUtil.toVo(request,CommunityChannel.class);
        channel.setMallid(request.getMallID());
        channel.setStatus(1);
        defaualVal(channel);
       var label=communityLabelRepository.getLabelById(request.getLabelId());
       if(label!=null){
           channel.setLabelName(label.getName());
       }
        channel = communityChannelRepository.saveEntity(channel);
        if (channel.getId() <= 0) {
            return new BizResult(0, "添加频道失败");
        }
        return new BizResult();
    }

    /***
     * 获取渠道
     * @param request
     * @return
     */
    public BizResult<CommunityChannelDto> getCommunityChannel(IdRequest request){
       var channel=communityChannelRepository.getCommunityChannelById(request.getMallID(), request.getId());
        if (channel == null) {
            return new BizResult(0, "频道不存在");
        }
        return new BizResult<>(ModelConverterUtil.toVo(channel,CommunityChannelDto.class));
    }

    /**
     * 更新权重
     * @param request
     * @return
     */
    public BizResult  updateChannelRank(AddCommunityChannelRequest request){
        var channel=communityChannelRepository.getCommunityChannelById(request.getMallID(), request.getId());
        if (channel == null) {
            return new BizResult(0, "频道不存在");
        }
        channel=communityChannelRepository.updateRank(request.getId(), request.getRank());
        if(channel==null){
            return new BizResult(0,"操作失败");
        }
        return  new BizResult();
    }

    /**
     * 编辑
     * @param request
     * @return
     */
    public BizResult updateCommunityChannel(AddCommunityChannelRequest request)
    {
        if(request.getId()==null||request.getId()==0){
            return new BizResult(0, "参数异常");
        }
        var channel=communityChannelRepository.getCommunityChannelById(request.getMallID(), request.getId());
        if (channel == null) {
            return new BizResult(0, "频道不存在");
        }
        channel=communityChannelRepository.updateChannel(request.getId(), request.getName(), request.getRank());
        if(channel==null){
            return new BizResult(0,"操作失败");
        }
        return  new BizResult();
    }

    /**
     * 变更渠道状态
     * @return
     */
    public BizResult updateChannelStatus(UpdateStatusRequest request){
        if(request.getStatus()!=0&&request.getStatus()!=1){
            return new BizResult(0, "参数异常");
        }
        var channel=communityChannelRepository.getCommunityChannelById(request.getMallID(), request.getId());
        if (channel == null) {
            return new BizResult(0, "频道不存在");
        }
        channel=communityChannelRepository.updateStatus(request.getMallID(), request.getId(), request.getStatus());
        if(channel==null){
            return new BizResult(0, "操作失败");
        }
        return new BizResult();
    }

    /**
     * 获取频道用于选择
     * @return
     */
    public BizResult<List<SelectChannelDto>>  getSelectChannel(BaseMallIDRequest request){
        var list=communityChannelRepository.getChannelsByMallId(request.getMallID());
        return new BizResult<>(ModelConverterUtil.toVos(list,SelectChannelDto.class));
    }
    //endregion

    //region 话题
    @Autowired
    private CommunityTopicRepository communityTopicRepository;
    /**
     * 获取话题
     * @return
     */
    public BizResult<Pager<CommunityTopicDto>> getTopicList(TopicListRequest request){
        var where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        if (!StringUtils.isEmpty(request.getName())) {
            Pattern pattern = Pattern.compile("^.*" + request.getName() + ".*$", Pattern.CASE_INSENSITIVE);
            try {
                where = where.orOperator(Criteria.where("Name").regex(pattern)
                        ,Criteria.where(DBConsts.ID).is(Long.valueOf(request.getName())));
            }catch (Exception e){
                where = where.and("Name").regex(request.getName());
            }
        }
        if (!StringUtils.isEmpty(request.getLabelName())) {
            Pattern pattern = Pattern.compile("^.*" + request.getLabelName() + ".*$", Pattern.CASE_INSENSITIVE);
            try {
                if(request.getRelationStatus()!=null){
                    if (request.getRelationStatus()==0){
                        where = where.orOperator(Criteria.where("LabelName").regex(pattern)
                                ,Criteria.where("LabelId").is(Long.valueOf(request.getLabelName())).is(0));
                    }else{
                        where = where.orOperator(Criteria.where("LabelName").regex(pattern)
                                ,Criteria.where("LabelId").is(Long.valueOf(request.getLabelName())).ne(0));
                    }
                }else{
                    where = where.orOperator(Criteria.where("LabelName").regex(pattern)
                            ,Criteria.where("LabelId").is(Long.valueOf(request.getLabelName())));
                }

            }catch (Exception e){
                if(request.getRelationStatus()!=null){
                    if (request.getRelationStatus()==0){
                        where =  where.and("LabelName").regex(pattern).and("LabelId").is(0);
                    }else{
                        where =  where.and("LabelName").regex(pattern).and("LabelId").ne(0);
                    }
                }else{
                    where = where.and("LabelName").regex(pattern);
                }
            }
        }else {
            if(request.getRelationStatus()!=null){
                if (request.getRelationStatus()==0){
                    where = where.and("LabelId").is(0);
                }else{
                    where = where.and("LabelId").ne(0);
                }
            }
        }
        if(request.getStatus()!=null){
            where = where.and("Status").is(request.getStatus());
        }

        var pager = communityTopicRepository.getPage(
                request.getPageIndex(), request.getPageSize(), where, CommunityTopicDto.class,
                DBConsts.CREATE_TIME, null);
        return new BizResult<>(pager);
    }

    /**
     * 新增话题
     * @return
     */
    public BizResult addTopic(AddTopicRequest request){
        CommunityTopic topic = CommunityTopic.CreateEntity(CommunityTopic.class);
        topic=ModelConverterUtil.toVo(request,CommunityTopic.class);
        topic.setMallid(request.getMallID());
        topic.setStatus(1);
        defaualVal(topic);
        var label=communityLabelRepository.getLabelById(request.getLabelId());
        if(label!=null){
            topic.setLabelName(label.getName());
        }
        topic = communityTopicRepository.saveEntity(topic);
        if (topic.getId() <= 0) {
            return new BizResult(0, "添加频道失败");
        }
        return new BizResult();
    }

    /**
     * 绑定小标签
     * @param request
     * @return
     */
    public BizResult bindLabel(BindLabelRequest request){
        var topic = communityTopicRepository.getTopicById(request.getId(), request.getMallID());
        if (topic == null) {
            return new BizResult(0, "话题不存在");
        }
        if(request.getLabelId()<=0){
            return new BizResult(0, "请选择小标签");
        }
        topic.setLabelId(request.getLabelId());
        var label=communityLabelRepository.getLabelById(request.getLabelId());
        if(label!=null){
            topic.setLabelName(label.getName());
        }
         topic=communityTopicRepository.bindLabel(topic);
        if(topic==null){
            return new BizResult(0, "管理话题失败");
        }
        return new BizResult<>();
    }
    /**
     * 获取话题详情
     * @param request
     * @return
     */
    public BizResult<CommunityTopicDto> getTopic(@RequestBody IdRequest request) {
        var topic = communityTopicRepository.getTopicById(request.getId(), request.getMallID());
        if (topic == null) {
            return new BizResult(0, "话题不存在");
        }
        return new BizResult<>(ModelConverterUtil.toVo(topic,CommunityTopicDto.class));
    }

    /**
     * 更新话题状态
     * @return
     */
    public BizResult updateTopicStatus(@RequestBody UpdateStatusRequest  request)
    {
        if(request.getStatus()!=0&&request.getStatus()!=2){
            return new BizResult(0, "参数异常");
        }
        var topic = communityTopicRepository.getTopicById(request.getId(), request.getMallID());
        if (topic == null) {
            return new BizResult(0, "话题不存在");
        }
        topic=communityTopicRepository.updateStatus(request.getMallID(), request.getId(), request.getStatus());
        if(topic==null){
            return new BizResult(0, "操作失败");
        }
        communityTopicRepository.batchCleanRecommend(request.getMallID(), request.getId());
        return new BizResult();
    }
    //endregion


}

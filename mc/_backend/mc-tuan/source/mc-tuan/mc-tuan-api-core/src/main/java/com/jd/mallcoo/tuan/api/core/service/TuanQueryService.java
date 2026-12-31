package com.jd.mallcoo.tuan.api.core.service;


import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.TypeReference;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.api.contract.dto.*;
import com.jd.mallcoo.tuan.api.contract.request.CheckActivityLimitRequest;
import com.jd.mallcoo.tuan.api.contract.request.CheckUserMemberRequest;
import com.jd.mallcoo.tuan.api.contract.request.TuanDetailSnapshotRequest;
import com.jd.mallcoo.tuan.api.contract.request.TuanListRequest;
import com.jd.mallcoo.tuan.api.contract.response.CheckActivityLimitModel;
import com.jd.mallcoo.tuan.api.contract.response.CheckUserMemberModel;
import com.jd.mallcoo.tuan.api.contract.response.TuanDetailSnapshotModel;
import com.jd.mallcoo.tuan.api.contract.response.TuanListModel;
import com.jd.mallcoo.tuan.api.core.client.MarketingApiClient;
import com.jd.mallcoo.tuan.api.core.client.request.ActivityGoodsCheckRequest;
import com.jd.mallcoo.tuan.api.core.client.request.GetGoodsActivityInfoListToCRequest;
import com.jd.mallcoo.tuan.api.core.client.request.MarketingCheckChanceRequest;
import com.jd.mallcoo.tuan.api.core.client.response.ActivityGoodsCheckResponse;
import com.jd.mallcoo.tuan.api.core.client.response.CVRByMallIDAndIDs;
import com.jd.mallcoo.tuan.api.core.client.response.GetGoodsActivityInfoListToCResponse;
import com.jd.mallcoo.tuan.api.core.client.response.MarketingCheckChanceResponse;
import com.jd.mallcoo.tuan.api.core.objmapping.RemarkMapping;
import com.jd.mallcoo.tuan.api.core.repository.mongo.*;
import com.jd.mallcoo.tuan.common.cache.CacheConst;
import com.jd.mallcoo.tuan.common.cache.RedisService;
import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.common.exception.BizException;
import com.jd.mallcoo.tuan.common.utils.ModelConverter;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.tuan.common.utils.TimeUtil;
import com.jd.mallcoo.tuan.pojo.mongo.*;
import com.jd.mallcoo.tuan.pojo.mongo.base.IncBaseEntity;
import com.jd.mallcoo.tuan.pojo.mongo.model.MallCardDiscountObj;
import com.jd.mallcoo.tuan.pojo.mongo.model.MallCardTypeObj;
import com.jd.mallcoo.tuan.pojo.mysql.entity.Order;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderItem;
import com.jd.mallcoo.tuan.pojo.mysql.entity.RefundOrder;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.util.Pair;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;
import java.util.Objects;
import java.util.concurrent.TimeUnit;
import java.util.stream.Collectors;

@Service
public class TuanQueryService {

    @Autowired
    private CategoryRepository categoryRepository;
    @Autowired
    private TradeCache tradeCache;
    @Autowired
    private GlobalConfigRepository globalConfigRepository;
    @Autowired
    private TuanRepository tuanRepository;
    @Autowired
    private MarketingService marketingService;
    @Autowired
    private GroupFoundRepository groupFoundRepository;
    @Autowired
    private MemberService memberService;
    @Autowired
    private ClientUserService clientUserService;
    @Autowired
    private TuanDetailRepository tuanDetailRepository;
    @Autowired
    private GoodsInfoRepository goodsInfoRepository;
    @Autowired
    private MarketingApiClient marketingApiClient;
    @Autowired
    private RedisService redisService;
    @Autowired
    private TuanOfferLogRepository tuanLogRepository;
    @Autowired
    private Coupon2Service coupon2Service;
    @Autowired
    private GroupItemRepository groupItemRepository;

    /**
     * 查询分类列表
     *
     * @param mallId 商场编号
     * @return 分类列表
     */
    public List<CategoryDto> categoryList(long mallId) {
        List<CategoryDto> categoryListDto = new ArrayList<>();
        String cacheKey = String.format(CacheConst.CategoriesCacheKey, mallId);
        List<Category> categoryList = tradeCache.getCache(cacheKey, () -> categoryRepository.getCategoryList(mallId), null, new TypeReference<List<Category>>() {}, 60, true);

        if (categoryList != null) {
            categoryList.forEach(x -> {
                CategoryDto cgDto = new CategoryDto();
                cgDto.setId(x.getId());
                cgDto.setName(x.getName());
                cgDto.setWeight(x.getWeight());
                categoryListDto.add(cgDto);
            });
        }
        return categoryListDto;
    }

    /**
     * 获取全局配置
     *
     * @param mallID 商场编号
     * @return 全局配置
     */
    public GlobalConfig getGlobalConfig(long mallID) {
        String globalCacheKey = String.format(CacheConst.GlobalConfigCacheKey, mallID);
        return tradeCache.getCache(globalCacheKey, () -> globalConfigRepository.getGlobalConfig(mallID), GlobalConfig.class, 60, true);
    }

    /**
     * 获取今天活动的团购列表
     *
     * @return 团购列表
     */
    public List<TuanOffer> getTodayTuanList() {
        return tuanRepository.getTodayTuanList();
    }

    /**
     * 获取团购详情
     */
    public TuanOffer getTuan(Long id, Boolean canUseCache) {
        String cacheKey = String.format(CacheConst.TuanOfferCacheKey, id);
        return tradeCache.getCache(cacheKey, () -> tuanRepository.get(id), TuanOffer.class, 10, canUseCache);
    }

    /**
     * 团购列表
     */
    public ResultVO<TuanListModel> getTuanList(TuanListRequest request) {
        long cid = request.getCategoryId() != null ? request.getCategoryId() : 0;

        List<CategoryDto> categoryListDto = new ArrayList<>();
        List<TuanDto> tuanListDto = new ArrayList<>();

        String cacheKey = String.format(CacheConst.CategoriesCacheKey, request.getMallId());
        List<Category> categoryList = tradeCache.getCache(cacheKey, () -> categoryRepository.getCategoryList(request.getMallId()), null, new TypeReference<List<Category>>() {}, 60, true);

        if (categoryList != null) {
            if (request.isQueryCategory()) {//是否查询业态分类
                categoryList.forEach(x -> {
                    CategoryDto cgDto = new CategoryDto();
                    cgDto.setId(x.getId());
                    cgDto.setName(x.getName());
                    cgDto.setWeight(x.getWeight());
                    categoryListDto.add(cgDto);
                });
            }
        }

        List<TuanOffer> tuanList = tuanRepository.getTuanByCategoryID(request.getMallId(), cid, request.getPageIndex(), request.getCount(), request.getTuanType(), request.getSortType());
        if (tuanList != null) {
            List<GroupFound> groupMasterList = new ArrayList<>();
            List<Long> tuanIdList = new ArrayList<>();
            //拼团
            tuanIdList = tuanList.stream().filter(o -> o.getType() == TuanType.Group.getCode()).map(TuanOffer::getId).collect(Collectors.toList());
            if (!tuanIdList.isEmpty()) {
                groupMasterList = groupFoundRepository.getGroupMasterInfos(request.getMallId(), tuanIdList);
            }

            //开始查询营销活动
            List<GoodsMarktingInfo> marketingInfoList = marketingService.getActivityRuleByTuanIds(request.getMallId(), tuanList.stream().map(TuanOffer::getId).collect(Collectors.toList()));

            List<GroupFound> finalGroupMasterList = groupMasterList;
            tuanList.forEach(x -> {
                TuanDto tDto = new TuanDto();
                tDto.setId(x.getId());
                tDto.setName(x.getName());
                tDto.setStock(x.getStock());
                tDto.setBeginTime(TimeUtil.convertDateTimeInt(x.getBeginTime()));
                tDto.setEndTime(TimeUtil.convertDateTimeInt(x.getEndTime()));
                tDto.setMarketPrice(x.getMarketPrice());
                tDto.setPrice(x.getPrice());
                tDto.setBigImage(x.getBigImage());
                tDto.setSmallImage(x.getSmallImage());
                tDto.setTotalSaled(x.getSaled());
                //这边做一套逻辑，如果团购生效了，就加上预设人数，如果没有生效就显示实际的购买数量
                if (LocalDateTime.now().isAfter(x.getBeginTime()) && LocalDateTime.now().isBefore(x.getEndTime())) {
                    tDto.setTotalSaled(x.getPreSaled() + x.getSaled());
                }

                tDto.setType(x.getType());
                tDto.setHidePresetBuy(x.getIsHidePresetBuy());
                tDto.setGroupPrice(x.getGroupPrice());
                tDto.setMaxDeductAmount(x.getMaxDeductAmount());
                tDto.setAllowScoreDeduct(x.getIsAllowScoreDeduct());
                tDto.setMaxDeductScore(x.getMaxDeductScore());
                tDto.setMinDeductAmount(BigDecimal.valueOf(x.getMinDeductAmount() * 0.01).setScale(2, BigDecimal.ROUND_HALF_UP));
                tDto.setMinDeductScore(x.getMinDeductScore());
                tDto.setExpireSeconds(x.getGroupExpire() * 60);
                tDto.setGroupPeopleNumber(x.getGroupPeopleNumber());
                tDto.setBuyLimit(x.getBuyLimit());
                tDto.setGroupPayAmount(x.getGroupPayAmount());
                tDto.setGroupPayScore(x.getGroupPayScore());
                tDto.setTuanPayAmount(x.getTuanPayAmount());
                tDto.setTuanPayScore(x.getTuanPayScore());
                tDto.setAllowDynamicDeduct(!x.getIsAllowScoreDeduct() && x.getType() != TuanType.Group.getCode() || x.getIsAllowDynamicDeduct());
                tDto.setCompatFullScore(x.getIsAllowDynamicDeduct() != null);

                //营销活动标签
                GoodsMarktingInfo goodsMarktingInfo = marketingInfoList.stream().filter(l -> l.getTuanId() == x.getId()).findFirst().orElse(null);
                if (goodsMarktingInfo != null) {
                    tDto = applyMarktingData(tDto, goodsMarktingInfo);
                }

                //特殊状态
                List<Remark> remarks = RemarkMapping.INSTANCE.toDto(x.getRemarks());
                tDto.setRemarks(remarks.stream().sorted(Comparator.comparing(Remark::getOrder).reversed()).collect(Collectors.toList()));
                tDto.setGroupMasterInfos(new ArrayList<>());
                //拼团
                if (!finalGroupMasterList.isEmpty() && x.getType() == TuanType.Group.getCode()) {
                    List<GroupFound> masterInfos = finalGroupMasterList.stream().filter(p -> p.getTuanId() == x.getId()).sorted(Comparator.comparing(GroupFound::getOpenGroupTime).reversed()).limit(2).toList();
                    tDto.setGroupMasterInfos(!masterInfos.isEmpty() ? masterInfos.stream().map(GroupFound::getAvatar).collect(Collectors.toList()) : new ArrayList<>());
                }

                tDto.setMemberCardDiscountParams(new MemberCardDiscountEntity());
                tDto.getMemberCardDiscountParams().setOpenMemberLevelDiscount(false);
                tDto.getMemberCardDiscountParams().setPaidMemberCardDiscount(new ArrayList<>());
                tDto.getMemberCardDiscountParams().setMallCardDiscount(new ArrayList<>());

                //开启会员优惠
                if (x.getIsOpenMemberLevelDiscount()) {
                    tDto.getMemberCardDiscountParams().setOpenMemberLevelDiscount(true);

                    if (x.getPaidMemberCardDiscount() != null && !x.getPaidMemberCardDiscount().isEmpty()) {
                        for (MallCardDiscountObj item : x.getPaidMemberCardDiscount()) {
                            tDto.getMemberCardDiscountParams().getPaidMemberCardDiscount().add(new MallCardDiscountEntity());
                            tDto.getMemberCardDiscountParams().getPaidMemberCardDiscount().get(tDto.getMemberCardDiscountParams().getPaidMemberCardDiscount().size() - 1).setId(item.getId());
                            tDto.getMemberCardDiscountParams().getPaidMemberCardDiscount().get(tDto.getMemberCardDiscountParams().getPaidMemberCardDiscount().size() - 1).setPrice(item.getPrice());
                            tDto.getMemberCardDiscountParams().getPaidMemberCardDiscount().get(tDto.getMemberCardDiscountParams().getPaidMemberCardDiscount().size() - 1).setPayScore(item.getPayScore());
                            tDto.getMemberCardDiscountParams().getPaidMemberCardDiscount().get(tDto.getMemberCardDiscountParams().getPaidMemberCardDiscount().size() - 1).setPayAmount(item.getPayAmount());
                        }
                    }

                    if (x.getMallCardDiscount() != null && !x.getMallCardDiscount().isEmpty()) {
                        for (MallCardDiscountObj item : x.getMallCardDiscount()) {
                            tDto.getMemberCardDiscountParams().getMallCardDiscount().add(new MallCardDiscountEntity());
                            tDto.getMemberCardDiscountParams().getMallCardDiscount().get(tDto.getMemberCardDiscountParams().getMallCardDiscount().size() - 1).setId(item.getId());
                            tDto.getMemberCardDiscountParams().getMallCardDiscount().get(tDto.getMemberCardDiscountParams().getMallCardDiscount().size() - 1).setPrice(item.getPrice());
                            tDto.getMemberCardDiscountParams().getMallCardDiscount().get(tDto.getMemberCardDiscountParams().getMallCardDiscount().size() - 1).setPayScore(item.getPayScore());
                            tDto.getMemberCardDiscountParams().getMallCardDiscount().get(tDto.getMemberCardDiscountParams().getMallCardDiscount().size() - 1).setPayAmount(item.getPayAmount());
                        }
                    }
                }
                tuanListDto.add(tDto);
            });
        }

        TuanListModel model = new TuanListModel();
        model.setCategories(categoryListDto);
        model.setTuans(tuanListDto);

        return ResultVOUtil.success(model);
    }

    /**
     * 获取营销活动详情
     */
    public TuanDetailDto getActivityDetail(TuanDetailDto tuanDetailDto, long mallId) {
        var goodsMarktingInfo = marketingService.getActivityRuleByTuanId(mallId, tuanDetailDto.getId());
        return (TuanDetailDto) applyMarktingData(tuanDetailDto, goodsMarktingInfo);
    }

    public ResultVO<CheckUserMemberModel> checkUserMember(CheckUserMemberRequest request) {
        if (request.getTuanId() <= 0) {
            return ResultVOUtil.fail(CodeEnum.TuanIdEmpty);
        }
        if (request.getMallId() <= 0) {
            return ResultVOUtil.fail(CodeEnum.MallIdEmpty);
        }
        if (request.getUserId() <= 0) {
            return ResultVOUtil.fail(CodeEnum.UserIdEmpty);
        }

        String tuanOfferCacheKey = String.format(CacheConst.TuanOfferCacheKey, request.getTuanId());
        TuanOffer tuan = tradeCache.getCache(tuanOfferCacheKey, () -> tuanRepository.get(request.getTuanId()), TuanOffer.class, 5, true);
        if (tuan == null) {
            return ResultVOUtil.fail(CodeEnum.TuanNotFound);
        }

        //判断是否付费会员
        boolean isPaidMembersOnly = false;
        String paidMembersName = "";
        if (tuan.getPaidMembersOnly()) {
            if (tuan.getPaidMemberCardLevels() != null && !tuan.getPaidMemberCardLevels().isEmpty()) {
                isPaidMembersOnly = memberService.checkFitPaidMembersOnlyByUID(request.getMallId(), request.getUserId(), tuan.getPaidMemberCardLevels().stream().map(MallCardTypeObj::getId).collect(Collectors.toList()));
            } else {
                isPaidMembersOnly = memberService.getPaidMembersOnlyByUID(request.getMallId(), request.getUserId());
            }
            paidMembersName = memberService.getPaidMembersNameByUID(request.getMallId());
        }

        CheckUserMemberModel checkUserMember = new CheckUserMemberModel();
        checkUserMember.setPaidMembersName(paidMembersName);
        checkUserMember.setPaidMembersOnly(isPaidMembersOnly);


        if (tuan.getNeedMallCard()) {
            if ((tuan.getMallCardTypes() == null || tuan.getMallCardTypes().isEmpty()) && (!tuan.getPaidMembersOnly() && (tuan.getPaidMemberCardLevels() == null || tuan.getPaidMemberCardLevels().isEmpty()))) {
                checkUserMember.setMatchMallCard(true);
                checkUserMember.setMember(true);
            } else {
                boolean isMatcheMallCard = false;
                if (tuan.getMallCardTypes() != null && !tuan.getMallCardTypes().isEmpty()) {

                    var mallCardResponse = clientUserService.getMallCard(request.getMallId(), request.getUserId(), false);
                    if (mallCardResponse.getCode() != 1 && mallCardResponse.getCode() != 403) {
                        return ResultVOUtil.fail(CodeEnum.FAIL);
                    }
                    if (mallCardResponse.getData() != null) {
                        //403未开卡
                        checkUserMember.setMember(mallCardResponse.getCode() == 1);
                        var card = mallCardResponse.getData();
                        if (card.getCardTypeId() != null && tuan.getMallCardTypes().stream().anyMatch(t -> t != null && t.getId() == card.getCardTypeId())) {
                            isMatcheMallCard = true;
                        }
                    }
                } else {
                    checkUserMember.setMember(true);
                }
                //验证付费会员等级
                if (!tuan.getPaidMembersOnly() && !isMatcheMallCard && tuan.getPaidMemberCardLevels() != null && !tuan.getPaidMemberCardLevels().isEmpty()) {
                    isMatcheMallCard = memberService.checkFitPaidMembersOnlyByUID(request.getMallId(), request.getUserId(), tuan.getPaidMemberCardLevels().stream().map(p -> p.getId()).collect(Collectors.toList()));
                }
                checkUserMember.setMatchMallCard(isMatcheMallCard);
            }
        } else {
            checkUserMember.setMatchMallCard(true);
            checkUserMember.setMember(true);
        }
        return ResultVOUtil.success(checkUserMember);
    }

    /**
     * 查询团购的详情
     */
    public ResultVO<Pair<TuanDetailDto, List<TuanGoodsDto>>> getTuanDetail(long mallID, long id, boolean useCache) {
        String tuanOfferCacheKey = String.format(CacheConst.TuanOfferCacheKey, id);
        TuanOffer tuan = tradeCache.getCache(tuanOfferCacheKey, () -> tuanRepository.get(id), TuanOffer.class, 5, useCache);
        if (tuan == null || tuan.getStatus() == BizStatusEnum.DELETED.getCode()) {
            return ResultVOUtil.fail(CodeEnum.TuanNotFound);
        }

        if (tuan.getShelfStatus() == ShelfStatusType.ShelfOff.getCode()) {
            return ResultVOUtil.fail(CodeEnum.TuanShelfOff);
        }
        if (tuan.getStatus() == BizStatusEnum.FROZEN.getCode()) {
            return ResultVOUtil.fail(CodeEnum.TuanFrozen);
        }
        if (tuan.getMallId() != mallID) {
            return ResultVOUtil.fail(CodeEnum.MallIdEmpty);
        }
        String tuanDetailCacheKey = String.format(CacheConst.TuanDetailCacheKey, id);
        TuanDetail tuanDetail = tradeCache.getCache(tuanDetailCacheKey, () -> tuanDetailRepository.get(id), TuanDetail.class, 5, true);
        if (tuanDetail == null) {
            return ResultVOUtil.fail(CodeEnum.TuanNotFound);
        }
        List<GoodsInfo> goods = getGoodInfoList(mallID, id);
        if (goods == null || goods.isEmpty()) {
            return ResultVOUtil.fail(CodeEnum.TuanCouponNotFound);
        }
        TuanDetailDto tDto = convertDto(tuan);
        tDto.setDetail(tuanDetail.getDetail());
        tDto.setReadme(tuanDetail.getReadme());

        String paidMembersName = "";
        if (tuan.getPaidMembersOnly()) {
            //商场配置的付费专享会员名称
            paidMembersName = memberService.getPaidMembersNameByUID(mallID);
        }
        tDto.setPaidMembersName(paidMembersName);
        List<Remark> remarks = RemarkMapping.INSTANCE.toDto(tuan.getRemarks());
        tDto.setRemarks(remarks.stream().sorted(Comparator.comparing(Remark::getOrder).reversed()).collect(Collectors.toList()));
        List<TuanGoodsDto> clDto = new ArrayList<>();
        for (GoodsInfo gi : goods) {
            try {
                TuanGoodsDto tgDto = new TuanGoodsDto();
                tgDto.setId(gi.getCvrId());
                tgDto.setName(gi.getName());
                tgDto.setCouponPutId(gi.getCouponPutId());
                clDto.add(tgDto);
            } catch (Exception ignored) {
            }
        }

        //开启会员优惠
        if (tDto.getMemberCardDiscountParams().isOpenMemberLevelDiscount()) {

            if (tuan.getMallCardDiscount() != null && !tuan.getMallCardDiscount().isEmpty()) {
                tDto.getMemberCardDiscountParams().setMallCardDiscount(new ArrayList<>());
                //获取会员卡列表
                var memberCardList = getMemberCardListByMallId(mallID);

                if (memberCardList != null && !memberCardList.isEmpty()) {
                    for (var item : tuan.getMallCardDiscount()) {
                        var memberCardInfo = memberCardList.stream().filter(p -> p.getId() == item.getId()).findFirst().orElse(null);
                        if (memberCardInfo != null && memberCardInfo.getId() > 0) {
                            MallCardDiscountEntity entity = new MallCardDiscountEntity();
                            entity.setId(item.getId());
                            entity.setPayAmount(item.getPayAmount());
                            entity.setPayScore(item.getPayScore());
                            entity.setPrice(item.getPrice());
                            entity.setName(memberCardInfo.getName());
                            tDto.getMemberCardDiscountParams().getMallCardDiscount().add(entity);
                        }
                    }
                }
            }
            if (tuan.getPaidMemberCardDiscount() != null && !tuan.getPaidMemberCardDiscount().isEmpty()) {
                tDto.getMemberCardDiscountParams().setPaidMemberCardDiscount(new ArrayList<>());
                List<MallCardTypeEntity> paidMembersCardLevelList = getPaidMembersCardLevelListByMallId(mallID);
                if (paidMembersCardLevelList != null && !paidMembersCardLevelList.isEmpty()) {
                    for (var item : tuan.getPaidMemberCardDiscount()) {
                        var paidMembersCardLevelInfo = paidMembersCardLevelList.stream().filter(p -> p.getId() == item.getId()).findFirst().orElse(null);
                        if (paidMembersCardLevelInfo != null && paidMembersCardLevelInfo.getId() > 0) {
                            MallCardDiscountEntity entity = new MallCardDiscountEntity();
                            entity.setId(item.getId());
                            entity.setPayAmount(item.getPayAmount());
                            entity.setPayScore(item.getPayScore());
                            entity.setPrice(item.getPrice());
                            entity.setName(paidMembersCardLevelInfo.getName());
                            tDto.getMemberCardDiscountParams().getPaidMemberCardDiscount().add(entity);
                        }
                    }
                }
            }
        }
        return ResultVOUtil.success(Pair.of(tDto, clDto));
    }

    /**
     * 查询团购快照
     */
    public ResultVO<TuanDetailSnapshotModel> getTuanDetailSnapshot(TuanDetailSnapshotRequest request) {
        if (request == null || request.getMallId() <= 0) {
            return ResultVOUtil.fail(CodeEnum.MallIdEmpty);
        }
        if (request.getTuanId() <= 0) {
            return ResultVOUtil.fail(CodeEnum.TuanIdEmpty);
        }
        if (request.getVersion() < 0) {
            return ResultVOUtil.fail(CodeEnum.TuanVersionError);
        }

        String bizId = String.format("tuansnapshot_%s_%s_%s", request.getMallId(), request.getTuanId(), request.getVersion());
        //var oldResult = await _idempotentChecker.CheckAsync(bizId);
        //if (oldResult.Item1 && oldResult.Item2 != null && oldResult.Item2.Length > 0)
        //{
        //    try
        //    {
        //        return Newtonsoft.Json.JsonConvert.DeserializeObject<TuanDetailSnapshotResponse>(Encoding.UTF8.GetString(oldResult.Item2));
        //    }
        //    catch { }
        //}
        //TODO变更缓存方式
        ResultVO result = redisService.getCacheObject(bizId, ResultVO.class);

        if (result != null) {
            return result;
        }

        TuanOffer tuan = tuanRepository.get(request.getTuanId());
        if (tuan == null) {
            return ResultVOUtil.fail(CodeEnum.TuanNotFound);
        }
        TuanDetail tuanDetail = tuanDetailRepository.get(request.getTuanId());
        if (tuanDetail == null) {
            return ResultVOUtil.fail(CodeEnum.TuanNotFound);
        }
        List<TuanOfferLog> tuanLogs = tuanLogRepository.getByIdAndVersion(request.getTuanId(), request.getVersion());
        List<GoodsInfo> goods = getGoodInfoList(request.getMallId(), request.getTuanId());
        if (goods == null || goods.isEmpty()) {
            return ResultVOUtil.fail(CodeEnum.TuanCouponNotFound);
        }

        TuanDetailDto tDto = convertDto(tuan);
        tDto.setDetail(tuanDetail.getDetail());
        tDto.setReadme(tuanDetail.getReadme());
        List<Remark> remarks = RemarkMapping.INSTANCE.toDto(tuan.getRemarks());
        tDto.setRemarks(remarks.stream().sorted(Comparator.comparing(Remark::getOrder).reversed()).collect(Collectors.toList()));

        tDto = getActivityDetail(tDto, request.getMallId());

        boolean isFinalResult = false;
        if (tuanLogs != null && !tuanLogs.isEmpty()) {
            List<Remark> updateRemarks = null;
            for (TuanOfferLog tuanLog : tuanLogs) {
                isFinalResult |= tuanLog.getVersion() == request.getVersion();
                if (!StringUtils.isEmpty(tuanLog.getCurrentBigImage())) {
                    tDto.setBigImage(tuanLog.getCurrentBigImage());
                }
                if (!StringUtils.isEmpty(tuanLog.getCurrentSmallImage())) {
                    tDto.setSmallImage(tuanLog.getCurrentSmallImage());
                }
                if (tuanLog.getCurrentRemarks() != null && !tuanLog.getCurrentRemarks().isEmpty()) {
                    updateRemarks = RemarkMapping.INSTANCE.toDto(tuanLog.getCurrentRemarks());
                }
                if (!StringUtils.isEmpty(tuanLog.getCurrentReadme())) {
                    tDto.setReadme(tuanLog.getCurrentReadme());
                }
                if (!StringUtils.isEmpty(tuanLog.getCurrentDetail())) {
                    tDto.setDetail(tuanLog.getCurrentDetail());
                }
                if (tuanLog.getCurrentMarketPrice().compareTo(BigDecimal.ZERO) > 0) {
                    tDto.setMarketPrice(tuanLog.getCurrentMarketPrice());
                }
                if (!StringUtils.isEmpty(tuanLog.getCurrentName())) {
                    tDto.setName(tuanLog.getCurrentName());
                }
            }
            if (updateRemarks != null) {
                tDto.setRemarks(RemarkMapping.INSTANCE.toDto(tuan.getRemarks())
                        .stream().sorted(Comparator.comparing(Remark::getOrder).reversed()).collect(Collectors.toList()));
            }
        }
        List<TuanGoodsDto> clDto = new ArrayList<>();

        List<CVRByMallIDAndIDs> cvrs = coupon2Service.getBatchCVRByMallIDAndID(request.getMallId(), goods.stream().map(GoodsInfo::getCvrId).collect(Collectors.toList()));
        for (CVRByMallIDAndIDs cvr : cvrs) {
            TuanGoodsDto tgDto = new TuanGoodsDto();
            tgDto.setId(cvr.getCVRID());
            tgDto.setName(cvr.getName());
            tgDto.setExpDate(cvr.getExpDate());
            tgDto.setType(cvr.getType());
            clDto.add(tgDto);
        }
        TuanDetailSnapshotModel model = new TuanDetailSnapshotModel();
        model.setTuan(tDto);
        model.setTuanGoods(clDto);
        try {
            if (isFinalResult) {
                redisService.setCacheObject(bizId, JSON.toJSONString(ResultVOUtil.success(model)), 30L, TimeUnit.DAYS);
            }
        } catch (Exception e) {
            // ignore
        }
        return ResultVOUtil.success(model);
    }

    public ResultVO<TuanDetailDto> getTuanShare(long mallID, long id) {
        //团购分享详情增加缓存一分钟
        String tuanDetailCacheKey = String.format(CacheConst.TuanDetailCacheKey, id);
        TuanDetail tuanDetail = tradeCache.getCache(tuanDetailCacheKey, () -> tuanDetailRepository.get(id), TuanDetail.class, 60, true);

        if (tuanDetail == null) {
            return ResultVOUtil.fail(CodeEnum.TuanNotFound);
        }

        TuanDetailDto tDto = new TuanDetailDto();
        tDto.setId(tuanDetail.getId());
        tDto.setSharePicture(tuanDetail.getSharePicture());
        tDto.setShareTitle(tuanDetail.getShareTitle());
        tDto.setShareContent(tuanDetail.getShareContent());
        tDto.setHShareContent(tuanDetail.getHShareContent());
        tDto.setHSharePicture(tuanDetail.getHSharePicture());
        tDto.setHShareTitle(tuanDetail.getHShareTitle());

        return ResultVOUtil.success(tDto);
    }

    public ResultVO<TuanGoodDetailDto> getCouponDetail(long mallID, long crvID) {
        CVRByMallIDAndIDs coupon = coupon2Service.getCVRByMallIDAndID(mallID, crvID);
        if (coupon == null) {
            return ResultVOUtil.fail(CodeEnum.TuanCouponNotFound);
        }
        TuanGoodDetailDto tgDto = ModelConverter.toVo(coupon, TuanGoodDetailDto.class);
        tgDto.setExpDate(coupon.getExpDate());
        return ResultVOUtil.success(tgDto);
    }

    /**
     * 获取拼团正在拼单列表
     * @param mallId 商场ID
     * @param tuanId 团购ID
     * @param userId 用户ID
     * @param count 数量
     * @return 拼团列表结果
     */
    public ResultVO<List<GroupFoundDto>> getGroupOrderList(Long mallId, Long tuanId, Long userId, Integer count) {
        List<GroupFoundDto> groupListDto = new ArrayList<>();
        //需要展示的拼单用户个数
        int showMemberNum = 4;
        List<GroupFound> groupFoundList = new ArrayList<>();
        List<GroupFound> offeredGroupList = new ArrayList<>();
        List<Long> offeredGroupIdList = new ArrayList<>();
        List<GroupItem> joinGroupItemList = new ArrayList<>();
        //获取团购信息
        TuanOffer tuan = tuanRepository.get(tuanId);
        if (tuan == null) {
            return ResultVOUtil.success(groupListDto);
        }
        //已经参与的正在拼单信息
        if (userId > 0) {
            //获取用户已参团的拼单记录(参团中和参团成功)
            joinGroupItemList = groupItemRepository.getGroupItemList(mallId, tuanId, userId);
            if (!joinGroupItemList.isEmpty()) {
                //已经参与的拼单Id列表
                offeredGroupIdList = joinGroupItemList.stream().map(GroupItem::getGroupId).distinct().collect(Collectors.toList());
                //获取正在拼单列表(拼单中, 拼团人数未满)
                offeredGroupList = groupFoundRepository.getOfferedGroupList(mallId, tuanId, offeredGroupIdList, count, tuan.getGroupPeopleNumber());
                //按照已拼单人数倒序排列，拼团截止时间正序排列
                groupFoundList = offeredGroupList.stream().sorted(Comparator.comparing(GroupFound::getOfferedNumber).reversed().thenComparing(GroupFound::getExpireTime)).collect(Collectors.toList());
            }
        }
        //还需要展示多少条拼单信息
        var stillNeedCount = 10 - groupFoundList.size();
        if (stillNeedCount > 0) {
            var selectGroupList = groupFoundRepository.getGroupList(mallId, tuanId, stillNeedCount, offeredGroupIdList, tuan.getGroupPeopleNumber());
            //按照已拼单人数倒序排列，拼团截止时间正序排列
            selectGroupList = selectGroupList.stream().sorted(Comparator.comparing(GroupFound::getOfferedNumber).reversed().thenComparing(GroupFound::getExpireTime)).collect(Collectors.toList());
            groupFoundList.addAll(selectGroupList);
        }
        //获取全部的GroupId,查询拼单记录
        List<Long> allGroupIdList = new ArrayList<>();
        List<GroupItem> allGroupItemList = new ArrayList<>();
        allGroupIdList = groupFoundList.stream().map(IncBaseEntity::getId).collect(Collectors.toList());
        //查询全部拼单的拼团记录信息
        if (!allGroupIdList.isEmpty()) {
            allGroupItemList = groupItemRepository.getItemListByGroupIds(mallId, tuanId, allGroupIdList);
        }
        for (var item : groupFoundList) {
            GroupFoundDto gDto = new GroupFoundDto();
            gDto.setId(item.getId());
            gDto.setLeaderAvatar(item.getAvatar());
            gDto.setLeaderNickName(item.getNickName());
            gDto.setGroupPeopleNumber(item.getGroupPeopleNumber());
            gDto.setOfferedNumber(item.getOfferedNumber());
            gDto.setExpireTime(TimeUtil.convertDateTimeInt(item.getExpireTime()));
            gDto.setMallId(item.getMallId());
            gDto.setTuanId(item.getTuanId());
            gDto.setTuanName(item.getTuanName());
            gDto.setIsOffered(offeredGroupIdList.contains(item.getId()));
            gDto.setIsMaster(userId > 0 && item.getUserId() == userId);
            //获取拼单的拼团记录信息
            var groupItems = allGroupItemList.stream().filter(p -> p.getGroupId() == item.getId()).sorted(Comparator.comparing(GroupItem::getOffertdSuccessTime).reversed()).limit(showMemberNum).collect(Collectors.toList());
            var memberInfos = ModelConverter.toVos(groupItems, GroupMemberInfo.class);
            gDto.setGroupMemberInfos(memberInfos);
            groupListDto.add(gDto);
        }
        return ResultVOUtil.success(groupListDto);
    }

    /**
     * 获取正在拼单人数
     * @param mallId 商场ID
     * @param tuanId 团购ID
     * @return 拼单人数
     */
    public Integer getSpellingPerpleNumber(Long mallId, Long tuanId) {
        int totalNumber = 0;
        List<GroupFound> spellingOrderList = groupFoundRepository.getSpellingOrderList(mallId, tuanId);
        if (!spellingOrderList.isEmpty()) {
            totalNumber = spellingOrderList.stream().mapToInt(GroupFound::getOfferedNumber).sum();
        }
        return totalNumber;
    }

    /**
     * 获取拼团详情
     * @param mallId 商场ID
     * @param tuanId 团购ID
     * @param groupId 拼团ID
     * @param userId 用户ID
     * @return 拼团详情结果
     */
    public ResultVO<GroupFoundDto> getGroupOrderDetail(Long mallId, Long tuanId, Long groupId, Long userId) {
        GroupFoundDto gDto = new GroupFoundDto();
        //需要展示的拼单用户个数
        int showMemberNum = 4;
        GroupFound groupInfo = groupFoundRepository.getGroupDetail(mallId, tuanId, groupId);
        if (groupInfo != null) {
            gDto.setId(groupInfo.getId());
            gDto.setLeaderAvatar(groupInfo.getAvatar());
            gDto.setLeaderNickName(groupInfo.getNickName());
            gDto.setGroupPeopleNumber(groupInfo.getGroupPeopleNumber());
            gDto.setOfferedNumber(groupInfo.getOfferedNumber());
            gDto.setExpireTime(TimeUtil.convertDateTimeInt(groupInfo.getExpireTime()));
            gDto.setMallId(groupInfo.getMallId());
            gDto.setTuanId(groupInfo.getTuanId());
            gDto.setTuanName(groupInfo.getTuanName());
            gDto.setGroupMemberInfos(new ArrayList<>());
            gDto.setFormSuccessTime(groupInfo.getGroupStatus() == GroupStatus.SpellSuccess.getCode() ? TimeUtil.convertDateTimeInt(groupInfo.getFormSuccessTime()) : 0L);
            gDto.setGroupStatus(groupInfo.getGroupStatus());
            //获取拼单的拼团记录详情
            List<GroupItem> groupItemList = groupItemRepository.getItemListByGroupId(mallId, tuanId, groupId);
            if (userId > 0) {
                gDto.setIsMaster(userId == groupInfo.getUserId());
                GroupItem offeredItem = groupItemList.stream().filter(it -> Objects.equals(it.getUserId(), userId)).findFirst().orElse(null);
                if (offeredItem != null) {
                    gDto.setIsOffered(true);
                    gDto.setOfferedOrderId(offeredItem.getOrderId());
                }
            }
            List<GroupItem> offeredSuccessItemList = groupItemList.stream()
                    .filter(x -> x.getIdentityType() == GroupIdentityType.Member.getCode() && x.getOfferedStatus() == OfferedGroupStatus.OfferedSuccess.getCode())
                    .sorted(Comparator.comparing(GroupItem::getOffertdSuccessTime).reversed())
                    .toList();
            List<GroupItem> selectedItemList = offeredSuccessItemList.stream().limit(showMemberNum).collect(Collectors.toList());
            if (!selectedItemList.isEmpty()) {
                List<GroupMemberInfo> memberInfos = ModelConverter.toVos(selectedItemList, GroupMemberInfo.class);
                gDto.setGroupMemberInfos(memberInfos);
            }
        }
        return ResultVOUtil.success(gDto);
    }

    /**
     * 验证营销活动限制
     * @param request 请求参数
     * @return 验证结果
     */
    public ResultVO<CheckActivityLimitModel> checkMarketActivityLimit(CheckActivityLimitRequest request) {
        //检查当前团购是否在营销活动中,这个接口记得有重复逻辑，需要重新规划 TODO:///
        String cacheKey = "Marketing_" + request.getMallId() + "_" + request.getTuanId();
        ResultVO<ActivityGoodsCheckResponse> activityResponse = tradeCache.getCache(cacheKey, () -> {
            //校验营销活动权益限制
            return marketingApiClient.checkSingleActivityGoods(new ActivityGoodsCheckRequest()
                    .setMallId(request.getMallId())
                    .setGoodsId(request.getTuanId())
                    .setBusinessType(1));
        }, null, new TypeReference<ResultVO<ActivityGoodsCheckResponse>>() {}, 10, true);

        if (activityResponse.code != 1) {
            CheckActivityLimitModel model = new CheckActivityLimitModel();
            model.setIsCanBuy(false);
            return ResultVOUtil.create(CodeEnum.MarketBuyLimit.getCode(), activityResponse.msg, model);
        }

        //营销活动下单
        if (activityResponse.data != null && activityResponse.data.getIsActivityGoods()) {
            ResultVO<MarketingCheckChanceResponse> marketingResponse = marketingApiClient.marketingCheckChance(new MarketingCheckChanceRequest()
                    .setBusinessType(1)
                    .setGoodsId(request.getTuanId())
                    .setMallId(request.getMallId())
                    .setUserId(request.getUserId()));

            if (marketingResponse.code != 1) {
                CheckActivityLimitModel model = new CheckActivityLimitModel();
                model.setIsCanBuy(false);
                return ResultVOUtil.create(CodeEnum.MarketBuyLimit.getCode(), marketingResponse.msg, model);
            }

            if (marketingResponse.data.getIsActivityGoods() == true && (marketingResponse.data.getHasChance() == null || !marketingResponse.data.getHasChance())) {
                CheckActivityLimitModel model = new CheckActivityLimitModel();
                model.setIsCanBuy(false);
                return ResultVOUtil.create(CodeEnum.MarketBuyLimit.getCode(), marketingResponse.data.getNoChanceMsg(), model);
            }
        }

        CheckActivityLimitModel model = new CheckActivityLimitModel();
        model.setIsCanBuy(true);
        return ResultVOUtil.success(model);
    }

    /**
     * 获取团购首页分享信息
     * @param mallId 商场ID
     * @return 团购分享信息结果
     */
    public ResultVO<TuanShareDto> getTuanHomeShare(Long mallId) {
        TuanShareDto tDto = new TuanShareDto();
        String globalCacheKey = String.format(CacheConst.GlobalConfigCacheKey, mallId);
        GlobalConfig globalConfig = tradeCache.getCache(globalCacheKey, () -> globalConfigRepository.getGlobalConfig(mallId), GlobalConfig.class, 60, true);
        if (globalConfig != null) {
            tDto.setSharePicture(globalConfig.getSharePicture());
            tDto.setShareTitle(globalConfig.getShareTitle());
            tDto.setShareContent(globalConfig.getShareContent());
        }
        return ResultVOUtil.success(tDto);
    }

    /**
     * 获取拼团信息
     */
    public GroupFound getGroupFoundInfo(long mallID, long tuanID, long groupId) {
        return groupFoundRepository.getGroupDetail(mallID, tuanID, groupId);
    }

    /**
     * 获取用户参团信息
     */
    public GroupItem getUserGroupItemByGroupId(long mallID, long tuanID, long groupId, long userId) {
        return groupItemRepository.getUserGroupItemByGroupId(mallID, tuanID, groupId, userId);
    }

    /**
     * 获取团购商品
     */
    public List<GoodsInfo> getTuanGoodsInfos(long id, boolean canUseCache) {
        String cacheKey = String.format(CacheConst.GoodsInfoCacheKey, id);
        return tradeCache.getCache(cacheKey, () -> goodsInfoRepository.getGoodsInfos(id), null, new TypeReference<List<GoodsInfo>>() {}, 60, canUseCache);
    }

    /**
     * 获取退款详情
     */
    public ResultVO<String> getRefundReadme(long mallID) {
        GlobalConfig config = getGlobalConfig(mallID);

        if (config != null) {
            if (!StringUtils.isEmpty(config.getRefundReadme())) {
                return ResultVOUtil.success(config.getRefundReadme());
            }
        }
        return ResultVOUtil.fail(CodeEnum.TuanNotFound);
    }

    /**
     * 查询团购的详情
     */
    public ResultVO<TuanOffer> getTuanDetailConfirm(long mallID, long id) {
        String tuanOfferCacheKey = String.format(CacheConst.TuanOfferCacheKey, id);

        TuanOffer tuan = tradeCache.getCache(tuanOfferCacheKey, () -> tuanRepository.get(id), TuanOffer.class, 5, true);
        if (tuan == null) {
            return ResultVOUtil.fail(CodeEnum.TuanNotFound);
        }
        tuan = getActivityDetail(tuan);

        if (tuan.getStatus() != BizStatusEnum.NORMAL.getCode()) {
            return ResultVOUtil.fail(CodeEnum.TuanFrozen);
        }
        if (tuan.getMallId() != mallID) {
            return ResultVOUtil.fail(CodeEnum.MallIdEmpty);
        }
        if (tuan.getBeginTime().isAfter(LocalDateTime.now())) {
            return ResultVOUtil.fail(CodeEnum.TuanNotStarted);
        }
        if (tuan.getEndTime().isBefore(LocalDateTime.now())) {
            return ResultVOUtil.fail(CodeEnum.TuanStopped);
        }
        return ResultVOUtil.success(tuan);
    }

    /**
     * 验证并获取机会购信息
     */
    public ResultVO<CheckBuyChanceForMarketingModel> checkBuyChanceForMarketing(long mallId, long tuanId) {
        CheckBuyChanceForMarketingModel res = new CheckBuyChanceForMarketingModel();
        String marketingInfoCacheKey = "marketingInfo_cache_" + mallId + "_" + tuanId;
        ResultVO<GetGoodsActivityInfoListToCResponse> activityInfo = tradeCache.getCache(marketingInfoCacheKey, () -> {
            GetGoodsActivityInfoListToCRequest request = new GetGoodsActivityInfoListToCRequest();
            request.setBusinessType(1);
            request.setGoodsId(tuanId);
            request.setMallId(mallId);
            return marketingApiClient.getGoodsActivityInfoListToC(request);
        }, null, new TypeReference<ResultVO<GetGoodsActivityInfoListToCResponse>>() {}, 5, true);

        if (activityInfo.code != 1 || activityInfo.data == null) {
            throw new BizException(activityInfo.code, activityInfo.msg);
        }
        if (activityInfo.data.isCurrentActive() && activityInfo.data.getActivityDetail() != null && activityInfo.data.getActivityDetail().getQuotaLimitType() != null) {
            if (activityInfo.data.getActivityDetail().getQuotaLimitType() == GoodsLimitType.BuyChance.getCode()) {
                res.setBuyChanceLimit(true);
            }
        }
        return ResultVOUtil.success(res);
    }

    /**
     * 验证并获取机会购信息
     */
    public ResultVO<GetBuyChanceActivityModel> getBuyChanceMarketingInfo(long mallId, long tuanId, long userId) {
        GetBuyChanceActivityModel res = new GetBuyChanceActivityModel();
        //进行机会查询
        ResultVO<MarketingCheckChanceResponse> marketingResponse = marketingApiClient.marketingCheckChance(new MarketingCheckChanceRequest()
                .setBusinessType(1)
                .setGoodsId(tuanId)
                .setMallId(mallId)
                .setUserId(userId));

        if (marketingResponse.code != 1 || marketingResponse.data == null) {
            throw new BizException(marketingResponse.code, marketingResponse.msg);
        }
        res.setBuyChanceLimit(true);
        res.setCanUseBuyChance(marketingResponse.data.getExtDesc().getCurrBuyChance());
        res.setBuyChanceTotalLimit(marketingResponse.data.getExtDesc().getTotalBuyChance());
        return ResultVOUtil.success(res);
    }

    /**
     * 获取营销活动详情
     * todo:这个逻辑不合理，目前拆分成两个能力，将活动商品信息写入团购中，未来将改成另外一个结构体
     */
    public TuanOffer getActivityDetail(TuanOffer tuan) {
        GoodsMarktingInfo goodsMarktingInfo = marketingService.getActivityRuleByTuanId(tuan.getMallId(), tuan.getId());
        return applyMarktingData(tuan, goodsMarktingInfo);
    }

    /**
     * 这边整合营销活动额度数据进入团购实体中
     * 本方法为通用方法，未来可能会移到关键方法中
     */
    private TuanOffer applyMarktingData(TuanOffer tuan, GoodsMarktingInfo goodsMarktingInfo) {
        //如果两个事件没有交集，取团购时间-1年作为团购开始时间和结束时间
        boolean marketingTimeBefore = goodsMarktingInfo.getEndDateTime() != null && goodsMarktingInfo.getEndDateTime().isBefore(tuan.getBeginTime());
        boolean marketingTimeAfter = goodsMarktingInfo.getStartDateTime() != null && goodsMarktingInfo.getStartDateTime().isAfter(tuan.getEndTime());
        if (marketingTimeBefore || marketingTimeAfter) {
            tuan.setBeginTime(LocalDateTime.now().minusYears(1));
            tuan.setEndTime(LocalDateTime.now().minusYears(1));
        } else {
            //如果营销活动开始时间大于团购开始时间，并且小于团购结束时间，去营销活动开始时间
            if (goodsMarktingInfo.getStartDateTime() != null && goodsMarktingInfo.getStartDateTime().isAfter(tuan.getBeginTime())
                    && goodsMarktingInfo.getStartDateTime().isBefore(tuan.getEndTime())
            ) {
                tuan.setBeginTime(goodsMarktingInfo.getStartDateTime());
            }

            if (goodsMarktingInfo.getEndDateTime() != null && goodsMarktingInfo.getEndDateTime().isBefore(tuan.getEndTime())
                    && goodsMarktingInfo.getEndDateTime().isAfter(tuan.getBeginTime())
            ) {
                tuan.setEndTime(goodsMarktingInfo.getEndDateTime());
            }

            if (goodsMarktingInfo.getStock() != null && goodsMarktingInfo.getStock() < tuan.getStock()) {
                tuan.setStock(goodsMarktingInfo.getStock());
            }
        }
        return tuan;
    }

    /**
     * 这边整合营销活动额度数据进入团购实体中
     * 本方法为通用方法，未来可能会移到关键方法中
     */
    private TuanDto applyMarktingData(TuanDto tuanDto, GoodsMarktingInfo goodsMarktingInfo) {
        //如果两个事件没有交集，取团购时间-1年作为团购开始时间和结束时间
        boolean marketingTimeBefore = goodsMarktingInfo.getEndDateTime() != null && TimeUtil.convertDateTimeInt(goodsMarktingInfo.getEndDateTime()) < tuanDto.getBeginTime();
        boolean marketingTimeAfter = goodsMarktingInfo.getStartDateTime() != null && TimeUtil.convertDateTimeInt(goodsMarktingInfo.getStartDateTime()) > tuanDto.getEndTime();

        if (marketingTimeBefore || marketingTimeAfter) {
            if (goodsMarktingInfo.getStartDateTime() != null && TimeUtil.convertDateTimeInt(goodsMarktingInfo.getStartDateTime()) < tuanDto.getBeginTime() &&
                    goodsMarktingInfo.getEndDateTime() != null && TimeUtil.convertDateTimeInt(goodsMarktingInfo.getEndDateTime()) > tuanDto.getEndTime()) {
                // 营销活动时间包含了团购时间
            } else if (goodsMarktingInfo.getStartDateTime() != null && TimeUtil.convertDateTimeInt(goodsMarktingInfo.getStartDateTime()) < tuanDto.getBeginTime() &&
                    goodsMarktingInfo.getEndDateTime() != null && TimeUtil.convertDateTimeInt(goodsMarktingInfo.getEndDateTime()) > tuanDto.getBeginTime()) {
                // 营销活动开始了，团购未开始
            } else if (goodsMarktingInfo.getStartDateTime() != null && goodsMarktingInfo.getStartDateTime().isAfter(LocalDateTime.now()) && tuanDto.getBeginTime() > TimeUtil.convertDateTimeInt(LocalDateTime.now())) {
                // 营销活动未开始且团购也未开始
            } else {
                tuanDto.setBeginTime(TimeUtil.convertDateTimeInt(LocalDateTime.now().minusYears(1)));
                tuanDto.setStrBeginTime(LocalDateTime.now().minusYears(1).format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
                tuanDto.setEndTime(TimeUtil.convertDateTimeInt(LocalDateTime.now().minusYears(1)));
                tuanDto.setStrEndTime(LocalDateTime.now().minusYears(1).format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            }
        } else {
            //如果营销活动开始时间大于团购开始时间，并且小于团购结束时间，去营销活动开始时间
            if (goodsMarktingInfo.getStartDateTime() != null && TimeUtil.convertDateTimeInt(goodsMarktingInfo.getStartDateTime()) > tuanDto.getBeginTime()
                    && TimeUtil.convertDateTimeInt(goodsMarktingInfo.getStartDateTime()) < tuanDto.getEndTime()
            ) {
                tuanDto.setBeginTime(TimeUtil.convertDateTimeInt(goodsMarktingInfo.getStartDateTime()));
            }

            if (goodsMarktingInfo.getEndDateTime() != null && TimeUtil.convertDateTimeInt(goodsMarktingInfo.getEndDateTime()) < tuanDto.getEndTime()
                    && TimeUtil.convertDateTimeInt(goodsMarktingInfo.getEndDateTime()) > tuanDto.getBeginTime()
            ) {
                tuanDto.setEndTime(TimeUtil.convertDateTimeInt(goodsMarktingInfo.getEndDateTime()));
            }

            if (goodsMarktingInfo.getStock() != null && goodsMarktingInfo.getStock() < tuanDto.getStock()) {
                tuanDto.setStock(goodsMarktingInfo.getStock());
            }
        }

        ActivityInfoEntity activityInfo = new ActivityInfoEntity();
        if (goodsMarktingInfo.getActivityDetailList() != null) {
            activityInfo.setActivityDetails(goodsMarktingInfo.getActivityDetailList().stream().map(l -> {
                ActivityDetail detail = new ActivityDetail();
                detail.setActivityDesciption(l.getActivityDesciption());
                detail.setActivityTagName(l.getActivityTagName());
                return detail;
            }).collect(Collectors.toList()));
        }
        tuanDto.setActivityInfo(activityInfo);

        return tuanDto;
    }

    /**
     * 团购商品数据
     */
    private List<GoodsInfo> getGoodInfoList(long mallID, long tuanID) {
        String goodsCacheKey = String.format(CacheConst.GoodsInfoCacheKey, tuanID);
        return tradeCache.getCache(goodsCacheKey, () -> goodsInfoRepository.getListByTuanId(tuanID), null, new TypeReference<List<GoodsInfo>>() {}, 5, true);
    }

    /**
     * 根据MallId获取会员卡信息
     */
    public List<MallCardTypeEntity> getMemberCardListByMallId(long mallID) {
        List<MallCardTypeEntity> levelListDto = new ArrayList<>();
        String memberCardLevelCacheKey = String.format(CacheConst.MemberCardLevelCacheKey, mallID);
        return tradeCache.getCache(memberCardLevelCacheKey, () -> clientUserService.getMemberCardList(mallID), null, new TypeReference<List<MallCardTypeEntity>>() {}, 60, true);
    }

    /**
     * 根据mallId获取付费会员等级
     */
    public List<MallCardTypeEntity> getPaidMembersCardLevelListByMallId(long mallID) {
        String paidMembersCardLevelCacheKey = String.format(CacheConst.PaidMembersCardLevelCacheKey, mallID);
        return tradeCache.getCache(paidMembersCardLevelCacheKey, () -> memberService.getPaidMembersCardLevelList(mallID), null, new TypeReference<List<MallCardTypeEntity>>() {}, 60, true);
    }

    public TuanDetailDto convertDto(TuanOffer tuan) {
        if (tuan == null) {
            return null;
        }
        TuanDetailDto tDto = new TuanDetailDto();
        tDto.setId(tuan.getId());
        tDto.setName(tuan.getName());
        tDto.setMarketPrice(tuan.getMarketPrice());
        tDto.setPrice(tuan.getPrice());
        tDto.setBigImage(tuan.getBigImage());
        tDto.setSmallImage(tuan.getSmallImage());
        tDto.setTotalSaled(tuan.getSaled());
        // 这边做一套逻辑，如果团购生效了，就加上预设人数，如果没有生效就显示实际的购买数量
        if (LocalDateTime.now().isAfter(tuan.getBeginTime()) && LocalDateTime.now().isBefore(tuan.getEndTime())) {
            tDto.setTotalSaled(tuan.getPreSaled() + tuan.getSaled());
        }
        tDto.setType(tuan.getType());
        tDto.setStock(tuan.getStock());
        tDto.setBeginTime(TimeUtil.convertDateTimeInt(tuan.getBeginTime()));
        tDto.setStrBeginTime(tuan.getBeginTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
        tDto.setEndTime(TimeUtil.convertDateTimeInt(tuan.getEndTime()));
        tDto.setStrEndTime(tuan.getEndTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
        tDto.setCanRefund(tuan.getCanRefund());
        tDto.setExpireAutoRefund(tuan.getExpireAutoRefund());
        tDto.setBuyLimit(tuan.getBuyLimitParams().getGeneralBuyLimit());
        tDto.setVersion(tuan.getVersion());
        tDto.setBuyerMsgTip(tuan.getBuyerMessageTip());
        tDto.setBuyerMsgTitle(tuan.getBuyerMessageTitle());
        tDto.setBuyerMsgRequired(tuan.getBuyerMessageRequired());
        tDto.setBuyMinLimit(tuan.getBuyMinLimit());
        // 设置是否是付费会员专享
        tDto.setPaidMembersOnly(tuan.getPaidMembersOnly());
        tDto.setCardTypes(new ArrayList<>());

        if (tuan.getNeedMallCard() && tuan.getMallCardTypes() != null && !tuan.getMallCardTypes().isEmpty()) {
            tDto.setCardTypes(tuan.getMallCardTypes().stream().map(MallCardTypeObj::getName).collect(Collectors.toList()));
        }

        if (tuan.getNeedMallCard() && !tuan.getPaidMembersOnly() && tuan.getPaidMemberCardLevels() != null && !tuan.getPaidMemberCardLevels().isEmpty()) {
            List<String> paidMembersCardLevels = tuan.getPaidMemberCardLevels().stream().map(MallCardTypeObj::getName).toList();
            tDto.getCardTypes().addAll(paidMembersCardLevels);
        }

        tDto.setHidePresetBuy(tuan.getIsHidePresetBuy());
        tDto.setGroupPrice(tuan.getGroupPrice());
        tDto.setExpireSeconds(tuan.getGroupExpire() * 60);
        tDto.setMinDeductAmount(BigDecimal.valueOf(tuan.getMinDeductAmount() * 0.01).setScale(2, RoundingMode.HALF_UP));
        tDto.setMinDeductScore(tuan.getMinDeductScore());
        tDto.setAllowScoreDeduct(tuan.getIsAllowScoreDeduct());
        tDto.setMaxDeductAmount(tuan.getMaxDeductAmount());
        tDto.setMaxDeductScore(tuan.getMaxDeductScore());
        tDto.setGroupPeopleNumber(tuan.getGroupPeopleNumber());
        tDto.setGroupMasterPrice(tuan.getGroupMasterPrice());
        tDto.setGroupPayAmount(tuan.getGroupPayAmount());
        tDto.setGroupPayScore(tuan.getGroupPayScore());
        tDto.setTuanPayAmount(tuan.getTuanPayAmount());
        tDto.setTuanPayScore(tuan.getTuanPayScore());
        tDto.setAllowDynamicDeduct(tuan.getIsAllowDynamicDeduct() == true);
        tDto.setGroupMasterPayAmount(tuan.getGroupMasterPayAmount());
        tDto.setGroupMasterPayScore(tuan.getGroupMasterPayScore());
        tDto.setCompatFullScore(tuan.getIsAllowDynamicDeduct() != null);
        tDto.setBuyLimitParams(new TuanDto().getBuyLimitParams());
        // 限购参数
        if (tuan.getBuyLimitParams() != null) {
            tDto.getBuyLimitParams().setGeneralBuyLimit(tuan.getBuyLimitParams().getGeneralBuyLimit());
            tDto.getBuyLimitParams().setDayBuyLimit(tuan.getBuyLimitParams().getDayBuyLimit());
            tDto.getBuyLimitParams().setWeekBuyLimit(tuan.getBuyLimitParams().getWeekBuyLimit());
            tDto.getBuyLimitParams().setMonthBuyLimit(tuan.getBuyLimitParams().getMonthBuyLimit());
            tDto.getBuyLimitParams().setSingleBuyLimit(tuan.getBuyLimitParams().getSingleBuyLimit());
            if (tuan.getBuyLimitParams().getGeneralBuyLimit() > 0 || tuan.getBuyLimitParams().getDayBuyLimit() > 0 || tuan.getBuyLimitParams().getWeekBuyLimit() > 0 || tuan.getBuyLimitParams().getMonthBuyLimit() > 0 || tuan.getBuyLimitParams().getSingleBuyLimit() > 0) {
                tDto.getBuyLimitParams().setOpenLimit(true);
            }
        }
        tDto.setAllowShare(tuan.getAllowShare() != null && tuan.getAllowShare() == true);
        tDto.setEnableShareProfit(tuan.getEnableShareProfit() != null && tuan.getEnableShareProfit() == true);


        tDto.setMemberCardDiscountParams(new TuanDto().getMemberCardDiscountParams());
        tDto.getMemberCardDiscountParams().setOpenMemberLevelDiscount(false);
        tDto.getMemberCardDiscountParams().setMallCardDiscount(new ArrayList<>());
        tDto.getMemberCardDiscountParams().setPaidMemberCardDiscount(new ArrayList<>());
        // 会员优惠
        if (tuan.getIsOpenMemberLevelDiscount()) {
            tDto.getMemberCardDiscountParams().setOpenMemberLevelDiscount(true);

            if (tuan.getMallCardDiscount() != null && !tuan.getMallCardDiscount().isEmpty()) {
                for (var item : tuan.getMallCardDiscount()) {
                    MallCardDiscountEntity discount = new MallCardDiscountEntity();
                    discount.setId(item.getId());
                    discount.setPayAmount(item.getPayAmount());
                    discount.setPayScore(item.getPayScore());
                    discount.setPrice(item.getPrice());
                    tDto.getMemberCardDiscountParams().getMallCardDiscount().add(discount);
                }
            }

            if (tuan.getPaidMemberCardDiscount() != null && !tuan.getPaidMemberCardDiscount().isEmpty()) {
                for (var item : tuan.getPaidMemberCardDiscount()) {
                    MallCardDiscountEntity discount = new MallCardDiscountEntity();
                    discount.setId(item.getId());
                    discount.setPayAmount(item.getPayAmount());
                    discount.setPayScore(item.getPayScore());
                    discount.setPrice(item.getPrice());
                    tDto.getMemberCardDiscountParams().getPaidMemberCardDiscount().add(discount);
                }
            }
        }
        return tDto;
    }

    public OrderItemDetailDto convertToDetailDto(OrderItem orderItem, Order order, OrderExtend orderExtend) {
        if (orderItem == null || order == null) {
            return null;
        }
        OrderItemDetailDto dto = new OrderItemDetailDto();
        PopulateOrderItemDto(dto, orderItem);
        dto.setTuanBigImage(order.getTuanBigImage());
        dto.setTuanSmallImage(order.getTuanSmallImage());
        dto.setTuanName(order.getTuanName());
        dto.setTuanType(order.getTuanType());
        dto.setMarketPrice(order.getMarketPrice());
        dto.setTuanPrice(order.getTuanPrice());
        dto.setTuanId(order.getTuanId());
        dto.setTuanVersion(order.getTuanVersion());
        dto.setOrderItemCount(order.getBuyCount());
        dto.setOrderTotalPrice(order.getTotalPrice());
        dto.setGroupPrice(order.getGroupPrice());
        dto.setScorePrice(order.getScorePrice());
        dto.setUsedScore(order.getUsedScore());
        dto.setGroupId(order.getGroupId());
        dto.setGroupMasterPrice(order.getGroupMasterPrice());
        if (orderExtend != null) {
            dto.setMemberDiscountPrice(orderExtend.getMemberDiscountPrice() != null ? orderExtend.getMemberDiscountPrice() : BigDecimal.ZERO);
            dto.setPaidMemberDiscountPrice(orderExtend.getPaidMemberDiscountPrice() != null ? orderExtend.getPaidMemberDiscountPrice() : BigDecimal.ZERO);
        }
        return dto;
    }

    private void PopulateOrderItemDto(OrderItemDto dto, OrderItem orderItem) {
        dto.setCanRefund(orderItem.isCanRefund());
        dto.setId(orderItem.getId());
        dto.setOrderId(orderItem.getOrderId());
        dto.setOrderStatus(orderItem.getOrderStatus());
        dto.setRefundStatus(orderItem.getRefundStatus());
        dto.setRefundOrderId(orderItem.getRefundOrderId());
    }

    public RefundOrderDto convertDto(RefundOrder refundOrder) {
        if (refundOrder == null) {
            return null;
        }
        RefundOrderDto dto = new RefundOrderDto();
        dto.setCash(refundOrder.getCash());
        dto.setScore(refundOrder.getScore());
        dto.setId(refundOrder.getId());
        dto.setRefundReason(refundOrder.getRefundReason());
        dto.setRefundStatus(refundOrder.getRefundStatus());
        dto.setChannel(refundOrder.getPayChannel());
        dto.setManualRefundChannel(refundOrder.getManualRefundChannel());
        dto.setRefundFlow(refundOrder.getRefundFlow());
        if (refundOrder.getApplyTime() != null && !refundOrder.getApplyTime().equals(TimeUtil.MinValue)) {
            dto.setApplyTimestamp(TimeUtil.convertDateTimeInt(refundOrder.getApplyTime()));
        }
        if (refundOrder.getAuditTime() != null && !refundOrder.getAuditTime().equals(TimeUtil.MinValue)) {
            dto.setAuditTimestamp(TimeUtil.convertDateTimeInt(refundOrder.getAuditTime()));
        }
        if (refundOrder.getRefundTime() != null && !refundOrder.getRefundTime().equals(TimeUtil.MinValue)) {
            dto.setRefundTimestamp(TimeUtil.convertDateTimeInt(refundOrder.getRefundTime()));
        }
        if (refundOrder.getUserCancelTime() != null && !refundOrder.getUserCancelTime().equals(TimeUtil.MinValue)) {
            dto.setUserCancelTimestamp(TimeUtil.convertDateTimeInt(refundOrder.getUserCancelTime()));
        }
        if (refundOrder.getManualRefundTime() != null && !refundOrder.getManualRefundTime().equals(TimeUtil.MinValue)) {
            dto.setManualRefundTimestamp(TimeUtil.convertDateTimeInt(refundOrder.getManualRefundTime()));
        }
        return dto;
    }

    public OrderDto convertDto(Order order) {
        if (order == null) {
            return null;
        }
        OrderDto dto = new OrderDto();
        dto.setCashPayStatus(order.getCashPayStatus());
        dto.setChannel(order.getPayChannel());
        dto.setCount(order.getBuyCount());
        dto.setCreateTimestamp(order.getCreateTimestamp());
        dto.setExpireTimestamp(TimeUtil.convertDateTimeInt(order.getExpireTime()));
        dto.setId(order.getId());
        dto.setMarketPrice(order.getMarketPrice());
        dto.setOrderStatus(order.getOrderStatus());
        dto.setPayCash(order.getPayCash());
        dto.setTotalPrice(order.getTotalPrice());
        dto.setTuanBigImage(order.getTuanBigImage());
        dto.setTuanBuyLimit(order.getTuanBuyLimit());
        dto.setTuanId(order.getTuanId());
        dto.setTuanName(order.getTuanName());
        dto.setTuanPrice(order.getTuanPrice());
        dto.setTuanSmallImage(order.getTuanSmallImage());
        dto.setTuanType(order.getTuanType());
        dto.setTuanVersion(order.getTuanVersion());
        dto.setPayOrderCreated(order.isPayOrderCreated());
        dto.setServiceTimestamp(TimeUtil.convertDateTimeInt(LocalDateTime.now()));
        dto.setGroupId(order.getGroupId());
        dto.setGroupStatus(order.getGroupStatus());
        dto.setScorePrice(order.getScorePrice());
        dto.setUsedScore(BigDecimal.valueOf(order.getUsedScore()));
        dto.setGroupPrice(order.getGroupPrice());
        dto.setSystemRefundOrderId(order.getSystemRefundOrderId());
        dto.setScoreStatus(order.getScoreStatus());
        dto.setGroupMaster(order.getGroupMasterPrice().compareTo(BigDecimal.ZERO) > 0);
        dto.setGroupMasterPrice(order.getGroupMasterPrice());
        dto.setCompatFullScore(false);
        dto.setSendCouponStatus(order.getSendCouponStatus());
        return dto;
    }

    public OrderItemDto convertDto(OrderItem orderItem) {
        if (orderItem == null) {
            return null;
        }
        OrderItemDto dto = new OrderItemDto();
        populateOrderItemDto(dto, orderItem);
        return dto;
    }

    private void populateOrderItemDto(OrderItemDto dto, OrderItem orderItem) {
        dto.setCanRefund(orderItem.isCanRefund());
        dto.setId(orderItem.getId());
        dto.setOrderId(orderItem.getOrderId());
        dto.setOrderStatus(orderItem.getOrderStatus());
        dto.setRefundStatus(orderItem.getRefundStatus());
        dto.setRefundOrderId(orderItem.getRefundOrderId());
    }
}

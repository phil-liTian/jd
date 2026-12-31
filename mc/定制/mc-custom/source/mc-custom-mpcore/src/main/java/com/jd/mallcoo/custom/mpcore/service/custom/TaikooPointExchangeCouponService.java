package com.jd.mallcoo.custom.mpcore.service.custom;

import cn.hutool.core.date.DateTime;
import com.fasterxml.jackson.core.type.TypeReference;
import com.jd.mallcoo.auto.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.dto.taikoo.*;
import com.jd.mallcoo.custom.mp.contract.request.taikoo.*;
import com.jd.mallcoo.custom.mp.contract.response.taikoo.*;
import com.jd.mallcoo.custom.mpcore.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.mpcore.client.coupon.dto.UseCouponInputModel;
import com.jd.mallcoo.custom.mpcore.client.coupon.dto.UseCouponModel;
import com.jd.mallcoo.custom.mpcore.client.coupon.dto.UseCouponOutModel;
import com.jd.mallcoo.custom.mpcore.client.coupon.dto.UseCouponRequest;
import com.jd.mallcoo.custom.mpcore.client.custom.CustomV3Client;
import com.jd.mallcoo.custom.mpcore.client.dto.BaseMcAPIResponse;
import com.jd.mallcoo.custom.mpcore.client.dto.BaseMpAPIResponse;
import com.jd.mallcoo.custom.mpcore.client.mall.Mall2Client;
import com.jd.mallcoo.custom.mpcore.client.mall.MallClient;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.*;
import com.jd.mallcoo.custom.mpcore.client.user.dto.GetMemberCardConfigRequest;
import com.jd.mallcoo.custom.mpcore.client.user.dto.MemberCardConfigModel;
import com.jd.mallcoo.custom.mpcore.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.mpcore.repository.mongo.taikoo.*;
import com.jd.mallcoo.custom.mpcore.service.RedisUtils;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.mpcore.utils.CommonUploadUtil;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.*;
import com.jd.mallcoo.mall.contract.service.AddExportRequest;
import com.jd.mallcoo.mallservice.contract.service.GetShopFlxListRequest;
import com.jd.mallcoo.mallservice.contract.service.GetShopListRequest;
import com.jd.mallcoo.mallservice.contract.service.dto.ShopDTO;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.collections4.CollectionUtils;
import org.apache.commons.lang3.StringUtils;
import org.aspectj.weaver.ast.Var;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.util.*;
import java.util.stream.Collectors;

/**
 * @Author penghaiqing3
 * @Date 2024/12/30 15:04
 * @Desc
 */
@Service
public class TaikooPointExchangeCouponService extends ServiceBase {

    @Autowired
    private MallClient mallClient;
    @Autowired
    private RedisUtils redisTemplate;
    @Autowired
    private TglMemberLevelConfigRepository tglMemberLevelConfigRepository;
    @Autowired
    private PointExchangeCouponCategoryRepository pointExchangeCouponCategoryRepository;
    @Autowired
    private PointExchangeCouponSettingRepository pointExchangeCouponSettingRepository;
    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;

    @Autowired
    private PointExchangeCouponOrderRepository pointExchangeCouponOrderRepository;

    @Autowired
    private PointExchangeCouponRefundOrderRepository pointExchangeCouponRefundOrderRepository;

    @Autowired
    private CommonUploadUtil commonUploadUtil;

    @Autowired
    private PointExchangeCouponSettingGroupRepository pointExchangeCouponSettingGroupRepository;

    @Autowired
    private TglBonusExchangeOrderRepository tglBonusExchangeOrderRepository;

    @Autowired
    private ClientCoupon clientCoupon;


    public List<CommonTreeRes> memberLevels(BaseMallIDRequest request) {
        String exchangeMallCategorySetting = getExtConfig(request.getMallID(), "ExchangeMallCategorySetting");
        if (StringUtils.isBlank(exchangeMallCategorySetting)) {
            throw new BizException("未配置业态关系");
        }
        List<Integer> subCategoryIds = Arrays.stream(exchangeMallCategorySetting.split(",")).map(e -> Integer.parseInt(e)).collect(Collectors.toList());
        // 查询对应的商户
        var shopRequest = new GetShopInfoRequest();
        shopRequest.MallID = request.getMallID();
        shopRequest.ShelfOff = 2;
        ResponseModel<List<ShopInfoModel>> shopList_Res = mallClient.GetShopList(shopRequest);
        if (shopList_Res.getCode() != 1 || CollectionUtils.isEmpty(shopList_Res.getData())) {
            throw new BizException("未配置商户");
        }
        // 查询所有的卡级配置
        List<TglMemberLevelConfig> memberLevelConfigs = tglMemberLevelConfigRepository.getMemberLevelConfigByMallId(request.getMallID(),true);

        // 已存在商户
        List<CommonTreeRes> nodeList = shopList_Res.getData().stream().filter(e -> subCategoryIds.contains(e.SubCommercialTypeID))
                .map(e -> {
                    CommonTreeRes commonTreeRes = new CommonTreeRes();
                    commonTreeRes.setId(e.ShopID + "");
                    commonTreeRes.setLabel(e.ShopName);
                    // 结合数据库进行匹配
                    TglMemberLevelConfig tglMemberLevelConfig = memberLevelConfigs.stream().filter(x -> x.getShopId() == e.ShopID)
                            .findFirst().orElse(null);
                    List<TreeNodeDto> children = new ArrayList<>();
                    commonTreeRes.setRelatedMall(tglMemberLevelConfig != null);
                    if (tglMemberLevelConfig != null && CollectionUtils.isNotEmpty(tglMemberLevelConfig.getMemberLevels())) {

                        children = tglMemberLevelConfig.getMemberLevels().stream()
                                //.sorted((o1, o2) -> o1.getWeight()>o2.getWeight()?0:1)
                                .map(f -> new TreeNodeDto(f.getCardLevelId(), f.getCardTypeName(), commonTreeRes.getId())).collect(Collectors.toList());
                    }
                    commonTreeRes.setChildren(children);
                    return commonTreeRes;
                }).collect(Collectors.toList());
        return nodeList;
    }

    public Boolean saveMemberLevel(SaveMemberLevelRequest request) {
        TglMemberLevelConfig memberLevelConfig = tglMemberLevelConfigRepository.getMemberLevelConfigByMallIdAndShopId(request.getMallID(), request.getShopId());
        if (memberLevelConfig == null) {
            memberLevelConfig = new TglMemberLevelConfig();
            memberLevelConfig.setMemberLevels(new ArrayList<>());
        }
        List<TglCardLevelEntity> cardTypeEntities = memberLevelConfig.getMemberLevels();
        memberLevelConfig = memberLevelConfig.CreateEntity();
        memberLevelConfig.setMallid(request.getMallID());
        if (StringUtils.isBlank(request.getCardTypeCode())) {
            memberLevelConfig.setRelatedMallId(request.getRelatedMallId());
            memberLevelConfig.setRelatedMallCode(request.getRelatedMallCode());
            memberLevelConfig.setRelatedMallName(request.getRelatedMallName());
            memberLevelConfig.setExchangeRate(request.getExchangeRate());
            memberLevelConfig.setRefundable(request.isRefundable());
            memberLevelConfig.setContractMobiles(request.getContractMobiles());
            memberLevelConfig.setShopId(request.getShopId());
            GetShopInfoRequest getShopInfoRequest = new GetShopInfoRequest();
            getShopInfoRequest.MallID = request.getMallID();
            getShopInfoRequest.ShopID = request.getShopId();
            ResponseModel<ShopInfoModel> shopInfo_res = mallClient.GetShopInfo(getShopInfoRequest);
            if (shopInfo_res.getCode() == 1 && shopInfo_res.getData() != null)
                memberLevelConfig.setShopName(shopInfo_res.getData().ShopName);
        }
        memberLevelConfig.setRelatedMallCode(request.getRelatedMallCode());
        memberLevelConfig.setRelatedMallName(request.getRelatedMallName());
        memberLevelConfig.setContractMobiles(request.getContractMobiles());
        memberLevelConfig.setContractEmails(request.getContractEmails());
        if (StringUtils.isNotBlank(request.getCardTypeCode())) {
            TglCardLevelEntity cardTypeEntity =
                    cardTypeEntities.stream().filter(e -> e.getCardTypeCode().equals(request.getCardTypeCode())).findFirst().orElse(null);
            if (cardTypeEntity != null && StringUtils.isBlank(request.getCardLevelId())) {
                throw new BizException("卡等级编码已存在");
            }
            if (cardTypeEntity == null && StringUtils.isNotBlank(request.getCardLevelId())) {
                cardTypeEntity =
                        cardTypeEntities.stream().filter(e -> e.getCardLevelId().equals(request.getCardLevelId())).findFirst().orElse(null);
            }
            if (cardTypeEntity == null) {
                cardTypeEntity = new TglCardLevelEntity();
                cardTypeEntities.add(cardTypeEntity);
            }
            if (StringUtils.isBlank(cardTypeEntity.getCardLevelId())) {
                cardTypeEntity.setCardLevelId(UUID.randomUUID().toString().replace("-", ""));
            }
            cardTypeEntity.setCardTypeCode(request.getCardTypeCode());
            cardTypeEntity.setCardTypeName(request.getCardTypeName());
            cardTypeEntity.setWeight(request.getWeight());
        }
        memberLevelConfig.setMemberLevels(cardTypeEntities);

        defaualVal(memberLevelConfig);
        tglMemberLevelConfigRepository.saveEntity(memberLevelConfig);
        return true;
    }

    /**
     * 冻结卡级别配置
     * @param request
     * @return
     */
    public Boolean frozenMemberLevel(BaseIdRequest request) {
        TglMemberLevelConfig memberLevelConfig = tglMemberLevelConfigRepository
                .getMemberLevelById(request.getId());
        if (memberLevelConfig == null) {
            throw new BizException("未配置");
        }
        int setBizStatus = memberLevelConfig.getBizStatus()==1?2:1;
        memberLevelConfig = memberLevelConfig.CreateEntity();
        memberLevelConfig.setBizStatus(setBizStatus);
        defaualVal(memberLevelConfig);
        tglMemberLevelConfigRepository.saveEntity(memberLevelConfig);
        return true;
    }

    /**
     * 删除某个卡级
     *
     * @param request
     * @return
     */
    public Boolean delMemberLevel(DelMemberLevelRequest request) {
        TglMemberLevelConfig memberLevelConfig = tglMemberLevelConfigRepository
                .getMemberLevelConfigByMallIdAndShopId(request.getMallID(), request.getShopId());
        if (memberLevelConfig == null)
            throw new BizException("删除的卡级不存在");

        if (memberLevelConfig.getMemberLevels() == null) {
            memberLevelConfig.setMemberLevels(new ArrayList<>());
        }
        // 卡级如果已被使用不能删除
        TglCardLevelEntity delCardTypeEntity =
                memberLevelConfig.getMemberLevels().stream()
                        .filter(e -> e.getCardLevelId().equals(request.getCardLevelId()))
                        .findFirst().orElse(null);
        if (delCardTypeEntity != null && pointExchangeCouponSettingRepository.existByCardLevelId(request.getMallID(), delCardTypeEntity.getCardLevelId())) {
            throw new BizException("卡级已创建权益，不能删除");
        }

        List<TglCardLevelEntity> cardTypeEntitys =
                memberLevelConfig.getMemberLevels().stream()
                        .filter(e -> !e.getCardLevelId().equals(request.getCardLevelId()))
                        .collect(Collectors.toList());
        memberLevelConfig = memberLevelConfig.CreateEntity();
        memberLevelConfig.setMemberLevels(cardTypeEntitys);
        defaualVal(memberLevelConfig);
        tglMemberLevelConfigRepository.updateById(memberLevelConfig);
        return true;
    }

    public List<CommonTreeRes> categoryList(CategoryListRequest request) {
        List<PointExchangeCouponCategory> categoryList = pointExchangeCouponCategoryRepository
                .getCategoryListByMallId(request.getMallID());
        if(request.getStatus()!=null)
        {
            categoryList = categoryList.stream()
                    .filter(e->e.getBizStatus()==request.getStatus())
                    .collect(Collectors.toList());
        }
        List<PointExchangeCouponCategory> parents = categoryList.stream().filter(e -> e.getParentId() == null || e.getParentId() == 0).collect(Collectors.toList());
        List<PointExchangeCouponCategory> finalCategoryList = categoryList;
        List<CommonTreeRes> nodeList = parents.stream()
                .map(e -> {
                    CommonTreeRes commonTreeRes = new CommonTreeRes();
                    commonTreeRes.setId(e.getId() + "");
                    commonTreeRes.setLabel(e.getCategoryName());
                    commonTreeRes.setRelatedMall(e.isRelatedMall());
                    // 结合数据库进行匹配
                    List<TreeNodeDto> children = finalCategoryList.stream().filter(f -> f.getParentId() != null && f.getParentId() == e.getId())
                            .map(f -> {
                                TreeNodeDto treeNodeDto = new TreeNodeDto();
                                treeNodeDto.setId(f.getId() + "");
                                treeNodeDto.setLabel(f.getCategoryName());
                                treeNodeDto.setParentId(commonTreeRes.getParentId());
                                return treeNodeDto;
                            }).collect(Collectors.toList());
                    commonTreeRes.setChildren(children);
                    return commonTreeRes;
                }).collect(Collectors.toList());
        return nodeList;
    }

    /**
     * 分类编辑
     *
     * @param request
     * @return
     */
    public Boolean saveCategory(SaveCategoryRequest request) {
        PointExchangeCouponCategory pointExchangeCouponCategory = null;
        if (request.getId() != null && request.getId() > 0) {
            pointExchangeCouponCategory = pointExchangeCouponCategoryRepository.queryByIdAndMallId(request.getId(), request.getMallID());
            // 如果父级 变更关联商场修改子集
            if (pointExchangeCouponCategory.getLevel() == 1) {
                pointExchangeCouponCategoryRepository.updateChildRelatedMall(pointExchangeCouponCategory.getId(), request.isRelatedMall());
            }
        }
        if (pointExchangeCouponCategory == null)
            pointExchangeCouponCategory = new PointExchangeCouponCategory();
        pointExchangeCouponCategory = pointExchangeCouponCategory.CreateEntity();
        pointExchangeCouponCategory.setParentId(request.getParentId());
        pointExchangeCouponCategory.setCategoryName(request.getCategoryName());
        pointExchangeCouponCategory.setShow(request.isShow());
        pointExchangeCouponCategory.setRelatedMall(request.isRelatedMall());
        pointExchangeCouponCategory.setLevel(request.getLevel());
        pointExchangeCouponCategory.setRelatedId(request.getRelatedId());
        if (request.getPartner() != null)
            pointExchangeCouponCategory.setPartner(ModelConverterUtil.toVo(request.getPartner(), PointExchangeCouponCategory.Partner.class));
        /*if (!request.isRelatedMall()) {
            GetShopInfoRequest getShopInfoRequest = new GetShopInfoRequest();
            getShopInfoRequest.MallID = request.getMallID();
            getShopInfoRequest.ShopID = request.getRelatedId();
            ResponseModel<ShopInfoModel> shopInfo_res = mallClient.GetShopInfo(getShopInfoRequest);
            if (shopInfo_res.getCode() == 1 && shopInfo_res.getData() != null)
                pointExchangeCouponCategory.setRelatedName(shopInfo_res.getData().ShopName);
        }*/
        pointExchangeCouponCategory.setRelatedName(request.getRelatedName());
        pointExchangeCouponCategory.setWeight(request.getWeight());
        pointExchangeCouponCategory.setMallid(request.getMallID());
        defaualVal(pointExchangeCouponCategory);
        pointExchangeCouponCategoryRepository.saveEntity(pointExchangeCouponCategory);
        return true;
    }

    public Boolean delCategory(BaseIdRequest request) {
        PointExchangeCouponCategory pointExchangeCouponCategory = pointExchangeCouponCategoryRepository.queryByIdAndMallId(request.getId(), request.getMallID());
        if (pointExchangeCouponCategory == null)
            throw new BizException("删除的分类不存在");
        // 删除的分类已创建权益不能删除
        if (pointExchangeCouponSettingRepository.existByCategoryId(pointExchangeCouponCategory.getMallid(),
                pointExchangeCouponCategory.getId(), pointExchangeCouponCategory.getLevel(),null)) {
            throw new BizException("分类已创建权益不能删除");
        }
        if(pointExchangeCouponCategory.getLevel() == 1){
            // 删除父亲分类，子分类直接删除
            pointExchangeCouponCategoryRepository.delChildCategory(pointExchangeCouponCategory.getId());
        }
        pointExchangeCouponCategory = pointExchangeCouponCategory.CreateEntity();
        pointExchangeCouponCategory.setIsDel(true);
        defaualVal(pointExchangeCouponCategory);
        pointExchangeCouponCategoryRepository.updateById(pointExchangeCouponCategory);
        return true;
    }

    /**
     * 保存积分兑换券规则
     *
     * @param request
     * @return
     */
    public Boolean saveExchangeSetting(SaveExchangeSettingRequest request) {
        // 分布式锁。防止并发
        var lock_key = "SES:" + request.getMallID() + "_" + getCurrUser().getId();
        var lock = redisTemplate.getLock(lock_key, 1, 15L);
        if (!lock)
            throw new BizException("请勿重复提交");
        try {
            PointExchangeCouponSetting pointExchangeCouponSetting = null;
            List<CouponInfoModel> oldPutInCoupons = new ArrayList<>();
            String settingNo = "";
            int stockCount = request.getStockCount();
            if (request.getId() != null && request.getId() > 0) {
                pointExchangeCouponSetting = pointExchangeCouponSettingRepository.queryByIdAndMallId(request.getId(), request.getMallID());
                if (pointExchangeCouponSetting == null)
                    throw new BizException("编辑的配置信息有误");
                oldPutInCoupons = new ArrayList<>(pointExchangeCouponSetting.getCoupons());
                settingNo = pointExchangeCouponSetting.getSettingNo();
                stockCount = pointExchangeCouponSetting.getStockCount();
            }
            if (pointExchangeCouponSetting == null) {
                pointExchangeCouponSetting = new PointExchangeCouponSetting();
                settingNo = autoIncrementedStringRepository.getNextCode("JFDQ", request.getMallID(), "PointExchangeCouponSetting", "SettingNo", "000000");
            }
            pointExchangeCouponSetting = pointExchangeCouponSetting.CreateEntity();

            // 初始库存
            if (pointExchangeCouponSetting.getId() == 0) {
                pointExchangeCouponSetting.setInitCount(stockCount);
            }

            pointExchangeCouponSetting.setSettingNo(settingNo);
            pointExchangeCouponSetting.setSettingName(request.getSettingName());
            pointExchangeCouponSetting.setCategoryId(request.getCategoryId());
            PointExchangeCouponCategory category = pointExchangeCouponCategoryRepository.queryById(request.getCategoryId());
            if (category != null) {
                pointExchangeCouponSetting.setCategoryName(category.getCategoryName());
            }
            pointExchangeCouponSetting.setSubCategoryId(request.getSubCategoryId());
            PointExchangeCouponCategory subCategory = pointExchangeCouponCategoryRepository.queryById(request.getSubCategoryId());
            if (subCategory != null) {
                pointExchangeCouponSetting.setSubCategoryName(subCategory.getCategoryName());
            }
            if (CollectionUtils.isEmpty(request.getCoupons())) {
                throw new BizException("请配置券");
            }
            if (CollectionUtils.isEmpty(request.getExchangeLimit())) {
                throw new BizException("请配置卡级兑换限制");
            }
            List<PointExchangeCouponSetting.ExchangeLimit> limits = ModelConverterUtil.toVos(request.getExchangeLimit(), PointExchangeCouponSetting.ExchangeLimit.class);
            // 限制需要额外关联
            for (PointExchangeCouponSetting.ExchangeLimit limit : limits) {
                TglMemberLevelConfig levelConfigByCardLevel = tglMemberLevelConfigRepository.getLevelConfigByCardLevelId(request.getMallID(), limit.getCardLevelId());
                if (levelConfigByCardLevel == null) {
                    limits.remove(limit);
                }
                if (!request.getDiscount()) {
                    limit.setLineBonus(0);
                }
                limit.setShopId(levelConfigByCardLevel.getShopId());
                TglCardLevelEntity tglCardLevelEntity = levelConfigByCardLevel.getMemberLevels().stream()
                        .filter(e -> e.getCardLevelId().equals(limit.getCardLevelId())).findFirst().get();
                limit.setCardType(tglCardLevelEntity);
                limit.setMallCode(levelConfigByCardLevel.getRelatedMallCode());
                limit.setMallName(levelConfigByCardLevel.getRelatedMallName());
            }

            pointExchangeCouponSetting.setExchangeLimit(limits);
            pointExchangeCouponSetting.setShow(request.isShow());
            pointExchangeCouponSetting.setStockCount(stockCount);
            pointExchangeCouponSetting.setExLimit(request.getExLimit());
            pointExchangeCouponSetting.setShowStartTime(request.getShowStartTime());
            pointExchangeCouponSetting.setShowEndTime(request.getShowEndTime());
            pointExchangeCouponSetting.setExchangeStartTime(request.getExchangeStartTime());
            pointExchangeCouponSetting.setExchangeEndTime(request.getExchangeEndTime());
            pointExchangeCouponSetting.setRefundable(request.isRefundable());
            pointExchangeCouponSetting.setListPic(request.getListPic());
            pointExchangeCouponSetting.setDetailPics(request.getDetailPics());
            pointExchangeCouponSetting.setExchangeRule(request.getExchangeRule());
            pointExchangeCouponSetting.setWeight(request.getWeight());

            pointExchangeCouponSetting.setStyleTags(request.getStyleTags());
            pointExchangeCouponSetting.setPostage(request.getPostage());
            pointExchangeCouponSetting.setDiscount(request.getDiscount());
            pointExchangeCouponSetting.setDiscountStartTime(request.getDiscountStartTime());
            pointExchangeCouponSetting.setDiscountEndTime(request.getDiscountEndTime());
            pointExchangeCouponSetting.setGroupCode(request.getGroupCode());
            pointExchangeCouponSetting.setUseCouponType(request.getUseCouponType());
            pointExchangeCouponSetting.setEmail(request.getEmail());
            pointExchangeCouponSetting.setGroupRemark(request.getGroupRemark());
            // 投放券
            List<CouponInfoModel> newCoupons = ModelConverterUtil.toVos(request.getCoupons(), CouponInfoModel.class);
            if (request.getUseCouponType() == 0) {
                List<CouponInfoModel> finalOldPutInCoupons = oldPutInCoupons;
                int finalStockCount = stockCount;
                newCoupons.stream().forEach(e -> {
                    e.setPutInCount(request.getStockCount() * e.getSendCount());
                    if (e.getPutID() > 0) {
                        // 修改单次发放量
                        var oldCoupon = finalOldPutInCoupons.stream().filter(item -> item.getPutID()
                                == e.getPutID()).findFirst().orElse(null);
                        if (oldCoupon != null) {
                            e.setUpdatePutInCount((e.getSendCount() - oldCoupon.getSendCount()) * finalStockCount);
                        }
                    }
                });


                newCoupons = ChangeCouponInfoV2(oldPutInCoupons, newCoupons,
                        request.getMallID(), settingNo,
                        request.getSettingName(), 46);
            }
            // 转化coupons
            List<TglCouponInfoModel> changeNewCoupons = newCoupons.stream().map(e -> {
                TglCouponInfoModel tglCouponInfoModel = ModelConverterUtil.toVo(e, TglCouponInfoModel.class);
                TglCouponInformationModel tglCouponInformationModel = request.getCoupons().stream().filter(f -> f.getRuleNo().equals(e.getRuleNo())).findFirst().get();
                tglCouponInfoModel.setTitle(tglCouponInformationModel.getTitle());
                tglCouponInfoModel.setSubTitle(tglCouponInformationModel.getSubTitle());
                tglCouponInfoModel.setRemark(tglCouponInformationModel.getRemark());
                return tglCouponInfoModel;
            }).collect(Collectors.toList());
            pointExchangeCouponSetting.setCoupons(changeNewCoupons);
            pointExchangeCouponSetting.setMallid(request.getMallID());
            defaualVal(pointExchangeCouponSetting);
            pointExchangeCouponSettingRepository.saveEntity(pointExchangeCouponSetting);
        } finally {
            redisTemplate.releaseLock(lock_key);
        }
        return true;
    }

    public Boolean changeStock(ChangeStockRequest request) {
        PointExchangeCouponSetting pointExchangeCouponSetting = pointExchangeCouponSettingRepository.queryByIdAndMallId(request.getId(), request.getMallID());
        if (pointExchangeCouponSetting == null)
            throw new BizException("配置信息有误");

        var lock_key = "PECS:" + request.getMallID() + "_" + request.getId();
        var lock = redisTemplate.getLock(lock_key, 1, 15L);
        if (!lock)
            throw new BizException("请勿重复提交");
        int currStock = pointExchangeCouponSetting.getStockCount() + request.getStock();
        try {
            if (currStock < 0) {
                throw new BizException("库存不足");
            }
            // 修改投放券的库存
            List<CouponInfoModel> couponInfoModels = new ArrayList<>(pointExchangeCouponSetting.getCoupons());
            couponInfoModels.stream().forEach(e -> {
                e.setPutInCount(e.getPutInCount() + request.getStock() * e.getSendCount());
                e.setRemainCount(e.getRemainCount() + request.getStock() * e.getSendCount());
                e.setUpdatePutInCount(request.getStock() * e.getSendCount());
            });
            if (pointExchangeCouponSetting.getUseCouponType() == 0) {
                couponInfoModels = ChangeCouponInfoV2(couponInfoModels, couponInfoModels,
                        request.getMallID(), pointExchangeCouponSetting.getSettingNo(),
                        pointExchangeCouponSetting.getSettingName(), 46);
            }
            List<TglCouponInfoModel> changeNewCoupons = getTglCouponInfos(pointExchangeCouponSetting, couponInfoModels);
            pointExchangeCouponSetting = pointExchangeCouponSetting.CreateEntity();

            pointExchangeCouponSetting.setCoupons(changeNewCoupons);
            pointExchangeCouponSetting.setStockCount(currStock);
            defaualVal(pointExchangeCouponSetting);
            pointExchangeCouponSettingRepository.updateById(pointExchangeCouponSetting);
        } finally {
            redisTemplate.releaseLock(lock_key);
        }
        return true;
    }

    private static List<TglCouponInfoModel> getTglCouponInfos(PointExchangeCouponSetting pointExchangeCouponSetting, List<CouponInfoModel> couponInfoModels) {
        // 转化coupons
        PointExchangeCouponSetting finalPointExchangeCouponSetting = pointExchangeCouponSetting;
        List<TglCouponInfoModel> changeNewCoupons = couponInfoModels.stream().map(e -> {
            TglCouponInfoModel tglCouponInfoModel = ModelConverterUtil.toVo(e, TglCouponInfoModel.class);
            TglCouponInfoModel tglCouponInfo = finalPointExchangeCouponSetting
                    .getCoupons().stream()
                    .filter(f -> f.getRuleNo().equals(e.getRuleNo())).findFirst().get();
            if (tglCouponInfo != null) {
                tglCouponInfoModel.setTitle(tglCouponInfo.getTitle());
                tglCouponInfoModel.setSubTitle(tglCouponInfo.getSubTitle());
                tglCouponInfoModel.setRemark(tglCouponInfo.getRemark());
            }
            return tglCouponInfoModel;
        }).collect(Collectors.toList());
        return changeNewCoupons;
    }

    public ExchangeSettingDto exchangeSetting(BaseIdRequest request) {
        PointExchangeCouponSetting pointExchangeCouponSetting = pointExchangeCouponSettingRepository.queryByIdAndMallId(request.getId(), request.getMallID());
        if (pointExchangeCouponSetting == null)
            throw new BizException("配置信息有误");
        // 刷新可用库存
        if (CollectionUtils.isNotEmpty(pointExchangeCouponSetting.getCoupons()) && pointExchangeCouponSetting.getUseCouponType() == 0) {
            var couponList = RefreshCouponInfo(new ArrayList<>(pointExchangeCouponSetting.getCoupons()));
            List<TglCouponInfoModel> changeNewCoupons =
                    getTglCouponInfos(pointExchangeCouponSetting, couponList);
            pointExchangeCouponSetting.setCoupons(changeNewCoupons);
        }
        return ModelConverterUtil.toVo(pointExchangeCouponSetting, ExchangeSettingDto.class);
    }

    public Boolean changeStatus(ChangeStatusRequest request) {
        PointExchangeCouponSetting pointExchangeCouponSetting = pointExchangeCouponSettingRepository.queryByIdAndMallId(request.getId(), request.getMallID());
        if (pointExchangeCouponSetting == null)
            throw new BizException("配置信息有误");
        if (request.getStatus() == -1 && pointExchangeCouponSetting.getBizStatus() != 2) {
            throw new BizException("已冻结的才进行删除操作");
        }
        if (request.getStatus() == -1 && pointExchangeCouponSetting.getUseCouponType() == 0) {
            // 释放库存
            ChangeCouponInfoV2(new ArrayList<>(pointExchangeCouponSetting.getCoupons()), new ArrayList<>(),
                    pointExchangeCouponSetting.getMallid(), pointExchangeCouponSetting.getSettingNo(),
                    pointExchangeCouponSetting.getSettingName(), 46);
        }

        pointExchangeCouponSetting = pointExchangeCouponSetting.CreateEntity();
        if (request.getStatus() == -1) {
            pointExchangeCouponSetting.setIsDel(true);
        } else
            pointExchangeCouponSetting.setBizStatus(request.getStatus() == 0 ? 2 : 1);
        defaualVal(pointExchangeCouponSetting);
        pointExchangeCouponSettingRepository.updateById(pointExchangeCouponSetting);
        return true;
    }

    /**
     * 分页查询列表
     *
     * @param request
     * @return
     */
    public Pager<ExchangeSettingDto> exchangeSettingList(ExchangeSettingListRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        if (StringUtils.isNotBlank(request.getSettingNo())) {
            criteria.and("settingNo").is(request.getSettingNo());
        }
        if (StringUtils.isNotBlank(request.getSettingName())) {
            criteria.and("settingName").is(request.getSettingName());
        }
        if (StringUtils.isNotBlank(request.getSettingNameLike())) {
            criteria.and("settingName").regex(request.getSettingNameLike().trim(), "i");
        }

        if (CollectionUtils.isNotEmpty(request.getGiftIds())) {
            criteria.and(DBConsts.ID).in(request.getGiftIds());
        }
        if (CollectionUtils.isNotEmpty(request.getCategorys())) {
            criteria.and("categoryId").is(request.getCategorys().get(0));
            if (request.getCategorys().size() > 1) {
                criteria.and("subCategoryId").is(request.getCategorys().get(1));
            }
        }

        if (request.getExchangeStartTime() != null && request.getExchangeEndTime() != null) {
            criteria.and("exchangeStartTime")
                    .lt(request.getExchangeEndTime())
                    .and("exchangeEndTime").gt(request.getExchangeStartTime());
        }
        if (request.getShowStartTime() != null && request.getShowEndTime() != null) {
            criteria.and("showStartTime")
                    .lt(request.getShowEndTime())
                    .and("showEndTime").gt(request.getShowStartTime());
        }
        if (request.isShow() != null)
            criteria.and("isShow").is(request.isShow());

        if (request.getHaveGroupCode() != null && !request.getHaveGroupCode()) {
            criteria.and("groupCode").in(Arrays.asList(null, ""));
        }

        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.UPDATE_TIME));
        return pointExchangeCouponSettingRepository.getPage(request.getPageIndex(), request.getPageSize(), criteria, ExchangeSettingDto.class, sortFunction, null);
    }

    /**
     * 查询订单列表
     *
     * @param request
     * @return
     */
    public Pager<ExchangeCouponOrderDto> exchangeOrderList(ExchangeOrderListRequest request) {
        return pointExchangeCouponOrderRepository.exchangeOrderList(request);
    }

    /**
     * 查询退单列表
     *
     * @param request
     * @return
     */
    public Pager<ExchangeCouponOrderDto> exchangeRefundOrderList(ExchangeOrderListRequest request) {
        return pointExchangeCouponRefundOrderRepository.exchangeRefundOrderList(request);
    }

    public BizResult exportExchangeOrderList(ExchangeOrderListRequest request) {
        var orderList = pointExchangeCouponOrderRepository.exchangeOrderAllList(request);

        AddExportRequest addExportRequest = new AddExportRequest();
        addExportRequest.setUserID(getCurrUser().getId());
        addExportRequest.setUserName(getCurrUser().getName());
        addExportRequest.setMallID(request.getMallID());
        addExportRequest.setExportType(904);
        request.setOrderType(1);
        addExportRequest.setFilterExp(JsonUtil.obj2String(request));
        addExportRequest.setGroupID(0L);
        List<String> excludeFields = new ArrayList<>();
        excludeFields.add("refundOrderNo");
        excludeFields.add("refundCount");
        excludeFields.add("refundTime");
        excludeFields.add("refundBonus");


        commonUploadUtil.exportExcludeFieldsExcel(ModelConverterUtil.toVos(orderList, ExchangeCouponOrderDto.class), addExportRequest,
                excludeFields, "积分兑礼订单列表" + DateTimeUtil.formatDateyyyyMMddHHmmss(DateTime.now()) + ".xlsx", ExchangeCouponOrderDto.class);
        return BizResultUtil.success();
    }


    public BizResult exportExchangeRefundOrderList(ExchangeOrderListRequest request) {
        var orderList = pointExchangeCouponRefundOrderRepository.exchangeRefundOrderAllList(request);

        AddExportRequest addExportRequest = new AddExportRequest();
        addExportRequest.setUserID(getCurrUser().getId());
        addExportRequest.setUserName(getCurrUser().getName());
        addExportRequest.setMallID(request.getMallID());
        addExportRequest.setExportType(904);
        request.setOrderType(2);
        addExportRequest.setFilterExp(JsonUtil.obj2String(request));
        addExportRequest.setGroupID(0L);
        List<String> excludeFields = new ArrayList<>();
        excludeFields.add("orderNo");
        excludeFields.add("count");
        excludeFields.add("exchangeTime");
        excludeFields.add("bonus");

        commonUploadUtil.exportExcludeFieldsExcel(ModelConverterUtil.toVos(orderList, ExchangeCouponOrderDto.class), addExportRequest,
                excludeFields, "积分兑礼退单列表" + DateTimeUtil.formatDateyyyyMMddHHmmss(DateTime.now()) + ".xlsx", ExchangeCouponOrderDto.class);
        return BizResultUtil.success();
    }

    public MemberLevelDto memberLevel(MemberLevelRequest request) {
        TglMemberLevelConfig memberLevelConfig = tglMemberLevelConfigRepository
                .getMemberLevelConfigByMallIdAndShopId(request.getMallID(), request.getShopId());
        if (memberLevelConfig == null) {
            throw new BizException("未配置");
        }
        MemberLevelDto memberLevelDto = new MemberLevelDto();
        memberLevelDto.setId(memberLevelConfig.getId());
        memberLevelDto.setContractEmails(memberLevelConfig.getContractEmails());
        memberLevelDto.setContractMobiles(memberLevelConfig.getContractMobiles());
        memberLevelDto.setShopId(memberLevelConfig.getShopId());
        memberLevelDto.setRelatedMallId(memberLevelConfig.getRelatedMallId());
        memberLevelDto.setRelatedMallCode(memberLevelConfig.getRelatedMallCode());
        memberLevelDto.setRelatedMallName(memberLevelConfig.getRelatedMallName());
        memberLevelDto.setExchangeRate(memberLevelConfig.getExchangeRate());
        memberLevelDto.setRefundable(memberLevelConfig.isRefundable());
        memberLevelDto.setBizStatus(memberLevelConfig.getBizStatus());
        if (StringUtils.isNotBlank(request.getCardLevelId())) {
            TglCardLevelEntity tglCardLevelEntity = memberLevelConfig.getMemberLevels().stream()
                    .filter(e -> e.getCardLevelId().equals(request.getCardLevelId())).findFirst().orElse(null);
            if (tglCardLevelEntity != null) {
                memberLevelDto.setCardLevelId(tglCardLevelEntity.getCardLevelId());
                memberLevelDto.setCardTypeCode(tglCardLevelEntity.getCardTypeCode());
                memberLevelDto.setCardTypeName(tglCardLevelEntity.getCardTypeName());
                memberLevelDto.setWeight(tglCardLevelEntity.getWeight());
            }
        }
        // 查询对应的卡等级
        if (memberLevelConfig.getRelatedMallId() != null) {
            var memberCardConfig_res = clientuser.getMemberCardConfig(new GetMemberCardConfigRequest(memberLevelConfig.getRelatedMallId()));
            if (memberCardConfig_res.getCode() == 1) {
                List<TglCardLevelDto> cardConfigs = memberCardConfig_res.getData().stream().map(e -> {
                    TglCardLevelDto tglCardLevelDto = new TglCardLevelDto();
                    tglCardLevelDto.setCardTypeName(e.getTitle());
                    tglCardLevelDto.setCardTypeCode(e.getCode());
                    return tglCardLevelDto;
                }).collect(Collectors.toList());
                memberLevelDto.setCardConfigList(cardConfigs);
            }
        }
        return memberLevelDto;
    }

    public ExchangeCouponCategoryDto categoryDetail(BaseIdRequest request) {
        PointExchangeCouponCategory category = pointExchangeCouponCategoryRepository.getCategoryByIdAndMallId(request.getMallID(), request.getId());
        if (category == null)
            throw new BizException("分类不存在");
        if (category.getPartner() == null)
            category.setPartner(new PointExchangeCouponCategory.Partner());
        return ModelConverterUtil.toVo(category, ExchangeCouponCategoryDto.class);
    }

    public List<MemberSpLevelDto> memberSpLevels(MemberSpLevelsRequest request) {
        List<TglMemberLevelConfig> memberLevelConfigs = tglMemberLevelConfigRepository.getMemberLevelConfigByMallId(request.getMallID(),false);
        if (CollectionUtils.isNotEmpty(memberLevelConfigs) && request.getSubCategoryId() != null) {
            PointExchangeCouponCategory pointExchangeCouponCategory = pointExchangeCouponCategoryRepository.queryById(request.getSubCategoryId().longValue());
            if (pointExchangeCouponCategory != null && pointExchangeCouponCategory.isRelatedMall()) {
                memberLevelConfigs = memberLevelConfigs.stream().filter(e -> e.getShopId() != pointExchangeCouponCategory.getRelatedId().longValue()).collect(Collectors.toList());
            }
        }
        return ModelConverterUtil.toVos(memberLevelConfigs, MemberSpLevelDto.class);
    }

    /**
     * 保存分组编码
     *
     * @param request
     * @return
     */
    public BizResult saveGiftGroupSetting(SaveGiftGroupSettingRequest request) {
        // 参数校验
        if (request == null) {
            return BizResultUtil.fail("请求参数不能为空");
        }

        try {
            // 1. 获取或创建设置组
            PointExchangeCouponSettingGroup settingGroup = getOrCreateSettingGroup(request.getId(), request.getGroupCode());

            // 2. 处理礼品ID
            List<Long> newGiftIds = convertToGiftIds(request.getGifts());

            // 3. 处理新增或更新逻辑
            if (isNewGroup(settingGroup)) {
                handleNewGroup(request, newGiftIds);
            } else {
                handleExistingGroup(request, settingGroup, newGiftIds);
            }

            // 4. 更新设置组
            saveSettingGroup(settingGroup, request);

            return BizResultUtil.success();
        } catch (Exception e) {
            return BizResultUtil.fail("保存失败：" + e.getMessage());
        }
    }

    private PointExchangeCouponSettingGroup getOrCreateSettingGroup(long id, String groupCode) {
        // 分组编码已存在
        if (pointExchangeCouponSettingGroupRepository.existGroupCode(id, groupCode)) {
            throw new BizException("分组编码已存在");
        }
        return id > 0 ?
                pointExchangeCouponSettingGroupRepository.queryById(id) :
                new PointExchangeCouponSettingGroup();
    }

    private List<Long> convertToGiftIds(List<GiftGroupSettingDto.CustomGroupDto> gifts) {
        return gifts.stream()
                .map(e -> Long.parseLong(e.getValue()))
                .collect(Collectors.toList());
    }

    private boolean isNewGroup(PointExchangeCouponSettingGroup group) {
        return group.getId() <= 0;
    }

    private void handleNewGroup(SaveGiftGroupSettingRequest request, List<Long> giftIds) {
        checkGroupCode(request, giftIds);
    }

    private void handleExistingGroup(SaveGiftGroupSettingRequest request,
                                     PointExchangeCouponSettingGroup settingGroup,
                                     List<Long> newGiftIds) {
        List<Long> oldGiftIds = settingGroup.getGifts().stream()
                .map(e -> Long.parseLong(e.getValue()))
                .collect(Collectors.toList());

        // 处理新增的礼品
        List<Long> addedGifts = new ArrayList<>(newGiftIds);
        addedGifts.removeAll(oldGiftIds);
        if (CollectionUtils.isNotEmpty(addedGifts)) {
            checkGroupCode(request, addedGifts);
        }

        // 处理需要删除的礼品
        List<Long> removedGifts = new ArrayList<>(oldGiftIds);
        removedGifts.removeAll(newGiftIds);
        if (CollectionUtils.isNotEmpty(removedGifts)) {
            updateRemovedGifts(removedGifts, request.getMallID());
        }
    }

    private void updateRemovedGifts(List<Long> removedGifts, long mallId) {
        List<PointExchangeCouponSetting> removedSettings = pointExchangeCouponSettingRepository
                .query(Criteria.where(DBConsts.ID).in(removedGifts)
                        .and(DBConsts.MAll_ID).is(mallId));

        for (PointExchangeCouponSetting setting : removedSettings) {
            PointExchangeCouponSetting newSetting = setting.CreateEntity();
            newSetting.setGroupCode("");
            newSetting.setGroupRemark("");
            defaualVal(newSetting);
            pointExchangeCouponSettingRepository.saveEntity(newSetting);
        }
    }

    private void saveSettingGroup(PointExchangeCouponSettingGroup settingGroup,
                                  SaveGiftGroupSettingRequest request) {
        PointExchangeCouponSettingGroup newGroup = settingGroup.CreateEntity();
        newGroup.setGroupCode(request.getGroupCode());
        newGroup.setGifts(ModelConverterUtil.toVos(request.getGifts(),
                PointExchangeCouponSettingGroup.CustomGroup.class));
        newGroup.setMallid(request.getMallID());

        setGiftGroup(newGroup);
        defaualVal(newGroup);
        pointExchangeCouponSettingGroupRepository.saveEntity(newGroup);
    }

    private void checkGroupCode(SaveGiftGroupSettingRequest request, List<Long> giftIds) {
        List<PointExchangeCouponSetting> settingList = pointExchangeCouponSettingRepository.query(Criteria.where(DBConsts.ID).in(giftIds)
                .and(DBConsts.MAll_ID).is(request.getMallID()));
        if (settingList.stream().anyMatch(e -> StringUtils.isNotBlank(e.getGroupCode()) && !e.getGroupCode().equals(request.getGroupCode()))) {
            throw new BizException("存在礼品已配置分组编码，请勿重复设置");
        }
    }

    private void setGiftGroup(PointExchangeCouponSettingGroup group) {
        // 查询礼品
        List<Long> giftIds = group.getGifts().stream().map(e -> Long.parseLong(e.getValue()))
                .collect(Collectors.toList());
        // 设置分组编码与分组备注
        List<PointExchangeCouponSetting> settingList = pointExchangeCouponSettingRepository.query(Criteria.where(DBConsts.ID).in(giftIds)
                .and(DBConsts.MAll_ID).is(group.getMallid()));
        for (PointExchangeCouponSetting setting : settingList) {

            setting = setting.CreateEntity();
            setting.setGroupCode(group.getGroupCode());
            Map<String, List<PointExchangeCouponSettingGroup.CustomGroup>> groupMap
                    = new HashMap<>();
            groupMap.put(group.getGroupCode(), group.getGifts());
            setting.setGroupRemark(JsonUtil.obj2String(groupMap));
            defaualVal(setting);
            pointExchangeCouponSettingRepository.saveEntity(setting);
        }
    }

    public BizResult<GiftGroupSettingDto> getGiftGroupSetting(BaseIdRequest request) {
        GiftGroupSettingDto giftGroupSettingDto = new GiftGroupSettingDto();
        giftGroupSettingDto.setGroupCode("");
        giftGroupSettingDto.setGifts(new ArrayList<>());
        giftGroupSettingDto.setMallID(request.getMallID());

        PointExchangeCouponSetting pointExchangeCouponSetting = pointExchangeCouponSettingRepository.queryByIdAndMallId(request.getId(), request.getMallID());
        if (pointExchangeCouponSetting == null)
            return BizResultUtil.success(giftGroupSettingDto);
        // 查询分组
        if (StringUtils.isBlank(pointExchangeCouponSetting.getGroupCode()))
            return BizResultUtil.success(giftGroupSettingDto);
        Map<String, List<SaveGiftGroupSettingRequest.CustomGroupDto>> group = JsonUtil.string2Obj(pointExchangeCouponSetting.getGroupRemark(), new TypeReference<Map<String, List<SaveGiftGroupSettingRequest.CustomGroupDto>>>() {
        });
        if (group != null) {
            giftGroupSettingDto.setGroupCode(pointExchangeCouponSetting.getGroupCode());
            giftGroupSettingDto.setGifts(group.get(pointExchangeCouponSetting.getGroupCode()));
        }
        PointExchangeCouponSettingGroup pointExchangeCouponSettingGroup = pointExchangeCouponSettingGroupRepository
                .queryOne(Criteria.where("groupCode").is(pointExchangeCouponSetting.getGroupCode())
                        .and(DBConsts.MAll_ID).is(request.getMallID()));
        if (pointExchangeCouponSettingGroup != null)
            giftGroupSettingDto.setId(pointExchangeCouponSettingGroup.getId());
        giftGroupSettingDto.setSelectedGifts(new ArrayList<>());
        if (CollectionUtils.isNotEmpty(giftGroupSettingDto.getGifts())) {
            // 查询礼品
            List<Long> giftIds = giftGroupSettingDto.getGifts().stream().map(e -> Long.parseLong(e.getValue()))
                    .collect(Collectors.toList());
            // 设置分组编码与分组备注
            List<PointExchangeCouponSetting> settingList = pointExchangeCouponSettingRepository.query(Criteria.where(DBConsts.ID).in(giftIds)
                    .and(DBConsts.MAll_ID).is(pointExchangeCouponSetting.getMallid()));
            List<GiftGroupSettingDto.SelectedGiftDto> giftDtos = settingList.stream().map(e -> {
                GiftGroupSettingDto.SelectedGiftDto selectedGiftDto = new GiftGroupSettingDto.SelectedGiftDto();
                selectedGiftDto.setId(e.getId());
                selectedGiftDto.setSettingName(e.getSettingName());
                return selectedGiftDto;
            }).collect(Collectors.toList());
            giftGroupSettingDto.setSelectedGifts(giftDtos);
        }
        return BizResultUtil.success(giftGroupSettingDto);
    }

    /**
     * 积分通兑订单
     *
     * @param request
     * @return
     */
    public Pager<BonusExchangeOrderDto> bonusExchangeOrderList(BonusExchangeOrderListRequest request) {
        return tglBonusExchangeOrderRepository.bonusExchangeOrderList(request);
    }


    //region poc券核销
    /**
     * 核销优惠券
     * @param request 核销请求参数
     * @return 核销结果
     */
    public Boolean verifyCoupon(VerifyCouponRequest request) {
        // 验证用户权限
        CMSUserDTO currUser = getCurrUser();
        validateUserPermission(currUser, request);

        // 获取并验证商场配置信息
        TglMemberLevelConfig levelConfig = getLevelConfig(request.getMallID());

        // 构建核销请求
        UseCouponRequest useCouponRequest = buildUseCouponRequest(currUser, request, levelConfig);

        // 执行核销并处理结果
        return processCouponVerification(useCouponRequest);
    }

    /**
     * 验证用户权限
     */
    private void validateUserPermission(CMSUserDTO currUser, VerifyCouponRequest request) {
        // 验证用户类型
        if (currUser.getUserType() != 2 && currUser.getUserType() != 3) {
            throw new BizException(0, "非单商场或单商户用户，无权限核销");
        }

        // 验证商场用户权限
        if (currUser.getUserType() == 2 && !hasPermissionForMall(currUser, request.getMallID())) {
            throw new BizException(0, "非当前商场用户，无权限核销");
        }

        // 验证商户用户权限
        if (currUser.getUserType() == 3 && !hasPermissionForShop(currUser, request.getShopId())) {
            throw new BizException(0, "非当前商戶用户，无权限核销");
        }
    }

    /**
     * 检查用户是否有指定商场的权限
     */
    private boolean hasPermissionForMall(CMSUserDTO user, Long mallId) {
        return CollectionUtils.isNotEmpty(user.getMallIdList())
                && user.getMallIdList().contains(mallId);
    }

    /**
     * 检查用户是否有指定商户的权限
     */
    private boolean hasPermissionForShop(CMSUserDTO user, Long shopId) {
        return CollectionUtils.isNotEmpty(user.getShopIDList())
                && user.getShopIDList().contains(shopId);
    }

    /**
     * 获取并验证商场级别配置
     */
    private TglMemberLevelConfig getLevelConfig(Long mallId) {
        TglMemberLevelConfig levelConfig = tglMemberLevelConfigRepository.getMemberLevelConfigByRelatedMallId(mallId);
        if (levelConfig == null || levelConfig.getShopId() == 0) {
            throw new BizException(0, "当前项目未被关联到集团");
        }
        return levelConfig;
    }

    /**
     * 构建核销请求对象
     */
    private UseCouponRequest buildUseCouponRequest(CMSUserDTO currUser, VerifyCouponRequest request, TglMemberLevelConfig levelConfig) {
        UseCouponRequest useCouponRequest = new UseCouponRequest();

        // 设置商铺信息
        setShopInfo(useCouponRequest, currUser, request, levelConfig);

        // 设置商场信息
        setMallInfo(useCouponRequest, levelConfig);

        // 设置核销通用信息
        useCouponRequest.IsAllSuccess = true;
        useCouponRequest.ChangeChannel = 1; // 猫管家
        useCouponRequest.ChangePlatform = 2; // web端

        // 设置核销券信息
        List<UseCouponInputModel> useInfoList = new ArrayList<>();
        UseCouponInputModel useInfo = new UseCouponInputModel();
        useInfo.VCode = request.getvCode();
        useInfoList.add(useInfo);
        useCouponRequest.UseInfoList = useInfoList;

        // 设置操作人信息
        useCouponRequest.OperatorID = currUser.getId();
        useCouponRequest.OperatorName = currUser.getName();

        return useCouponRequest;
    }

    /**
     * 设置商铺信息
     */
    private void setShopInfo(UseCouponRequest useCouponRequest, CMSUserDTO currUser, VerifyCouponRequest request, TglMemberLevelConfig levelConfig) {
        // 默认使用配置中的商铺信息
        useCouponRequest.UseShopID = levelConfig.getShopId();
        useCouponRequest.UseShopName = levelConfig.getShopName();

        // 如果是商户用户，需要查询并使用对应的商铺信息
        if (currUser.getUserType() == 3) {
            ShopInfoModel shopInfo = getShopInfo(levelConfig.getMallid(), request.getShopId());
            useCouponRequest.UseShopID = shopInfo.ShopID;
            useCouponRequest.UseShopName = shopInfo.ShopName;
        }
    }

    /**
     * 获取商铺信息
     */
    private ShopInfoModel getShopInfo(Long mallId, Long shopId) {
        GetShopInfoRequest shopRequest = new GetShopInfoRequest();
        shopRequest.MallID = mallId;
        shopRequest.ShopCode = String.valueOf(shopId);
        shopRequest.ShopID = 0;
        shopRequest.IsIgoredStatus = true;

        ResponseModel<ShopInfoModel> shopInfoResponse = mallClient.GetShopInfo(shopRequest);
        if (shopInfoResponse.getCode() != 1 || shopInfoResponse.getData() == null) {
            throw new BizException(0, "当前商戶未同步到集团");
        }

        return shopInfoResponse.getData();
    }

    /**
     * 设置商场信息
     */
    private void setMallInfo(UseCouponRequest useCouponRequest, TglMemberLevelConfig levelConfig) {
        useCouponRequest.MallID = levelConfig.getMallid();

        GetMallInfoRequest getMallInfoRequest = new GetMallInfoRequest();
        getMallInfoRequest.setMallid(useCouponRequest.MallID);

        ResponseModel<MallInfoModel> mallInfoResponse = mallClient.GetMallInfo(getMallInfoRequest);
        if (mallInfoResponse.getCode() != null && mallInfoResponse.getData() != null) {
            useCouponRequest.MallName = mallInfoResponse.getData().MallName;
        }
    }

    /**
     * 执行核销并处理结果
     */
    private Boolean processCouponVerification(UseCouponRequest useCouponRequest) {
        BaseMpAPIResponse<UseCouponModel> response = clientCoupon.UseCoupon(useCouponRequest);

        // 检查响应结果
        if (response.getCode() != 1 || response.getData() == null ||
                CollectionUtils.isEmpty(response.getData().UseInfoList)) {
            throw new BizException(0, "核销失败," + response.getMessage());
        }

        // 检查核销详情
        UseCouponOutModel resultModel = response.getData().UseInfoList.get(0);
        if (resultModel.Code != 1) {
            throw new BizException(0, "核销失败," + resultModel.CodeMsg);
        }

        return true;
    }
    //endregion


    //region 商户同步及业态同步刷新
    @Autowired
    private CommercialMapperRepository commercialMapperRepository;
    @Autowired
    private Mall2Client mall2Client;
    @Autowired
    private CustomV3Client customV3Client;


    public List<ShopSyncStatusDto> syncStatus(BaseMallIDRequest request) {
        List<TglMemberLevelConfig> configList = tglMemberLevelConfigRepository.getMemberLevelConfigByMallId(request.getMallID(), false);
        List<ShopSyncStatusDto> retDto = new ArrayList<>();
        for (TglMemberLevelConfig config : configList) {
            if(Optional.ofNullable(config.getRelatedMallId()).orElse(0L)>0)
            {
                ShopSyncStatusDto shopSyncStatusDto = new ShopSyncStatusDto();
                shopSyncStatusDto.setMallId(config.getRelatedMallId());
                shopSyncStatusDto.setMallCode(config.getRelatedMallCode());
                shopSyncStatusDto.setMallName(config.getRelatedMallName());
                CommercialMapper parentCommercial = commercialMapperRepository.getParentCommercial(request.getMallID(), config.getRelatedMallId());
                shopSyncStatusDto.setCommercialSync(false);
                if(parentCommercial!=null)
                {
                    shopSyncStatusDto.setCommercialSync(true);
                    ResultVO<BizResult<com.jd.mallcoo.mallservice.contract.utils.Pager<ShopDTO>>> shopList = mall2Client
                            .getShopFlxList(createShopListRequest(request.getMallID(),parentCommercial.getCommercialId(), 1, 10));
                    shopSyncStatusDto.setShopSync(false);
                    shopSyncStatusDto.setSyncShopCount(0L);
                    if(isValidResponse(shopList)){
                        shopSyncStatusDto.setShopSync(true);
                        shopSyncStatusDto.setSyncShopCount(shopList.data.getData().getTotalCount());
                    }
                }

                ResultVO<BizResult<com.jd.mallcoo.mallservice.contract.utils.Pager<ShopDTO>>> srcShopList
                        = mall2Client.getShopList(new GetShopListRequest(){{
                            setMallId(config.getRelatedMallId());
                            setPageIndex(1);
                            setPageSize(10);
                }});
                shopSyncStatusDto.setSrcShopCount(0L);
                if(isValidResponse(srcShopList)) {
                    shopSyncStatusDto.setSrcShopCount(srcShopList.data.getData().getTotalCount());
                }
                retDto.add(shopSyncStatusDto);
            }
        }
        return retDto;
    }

    private GetShopFlxListRequest createShopListRequest(Long mallId,int parentCId, int pageIndex, int pageSize) {
        GetShopFlxListRequest request = new GetShopFlxListRequest();
        request.setMallId(mallId);
        request.setPageIndex(pageIndex);
        request.setPageSize(pageSize);
        request.setCommercialTypeId(parentCId);
        return request;
    }

    private boolean isValidResponse(ResultVO<BizResult<com.jd.mallcoo.mallservice.contract.utils.Pager<ShopDTO>>> response) {
        return response.code == 1 &&
                response.data.bizCode == 1 &&
                response.data.getData() != null &&
                !response.data.getData().getData().isEmpty();
    }

    public Boolean syncCommercial(SyncShopRequest request) {
        customV3Client.syncCommercial(new BaseMallIDRequest(){{setMallID(request.getSyncMallId());}});
        return true;
    }

    public Boolean syncShop(SyncShopRequest request) {
        customV3Client.syncShop(new BaseMallIDRequest(){{setMallID(request.getSyncMallId());}});
        return true;
    }

    /**
     * 冻结启用兑换分类
     * @param request
     * @return
     */
    public Boolean changeCategoryStatus(ChangeStatusRequest request) {
        PointExchangeCouponCategory pointExchangeCouponCategory
                = pointExchangeCouponCategoryRepository.queryByIdAndMallId(request.getId(), request.getMallID());
        if (pointExchangeCouponCategory == null)
            throw new BizException("操作的分类不存在");
        // 删除的分类已创建权益不能删除
        if (request.getStatus() == 0 && pointExchangeCouponSettingRepository.existByCategoryId(pointExchangeCouponCategory.getMallid(),
                pointExchangeCouponCategory.getId(), pointExchangeCouponCategory.getLevel(),1)) {
            throw new BizException("存在启用的权益配置，请先禁用再冻结");
        }
        if(pointExchangeCouponCategory.getLevel() == 1){
            // 修改父亲分类，子分类直接修改
            pointExchangeCouponCategoryRepository.changeChildCategoryStatus(pointExchangeCouponCategory.getId(),request.getStatus());
        }
        pointExchangeCouponCategory = pointExchangeCouponCategory.CreateEntity();
        pointExchangeCouponCategory.setBizStatus(request.getStatus()==0?2:1);
        defaualVal(pointExchangeCouponCategory);
        pointExchangeCouponCategoryRepository.updateById(pointExchangeCouponCategory);
        return true;
    }
    //endregion
}
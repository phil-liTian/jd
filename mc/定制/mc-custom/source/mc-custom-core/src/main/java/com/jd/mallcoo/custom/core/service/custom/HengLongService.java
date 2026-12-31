package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.base.mq.MQUseCouponRequest;
import com.jd.mallcoo.custom.contract.dto.henglong.BonusConfigRequest;
import com.jd.mallcoo.custom.contract.dto.henglong.BonusConfigResponse;
import com.jd.mallcoo.custom.contract.dto.henglong.QueryMallCardRequest;
import com.jd.mallcoo.custom.contract.dto.henglong.QueryMallCardResponse;
import com.jd.mallcoo.custom.contract.request.henglong.*;
import com.jd.mallcoo.custom.contract.request.henglong.HasConsumeByUserIDRequest;
import com.jd.mallcoo.custom.contract.response.henglong.*;
import com.jd.mallcoo.custom.core.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.core.client.coupon.dto.GetMyCouponListParam;
import com.jd.mallcoo.custom.core.client.coupon.dto.GetShopByCouponIDParam;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.dto.GetShopListByIDsRequest;
import com.jd.mallcoo.custom.core.client.promotion.PromotionClient;
import com.jd.mallcoo.custom.core.client.promotion.dto.GetActivityBatchByIDRequest;
import com.jd.mallcoo.custom.core.client.shopping.ShoppingClient;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.GetConsumeBonusListRequest;
import com.jd.mallcoo.custom.core.client.user.dto.GetMallCardRequest;
import com.jd.mallcoo.custom.core.client.user.dto.GetUserRequest;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.core.repository.mongo.henglong.*;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.henglong.HLMembershipChangeHistory;
import com.jd.mallcoo.custom.pojo.mongo.custom.henglong.HLRewardInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.henglong.HLShopThemeImageTag;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.web.bind.annotation.RequestBody;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:05
 */
@Service
public class HengLongService extends ServiceBase {
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private MallClient mallClient;
    @Autowired
    private PromotionClient promotionClient;
    @Autowired
    private ClientCoupon clientCoupon;
    @Autowired
    private ShoppingClient shoppingClient;
    @Autowired
    private BonusConfigRepository bonusConfigRepository;
    @Autowired
    private ThirdApi trdApiClient;
    @Autowired
    private ShopInfoRepository shopInfoRepository;
    @Autowired
    private ShopThemeImageTagRepository shopThemeImageTagRepository;
    @Autowired
    private RewardInfoRepository rewardInfoRepository;
    @Autowired
    private ClientCoupon couponClient;
    @Autowired
    private MembershipChangeHistoryRepository membershipChangeRepository;


    public BonusConfigResponse getBonusConfig(BonusConfigRequest request){

        var config = bonusConfigRepository.getBonusConfig(request.getMallID());
        if (config == null) {
            throw new BizException(0, "未找到配置信息");
        }
        BonusConfigResponse result = ModelConverterUtil.toVo(config, BonusConfigResponse.class);
        return result;
    }

    public QueryMallCardResponse queryMallCard(QueryMallCardRequest request) {
        var mallcardData = clientUser.getMallCard(new GetMallCardRequest() {{
            setMallID(request.getMallID());
            setCardNO(request.getCardNo());
            setiSRealBonus(true);
        }});
        if(mallcardData.getCode()==1){
           var userData= clientUser.getUser(new GetUserRequest(request.getMallID(),mallcardData.getData().getUID()));
           if(userData.getCode()==1){
               return new QueryMallCardResponse(){{
                   setAvatar(userData.getData().getAvatar());
                   setBonus(mallcardData.getData().getBonus());
                   setNickName(userData.getData().getNickName());
               }};
           }else {
                throw new BizException(0,userData.getMessage());
           }
        }else {
            throw new BizException(0,mallcardData.getMessage());
        }
    }

    public Pager<GetShopListResponse> getShopList(GetShopListRequest request, boolean isCommercialTypeID) {
        List<Long> tagIDList = new ArrayList<>();
        if(StringUtils.isNotEmpty(request.getKey())){
            Criteria whereTag = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("Type").is(2).and("Name").regex(".*" + request.getKey() + ".*");
            var tagList = shopThemeImageTagRepository.query(whereTag);
            if(!CollectionUtils.isEmpty(tagList)){
                tagIDList = tagList.stream().map(HLShopThemeImageTag::getId).collect(Collectors.toList());
            }
        }
        Pager<GetShopListResponse> pageInfo = shopInfoRepository.qryShopListPage(request, tagIDList, isCommercialTypeID);
        if(pageInfo != null && pageInfo.getData() != null){
            //查 图例
            var legendList = shopThemeImageTagRepository.qryLegendImageTag(request.getMallID());
            if(!CollectionUtils.isEmpty(legendList)){
                for (var shopInfo : pageInfo.getData()) {
                    if(!CollectionUtils.isEmpty(shopInfo.getLegendList())){
                        List<ShopLegendModel> legendModels = new ArrayList<>();
                        for (var legend : shopInfo.getLegendList()) {
                            var model = legendList.stream().filter(x -> x.getId() == legend.intValue()).findFirst().orElse(null);
                            if(model != null){
                                ShopLegendModel slModel = ModelConverterUtil.toVo(model, ShopLegendModel.class);
                                legendModels.add(slModel);
                            }
                        }
                        shopInfo.setLegendInfoList(legendModels);
                    }
                }
            }
        }
        return pageInfo;
    }

    public GetShopDetailResponse getShopDetail(GetShopDetailRequest request) {
        if(request.getShopID() == null){
            throw new BizException(-2,"参数异常");
        }
        var shopInfo = shopInfoRepository.getShopInfo(request.getMallID(), request.getShopID());
        if(shopInfo == null){
            throw new BizException(0,"未查询到商户");
        }
        GetShopDetailResponse detailResponse = ModelConverterUtil.toVo(shopInfo, GetShopDetailResponse.class);
        //查 图例 //查 标签
        var legendList = shopThemeImageTagRepository.qryLegendImageTag(request.getMallID());
        List<ShopLegendModel> legendModels = new ArrayList<>();
        if(!CollectionUtils.isEmpty(legendList) && !CollectionUtils.isEmpty(shopInfo.getLegendList())){
            for (var legend : shopInfo.getLegendList()) {
                var model = legendList.stream().filter(x -> x.getId() == legend.intValue()).findFirst().orElse(null);
                if(model != null){
                    ShopLegendModel slModel = ModelConverterUtil.toVo(model, ShopLegendModel.class);
                    legendModels.add(slModel);
                }
            }
            detailResponse.setLegendInfoList(legendModels);
        }

        List<String> tagList = new ArrayList<>();
        if(!CollectionUtils.isEmpty(shopInfo.getCategoryTagList())){
            for(var tag : shopInfo.getCategoryTagList()){
                var tagModel = legendList.stream().filter(x -> x.getId() == tag.intValue()).findFirst().orElse(null);
                if(tagModel != null){
                    tagList.add(tagModel.getName());
                }
            }
            detailResponse.setCategoryTagInfoList(tagList);
        }


        //region 活动&优惠    //查 推荐活动
        if (!CollectionUtils.isEmpty(shopInfo.getRecommendActivityList())) {
            var promotionIDs = shopInfo.getRecommendActivityList().stream().map(x -> x.getId()).collect(Collectors.toList());
            var promotionRes = promotionClient.GetActivityBatchByIDList(new GetActivityBatchByIDRequest(promotionIDs));
            if (promotionRes.getCode() == 1 && !CollectionUtils.isEmpty(promotionRes.getData())) {
                detailResponse.getRecommendActivityList().forEach(item -> {
                    var promotion = promotionRes.getData().stream().filter(x -> x.ID == item.getId()).findFirst().orElse(null);
                    if (promotion != null) {
                        item.setPhoto(promotion.Photo);
                        item.setName(promotion.Name);
                        item.setSignStartTime(promotion.getSignStartTime());
                        item.setSignEndTime(promotion.getSignEndTime());
                        item.setStartTime(promotion.getStartTime());
                        item.setEndTime(promotion.getEndTime());
                        item.setSubTitle(promotion.SubTitle);
                        item.setState(promotion.State);
                    }
                });
            }
        }
        //endregion
        //查 推荐商户
        if(!CollectionUtils.isEmpty(shopInfo.getRecommendShopList())){
            var shopIDs = shopInfo.getRecommendShopList().stream().map(x -> x.getId()).collect(Collectors.toList());
//            var shopRes = shopInfoRepository.qryShopList(request.getMallID(), shopIDs);
//            if (!CollectionUtils.isEmpty(shopRes)) {
//                detailResponse.getRecommendShopList().forEach(item -> {
//                    var shop = shopRes.stream().filter(x -> x.getShopID().equals(item.getId())).findFirst().orElse(null);
//                    if (shop != null) {
//                        item.setImage(shop.getLogo());
//                        item.setName(shop.getShopName());
//                    }
//                });
//            }
            var shopRes = mallClient.GetShopListByIDs(new GetShopListByIDsRequest(request.getMallID(), shopIDs));
            if(shopRes.getCode() == 1 && shopRes.getData() != null){
                if (!CollectionUtils.isEmpty(shopRes.getData().ShopList)) {
                    detailResponse.getRecommendShopList().forEach(item -> {
                        var shop = shopRes.getData().ShopList.stream().filter(x -> x.ShopID == item.getId()).findFirst().orElse(null);
                        if (shop != null) {
                            item.setImage(shop.Logo);
                            item.setName(shop.Name);
                        }
                    });
                }
            }
        }
        //处理楼层信息
        if(shopInfo.getFloorID() != null && shopInfo.getFloorID() == 0 && StringUtils.isEmpty(shopInfo.getFloorName())){
            detailResponse.setFloorID(null);
        }
        return detailResponse;
    }

    public List<GetSearchConfigResponse> getSearchConfig(BaseMallIDRequest request) {

        var config = shopThemeImageTagRepository.getSearchConfig(request.getMallID());
        if (config == null) {
            throw new BizException(0, "未找到配置信息");
        }
        List<GetSearchConfigResponse> result = ModelConverterUtil.toVos(config, GetSearchConfigResponse.class);

        return result;

    }


    public List<GetShopByRuleNoModel.GetCouponShopModel> getShopByCVRID(GetShopByRuleNoRequest request) {

        var config = rewardInfoRepository.getRewardInfo(request.getMallID(), request.getRuleNo());
        if (config == null || config.getCouponInfo() == null) {
            throw new BizException(0, "未找到配置信息");
        }
        var requestModel = new GetShopByCouponIDParam();
        requestModel.MallID = request.getMallID();
        requestModel.CVRID = config.getCouponInfo().getRuleID();
        var couponRes = couponClient.GetShopByCVRID(requestModel);
        if(couponRes.getCode() != 1 || couponRes.getData() == null){
            throw new BizException(0, "未找到配置信息");
        }
        List<GetShopByRuleNoModel.GetCouponShopModel> result = new ArrayList<>();
        if(!CollectionUtils.isEmpty(couponRes.getData())){
            for (var shopModel : couponRes.getData()) {
                if(!CollectionUtils.isEmpty(shopModel.getShopList())){
                    var couponShop = ModelConverterUtil.toVos(shopModel.getShopList(), GetShopByRuleNoModel.GetCouponShopModel.class);
                    result.addAll(couponShop);
                }
            }
        }
        return result;

    }


    public List<GetShopByRuleNoModel> getShopByCVRIDV2(GetShopByRuleNoRequest request) {

        var config = rewardInfoRepository.getRewardInfo(request.getMallID(), request.getRuleNo());
        if (config == null || config.getCouponInfo() == null) {
            throw new BizException(0, "未找到配置信息");
        }
        var requestModel = new GetShopByCouponIDParam();
        requestModel.MallID = request.getMallID();
        requestModel.CVRID = config.getCouponInfo().getRuleID();
        var couponRes = couponClient.GetShopByCVRID(requestModel);
        if(couponRes.getCode() != 1 || couponRes.getData() == null){
            throw new BizException(0, "未找到配置信息");
        }
        var couponShopResult = ModelConverterUtil.toVos(couponRes.getData(), GetShopByRuleNoModel.class);

        return couponShopResult;

    }


    //region 判断是否有消费
    public BizResult<Boolean> getHasConsumeByUserID(@RequestBody HasConsumeByUserIDRequest request){
        if(request.getMallID()<=0){
            return new BizResult<>(0,"商场Id不存在");
        }
        if(request.getUserId()<=0){
            return new BizResult<>(0,"用户Id不存在");
        }
        if(request.getStartTime()==null){
            return new BizResult<>(0,"开始时间不能为空");
        }
        if(request.getEndTime()==null){
            return new BizResult<>(0,"结束时间不能为空");
        }
        GetConsumeBonusListRequest getConsumeBonusListRequest=new GetConsumeBonusListRequest();
        getConsumeBonusListRequest.setMallId(request.getMallID());
        getConsumeBonusListRequest.setUserId(request.getUserId());
        getConsumeBonusListRequest.setConsumeEndTime(request.getEndTime());
        getConsumeBonusListRequest.setConsumeStartTime(request.getStartTime());
        getConsumeBonusListRequest.setPageSize(1);
        getConsumeBonusListRequest.setPagingId(0);
        var res=clientUser.GetConsumeBonusList(getConsumeBonusListRequest);
        if(res.getCode()!=1){
            return new BizResult<>(res.getCode(),res.getMessage());
        }
        if(res.getData()==null){
            return new BizResult<>(0,"返回值异常");
        }
        return  new BizResult<>(res.getData().getCount()>0);
    }
    //endregion


    //region 奖赏列表
    public GetRewardItemResponse getRewardList(GetRewardListByTypeRequest request) {
        //不分非会员参与、不分卡级、不分积分、分小程序隐藏、兑换时间、分限定Mall；
        GetRewardItemResponse result = new GetRewardItemResponse();
        Criteria criteria = Criteria.where("SmallProgramHiding").ne(1).and("StatusCode").is(100000001).and(DBConsts.MAll_ID).is(request.getMallID());
//        if(request.getRewardType() != null && request.getRewardType() > 0){
//            criteria.and("RewardType").is(request.getRewardType());
//        }
        if(request.getRewardUse() != null && request.getRewardUse() > 0){
            criteria.and("RewardUse").is(request.getRewardUse());
        }
        if(!CollectionUtils.isEmpty(request.getRewardDetailTypeName())){
            criteria.and("RewardDetailTypeName").elemMatch(new Criteria().in(request.getRewardDetailTypeName()));
        }
        LocalDateTime nowDate = LocalDateTime.now();
        Criteria endTime = Criteria.where("RedempEndDate").gte(nowDate);
        Criteria startTime = Criteria.where("RedempBeginDate").lte(nowDate);

        if(request.getMainMall() != null && request.getMainMall() > 0){
            //homeMall商场
            Criteria homeMall = null;
            //非homeMall 商场
            Criteria unHomeMall = null;
            if(request.getMallID() == request.getMainMall().longValue()){
                homeMall = Criteria.where("DiscountAvailableStore").is(100000000);//.and(DBConsts.MAll_ID).is(request.getMallID());
//                unHomeMall = Criteria.where("DiscountAvailableStore").ne(100000001);//.and(DBConsts.MAll_ID).is(request.getMallID());
            }else{
//                homeMall = Criteria.where("DiscountAvailableStore").ne(100000000);//.and(DBConsts.MAll_ID).is(request.getMallID());
                unHomeMall = Criteria.where("DiscountAvailableStore").is(100000001);//.and(DBConsts.MAll_ID).is(request.getMallID());
            }

            //所有商场
            Criteria allMall = Criteria.where("DiscountAvailableStore").is(100000002);//.and(DBConsts.MAll_ID).is(request.getMallID());
            //指定商场
            Criteria designatedMall = Criteria.where("DiscountAvailableStore").is(100000003);//.and(DBConsts.MAll_ID).is(request.getMallID());

            List<GetHLHomeMallRes> resList = new ArrayList<>();

            var homeMallConfig = customExtConfigClient.GetMallExtentionConfig(
                    new GetMallExtentionConfigRequest("Custom_HL_CommonConfig", request.getMallID()));
            if (homeMallConfig.getCode() != 1 || homeMallConfig.getData() == null) {

                homeMallConfig = customExtConfigClient.GetMallExtentionConfig(
                        new GetMallExtentionConfigRequest("Custom_HL_CommonConfig", 10000L));
            }

            if (homeMallConfig.getCode() == 1 && homeMallConfig.getData() != null && StringUtils.isNotEmpty(homeMallConfig.getData().getConfigValue())) {
                var mallConfig = com.jd.mallcoo.framework.utils.JsonUtil.parseObject(homeMallConfig.getData().getConfigValue(), GetHLHomeMallRes.class);

                var mainMall = mallConfig.getHengLongGroup().stream().filter(x-> x.getMallID() == request.getMainMall().intValue()).findFirst().orElse(null);
                if(mainMall != null){
                    designatedMall.and("DesignatedMallList").is(mainMall.getMallCode());
                }
            }

            List<Criteria> criteriaList = new ArrayList<>();
            if(homeMall != null) criteriaList.add(homeMall);
            if(unHomeMall != null) criteriaList.add(unHomeMall);
            criteriaList.add(allMall);
            criteriaList.add(designatedMall);
            Criteria orCriteria = new Criteria().orOperator(criteriaList);
            criteria.andOperator(endTime, startTime, orCriteria);

        }else{
//            criteria.and(DBConsts.MAll_ID).is(request.getMallID());
            criteria.andOperator(endTime, startTime);
        }

        ISortFunction sort = x->x.with(Sort.by(Sort.Direction.DESC, "RequestPointsAmount")).with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

        Pager<HLRewardInfo> pageInfo =  rewardInfoRepository.getPage(request.getPageIndex(), request.getPageSize(), criteria, HLRewardInfo.class, sort, null);
        if(pageInfo != null && pageInfo.getData() != null){
            result.setRecordCount(pageInfo.getTotalCount());
            List<GetRewardItemResponse.RewardListItem> rewardListItems = new ArrayList<>();
            for (HLRewardInfo item : pageInfo.getData()) {
                GetRewardItemResponse.RewardListItem rewardItem = ModelConverterUtil.toVo(item, GetRewardItemResponse.RewardListItem.class);
                rewardListItems.add(rewardItem);
            }
            result.setRewardList(rewardListItems);
        }
        return result;
    }
    //endregion

    public Integer getMyCouponCount(GetMyCouponCountRequest request) {
        if(request.getShopID() != null){
            request.setShopIDList(new ArrayList<>() {
                {
                    add(request.getShopID());
                }});
        }else{
            request.setSearchType(1);
        }
        if(!CollectionUtils.isEmpty(request.getShopIDList())){
            request.setSearchType(2);
            request.setVerification(3);
        }

        var giftCoupons = clientCoupon.getMyCouponList(new GetMyCouponListParam() {{
            MallID = request.getMallID();
            UserID = request.getUserId();
            SearchType = request.getSearchType();//查询类别
            Verification = request.getVerification();
            MinID = 0L;
            PageSize = 200;
            PlatformTypeList = request.getPlatformTypeList();
            JoinShopIDList = request.getShopIDList();
        }});

        if (giftCoupons.getCode() == 1 && giftCoupons.getData() != null){
            return giftCoupons.getData().size();
        }
        throw new BizException(0, "未找到可用券信息");
    }

    //region Home Mall

    /**
     * 恒隆商场列表
     */
    public List<GetHLHomeMallRes.HengLongGroup> GetMallList(BaseMallIDRequest request) {

        var homeMallConfig = customExtConfigClient.GetMallExtentionConfig(
                new GetMallExtentionConfigRequest("Custom_HL_CommonConfig", 10000L));

        if (homeMallConfig.getCode() == 1 && homeMallConfig.getData() != null && StringUtils.isNotEmpty(homeMallConfig.getData().getConfigValue())) {
            GetHLHomeMallRes mallConfig = com.jd.mallcoo.framework.utils.JsonUtil.parseObject(homeMallConfig.getData().getConfigValue(), GetHLHomeMallRes.class);

            return  mallConfig.getHengLongGroup();
        }

        return null;
    }


    /**
     * 申请会籍变更
     */
    public BizResult<String> applyMembershipChange(ApplyMembershipChangeRequest request)
    {
        if(request.getMallID()<=0){
            return BizResultUtil.fail(0,"商场Id不存在");
        }
        request.setUserId(LoginUtil.getUserId());
        if(request.getUserId()<=0){
            return BizResultUtil.fail(0,"用户Id不存在");
        }
        if(request.getTargetMallId()<= 0 || StringUtils.isEmpty(request.getTargetMallCode())){
            return BizResultUtil.fail(0,"目标商场参数异常");
        }

        //查询用户信息
        var userInfo = getCurrUser(request, true);

        var trdRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("ApplyMembershipChange");
            setArgs(new ArrayList<>() {{
                add(String.valueOf(request.getLangId()));
                add(String.valueOf(request.getPhoneCountryCode()));
                add(userInfo.Mobile);
                add(request.getTargetMallCode());
            }});
        }});
        if (trdRes.getCode() != 1 || trdRes.getData() == null){
            throw new BizException(trdRes.getCode(), trdRes.getMessage());
        }

        HLMembershipChangeHistory info = HLMembershipChangeHistory.CreateEntity(HLMembershipChangeHistory.class);
        info.setMallid(request.getMallID());
        info.setApplyId(trdRes.getData());
        info.setTargetMallId(request.getTargetMallId());
        info.setTargetMallCode(request.getTargetMallCode());
        info.setUserId(request.getUserId());
        info.setMobile(userInfo.Mobile);
        info.setAuditStatus(1); //待审批
        membershipChangeRepository.saveEntity(info);

        return BizResultUtil.success(trdRes.getData());
    }



    /**
     * 查询会籍变更记录列表
     */
    public BizResult<List<MembershipChangeHistoryDto>> getMembershipChangeHistory(GetMembershipChangeHistoryRequest request)
    {
        if(request.getMallID()<=0){
            return BizResultUtil.fail(0,"商场Id不存在");
        }
        request.setUserId(LoginUtil.getUserId());
        if(request.getUserId()<=0){
            return BizResultUtil.fail(0,"用户Id不存在");
        }

        //查询用户信息
        var userInfo = getCurrUser(request, true);

        var trdRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("GetMembershipChangeHistory");
            setArgs(new ArrayList<>() {{
                add(String.valueOf(request.getLangId()));
                add(String.valueOf(request.getPhoneCountryCode()));
                add(userInfo.Mobile);
                add(StringUtils.isEmpty(request.getBeginDate())?"":request.getBeginDate());
                add(StringUtils.isEmpty(request.getEndDate())?"":request.getEndDate());
                add(request.getPageIndex()>0? String.valueOf(request.getPageIndex()) : "");
                add(request.getPageSize()>0? String.valueOf(request.getPageSize()) : "");
            }});
        }});
        if (trdRes.getCode() != 1 || trdRes.getData() == null){
            throw new BizException(trdRes.getCode(), trdRes.getMessage());
        }
        List<MembershipChangeHistoryDto> trdResData = trdRes.getFormatDataList(MembershipChangeHistoryDto.class);

        return BizResultUtil.success(trdResData);
    }


    /**
     * 查询会籍变更信息
     */
    public BizResult<MembershipChangeInfoDto> getMembershipChangeInfo(GetMembershipChangeInfoRequest request)
    {
        if(request.getMallID()<=0){
            return BizResultUtil.fail(0,"商场Id不存在");
        }
        request.setUserId(LoginUtil.getUserId());
        if(request.getUserId()<=0){
            return BizResultUtil.fail(0,"用户Id不存在");
        }
        if(StringUtils.isEmpty(request.getApplyId())){
            //查询当前最近的一次 审批通过 的变更记录
            Criteria whereOrder = Criteria.where("UserId").is(request.getUserId()).and("AuditStatus").in(1,2,4); //(DBConsts.MAll_ID).is(request.getMallID()) //会籍变更查询，不分商场
            ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
            HLMembershipChangeHistory order = membershipChangeRepository.queryOne(whereOrder, sortFunction);
            if(order == null){
                return BizResultUtil.success(null);
            }
            request.setApplyId(order.getApplyId());
        }
        //查询用户信息
        var userInfo = getCurrUser(request, true);

        var trdRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("GetMembershipChangeInfo");
            setArgs(new ArrayList<>() {{
                add(String.valueOf(request.getLangId()));
                add(String.valueOf(request.getPhoneCountryCode()));
                add(userInfo.Mobile);
                add(request.getApplyId());
            }});
        }});
        if (trdRes.getCode() != 1 || trdRes.getData() == null){
            throw new BizException(trdRes.getCode(), trdRes.getMessage());
        }
        MembershipChangeInfoDto trdResData = trdRes.getFormatData(MembershipChangeInfoDto.class);

        Criteria whereOrder = Criteria.where("UserId").is(request.getUserId()).and("ApplyId").is(request.getApplyId());
        HLMembershipChangeHistory entity = membershipChangeRepository.queryOne(whereOrder);
        if(entity != null){
            HLMembershipChangeHistory dbEntity = entity.CreateEntity();
            dbEntity.setApplyTime(trdResData.getApplyTime());
            dbEntity.setAuditStatus(trdResData.getAuditStatus());
            dbEntity.setExecuteTime(trdResData.getExecuteTime());
            dbEntity.setExecuteStatus(trdResData.getExecuteStatus());
            dbEntity.setMallCode(trdResData.getMallId());
            dbEntity.setMallName(trdResData.getMallName());
            dbEntity.setTargetMallName(trdResData.getTargetMallName());
            membershipChangeRepository.updateById(dbEntity);
        }

        return BizResultUtil.success(trdResData);
    }

    //endregion

    //region 优惠券

    /**
     * 分页查询优惠券列表（恒隆 GetCoupons）
     */
    public BizResult<List<GetCouponsResponse.CouponItem>> getCoupons(GetCouponsRequest request) {
        if (request.getMallID() <= 0) {
            return BizResultUtil.fail(0, "商场Id不存在");
        }
        request.setUserId(LoginUtil.getUserId());
        if (request.getUserId() <= 0) {
            return BizResultUtil.fail(0, "用户Id不存在");
        }

        //查询用户信息，回填手机号
        var userInfo = getCurrUser(request, true);
        if (StringUtils.isBlank(request.getMobileNumber())) {
            request.setMobileNumber(userInfo.Mobile);
        }

        // 入参券类型转换：mallcoo 券类型 → 第三方券类型
        if (StringUtils.isNotBlank(request.getCouponModelType())) {
            try {
                Integer mallcooType = Integer.valueOf(request.getCouponModelType().trim());
                Integer trdType = mapCouponTypeToThirdParty(mallcooType);
                if (trdType != null) {
                    request.setCouponModelType(String.valueOf(trdType));
                }
            } catch (NumberFormatException ignored) {
                // 非数字券类型不转换，保持原值透传
            }
        }

        // 券状态桥接：host-api 入参 couponStatus（猫酷枚举 3可使用/1已使用/2已过期）
        // 原值透传给 C# GetCouponsPara.MallCooStatus，由 C# 侧转换为恒隆枚举 0/1/2
        request.setMallCooStatus(request.getCouponStatus());

        var trdRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("GetCoupons");
            setArgs(new ArrayList<>() {{
                add(JsonUtil.obj2String(request));
            }});
        }});
        if (trdRes.getCode() != 1 || trdRes.getData() == null) {
            throw new BizException(trdRes.getCode(), trdRes.getMessage());
        }
        GetCouponsDto trdResData = trdRes.getFormatData(GetCouponsDto.class);

        // 将 C# 原始返回结构映射为前端目标返回结构
        GetCouponsResponse response = mapCoupons(trdResData);
        return BizResultUtil.success(response.getCoupons());
    }

    /**
     * 券类型枚举差异映射：原始 CouponModelType → 前端目标 Type。
     * <p>原始：1代金券 2折扣券 3礼品兑换券 4停车券 5第三方礼品券
     * → 目标：1代金券 2折扣券 3兑换券 5停车券 15第三方礼品券</p>
     *
     * @param srcType 原始券类型，null 返回 null
     * @return 目标券类型，无法识别返回 null
     */
    private Integer mapCouponType(Integer srcType) {
        if (srcType == null) {
            return null;
        }
        switch (srcType) {
            case 1: return 1;   // 代金券
            case 2: return 2;   // 折扣券
            case 3: return 3;   // 礼品兑换券 → 兑换券
            case 4: return 5;   // 停车券
            case 5: return 15;  // 第三方礼品券
            default: return null; // 无法识别
        }
    }

    /**
     * 券类型枚举差异映射（反向）：mallcoo 目标 Type → 第三方原始 CouponModelType。
     * <p>mallcoo：1代金券 2折扣券 3兑换券 5停车券 15第三方礼品券
     * → 第三方：1代金券 2折扣券 3礼品兑换券 4停车券 5第三方礼品券</p>
     *
     * @param mallcooType mallcoo 券类型，null 返回 null
     * @return 第三方原始券类型，无法识别返回 null
     */
    private Integer mapCouponTypeToThirdParty(Integer mallcooType) {
        if (mallcooType == null) {
            return null;
        }
        switch (mallcooType) {
            case 1: return 1;   // 代金券
            case 2: return 2;   // 折扣券
            case 3: return 3;   // 兑换券 → 礼品兑换券
            case 5: return 4;   // 停车券
            case 15: return 5;  // 第三方礼品券
            default: return null; // 无法识别
        }
    }

    /**
     * 券使用状态枚举差异映射：原始 Status → 前端目标 UseState。
     * <p>原始：0已领取未使用 1已使用 2已失效 3已取消 4无效 5已退回
     * → 目标：0无意义 1已使用 2已过期 3未使用 5领取撤销(券作废) 6废弃</p>
     *
     * @param srcState 原始券使用状态，null 返回 null
     * @return 目标券使用状态，无法识别返回 null
     */
    private Integer mapCouponUseState(Integer srcState) {
        if (srcState == null) {
            return null;
        }
        switch (srcState) {
            case 0: return 3;   // 已领取未使用 → 未使用
            case 1: return 1;   // 已使用
            case 2: return 2;   // 已失效 → 已过期
            case 3: return 5;   // 已取消 → 领取撤销(券作废)
            case 4: return 6;   // 无效 → 废弃
            case 5: return 5;   // 已退回 → 领取撤销(券作废)
            default: return null; // 无法识别
        }
    }

    /**
     * 将 C# 原始优惠券返回结构 {@link GetCouponsDto} 映射为前端目标结构 {@link GetCouponsResponse}。
     * <p>映射规则：CouponCode→VCode 并拼接 CodeUrl，CouponModelName→Name，CouponModelType→Type，
     * EffectBeginTime→EnableTime，EffectEndTime→OverdueTime，CouponThumbnailUrl→LogoList（单值包成单元素列表），
     * Status→UseState；停车券优惠按 ParkingFeeType 拆分，减免时长(1)→InsteadTime，减免金额(2)→InsteadMoney，
     * ParkingFeeType 同名透传（减免时长 parkingFeeValue 单位为小时，映射为分钟制 InsteadTime 时需 ×60）；未被重命名的原始字段（CouponId/MemberCode/CouponQrCodeContent/DiscountValueDesc/
     * CouponDiscountDetails/CouponUsageInstructions/UseConditionsType/UseConditionsAmount/TimeDesc 等）同名透传；
     * 其余无来源字段保持 null。</p>
     */
    private GetCouponsResponse mapCoupons(GetCouponsDto dto) {
        GetCouponsResponse resp = new GetCouponsResponse();
        if (dto == null) {
            return resp;
        }
        resp.setReturnCode(dto.getReturnCode());
        resp.setReturnMessage(dto.getReturnMessage());
        resp.setReturnTime(dto.getReturnTime());
        resp.setRecordCount(dto.getRecordCount());

        if (CollectionUtils.isEmpty(dto.getCoupons())) {
            return resp;
        }
        List<GetCouponsResponse.CouponItem> items = dto.getCoupons().stream()
                .filter(java.util.Objects::nonNull)
                .map(src -> {
                    GetCouponsResponse.CouponItem item = new GetCouponsResponse.CouponItem();
                    // 名称/类型（重命名映射）
                    item.setName(src.getCouponModelName());           // CouponModelName → Name
                    item.setType(mapCouponType(src.getCouponModelType())); // CouponModelType → Type（枚举差异映射）
                    // 停车券优惠类型（同名透传，供前端判断优惠类型）
                    item.setParkingFeeType(src.getParkingFeeType());
                    // 停车券优惠值按类型拆分：减免时长(1)→InsteadTime，减免金额(2)→InsteadMoney
                    Integer parkingFeeType = src.getParkingFeeType();
                    java.math.BigDecimal parkingFeeValue = src.getParkingFeeValue();
                    if (parkingFeeType != null && parkingFeeValue != null) {
                        switch (parkingFeeType) {
                            case 1: // 减免时长 → InsteadTime（parkingFeeValue 单位为小时，InsteadTime 单位为分钟，需 ×60 换算）
                                item.setInsteadTime(parkingFeeValue.multiply(java.math.BigDecimal.valueOf(60)).intValue());
                                break;
                            case 2: // 减免金额 → InsteadMoney
                                item.setInsteadMoney(parkingFeeValue);
                                break;
                            default:
                                break;
                        }
                    }
                    // 有效期（重命名映射）
                    item.setEnableTime(src.getEffectBeginTime());     // EffectBeginTime → EnableTime
                    item.setOverdueTime(src.getEffectEndTime());      // EffectEndTime   → OverdueTime
                    // 券码 → VCode，并拼接 CodeUrl
                    String vCode = src.getCouponCode();
                    item.setVCode(vCode);
                    if (StringUtils.isNotBlank(vCode)) {
                        item.setCodeUrl("service/CreateQrCode?code=" + vCode + "&w=288&h=288");
                    }
                    // 状态（枚举差异映射）
                    item.setUseState(mapCouponUseState(src.getStatus())); // Status → UseState（枚举差异映射）
                    // LogoList（CouponThumbnailUrl 单值包成单元素列表；null/空保持 null）
                    if (StringUtils.isNotBlank(src.getCouponThumbnailUrl())) {
                        item.setLogoList(java.util.Collections.singletonList(src.getCouponThumbnailUrl()));
                    }
                    // 原始字段（同名透传，不做重命名映射）
                    item.setCouponId(src.getCouponId());
                    item.setMemberCode(src.getMemberCode());
                    item.setCouponQrCodeContent(src.getCouponQrCodeContent());
                    item.setDiscountValueDesc(src.getDiscountValueDesc());
                    item.setCouponDiscountDetails(src.getCouponDiscountDetails());
                    item.setCouponUsageInstructions(src.getCouponUsageInstructions());
                    item.setUseConditionsType(src.getUseConditionsType());
                    item.setUseConditionsAmount(src.getUseConditionsAmount());
                    item.setTimeDesc(src.getTimeDesc());
                    // 其余字段原始无来源，保持 null
                    return item;
                })
                .collect(java.util.stream.Collectors.toList());
        resp.setCoupons(items);
        return resp;
    }

    /**
     * 券核销（恒隆 RedeemCoupon）
     */
    public BizResult<Boolean> redeemCoupon(RedeemCouponRequest request) {
        if (request.getMallID() <= 0) {
            return BizResultUtil.fail(0, "商场Id不存在");
        }
        request.setUserId(LoginUtil.getUserId());
        if (request.getUserId() <= 0) {
            return BizResultUtil.fail(0, "用户Id不存在");
        }
        if (StringUtils.isBlank(request.getCouponCode()) || StringUtils.isBlank(request.getTenantId())) {
            return BizResultUtil.fail(0, "券码或核销门店参数异常");
        }

        //查询用户信息，回填手机号
        var userInfo = getCurrUser(request, true);
        if (StringUtils.isBlank(request.getMobileNumber())) {
            request.setMobileNumber(userInfo.Mobile);
        }

        var trdRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("RedeemCoupon");
            setArgs(new ArrayList<>() {{
                add(JsonUtil.obj2String(request));
            }});
        }});
        if (trdRes.getCode() != 1 || trdRes.getData() == null) {
            throw new BizException(trdRes.getCode(), trdRes.getMessage());
        }
        return BizResultUtil.success(true);
    }

    /**
     * 券核销通知（订阅券核销事件）
     * 接收猫酷券核销 MQ 通知，将核销信息通过 trdApiClient.AnyMallCard-RedeemCoupon 通知第三方。
     */
    public BizResult useCoupon(MQUseCouponRequest request) {
        //仅第三方券码才同步第三方
        if (request.IsThirdVCode == null || !request.IsThirdVCode) {
            return new BizResult(1, "非第三方券码，忽略");
        }
        if (request.MallID <= 0 || request.UserID <= 0) {
            return BizResultUtil.fail(0, "商场Id或用户Id不存在");
        }
        if (StringUtils.isBlank(request.VCode)) {
            return BizResultUtil.fail(0, "券码为空");
        }

        //券码前三位为957时，去掉前5位得到真实第三方券码
        String realVCode = request.VCode;
        if (realVCode.startsWith("957") && realVCode.length() > 5) {
            realVCode = realVCode.substring(5);
        }

        //查询用户信息，回填手机号
        var userData = clientUser.getUser(new GetUserRequest(request.MallID, request.UserID));
        if (userData.getCode() != 1 || userData.getData() == null) {
            throw new BizException(userData.getCode(), userData.getMessage());
        }

        RedeemCouponRequest redeemRequest = new RedeemCouponRequest();
        redeemRequest.setMallID(request.MallID);
        redeemRequest.setUserId(request.UserID);
        redeemRequest.setMobileNumber(userData.getData().getMobile());
        redeemRequest.setCouponCode(realVCode);
        redeemRequest.setTenantId(String.valueOf(request.OperatorShopID));
//        redeemRequest.setTransactionNo(request.BussinessID);

        var trdRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.MallID);
            setMethod("RedeemCoupon");
            setArgs(new ArrayList<>() {{
                add(JsonUtil.obj2String(redeemRequest));
            }});
        }});
        if (trdRes.getCode() != 1 || trdRes.getData() == null) {
            throw new BizException(trdRes.getCode(), trdRes.getMessage());
        }
        return BizResultUtil.success(true);
    }

    //endregion
}

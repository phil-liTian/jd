package com.jd.mallcoo.mall.dao;

import com.jd.mallcoo.mall.pojo.Promotion;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Date;
import java.util.List;
import java.util.stream.Collectors;

@Component
public class PromotionDao {

    private static final int PROMOTION_USED_FOR_TYPE_ACTIVITY = 1;
    private static final String ID = "_id";
    private static final String MALL_ID = "MallID";
    private static final String MALL_NAME = "MallName";
    private static final String USED_FOR_TYPE = "UsedForType";
    private static final String CATEGORY_ID = "CategoryID";
    private static final String CATEGORY_NAME = "CategoryName";
    private static final String SUB_CATEGORY_ID = "SubCategoryID";
    private static final String SUB_CATEGORY_NAME = "SubCategoryName";
    private static final String NAME = "Name";
    private static final String SUB_TITLE = "SubTitle";
    private static final String PACT = "Pact";
    private static final String START_TIME = "StartTime";
    private static final String END_TIME = "EndTime";
    private static final String SHOW_START_TIME = "ShowStartTime";
    private static final String SHOW_END_TIME = "ShowEndTime";
    private static final String PUBLISH_START_TIME = "PublishStartTime";
    private static final String PUBLISH_END_TIME = "PublishEndTime";
    private static final String RANK = "Rank";
    private static final String IS_NEED_SIGN = "IsNeedSign";
    private static final String SIGN_START_TIME = "SignStartTime";
    private static final String SIGN_END_TIME = "SignEndTime";
    private static final String IS_AUDIT = "IsAudit";
    private static final String IS_BIND_MOBILE = "IsBindMobile";
    private static final String NO_PASS_TIME = "NoPassTime";
    private static final String IS_HIDE_SIGN_COUNT = "IsHideSignCount";
    private static final String IS_WRITE_RI = "IsWriteRI";
    private static final String IS_NEED_CARD_TYPE = "IsNeedCardType";
    private static final String IS_ALL_CARD_TYPE = "IsAllCardType";
    private static final String MALL_CARD_TYPE_ID_LIST = "MallCardTypeIDList";
    private static final String IS_INCLUDE_VIP_CARD = "IsIncludeVipCard";
    private static final String VIP_CARD_TYPE_ID_LIST = "VipCardTypeIDList";
    private static final String VIP_CARD_TYPE_NAME = "VipCardTypeName";
    private static final String MALL_CARD_TYPE_NAME = "MallCardTypeName";
    private static final String TOTAL_COUNT_LIMIT = "TotalCountLimit";
    private static final String TOTAL_SIGN_COUNT = "TotalSignCount";
    private static final String IS_SIGN_LIMIT = "IsSignLimit";
    private static final String SIGN_LIMIT_COUNT = "SignLimitCount";
    private static final String SINGLE_SIGN_COUNT = "SingleSignCount";
    private static final String PHOTO = "Photo";
    private static final String PHOTO_FOR_LIST = "PhotoForList";
    private static final String MID_PHOTO_FOR_LIST = "MidPhotoForList";
    private static final String ARTICLE_LIST = "ArticleList";
    private static final String ARTICLE = "Article";
    private static final String NOT_SHOW_IN_LIST = "NotShowInList";
    private static final String CAN_WEIXIN_SHARE = "CanWeixinShare";
    private static final String WEIXIN_RELAY = "WeixinRelay";
    private static final String SHARE_COUNT = "ShareCount";
    private static final String SHARE_BONUS = "ShareBonus";
    private static final String MAX_SHARE_BONUS = "MaxShareBonus";
    private static final String REWARD_PLAN_LIST = "RewardPlanList";
    private static final String COUPON_SYS_TYPE = "CouponSysType";
    private static final String IS_SHOW_LEFT_COUPON_COUNT = "IsShowLeftCouponCount";
    private static final String MEMBER_LIMIT = "MemberLimit";
    private static final String IS_GIFT_PACKAGE = "IsGiftPackage";
    private static final String P_SINGLE_FIELD_LIST = "PSingleFieldList";
    private static final String IS_MULTI_SESSION = "IsMultiSession";
    private static final String SESSION_TYPE = "SessionType";
    private static final String MULTI_SESSION_TYPE = "MultiSessionType";
    private static final String TIME_STAMP = "TimeStamp";
    private static final String IS_NEED_FEE = "IsNeedFee";
    private static final String IS_HIDE_FEE_TIP = "IsHideFeeTip";
    private static final String PAY_TYPE = "PayType";
    private static final String TOTAL_AMOUNT = "TotalAmount";
    private static final String PAY_AMOUNT = "PayAmount";
    private static final String IS_DEDUCTION_BONUS = "IsDeductionBonus";
    private static final String DEDUCTION_BONUS = "DeductionBonus";
    private static final String MEMBER_BENEFIT_LIST = "MemberBenefitList";
    private static final String VERSION = "Version";
    private static final String STATUS = "Status";
    private static final String CREATE_TIME = "CreateTime";
    private static final String CREATOR_ID = "CreatorID";
    private static final String CREATOR = "Creator";
    private static final String UPDATE_TIME = "UpdateTime";
    private static final String UPDATOR_ID = "UpdatorID";
    private static final String UPDATOR = "Updator";
    private static final String COMPAGE_ID = "CommpageID";
    private static final String IS_JOIN_DISCOUNT = "IsJoinDiscount";
    private static final String IS_ANTI_BRUSHING = "IsAntiBrushing";
    private static final String IS_SUPPORT_REFUND = "IsSupportRefund";
    private static final String REFUND_DATE_TYPE = "RefundDateType";
    private static final String COUNT_DOWN_HOUR = "CountDownHour";
    private static final String IS_REFUND_AUDIT = "IsRefundAudit";
    private static final String IS_AUTOMATIC_AUDIT = "IsAutomaticAudit";
    private static final String IS_OPEN_REAL_NAME = "IsOpenRealName";
    private static final String IS_REGISTER_BY_PERSON_TIME = "IsRegisterByPersonTime";
    private static final String IS_SUPPORT_SHARE = "IsSupportShare";
    private static final String APPLET_RELAY = "AppletRelay";
    private static final String IS_MERCHANT_CREATION = "IsMerchantCreation";
    private static final String SHOP_ID = "ShopID";
    private static final String SHOP_NAME = "ShopName";
    private static final String IS_NEED_MERCHANT_REVIEW = "IsNeedMerchantReview";
    private static final String MERCHANT_REVIEW_STATUS = "MerchantReviewStatus";
    private static final String REJECT_REMARK = "RejectRemark";
    private static final String REJECT_REMARK_HISTORY = "RejectRemarkHistory";
    private static final String IS_AUTO_EXPIRED_REFUND = "IsAutoExpiredRefund";
    private static final String COUPON_RULE_ID = "CouponRuleID";
    private static final String VIDEO_URL = "VideoUrl";
    private static final String IS_USE_SCOPE = "IsUseScope";
    private static final String IS_OPEN_SCOPE = "IsOpenScope";
    private static final String COUPON_RULE_ID_LIST = "CouponRuleIdList";
    private static final String SCOPE_TYPE = "ScopeType";
    private static final String PROMOTION_COUPONS = "PromotionCoupons";
    private static final String SHOP_ID_LIST = "ShopIDList";

    @Autowired
    @Qualifier("mallMongoTemplate")
    private MongoTemplate mongoTemplate;

    public Promotion getById(Long id) {
        Query query = new Query(Criteria.where(ID).is(id));
        return mongoTemplate.findOne(query, Promotion.class);
    }

    public Promotion getById(Long id, String[] includes) {
        Query query = new Query(Criteria.where(ID).is(id));
        if (includes != null && includes.length > 0) {
            for (String include : includes) {
                query.fields().include(include);
            }
        }
        return mongoTemplate.findOne(query, Promotion.class);
    }

    public List<Promotion> findListByMallId(Long mallId) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId));
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return mongoTemplate.find(query, Promotion.class);
    }

    public List<Promotion> findListByMallIdAndStatus(Long mallId, Integer status) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId).and(STATUS).is(status));
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return mongoTemplate.find(query, Promotion.class);
    }

    public List<Promotion> findListByShopId(Long shopId) {
        Query query = new Query(Criteria.where(SHOP_ID).is(shopId));
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return mongoTemplate.find(query, Promotion.class);
    }

    public List<Promotion> findListByCategoryId(Long categoryId) {
        Query query = new Query(Criteria.where(CATEGORY_ID).is(categoryId));
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return mongoTemplate.find(query, Promotion.class);
    }

    public List<Promotion> findListByIds(List<Long> ids) {
        Query query = new Query(Criteria.where(ID).in(ids));
        return mongoTemplate.find(query, Promotion.class);
    }

    public List<Promotion> listAll() {
        Query query = new Query();
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return mongoTemplate.find(query, Promotion.class);
    }

    public long countByMallId(Long mallId) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId));
        return mongoTemplate.count(query, Promotion.class);
    }

    public long countByMallIdAndStatus(Long mallId, Integer status) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId).and(STATUS).is(status));
        return mongoTemplate.count(query, Promotion.class);
    }

    public long countByShopId(Long shopId) {
        Query query = new Query(Criteria.where(SHOP_ID).is(shopId));
        return mongoTemplate.count(query, Promotion.class);
    }

    public long countByCategoryId(Long categoryId) {
        Query query = new Query(Criteria.where(CATEGORY_ID).is(categoryId));
        return mongoTemplate.count(query, Promotion.class);
    }

    public boolean existsById(Long id) {
        Query query = new Query(Criteria.where(ID).is(id));
        return mongoTemplate.exists(query, Promotion.class);
    }

    public Promotion insert(Promotion promotion) {
        return mongoTemplate.insert(promotion);
    }

    public void insertBatch(List<Promotion> promotions) {
        mongoTemplate.insertAll(promotions);
    }

    public void update(Promotion promotion, String updater, Long updaterId) {
        Query query = new Query(Criteria.where(ID).is(promotion.getId()));
        Update update = new Update()
            .set(MALL_ID, promotion.getMallID())
            .set(MALL_NAME, promotion.getMallName())
            .set(USED_FOR_TYPE, promotion.getUsedForType())
            .set(CATEGORY_ID, promotion.getCategoryID())
            .set(CATEGORY_NAME, promotion.getCategoryName())
            .set(SUB_CATEGORY_ID, promotion.getSubCategoryID())
            .set(SUB_CATEGORY_NAME, promotion.getSubCategoryName())
            .set(NAME, promotion.getName())
            .set(SUB_TITLE, promotion.getSubTitle())
            .set(PACT, promotion.getPact())
            .set(START_TIME, promotion.getStartTime())
            .set(END_TIME, promotion.getEndTime())
            .set(SHOW_START_TIME, promotion.getShowStartTime())
            .set(SHOW_END_TIME, promotion.getShowEndTime())
            .set(PUBLISH_START_TIME, promotion.getPublishStartTime())
            .set(PUBLISH_END_TIME, promotion.getPublishEndTime())
            .set(RANK, promotion.getRank())
            .set(IS_NEED_SIGN, promotion.getIsNeedSign())
            .set(SIGN_START_TIME, promotion.getSignStartTime())
            .set(SIGN_END_TIME, promotion.getSignEndTime())
            .set(IS_AUDIT, promotion.getIsAudit())
            .set(IS_BIND_MOBILE, promotion.getIsBindMobile())
            .set(NO_PASS_TIME, promotion.getNoPassTime())
            .set(IS_HIDE_SIGN_COUNT, promotion.getIsHideSignCount())
            .set(IS_WRITE_RI, promotion.getIsWriteRI())
            .set(IS_NEED_CARD_TYPE, promotion.getIsNeedCardType())
            .set(IS_ALL_CARD_TYPE, promotion.getIsAllCardType())
            .set(MALL_CARD_TYPE_ID_LIST, promotion.getMallCardTypeIDList())
            .set(IS_INCLUDE_VIP_CARD, promotion.getIsIncludeVipCard())
            .set(VIP_CARD_TYPE_ID_LIST, promotion.getVipCardTypeIDList())
            .set(VIP_CARD_TYPE_NAME, promotion.getVipCardTypeName())
            .set(MALL_CARD_TYPE_NAME, promotion.getMallCardTypeName())
            .set(TOTAL_COUNT_LIMIT, promotion.getTotalCountLimit())
            .set(TOTAL_SIGN_COUNT, promotion.getTotalSignCount())
            .set(IS_SIGN_LIMIT, promotion.getIsSignLimit())
            .set(SIGN_LIMIT_COUNT, promotion.getSignLimitCount())
            .set(SINGLE_SIGN_COUNT, promotion.getSingleSignCount())
            .set(PHOTO, promotion.getPhoto())
            .set(PHOTO_FOR_LIST, promotion.getPhotoForList())
            .set(MID_PHOTO_FOR_LIST, promotion.getMidPhotoForList())
            .set(ARTICLE_LIST, promotion.getArticleList())
            .set(ARTICLE, promotion.getArticle())
            .set(NOT_SHOW_IN_LIST, promotion.getNotShowInList())
            .set(CAN_WEIXIN_SHARE, promotion.getCanWeixinShare())
            .set(WEIXIN_RELAY, promotion.getWeixinRelay())
            .set(SHARE_COUNT, promotion.getShareCount())
            .set(SHARE_BONUS, promotion.getShareBonus())
            .set(MAX_SHARE_BONUS, promotion.getMaxShareBonus())
            .set(REWARD_PLAN_LIST, promotion.getRewardPlanList())
            .set(COUPON_SYS_TYPE, promotion.getCouponSysType())
            .set(IS_SHOW_LEFT_COUPON_COUNT, promotion.getIsShowLeftCouponCount())
            .set(MEMBER_LIMIT, promotion.getMemberLimit())
            .set(IS_GIFT_PACKAGE, promotion.getIsGiftPackage())
            .set(P_SINGLE_FIELD_LIST, promotion.getPSingleFieldList())
            .set(IS_MULTI_SESSION, promotion.getIsMultiSession())
            .set(SESSION_TYPE, promotion.getSessionType())
            .set(MULTI_SESSION_TYPE, promotion.getMultiSessionType())
            .set(TIME_STAMP, promotion.getTimeStamp())
            .set(IS_NEED_FEE, promotion.getIsNeedFee())
            .set(IS_HIDE_FEE_TIP, promotion.getIsHideFeeTip())
            .set(PAY_TYPE, promotion.getPayType())
            .set(TOTAL_AMOUNT, promotion.getTotalAmount())
            .set(PAY_AMOUNT, promotion.getPayAmount())
            .set(IS_DEDUCTION_BONUS, promotion.getIsDeductionBonus())
            .set(DEDUCTION_BONUS, promotion.getDeductionBonus())
            .set(MEMBER_BENEFIT_LIST, promotion.getMemberBenefitList())
            .set(VERSION, promotion.getVersion())
            .set(STATUS, promotion.getStatus())
            .set(COMPAGE_ID, promotion.getCommpageID())
            .set(IS_JOIN_DISCOUNT, promotion.getIsJoinDiscount())
            .set(IS_ANTI_BRUSHING, promotion.getIsAntiBrushing())
            .set(IS_SUPPORT_REFUND, promotion.getIsSupportRefund())
            .set(REFUND_DATE_TYPE, promotion.getRefundDateType())
            .set(COUNT_DOWN_HOUR, promotion.getCountDownHour())
            .set(IS_REFUND_AUDIT, promotion.getIsRefundAudit())
            .set(IS_AUTOMATIC_AUDIT, promotion.getIsAutomaticAudit())
            .set(IS_OPEN_REAL_NAME, promotion.getIsOpenRealName())
            .set(IS_REGISTER_BY_PERSON_TIME, promotion.getIsRegisterByPersonTime())
            .set(IS_SUPPORT_SHARE, promotion.getIsSupportShare())
            .set(APPLET_RELAY, promotion.getAppletRelay())
            .set(IS_MERCHANT_CREATION, promotion.getIsMerchantCreation())
            .set(SHOP_ID, promotion.getShopID())
            .set(SHOP_NAME, promotion.getShopName())
            .set(IS_NEED_MERCHANT_REVIEW, promotion.getIsNeedMerchantReview())
            .set(MERCHANT_REVIEW_STATUS, promotion.getMerchantReviewStatus())
            .set(REJECT_REMARK, promotion.getRejectRemark())
            .set(REJECT_REMARK_HISTORY, promotion.getRejectRemarkHistory())
            .set(IS_AUTO_EXPIRED_REFUND, promotion.getIsAutoExpiredRefund())
            .set(COUPON_RULE_ID, promotion.getCouponRuleID())
            .set(VIDEO_URL, promotion.getVideoUrl())
            .set(IS_USE_SCOPE, promotion.getIsUseScope())
            .set(IS_OPEN_SCOPE, promotion.getIsOpenScope())
            .set(COUPON_RULE_ID_LIST, promotion.getCouponRuleIdList())
            .set(SCOPE_TYPE, promotion.getScopeType())
            .set(PROMOTION_COUPONS, promotion.getPromotionCoupons())
            .set(SHOP_ID_LIST, promotion.getShopIDList())
            .set(UPDATOR, updater)
            .set(UPDATOR_ID, updaterId)
            .set(UPDATE_TIME, new Date());
        mongoTemplate.updateFirst(query, update, Promotion.class);
    }

    public void deleteById(Long id) {
        Query query = new Query(Criteria.where(ID).is(id));
        mongoTemplate.remove(query, Promotion.class);
    }

    public void deleteByMallId(Long mallId) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId));
        mongoTemplate.remove(query, Promotion.class);
    }

    public void deleteByShopId(Long shopId) {
        Query query = new Query(Criteria.where(SHOP_ID).is(shopId));
        mongoTemplate.remove(query, Promotion.class);
    }

    public List<Long> getPromotionList(Long mallId) {
        Criteria criteria = Criteria.where(MALL_ID).is(mallId)
            .and(USED_FOR_TYPE).is(PROMOTION_USED_FOR_TYPE_ACTIVITY)
            .and(IS_AUDIT).is(true)
            .and(END_TIME).gt(LocalDateTime.now());
        Query query = new Query(criteria);
        List<Promotion> list = mongoTemplate.find(query, Promotion.class);
        
        if (!list.isEmpty()) {
            return list.stream().map(Promotion::getId).collect(Collectors.toList());
        } else {
            return new ArrayList<>();
        }
    }
}

package com.jd.mallcoo.mall.dao;

import com.jd.mallcoo.mall.client.response.GetPromotionSignDTO;
import com.jd.mallcoo.mall.pojo.PromotionSign;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Component;

import java.util.Date;
import java.util.List;

@Component
public class PromotionSignDao {

    private static final String ID = "_id";
    private static final String MALL_ID = "MallID";
    private static final String PROMOTION_ID = "PromotionID";
    private static final String UID = "UID";
    private static final String PROMOTION_NAME = "PromotionName";
    private static final String MOBILE = "Mobile";
    private static final String CARD_NO = "CardNo";
    private static final String USER_NAME = "UserName";
    private static final String AVATAR = "Avatar";
    private static final String SIGN_TIME = "SignTime";
    private static final String IS_PUSH = "IsPush";
    private static final String AUDIT_STATUS = "AuditStatus";
    private static final String AUDIT_TIME = "AuditTime";
    private static final String AUDIT_OPERATOR_ID = "AuditOperatorID";
    private static final String AUDIT_OPERATOR = "AuditOperator";
    private static final String IS_AUTO_CHECK = "IsAutoCheck";
    private static final String IS_CONSUMED = "IsConsumed";
    private static final String CONSUME_TIME = "ConsumeTime";
    private static final String CONSUME_OPERATOR_ID = "ConsumeOperatorID";
    private static final String CONSUME_OPERATOR = "ConsumeOperator";
    private static final String COUPON_ID = "CouponID";
    private static final String VCODE = "Vcode";
    private static final String STATUS = "Status";
    private static final String DEDUCTION_BONUS = "DeductionBonus";
    private static final String IDENTITY_ID = "IdentityID";
    private static final String P_SINGLE_FIELD_VALUE_LIST = "PSingleFieldValueList";
    private static final String IS_MULTI_SESSION = "IsMultiSession";
    private static final String SESSION_TYPE = "SessionType";
    private static final String SESSION_START_TIME = "SessionStartTime";
    private static final String SESSION_END_TIME = "SessionEndTime";
    private static final String SESSION_ID = "SessionID";
    private static final String VERSION = "Version";
    private static final String IS_IN_VALIDATE = "IsInValidate";
    private static final String UPDATE_TIME = "UpdateTime";
    private static final String UPDATOR = "Updator";
    private static final String UPDATOR_ID = "UpdatorID";
    private static final String SIGN_SOURCE = "SignSource";
    private static final String COUPON_SYS_TYPE = "CouponSysType";
    private static final String IS_SVIP = "IsSvip";
    private static final String IS_MERCHANT_CREATION = "IsMerchantCreation";
    private static final String SHOP_ID = "ShopID";
    private static final String SHOP_NAME = "ShopName";
    private static final String IS_AUTO_EXPIRED_REFUND = "IsAutoExpiredRefund";
    private static final String AUTO_EXPIRED_TIME = "AutoExpiredTime";

    @Autowired
    @Qualifier("mallMongoTemplate")
    private MongoTemplate mongoTemplate;

    public PromotionSign getById(Long id) {
        Query query = new Query(Criteria.where(ID).is(id));
        return mongoTemplate.findOne(query, PromotionSign.class);
    }

    public PromotionSign getById(Long id, String[] includes) {
        Query query = new Query(Criteria.where(ID).is(id));
        if (includes != null && includes.length > 0) {
            for (String include : includes) {
                query.fields().include(include);
            }
        }
        return mongoTemplate.findOne(query, PromotionSign.class);
    }

    public List<PromotionSign> findListByMallId(Long mallId) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId));
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return mongoTemplate.find(query, PromotionSign.class);
    }

    public List<PromotionSign> findListByPromotionId(Long promotionId) {
        Query query = new Query(Criteria.where(PROMOTION_ID).is(promotionId));
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return mongoTemplate.find(query, PromotionSign.class);
    }

    public List<PromotionSign> findListByUid(Long uid) {
        Query query = new Query(Criteria.where(UID).is(uid));
        query.with(Sort.by(Sort.Direction.DESC, SIGN_TIME));
        return mongoTemplate.find(query, PromotionSign.class);
    }

    public List<PromotionSign> findListByAuditStatus(Integer auditStatus) {
        Query query = new Query(Criteria.where(AUDIT_STATUS).is(auditStatus));
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return mongoTemplate.find(query, PromotionSign.class);
    }

    public List<PromotionSign> findListByMallIdAndAuditStatus(Long mallId, Integer auditStatus) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId).and(AUDIT_STATUS).is(auditStatus));
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return mongoTemplate.find(query, PromotionSign.class);
    }

    public List<PromotionSign> findListByIds(List<Long> ids) {
        Query query = new Query(Criteria.where(ID).in(ids));
        return mongoTemplate.find(query, PromotionSign.class);
    }

    public List<PromotionSign> listAll() {
        Query query = new Query();
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return mongoTemplate.find(query, PromotionSign.class);
    }

    public long countByMallId(Long mallId) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId));
        return mongoTemplate.count(query, PromotionSign.class);
    }

    public long countByPromotionId(Long promotionId) {
        Query query = new Query(Criteria.where(PROMOTION_ID).is(promotionId));
        return mongoTemplate.count(query, PromotionSign.class);
    }

    public long countByAuditStatus(Integer auditStatus) {
        Query query = new Query(Criteria.where(AUDIT_STATUS).is(auditStatus));
        return mongoTemplate.count(query, PromotionSign.class);
    }

    public long countByMallIdAndAuditStatus(Long mallId, Integer auditStatus) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId).and(AUDIT_STATUS).is(auditStatus));
        return mongoTemplate.count(query, PromotionSign.class);
    }

    public boolean existsById(Long id) {
        Query query = new Query(Criteria.where(ID).is(id));
        return mongoTemplate.exists(query, PromotionSign.class);
    }

    public PromotionSign insert(PromotionSign promotionSign) {
        return mongoTemplate.insert(promotionSign);
    }

    public void insertBatch(List<PromotionSign> promotionSigns) {
        mongoTemplate.insertAll(promotionSigns);
    }

    public void deleteById(Long id) {
        Query query = new Query(Criteria.where(ID).is(id));
        mongoTemplate.remove(query, PromotionSign.class);
    }

    public void deleteByMallId(Long mallId) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId));
        mongoTemplate.remove(query, PromotionSign.class);
    }

    public void deleteByPromotionId(Long promotionId) {
        Query query = new Query(Criteria.where(PROMOTION_ID).is(promotionId));
        mongoTemplate.remove(query, PromotionSign.class);
    }


    /**
     * 获取待审核活动报名数量
     */
    public GetPromotionSignDTO getPromotionSignCount(Long mallId, List<Long> promotionIDList) {
        Criteria criteria = Criteria.where("MallID").is(mallId)
                .and("PromotionID").in(promotionIDList)
                .and("AuditStatus").is(1);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc("PromotionID")));
        List<PromotionSign> list = mongoTemplate.find(query, PromotionSign.class);

        long count = list.stream().map(PromotionSign::getPromotionID).distinct().count();
        long promotionID = 0L;
        if (!list.isEmpty()) {
            promotionID = list.get(0).getPromotionID();
        }
        return new GetPromotionSignDTO(count,promotionID);
    }
}

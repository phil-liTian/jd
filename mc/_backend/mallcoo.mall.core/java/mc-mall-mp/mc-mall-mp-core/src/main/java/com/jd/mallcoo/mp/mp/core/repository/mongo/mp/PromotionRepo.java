package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.promotion.Promotion;
import com.jd.mallcoo.mp.common.enums.promotion.PromotionUsedForType;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.pojo.entity.promotion.RewardPlan;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 营销活动 Repository
 * 对应 .NET: PromotionRepo
 */
@Repository
public class PromotionRepo extends SPMallBaseRepository<Promotion, Long> {

    /**
     * 获取活动
     */
    public Promotion getActivity(Long id) {
        Criteria criteria = Criteria.where("ID").is(id)
                .and("UsedForType").is(PromotionUsedForType.Activity.getValue());
        Query query = Query.query(criteria);
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 获取优惠
     */
    public Promotion getPromotion(Long id) {
        Criteria criteria = Criteria.where("ID").is(id)
                .and("UsedForType").is(PromotionUsedForType.Promotion.getValue());
        Query query = Query.query(criteria);
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 根据分类获取优惠列表
     */
    public List<Promotion> getPromotionListByCategory(PromotionUsedForType usedForType, Long categoryID, Long parentCategoryID) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("UsedForType").is(usedForType.getValue()));
        criteriaList.add(Criteria.where("Status").is(Status.Normal.getCode()));
        if (parentCategoryID == null || parentCategoryID == 0) {
            criteriaList.add(Criteria.where("CategoryID").is(categoryID));
        } else {
            criteriaList.add(Criteria.where("SubCategoryID").is(categoryID));
        }
        Criteria criteria = new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
        Query query = Query.query(criteria);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 活动列表页面分页查询
     */
    public List<Promotion> getList(PromotionUsedForType usedForType, Long mallID, Status status, LocalDateTime startTime, LocalDateTime endTime,
                                     String name, Long id, Long categoryID, Long subCategoryID, Boolean notShowInList, Integer plane, Integer sessionType,
                                     String keyword, String sf, String sd, int pageIndex, int pageSize) {
        Criteria criteria = getListCriteria(usedForType, mallID, status, startTime, endTime, name, id, categoryID, subCategoryID, notShowInList, plane, sessionType, keyword);
        Query query = Query.query(criteria);
        
        Sort sort = getSort(sf, sd);
        if (sort != null) {
            query.with(sort);
        }
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 获取活动数量
     */
    public long getCount(PromotionUsedForType usedForType, Long mallID, Status status, LocalDateTime startTime, LocalDateTime endTime,
                        String name, Long id, Long categoryID, Long subCategoryID, Boolean notShowInList, Integer plane, Integer sessionType, String keyword) {
        Criteria criteria = getListCriteria(usedForType, mallID, status, startTime, endTime, name, id, categoryID, subCategoryID, notShowInList, plane, sessionType, keyword);
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    private Criteria getListCriteria(PromotionUsedForType usedForType, Long mallID, Status status, LocalDateTime startTime, LocalDateTime endTime,
                                    String name, Long id, Long categoryID, Long subCategoryID, Boolean notShowInList, Integer plane, Integer sessionType, String keyword) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("UsedForType").is(usedForType.getValue()));
        criteriaList.add(Criteria.where("MallID").is(mallID));
        if (usedForType == PromotionUsedForType.Activity) {
            criteriaList.add(Criteria.where("IsMerchantCreation").ne(true));
        }
        if (status != null) {
            criteriaList.add(Criteria.where("Status").is(status.getValue()));
        } else {
            criteriaList.add(Criteria.where("Status").ne(Status.Deleted.getCode()));
        }
        if (startTime != null) {
            criteriaList.add(Criteria.where("StartTime").gte(startTime));
        }
        if (endTime != null) {
            criteriaList.add(Criteria.where("EndTime").lte(endTime));
        }
        if (name != null && !name.isEmpty()) {
            criteriaList.add(Criteria.where("Name").regex(name, "i"));
        }
        if (id != null) {
            criteriaList.add(Criteria.where("ID").is(id));
        }
        if (categoryID != null) {
            criteriaList.add(Criteria.where("CategoryID").is(categoryID));
        }
        if (subCategoryID != null) {
            criteriaList.add(Criteria.where("SubCategoryID").is(subCategoryID));
        }
        if (notShowInList != null) {
            criteriaList.add(Criteria.where("NotShowInList").is(notShowInList));
        }
        if (plane != null) {
            LocalDateTime now = LocalDateTime.now();
            if (plane == 0) {
                criteriaList.add(Criteria.where("StartTime").gt(now));
            } else if (plane == 2) {
                criteriaList.add(Criteria.where("EndTime").lt(now));
            } else if (plane == 1) {
                criteriaList.add(Criteria.where("StartTime").lte(now));
                criteriaList.add(Criteria.where("EndTime").gt(now));
            }
        }
        if (sessionType != null) {
            criteriaList.add(Criteria.where("SessionType").is(sessionType));
        }
        if (keyword != null && !keyword.isEmpty()) {
            try {
                Long keyId = Long.parseLong(keyword);
                criteriaList.add(new Criteria().orOperator(
                        Criteria.where("Name").regex(keyword, "i"),
                        Criteria.where("ID").is(keyId)
                ));
            } catch (NumberFormatException e) {
                criteriaList.add(Criteria.where("Name").regex(keyword, "i"));
            }
        }
        return new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
    }

    private Sort getSort(String sf, String sd) {
        boolean isDesc = "desc".equalsIgnoreCase(sd);
        switch (sf) {
            case "Name":
                return Sort.by(isDesc ? Sort.Order.desc("Name") : Sort.Order.asc("Name"));
            case "StartTime":
                return Sort.by(isDesc ? Sort.Order.desc("StartTime") : Sort.Order.asc("StartTime"));
            case "PublishStartTime":
                return Sort.by(isDesc ? Sort.Order.desc("PublishStartTime") : Sort.Order.asc("PublishStartTime"));
            case "Rank":
                return Sort.by(isDesc ? Sort.Order.desc("Rank") : Sort.Order.asc("Rank"));
            case "_id":
            default:
                return Sort.by(isDesc ? Sort.Order.desc("ID") : Sort.Order.asc("ID"));
        }
    }

    /**
     * 把当前条的数据状态更改为冻结
     */
    public void modifyActivitySomeStatus(Long id) {
        Criteria criteria = Criteria.where("ID").is(id);
        Query query = Query.query(criteria);
        Update update = new Update();
        update.set("RewardPlanList", new ArrayList<>());
        update.set("Status", Status.Freezed.getCode());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
     * 获取活动列表
     */
    public List<Long> getPromotionList(Long mallId) {
        Criteria criteria = Criteria.where("MallID").is(mallId)
                .and("UsedForType").is(PromotionUsedForType.Activity.getValue())
                .and("IsAudit").is(true)
                .and("EndTime").gt(LocalDateTime.now());
        Query query = Query.query(criteria);
        List<Promotion> list = getMongoTemplate().find(query, getEntityClass());
        List<Long> result = new ArrayList<>();
        if (list != null) {
            for (Promotion p : list) {
                result.add(p.getId());
            }
        }
        return result;
    }

    /**
     * 修改资格核心ID
     */
    public void setCommpageID(Long promotionID, String commpageID) {
        Criteria criteria = Criteria.where("ID").is(promotionID);
        Query query = Query.query(criteria);
        Update update = new Update();
        update.set("CommpageID", commpageID);
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
     * 根据ID获取活动/优惠
     */
    public Promotion getByID(Long id) {
        return findById(id);
    }

    /**
     * 更新礼包状态
     */
    public void updateGiftPackageStatus(Long promotionId, boolean isGiftPackage, Long updatorID, String updator, LocalDateTime updateTime) {
        Query query = new Query(Criteria.where("_id").is(promotionId));
        Update update = new Update()
                .set("IsGiftPackage", isGiftPackage)
                .set("UpdatorID", updatorID)
                .set("Updator", updator)
                .set("UpdateTime", updateTime);
        getMongoTemplate().updateFirst(query, update, Promotion.class);
    }

    /**
     * 根据Query获取列表
     */
    public List<Promotion> getList(Query query) {
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 根据Query计数
     */
    public long count(Query query) {
        return getMongoTemplate().count(query, getEntityClass());
    }

    /**
     * 根据ID列表获取活动列表
     */
    public List<Promotion> getListByIdList(List<Long> idList) {
        Query query = new Query(Criteria.where("_id").in(idList));
        query.fields().include("MallID").include("ID").include("DeductionBonus").include("PayType").include("PayAmount");
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 修改活动优惠券关联数据
     */
    public void modifyCouponScope(Promotion actEn) {
        Query query = new Query(Criteria.where("_id").is(actEn.getId()));
        Update update = new Update()
                .set("CouponRuleIdList", actEn.getCouponRuleIdList())
                .set("ScopeType", actEn.getScopeType())
                .set("PromotionCoupons", actEn.getPromotionCoupons())
                .set("ShopIDList", actEn.getShopIDList());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
     * 新增成功后修改数据
     */
    public void modifyActivity(Long id, List<RewardPlan> rewardPlans) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update().set("RewardPlanList", rewardPlans);
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }
}

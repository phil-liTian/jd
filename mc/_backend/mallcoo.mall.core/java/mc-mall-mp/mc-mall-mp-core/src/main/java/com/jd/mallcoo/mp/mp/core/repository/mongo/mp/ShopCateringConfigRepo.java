package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.restaurant.ShopCateringConfig;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;

/**
 * 商户餐饮配置 Repository (MP 管理后台)
 * 原 C#: ShopCateringConfigRepo
 * 继承: MallBase_OPLog_Repository_Mongo<ShopCateringConfig, long>
 * 数据库: SP_Mall (标准版)
 *
 * 注意：数据库字段名使用 @Field 注解值（PascalCase）
 */
@Repository
public class ShopCateringConfigRepo extends SPMallBaseRepository<ShopCateringConfig, Long> {

    /**
     * 获取列表
     */
    public List<ShopCateringConfig> getList(Long mallID, String shopName, Long categoryID,
                                            Boolean isBindThirdParty, Boolean isQueueUp, int queueUpQualification,
                                            Boolean hasQueueUpBonusSetting, Boolean isVipQueueUp, int vipQueueUpQualification,
                                            Boolean hasVipQueueUpBonusSetting, Boolean isBook, int bookQualification,
                                            Boolean hasBookBonusSetting, Boolean isOrderDishes, int pageIndex, int pageSize) {
        Query query = buildQuery(mallID, shopName, categoryID, isBindThirdParty, isQueueUp, queueUpQualification,
                hasQueueUpBonusSetting, isVipQueueUp, vipQueueUpQualification, hasVipQueueUpBonusSetting,
                isBook, bookQualification, hasBookBonusSetting, isOrderDishes);
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        query.limit(pageSize);
        query.skip((long) (pageIndex - 1) * pageSize);

        return getList(query);
    }

    /**
     * 获取数量
     */
    public long getCount(Long mallID, String shopName, Long categoryID, Boolean isBindThirdParty,
                        Boolean isQueueUp, int queueUpQualification, Boolean hasQueueUpBonusSetting,
                        Boolean isVipQueueUp, int vipQueueUpQualification, Boolean hasVipQueueUpBonusSetting,
                        Boolean isBook, int bookQualification, Boolean hasBookBonusSetting, Boolean isOrderDishes) {
        Query query = buildQuery(mallID, shopName, categoryID, isBindThirdParty, isQueueUp, queueUpQualification,
                hasQueueUpBonusSetting, isVipQueueUp, vipQueueUpQualification, hasVipQueueUpBonusSetting,
                isBook, bookQualification, hasBookBonusSetting, isOrderDishes);
        return count(query);
    }

    /**
     * 构建查询条件
     */
    private Query buildQuery(Long mallID, String shopName, Long categoryID, Boolean isBindThirdParty,
                            Boolean isQueueUp, int queueUpQualification, Boolean hasQueueUpBonusSetting,
                            Boolean isVipQueueUp, int vipQueueUpQualification, Boolean hasVipQueueUpBonusSetting,
                            Boolean isBook, int bookQualification, Boolean hasBookBonusSetting, Boolean isOrderDishes) {
        Query query = new Query();
        List<Criteria> criteriaList = new ArrayList<>();

        if (mallID != null) {
            criteriaList.add(Criteria.where("MallID").is(mallID));
        }

        if (shopName != null && !shopName.isEmpty()) {
            Pattern pattern = Pattern.compile(Pattern.quote(shopName), Pattern.CASE_INSENSITIVE);
            criteriaList.add(Criteria.where("ShopName").regex(pattern));
        }

        if (categoryID != null) {
            criteriaList.add(Criteria.where("CategoryID").is(categoryID));
        }

        if (isBindThirdParty != null) {
            if (isBindThirdParty) {
                criteriaList.add(Criteria.where("ThirdPartyShopID").ne(null));
                criteriaList.add(Criteria.where("ThirdPartyShopID").ne(""));
            } else {
                criteriaList.add(new Criteria().orOperator(
                        Criteria.where("ThirdPartyShopID").is(null),
                        Criteria.where("ThirdPartyShopID").is("")));
            }
        }

        // 排号
        if (isQueueUp != null) {
            criteriaList.add(Criteria.where("IsQueueUp").is(isQueueUp));
        }

        // 排号资格
        if (queueUpQualification == 1) {
            criteriaList.add(Criteria.where("QueueUpQualification.HasMobile").is(true));
        } else if (queueUpQualification == 2) {
            criteriaList.add(Criteria.where("QueueUpQualification.CardQualification").not().size(0));
        }

        // 排号积分设置
        if (hasQueueUpBonusSetting != null) {
            criteriaList.add(Criteria.where("QueueUpBonusSetting.IsNeedBonus").is(hasQueueUpBonusSetting));
        }

        // VIP排号
        if (isVipQueueUp != null) {
            criteriaList.add(Criteria.where("IsVIPQueueUp").is(isVipQueueUp));
        }

        // VIP排号资格
        if (vipQueueUpQualification == 1) {
            criteriaList.add(Criteria.where("VIPQueueUpQualification.HasMobile").is(true));
        } else if (vipQueueUpQualification == 2) {
            criteriaList.add(Criteria.where("VIPQueueUpQualification.CardQualification").not().size(0));
        }

        // VIP排号积分设置
        if (hasVipQueueUpBonusSetting != null) {
            criteriaList.add(Criteria.where("VIPQueueUpBonusSetting.IsNeedBonus").is(hasVipQueueUpBonusSetting));
        }

        // 订座
        if (isBook != null) {
            criteriaList.add(Criteria.where("IsBook").is(isBook));
        }

        // 订座资格
        if (bookQualification == 1) {
            criteriaList.add(Criteria.where("BookQualification.HasMobile").is(true));
        } else if (bookQualification == 2) {
            criteriaList.add(Criteria.where("BookQualification.CardQualification").not().size(0));
        }

        // 订座积分设置
        if (hasBookBonusSetting != null) {
            criteriaList.add(Criteria.where("BookBonusSetting.IsNeedBonus").is(hasBookBonusSetting));
        }

        // 点菜
        if (isOrderDishes != null) {
            criteriaList.add(Criteria.where("IsOrderDishes").is(isOrderDishes));
        }

        criteriaList.add(Criteria.where("Status").is(Status.Normal.getCode()));

        if (!criteriaList.isEmpty()) {
            query.addCriteria(new Criteria().andOperator(criteriaList.toArray(new Criteria[0])));
        }

        return query;
    }

    /**
     * 根据商场ID和商户ID获取配置
     */
    public ShopCateringConfig get(Long mallID, Long shopID) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallID));
        query.addCriteria(Criteria.where("ShopID").is(shopID));
        return get(query);
    }

    /**
     * 更新或插入配置
     */
    public void updateOrInsertOne(Long mallID, Long shopID, ShopCateringConfig entity) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallID));
        query.addCriteria(Criteria.where("ShopID").is(shopID));
        ShopCateringConfig shopCateringConfig = get(query);
        if (entity.getId() != null && entity.getId() > 0) {
            update(entity.getId(), entity);
        } else {
            getMongoTemplate().save(entity);
        }
    }

    /**
     * 更新状态
     */
    public void updateStatus(Long mallID, Long shopID, Status status) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallID));
        query.addCriteria(Criteria.where("ShopID").is(shopID));

        Update update = new Update().set("Status", status.getCode());
        getMongoTemplate().updateFirst(query, update, ShopCateringConfig.class);
    }
}

package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.activity.CouponRightsSet;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * 券权益 Repository
 * 对应 .NET: CouponRightsSetRepository
 */
@Repository
public class CouponRightsSetRepo extends SPMallBaseRepository<CouponRightsSet, Long> {

    /**
     * 根据MallID获取券优惠配置信息
     */
    public CouponRightsSet getModelByMallID(Long mallID) {
        Criteria criteria = Criteria.where("MallID").is(mallID)
                .and("Status").is(Status.Normal.getCode());
        Query query = Query.query(criteria);
        try {
            return getMongoTemplate().findOne(query, getEntityClass());
        } catch (Exception e) {
            return null;
        }
    }

    /**
     * 新增
     */
    public boolean insertModel(CouponRightsSet entity) {
        insert(entity);
        return entity.getId() != null && entity.getId() > 0;
    }

    /**
     * 修改
     */
    public boolean modifyModel(CouponRightsSet entity) {
        Criteria criteria = Criteria.where("MallID").is(entity.getMallID());
        Query query = Query.query(criteria);
        Update update = new Update();
        update.set("CouponLimitType", entity.getCouponLimitType());
        update.set("CouponUseNumber", entity.getCouponUseNumber());
        update.set("CouponUseNumberEverytime", entity.getCouponUseNumberEverytime());
        update.set("IsIntellegent", entity.getIsIntellegent());
        update.set("UpdateTime", entity.getUpdateTime());
        update.set("UpdatorID", entity.getUpdatorID());
        update.set("Updator", entity.getUpdator());
        return getMongoTemplate().findAndModify(query, update, getEntityClass()) != null;
    }
}

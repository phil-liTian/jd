package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.common.enums.GiftPackageType;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.GiftPackage;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

@Repository
public class GiftPackageRepo extends SPMallBaseRepository<GiftPackage, Long> {

    public GiftPackage getByMallIdAndType(Long mallID, GiftPackageType type) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallID));
        query.addCriteria(Criteria.where("GiftPackageType").is(type.getCode()));
        return get(query);
    }

    public GiftPackage getById(Long id) {
        return findById(id);
    }

    public GiftPackage getOtherGiftPackage(Long excludeId, Long mallID, Long pid) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallID));
        query.addCriteria(Criteria.where("PID").is(pid));
        query.addCriteria(Criteria.where("_id").ne(excludeId));
        return get(query);
    }

    public void updateGiftPackage(Long giftPackageID, GiftPackage giftPackage, Long updatorID, String updator) {
        Query query = new Query(Criteria.where("_id").is(giftPackageID));
        Update update = new Update()
                .set("PID", giftPackage.getPid())
                .set("IsOpenPackage", giftPackage.getIsOpenPackage())
                .set("StartDate", giftPackage.getStartDate())
                .set("EndDate", giftPackage.getEndDate())
                .set("GetCondition", giftPackage.getGetCondition())
                .set("UpdatorID", updatorID)
                .set("Updator", updator)
                .set("UpdateTime", giftPackage.getUpdateTime())
                .set("GetDays", giftPackage.getGetDays());
        getMongoTemplate().updateFirst(query, update, GiftPackage.class);
    }

    public void insert(GiftPackage giftPackage) {
        insert(giftPackage);
    }
}

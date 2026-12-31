package com.jd.mallcoo.custom.core.repository.mongo.yishidan;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.TJYiShiDan.TJYSDMemberBenefitUsage;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.List;


@Repository
public class MemberBenefitUsageRepository extends BaseIDRepository<TJYSDMemberBenefitUsage> {


    public List<TJYSDMemberBenefitUsage> findByUserAndDate(long mallId, long userId, LocalDate nowDate) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("UserId").is(userId)
                .and("UsageDate").is(nowDate).and(DBConsts.IS_DEL).is(false);

        return query(criteria);
    }

    public List<TJYSDMemberBenefitUsage> findByUserAndDate(long mallId, long userId, LocalDate nowDate, boolean primaryPreferred) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("UserId").is(userId)
                .and("UsageDate").is(nowDate).and(DBConsts.IS_DEL).is(false);

        return query(criteria, primaryPreferred);
    }


    /**
     * 只校验 可用券
     */
    public List<TJYSDMemberBenefitUsage> findByCodeAndDate(long mallId, List<String> codeList, LocalDate nowDate) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("VCode").in(codeList)
                .and("UsageDate").is(nowDate).and(DBConsts.IS_DEL).is(false);

        return query(criteria);
    }

    public void updateStatus(List<Long> idList, LocalDateTime usageTime){
        if(!CollectionUtils.isEmpty(idList)){
            Criteria criteria = Criteria.where(DBConsts.ID).in(idList);
            Update update = new Update();
            update.set("Status",1);
            update.set("UsageTime", usageTime);
            update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());

            mongoTemplate.updateMulti(new Query(criteria), update, TJYSDMemberBenefitUsage.class);
        }
    }

}

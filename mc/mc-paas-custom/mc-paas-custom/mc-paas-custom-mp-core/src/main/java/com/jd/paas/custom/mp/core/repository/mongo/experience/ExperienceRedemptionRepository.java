package com.jd.paas.custom.mp.core.repository.mongo.experience;

import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.mp.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.pojo.mongo.experience.ExperienceRedemption;
import com.jd.paas.custom.pojo.mongo.point.IntegralDeductionRecord;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;
import java.util.Set;
import java.util.stream.Collectors;

@Repository
public class ExperienceRedemptionRepository extends GrandJoyBaseRepository<ExperienceRedemption, Long> {

    public Set<String> findExistingCodes(Set<String> codes) {

        try {
            //查询主库
            getMongoTemplate().setReadPreference(ReadPreference.primaryPreferred());
            if (codes == null || codes.isEmpty()) {
                return Set.of();
            }
            Criteria criteria = Criteria.where("redemptionCode").in(codes);
            Query query = new Query(criteria);
            query.fields().include("redemptionCode");
            List<ExperienceRedemption> existing = getList(query);
            return existing.stream()
                    .map(ExperienceRedemption::getRedemptionCode)
                    .collect(Collectors.toSet());
        }catch (Exception ex)
        {
            return null;
        }finally {
            getMongoTemplate().setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    public void saveAll(List<ExperienceRedemption> redemptions) {
        if (redemptions != null && !redemptions.isEmpty()) {
            getMongoTemplate().insertAll(redemptions);
        }
    }

    public List<ExperienceRedemption> findExperienceRedemptionList(int limit) {

        try {
            //查询主库
            getMongoTemplate().setReadPreference(ReadPreference.primaryPreferred());
            Criteria criteria = Criteria.where("status").is(0);
            Query query = new Query(criteria);
            query.limit(limit);
            return getList(query);
        }catch (Exception ex)
        {
            return null;
        }finally {
            getMongoTemplate().setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    public long countExperienceRedemption() {
            Criteria criteria = Criteria.where("status").is(0);
            Query query = new Query(criteria);
            return count(query,ReadPreference.primaryPreferred());//查询主库
    }

    public void updateStatusByIds(List<Long> ids, int status) {
        Criteria criteria = Criteria.where(DBConst.ID).in(ids);
        Query query = new Query(criteria);
        getMongoTemplate().updateMulti(query, 
            new Update().set("status", status),
            ExperienceRedemption.class);
    }
}

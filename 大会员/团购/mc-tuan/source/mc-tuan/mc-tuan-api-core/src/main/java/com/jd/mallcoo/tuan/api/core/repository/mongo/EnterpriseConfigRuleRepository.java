package com.jd.mallcoo.tuan.api.core.repository.mongo;

import com.jd.mallcoo.tuan.api.core.repository.mongo.base.TuanBaseRepository;
import com.jd.mallcoo.tuan.common.enums.PeriodType;
import com.jd.mallcoo.tuan.pojo.mongo.EnterpriseConfigRule;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

@Repository
public class EnterpriseConfigRuleRepository extends TuanBaseRepository<EnterpriseConfigRule, Long> {

    /**
     * 获取有效的规则
     * @param mallId 商场编号
     * @param tuanId 团购编号
     * @return 企业配置规则
     */
    public EnterpriseConfigRule getEffectRuleByTuanId(long mallId, long tuanId) {
        LocalDateTime now = LocalDateTime.now();
        Criteria criteria = Criteria.where("MallId").is(mallId)
                .and("TuanId").is(tuanId)
                .and("IsDel").is(false)
                .orOperator(
                        Criteria.where("ShowBeginTime").lte(now).and("ShowEndTime").gte(now),
                        Criteria.where("PeriodType").is(PeriodType.LongTerm.getCode())
                );
        Query query = new Query(criteria);
        return get(query);
    }
}

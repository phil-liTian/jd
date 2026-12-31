package com.jd.mallcoo.tuan.mp.core.repository.mongo;

import com.jd.mallcoo.tuan.common.enums.PeriodType;
import com.jd.mallcoo.tuan.mp.core.repository.mongo.base.TuanBaseRepository;
import com.jd.mallcoo.tuan.pojo.mongo.EnterpriseConfig;
import com.jd.mallcoo.tuan.pojo.mongo.EnterpriseConfigRule;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.data.util.Pair;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

@Repository
public class EnterpriseConfigRuleRepository extends TuanBaseRepository<EnterpriseConfigRule, Long> {

    public List<EnterpriseConfigRule> getListById(long mallID, Long configId) {
        Criteria criteria = Criteria.where(MallId).is(mallID);
        criteria.and("IsDel").is(false);
        if (configId > 0) {
            criteria.and("BusinessConfigId").is(configId);
        }

        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, ID));

        return getList(query);
    }

    /**
     * 删除多条规则
     */
    public void deleteManyRule(Long configId, Long mallId, String updator, long userId) {
        Query query = new Query(Criteria.where(MallId).is(mallId)
                .and("BusinessConfigId").is(configId)
                .and("IsDel").is(false));

        Update update = new Update()
                .set("IsDel", true)
                .set(UpdatorID, userId)
                .set(Updator, updator)
                .set(UpdateTime, LocalDateTime.now());

        updateMany(query, update);
    }

    /**
     * 判断是否存在指定团购长期有效得企微配置
     */
    public Pair<Boolean, Long> isExistLongTermRule(EnterpriseConfig config, List<Long> tuanIdList) {
        Criteria criteria = Criteria.where(MallId).is(config.getMallId())
                .and("IsDel").is(false)
                .and("TuanId").in(tuanIdList)
                .and("PeriodType").is(PeriodType.LongTerm.getCode());

        if(config.getId() > 0) {
            criteria.and("BusinessConfigId").ne(config.getId());
        }

        Query query = new Query(criteria);

        query.fields()
                .include(ID)
                .include("ShowBeginTime")
                .include("ShowEndTime")
                .include("TuanId");

        List<EnterpriseConfigRule> list = getList(query);

        // 获取第一个团购ID,如果没有则返回0
        long tuanId = list.isEmpty() ? 0 : list.get(0).getTuanId();
        return Pair.of(!list.isEmpty(), tuanId);
    }

    /**
     * 判断规则是否已经存在
     */
    public Pair<Boolean, Long> isExistSameRule(EnterpriseConfig config, List<Long> tuanIdList) {
        Criteria criteria = Criteria.where(MallId).is(config.getMallId())
                .and("IsDel").is(false)
                .and("TuanId").in(tuanIdList);

        if(config.getId() > 0) {
            criteria.and("BusinessConfigId").ne(config.getId());
        }

        if(config.getPeriodType() == PeriodType.LimitedValidity.getCode()) {
            criteria.orOperator(
                    // 情况1: 配置结束时间在现有区间内
                    Criteria.where("ShowBeginTime").lt(config.getShowEndTime())
                            .and("ShowEndTime").gt(config.getShowEndTime()),
                    // 情况2: 配置时间段完全包含现有区间
                    Criteria.where("ShowBeginTime").gte(config.getShowBeginTime())
                            .and("ShowEndTime").lt(config.getShowEndTime()),
                    // 情况3: 配置开始时间在现有区间内
                    Criteria.where("ShowBeginTime").lte(config.getShowBeginTime())
                            .and("ShowEndTime").gt(config.getShowBeginTime())
            );
        } else {
            // 长期有效,查询固定期限的配置
            criteria.and("PeriodType").is(PeriodType.LimitedValidity.getCode());
        }

        Query query = new Query(criteria);

        query.fields()
                .include(ID)
                .include("ShowBeginTime")
                .include("ShowEndTime")
                .include("TuanId");

        List<EnterpriseConfigRule> list = getList(query);

        long tuanId = list.isEmpty() ? 0 : list.get(0).getTuanId();

        return Pair.of(!list.isEmpty(), tuanId);
    }
}

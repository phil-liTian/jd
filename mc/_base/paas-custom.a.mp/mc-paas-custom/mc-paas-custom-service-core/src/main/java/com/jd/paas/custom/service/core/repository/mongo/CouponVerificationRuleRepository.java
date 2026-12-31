package com.jd.paas.custom.service.core.repository.mongo;

import com.jd.paas.custom.common.enums.CouponVerificationRuleEnum;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.pojo.mongo.pos.CouponVerificationRule;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/6/5
 * @Desc 券核销规则仓库
 */
@Repository
public class CouponVerificationRuleRepository extends GrandJoyBaseRepository<CouponVerificationRule, Long> {

    /**
     * 查询有效的券规则
     *
     * @param mallId 项目ID
     * @param currentTime 当前时间
     * @return 有效的券规则列表
     */
    public List<CouponVerificationRule> findValidRulesByTime(Long mallId, LocalDateTime currentTime) {
        Criteria criteria = Criteria.where(DBConst.IS_DEL).is(false)
                .and("mallId").is(mallId)
                .and("ruleStatus").is(CouponVerificationRuleEnum.ACTIVE.getCode())
                .and("effectiveTimeStart").lte(currentTime)
                .and("effectiveTimeEnd").gte(currentTime);
        return getList(new Query(criteria));
    }

    /**
     * 查询有效的券规则，使用当前时间
     *
     * @param mallId 项目ID
     * @return 有效的券规则列表
     */
    public List<CouponVerificationRule> findValidRules(Long mallId) {
        return findValidRulesByTime(mallId, LocalDateTime.now());
    }

    public void refreshCouponVerifyRule() {
        updateMany(new Query(Criteria.where(DBConst.IS_DEL).is(false)
                .and("effectiveTimeStart").lt(LocalDateTime.now())),
                new Update().set("ruleStatus", CouponVerificationRuleEnum.PENDING.getCode())
                        .set("updateTime",LocalDateTime.now()));

        updateMany(new Query(Criteria.where(DBConst.IS_DEL).is(false)
                        .and("effectiveTimeEnd").lt(LocalDateTime.now())),
                new Update().set("ruleStatus", CouponVerificationRuleEnum.INACTIVE.getCode())
                        .set("updateTime",LocalDateTime.now()));

        updateMany(new Query(Criteria.where(DBConst.IS_DEL).is(false)
                        .and("effectiveTimeStart").lte(LocalDateTime.now())
                        .and("effectiveTimeEnd").gt(LocalDateTime.now())),
                new Update().set("ruleStatus", CouponVerificationRuleEnum.ACTIVE.getCode())
                        .set("updateTime",LocalDateTime.now()));
    }
}

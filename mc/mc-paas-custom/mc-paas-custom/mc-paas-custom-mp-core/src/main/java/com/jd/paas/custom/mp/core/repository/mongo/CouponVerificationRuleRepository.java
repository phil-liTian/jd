package com.jd.paas.custom.mp.core.repository.mongo;

import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.common.utils.ModelConverterUtil;
import com.jd.paas.custom.mp.contract.request.CouponVerificationRuleListRequest;
import com.jd.paas.custom.mp.contract.response.dto.CouponVerificationRuleDto;
import com.jd.paas.custom.pojo.mongo.pos.CouponVerificationRule;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/6/4 17:10
 * @Desc 券核销规则Repository
 */
@Repository
public class CouponVerificationRuleRepository extends GrandJoyBaseRepository<CouponVerificationRule, Long> {

    /**
     * 分页查询券核销规则列表
     * @param request
     * @return
     */
    public Pager<CouponVerificationRuleDto> couponVerificationRuleList(CouponVerificationRuleListRequest request) {
        Criteria criteria = Criteria.where("mallId").is(request.getMallId());
        

        if (StringUtils.isNotBlank(request.getCouponTemplateCode())) {
            criteria.and("couponTemplateCode").is(request.getCouponTemplateCode());
        }

        if (request.getCouponRuleId()!=null) {
            criteria.and("couponTemplateId").is(request.getCouponRuleId());
        }

        if (StringUtils.isNotBlank(request.getCouponTitle())) {
            criteria.and("couponTitle").is(request.getCouponTitle());
        }
        
        if (request.getRuleType() != null) {
            criteria.and("ruleType").is(request.getRuleType());
        }
        
        if (request.getEffectiveStartTime() != null && request.getEffectiveEndTime() != null) {
            criteria.and("effectiveTimeStart").lt(request.getEffectiveEndTime());
            criteria.and("effectiveTimeEnd").gt(request.getEffectiveStartTime());
        }

        if (request.getCreateStartTime() != null && request.getCreateEndTime() != null) {
            criteria.and("CreateTime").gte(request.getCreateStartTime())
                    .lte(request.getCreateEndTime());
        }
        
        if (request.getRuleStatus() != null) {
            criteria.and("ruleStatus").is(request.getRuleStatus());
        }
        
        return getPageList(criteria, request, "UpdateTime", Sort.Direction.DESC, CouponVerificationRuleDto.class,null);
    }

    public CouponVerificationRule getById(long mallId,Long id) {
        Criteria criteria = Criteria.where("mallId").is(mallId)
                .and(DBConst.ID).is(id)
                .and(DBConst.IS_DEL).is(false);
        return queryOne(criteria);
    }

    /**
     * 判断当前时间区间的券核销规则是否存在
     * @param rule
     * @return
     */
    public boolean hasActivedRule(CouponVerificationRule rule) {
        Criteria criteria = Criteria.where("mallId").is(rule.getMallId())
                .and(DBConst.ID).ne(rule.getId())
                .and("couponTemplateId").is(rule.getCouponTemplateId())
                .and("effectiveTimeStart").lte(rule.getEffectiveTimeEnd())
                .and("effectiveTimeEnd").gt(rule.getEffectiveTimeStart())
                .and(DBConst.IS_DEL).is(false);
        return queryOne(criteria) != null;
    }
}

package com.jd.paas.custom.mp.core.repository.mongo.experience;

import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.mp.contract.base.BasePageRequest;
import com.jd.paas.custom.mp.contract.request.experience.ExperienceCardExchangeRequest;
import com.jd.paas.custom.mp.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.pojo.mongo.experience.ExperienceCardExchange;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

@Repository
public class ExperienceCardExchangeRepository extends GrandJoyBaseRepository<ExperienceCardExchange, Long> {

    /**
     * 根据条件分页查询体验卡兑换记录
     */
    public Pager<ExperienceCardExchange> findByCondition(ExperienceCardExchangeRequest request) {
        Criteria criteria = new Criteria();
        
        // 兑换时间范围查询
        if (request.getExchangeStartTime() != null && request.getExchangeEndTime() != null) {
            criteria.and("CreateTime").gte(request.getExchangeStartTime()).lte(request.getExchangeEndTime());
        } else if (request.getExchangeStartTime() != null) {
            criteria.and("CreateTime").gte(request.getExchangeStartTime());
        } else if (request.getExchangeEndTime() != null) {
            criteria.and("CreateTime").lte(request.getExchangeEndTime());
        }
        
        // 活动查询（同时匹配活动ID和活动名称）
        if (StringUtils.isNotBlank(request.getActivityQuery())) {
            Criteria activityCriteria = new Criteria();
            // 尝试解析为数字，如果成功则同时查询活动ID
            try {
                Long activityId = Long.parseLong(request.getActivityQuery().trim());
                activityCriteria.orOperator(
                    Criteria.where("activityId").is(activityId),
                    Criteria.where("activityName").regex(".*" + request.getActivityQuery() + ".*", "i")
                );
            } catch (NumberFormatException e) {
                // 如果不是数字，则只按活动名称模糊查询
                activityCriteria = Criteria.where("activityName").regex(".*" + request.getActivityQuery() + ".*", "i");
            }
            criteria.andOperator(activityCriteria);
        }
        
        // 兑换项目名称模糊查询
        if (request.getExchangeProjectId() != null) {
            criteria.and("exchangeProjectId").is(request.getExchangeProjectId());
        }
        
        // 用户ID精确查询
        if (request.getUserId() != null) {
            criteria.and("userId").is(request.getUserId());
        }
        
        // 用户名称模糊查询
        if (StringUtils.isNotBlank(request.getUserName())) {
            criteria.and("userName").regex(".*" + request.getUserName() + ".*", "i");
        }
        
        // 用户手机号模糊查询
        if (StringUtils.isNotBlank(request.getUserPhone())) {
            criteria.and("userPhone").regex(".*" + request.getUserPhone() + ".*", "i");
        }
        
        // 参与口令模糊查询
        if (StringUtils.isNotBlank(request.getUsedPassword())) {
            criteria.and("usedPassword").regex(".*" + request.getUsedPassword() + ".*", "i");
        }

        // 参与兑换码模糊查询
        if (StringUtils.isNotBlank(request.getUsedRedemption())) {
            criteria.and("usedRedemption").regex(".*" + request.getUsedRedemption() + ".*", "i");
        }
        
        // 项目所属区域精确查询
        if (request.getProjectRegionCode() !=null) {
            criteria.and("projectRegionCode").is(request.getProjectRegionCode());
        }
        
        BasePageRequest pageRequest = new BasePageRequest();
        pageRequest.setPageSize(request.getPageSize());
        pageRequest.setPageIndex(request.getPageIndex());
        
        return getPageList(criteria, pageRequest, "CreateTime", Sort.Direction.DESC, ExperienceCardExchange.class, null);
    }
}

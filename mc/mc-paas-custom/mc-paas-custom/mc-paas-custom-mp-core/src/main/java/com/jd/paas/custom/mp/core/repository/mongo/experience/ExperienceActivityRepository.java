package com.jd.paas.custom.mp.core.repository.mongo.experience;

import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.mp.contract.base.BasePageRequest;
import com.jd.paas.custom.mp.contract.request.experience.ExperienceActivityListRequest;
import com.jd.paas.custom.mp.contract.response.dto.experience.ExperienceActivityDto;
import com.jd.paas.custom.mp.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.pojo.mongo.experience.ExperienceActivity;
import com.mongodb.ReadPreference;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

@Repository
public class ExperienceActivityRepository extends GrandJoyBaseRepository<ExperienceActivity, Long> {

    /**
     * 根据条件分页查询体验活动列表
     */
    public Pager<ExperienceActivityDto> findByCondition(ExperienceActivityListRequest request) {
        Criteria criteria = new Criteria();
        
        // 活动名称模糊搜索
        if (StringUtils.isNotBlank(request.getActivityName())) {
            criteria.and("activityName").regex(".*" + request.getActivityName() + ".*", "i");
        }
        
        // 活动ID精确搜索
        if (request.getActivityId() != null) {
            criteria.and(DBConst.ID).is(request.getActivityId());
        }
        
        // 活动状态筛选
        if (request.getActivityStatus() != null) {
            criteria.and("activityStatus").is(request.getActivityStatus());
        }
        
        // 投放项目筛选
        if (request.getRedeemableItem() != null) {
            criteria.and("deployProjects.deployProjectId").is(request.getRedeemableItem());
        }
        
        // 发布时间范围筛选
        if (request.getPublishStartTime() != null && request.getPublishEndTime() != null) {
            criteria.and("CreateTime").gte(request.getPublishStartTime()).lte(request.getPublishEndTime());
        } else if (request.getPublishStartTime() != null) {
            criteria.and("CreateTime").gte(request.getPublishStartTime());
        } else if (request.getPublishEndTime() != null) {
            criteria.and("CreateTime").lte(request.getPublishEndTime());
        }
        
        BasePageRequest pageRequest = new BasePageRequest();
        pageRequest.setPageSize(request.getPageSize());
        pageRequest.setPageIndex(request.getPageIndex());
        return getPageList(criteria, pageRequest, "CreateTime", Sort.Direction.DESC, ExperienceActivityDto.class, null);
    }

    /**
     * 根据ID查找体验活动
     */
    public ExperienceActivity findByStringId(Long id) {
        if (id == null) {
            return null;
        }
        try {
            //查询主库
            getMongoTemplate().setReadPreference(ReadPreference.primaryPreferred());
            Criteria criteria = Criteria.where(DBConst.ID).is(id)
                    .and(DBConst.IS_DEL).is(false);
            return queryOne(criteria);
        }catch (Exception ex)
        {
            return null;
        }finally {
            getMongoTemplate().setReadPreference(ReadPreference.secondaryPreferred());
        }
    }


}

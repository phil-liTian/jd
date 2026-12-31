package com.jd.paas.custom.mp.core.repository.mongo.experience;

import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.mp.contract.base.BasePageRequest;
import com.jd.paas.custom.mp.contract.request.experience.ExperiencePasswordListRequest;
import com.jd.paas.custom.mp.contract.response.dto.experience.ExperiencePasswordDto;
import com.jd.paas.custom.mp.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.pojo.mongo.experience.ExperiencePassword;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

@Repository
public class ExperiencePasswordRepository extends GrandJoyBaseRepository<ExperiencePassword, Long> {

    /**
     * 根据条件分页查询口令列表
     */
    public Pager<ExperiencePassword> findEntityByCondition(ExperiencePasswordListRequest request) {
        Criteria criteria = Criteria.where("activityId").is(request.getActivityId());
        BasePageRequest pageRequest = new BasePageRequest();
        pageRequest.setPageSize(request.getPageSize());
        pageRequest.setPageIndex(request.getPageIndex());
        return getPageList(criteria, pageRequest, "CreateTime", Sort.Direction.DESC, ExperiencePassword.class, null);
    }

    /**
     * 根据内容查找口令（排除指定ID）
     */
    public ExperiencePassword findByContentExcludeId(String passwordContent, Long excludeId) {
        Criteria criteria = Criteria.where(DBConst.ID).ne(excludeId)
                .and(DBConst.IS_DEL).is(false)
                .and("passwordContent").is(passwordContent);
        return queryOne(criteria);
    }

    /**
     * 根据ID查找口令
     */
    public ExperiencePassword findByStringId(Long id) {
        if (id == null) {
            return null;
        }
        Criteria criteria = Criteria.where(DBConst.ID).is(id)
                .and(DBConst.IS_DEL).is(false);
        return queryOne(criteria);
    }


    /**
     * 根据活动ID查找有效口令列表
     * 条件：启用状态(publishStatus=2)
     */
    public Pager<ExperiencePasswordDto> findValidPasswordsByActivity(Long activityId) {
        Criteria criteria = Criteria.where("activityId").is(activityId)
                .and("publishStatus").is(2); // 2-启用状态
        
        BasePageRequest pageRequest = new BasePageRequest();
        pageRequest.setPageSize(1000); // 最多查询1000条
        pageRequest.setPageIndex(1);
        
        return getPageList(criteria, pageRequest, "CreateTime", Sort.Direction.DESC, ExperiencePasswordDto.class, null);
    }

}

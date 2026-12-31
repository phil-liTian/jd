package com.jd.paas.custom.mp.core.repository.mongo.enterprise;

import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.mp.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.mp.contract.request.enterprise.EnterpriseLevelChangeLogListRequest;
import com.jd.paas.custom.mp.contract.response.dto.enterprise.EnterpriseLevelChangeLogDTO;
import com.jd.paas.custom.pojo.mongo.enterprise.EnterpriseLevelChangeLog;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc 企业等级变更记录仓储
 */
@Repository
public class EnterpriseLevelChangeLogRepository extends GrandJoyBaseRepository<EnterpriseLevelChangeLog, Long> {

    /**
     * 等级变更记录列表分页（字段与 DTO 同名，直接映射）
     */
    public Pager<EnterpriseLevelChangeLogDTO> findPage(EnterpriseLevelChangeLogListRequest request) {
        Criteria criteria = Criteria.where(DBConst.IS_DEL).is(false);
        if (request.getGroupId() != null && request.getGroupId() > 0) {
            criteria.and("groupId").is(request.getGroupId());
        }
        if (request.getEnterpriseId() != null && request.getEnterpriseId() > 0) {
            criteria.and("enterpriseId").is(request.getEnterpriseId());
        }
        if (request.getChangeSource() != null && request.getChangeSource() > 0) {
            criteria.and("changeSource").is(request.getChangeSource());
        }
        if (request.getChangeStartTime() != null && request.getChangeEndTime() != null) {
            criteria.and(DBConst.CREATE_TIME).gte(request.getChangeStartTime()).lt(request.getChangeEndTime());
        } else if (request.getChangeStartTime() != null) {
            criteria.and(DBConst.CREATE_TIME).gte(request.getChangeStartTime());
        } else if (request.getChangeEndTime() != null) {
            criteria.and(DBConst.CREATE_TIME).lt(request.getChangeEndTime());
        }
        return getPageList(criteria, request, DBConst.CREATE_TIME, Sort.Direction.DESC, EnterpriseLevelChangeLogDTO.class, null);
    }
}

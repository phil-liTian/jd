package com.jd.mallcoo.open.repository.open;

import com.jd.mallcoo.open.contract.mpapi.GetApiReactionLogListPageRequest;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.model.mongo.open.constant.ModelConstant;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiReactionLog;
import com.jd.mallcoo.open.repository.base.OpenBaseMongoRepository;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;
import org.springframework.util.StringUtils;

/**
 * @author zhangzhiheng19
 */
@Repository
public class ApiReactionLogRepository extends OpenBaseMongoRepository<ApiReactionLog, Long> {

    public ApiReactionLog addApiReactionLog(ApiReactionLog apiReactionLog) {
        return insertAndReturn(apiReactionLog);
    }

    public Pager<ApiReactionLog> pageList(GetApiReactionLogListPageRequest request) {

        Criteria criteria = Criteria.where(ModelConstant.TYPE).is(request.getType());

        if (request.getRequestStartTime() != null && request.getRequestEndTime() != null) {
            criteria = criteria.andOperator(
            Criteria.where(ModelConstant.REQUEST_TIME).gte(request.getRequestStartTime()),
            Criteria.where(ModelConstant.REQUEST_TIME).lte(request.getRequestEndTime())
            );
        }

        if (StringUtils.hasLength(request.getPublicKey())) {
            criteria = criteria.and(ModelConstant.PUBLIC_KEY).is(request.getPublicKey());
        }

        if (StringUtils.hasLength(request.getSign())) {
            criteria = criteria.and(ModelConstant.SIGN).is(request.getSign());
        }

        if (StringUtils.hasLength(request.getAppId())) {
            criteria = criteria.and(ModelConstant.APP_ID).is(request.getAppId());
        }

        if (StringUtils.hasLength(request.getTraceId())) {
            criteria = criteria.and(ModelConstant.TRACE_ID).is(request.getTraceId());
        }

        Query query = new Query(criteria);
        return getPageList(query, request.getPageIndex(), request.getPageSize(),
        Sort.by(Sort.Direction.DESC, ModelConstant.ID));
    }

}

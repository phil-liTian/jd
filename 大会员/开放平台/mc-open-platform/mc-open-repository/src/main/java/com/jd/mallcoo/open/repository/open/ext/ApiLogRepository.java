package com.jd.mallcoo.open.repository.open.ext;

import com.jd.mallcoo.open.contract.mpapi.GetApiLogListPageRequest;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.model.mongo.open.ext.entity.ApiLog;
import com.jd.mallcoo.open.repository.base.OpenExtBaseMongoRepository;
import java.util.regex.Pattern;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;
import org.springframework.util.StringUtils;

/**
 * 接口日志管理
 *
 * @author zhangzhiheng19
 */
@Repository
public class ApiLogRepository extends OpenExtBaseMongoRepository<ApiLog, String> {

    public ApiLog addApiLog(ApiLog apiLog) {

        return insertAndReturn(apiLog);
    }

    private static final String ID = "_id";

    private static final String API_NAME = "APIName";

    private static final String TIME = "RequestTime";

    private static final String APP_ID = "AppID";

    private static final String PUBLIC_KEY = "PublicKey";

    private static final String SIGN = "Sign";

    private static final String TRACE_ID = "TraceID";

    public Pager<ApiLog> pageList(GetApiLogListPageRequest request) {

        Criteria criteria = new Criteria();

        if (request.getApiName() != null && !"".equals(request.getApiName())) {
            Pattern pattern = Pattern.compile("^.*" + request.getApiName() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and(API_NAME).regex(pattern);
        }

        if (request.getRequestStartTime() != null && request.getRequestEndTime() != null) {
            criteria = criteria.andOperator(
            Criteria.where(TIME).gte(request.getRequestStartTime()),
            Criteria.where(TIME).lte(request.getRequestEndTime())
            );
        }

        if (StringUtils.hasLength(request.getPublicKey())) {
            criteria = criteria.and(PUBLIC_KEY).is(request.getPublicKey());
        }

        if (StringUtils.hasLength(request.getSign())) {
            criteria = criteria.and(SIGN).is(request.getSign());
        }

        if (StringUtils.hasLength(request.getTraceId())) {
            criteria = criteria.and(TRACE_ID).is(request.getTraceId());
        }

        if (StringUtils.hasLength(request.getAppId())) {
            criteria = criteria.and(APP_ID).is(request.getAppId());
        }

        Query query = new Query(criteria);
        return getPageList(query, request.getPageIndex(), request.getPageSize(),
        Sort.by(Sort.Direction.DESC, ID));
    }

}

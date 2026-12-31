package com.jd.mallcoo.open.repository.open;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.open.contract.mpapi.GetApiConfigListPageRequest;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.enums.StatusEnum;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiConfig;
import com.jd.mallcoo.open.repository.base.OpenBaseMongoRepository;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;
import java.util.regex.Pattern;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.StringUtils;

@Repository
public class ApiConfigRepository extends OpenBaseMongoRepository<ApiConfig, Long> {

    public List<ApiConfig> findListByApiUrl(String apiUrl) {
        Criteria criteria = Criteria.where("Status").ne(StatusEnum.Deleted.getCode());
        // 模糊匹配 忽略大小写
        Pattern pattern = Pattern.compile("^.*" + apiUrl + ".*$", Pattern.CASE_INSENSITIVE);
        criteria.and("ApiUrl").is(pattern);
        Query query = new Query(criteria);
        return getList(query);
    }

    public List<ApiConfig> findListByMethod(String method) {
        Criteria criteria = Criteria.where("Status").ne(StatusEnum.Deleted.getCode());
        criteria.and("method").is(method);
        Query query = new Query(criteria);
        return getList(query);
    }

    public Pager<ApiConfig> pageList(GetApiConfigListPageRequest request) {

        Criteria criteria = Criteria.where("HideFlag").ne(true);

        if (!StringUtils.isEmpty(request.getApiName())) {
            criteria.and("APIName").regex(request.getApiName());
        }

        if (request.getStatus() != null) {
            criteria.and("Status").is(request.getStatus());
        } else {
            criteria.and("Status").ne(StatusEnum.Deleted.getCode());
        }

        if (request.getBizId() != null) {
            criteria.and("BizID").is(request.getBizId());
        }

        if (request.getRequestType() != null) {
            criteria.and("RequestType").is(request.getRequestType());
        }

        if (!StringUtils.isEmpty(request.getUpdator())) {
            criteria.and("Updator").is(request.getUpdator());
        }

        if (request.getUseType() != null) {
            criteria.and("UseType").is(request.getUseType());
        }

        if (!StringUtils.isEmpty(request.getPublishDateTimeStart()) && !StringUtils.isEmpty(request.getPublishDateTimeEnd())) {
            criteria = criteria.andOperator(
            Criteria.where("PublishTime").gte(LocalDateTime.parse(request.getPublishDateTimeStart(), DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"))),
            Criteria.where("PublishTime").lte(LocalDateTime.parse(request.getPublishDateTimeEnd(), DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")))
            );
        }

        if (!StringUtils.isEmpty(request.getFirstOnlineDateTimeStart()) && !StringUtils.isEmpty(request.getFirstOnlineDateTimeEnd())) {
            criteria = criteria.andOperator(
            Criteria.where("FirstOnlineTime").gte(LocalDateTime.parse(request.getFirstOnlineDateTimeStart(), DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"))),
            Criteria.where("FirstOnlineTime").lte(LocalDateTime.parse(request.getFirstOnlineDateTimeEnd(), DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")))
            );
        }

        // 模糊匹配 忽略大小写
        if (!StringUtils.isEmpty(request.getApiUrl())) {
            Pattern pattern = Pattern.compile("^.*" + request.getApiUrl() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria.and("ApiUrl").regex(pattern);
        }

        Query query = new Query(criteria);
        return getPageList(query, request.getPageIndex(), request.getPageSize(),
        Sort.by(Sort.Direction.DESC, "_id"));
    }

    public ApiConfig getById(Long id) {
        Query query = new Query(Criteria.where("_id").is(id).and("Status").ne(StatusEnum.Deleted.getCode()));
        return get(query);
    }

    public boolean existsByApiName(String apiName) {
        Query query = new Query(Criteria.where("APIName").is(apiName).and("Status").ne(StatusEnum.Deleted.getCode()));
        return count(query) > 0;
    }

    public boolean existsByApiUrl(String apiUrl) {
        Query query = new Query(Criteria.where("ApiUrl").is(apiUrl).and("Status").ne(StatusEnum.Deleted.getCode()));
        return count(query) > 0;
    }

    public List<ApiConfig> findListByApiName(String apiName) {
        Query query = new Query(Criteria.where("APIName").is(apiName).and("Status").ne(StatusEnum.Deleted.getCode()));
        return getList(query);
    }

    public List<ApiConfig> findListByApiUrl(List<String> apiUrlList) {
        Query query = new Query(Criteria.where("ApiUrl").in(apiUrlList).and("Status").ne(StatusEnum.Deleted.getCode()));
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        return getList(query);
    }

    public void deleteById(Long id) {
        Query query = new Query(Criteria.where("_id").is(id));

        Update update = new Update();
        update.set("UpdatorID", AuthContextUtil.getCurrentUser().getId());
        update.set("Updator", AuthContextUtil.getCurrentUser().getName());
        update.set("UpdateTime", LocalDateTime.now());
        update.set("Status", StatusEnum.Deleted.getCode());

        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    public ApiConfig addApiConfig(ApiConfig apiConfig) {
        var userName = AuthContextUtil.getCurrentUser().getName();
        var userId = AuthContextUtil.getCurrentUser().getId();
        var now = LocalDateTime.now();

        apiConfig.setCreateTime(now);
        apiConfig.setCreator(userName);
        apiConfig.setCreatorId(userId);
        apiConfig.setUpdateTime(now);
        apiConfig.setUpdator(userName);
        apiConfig.setUpdatorId(userId);
        return insertAndReturn(apiConfig);
    }

    public void updatePublishStatus(ApiConfig apiConfig) {
        var now = LocalDateTime.now();
        Query query = new Query(Criteria.where("_id").is(apiConfig.getId()));

        Update update = new Update();
        update.set("UpdatorID", AuthContextUtil.getCurrentUser().getId());
        update.set("Updator", AuthContextUtil.getCurrentUser().getName());
        update.set("UpdateTime", LocalDateTime.now());

        update.set("Status", apiConfig.getStatus());
        if (apiConfig.getStatus() == 1) {
            update.set("PublishTime", now);
        }

        if (apiConfig.getStatus() == 3 && apiConfig.getFirstOnlineTime() == null) {
            update.set("FirstOnlineTime", now);
        }

        if (!StringUtils.isEmpty(apiConfig.getApiUrl())) {
            update.set("ApiUrl", apiConfig.getApiUrl());
        }

        if (apiConfig.getHideFlag() != null) {
            update.set("HideFlag", apiConfig.getHideFlag());
        }

        if (apiConfig.getLimitEditFlag() != null) {
            update.set("LimitEditFlag", apiConfig.getLimitEditFlag());
        }

        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    public void updateLimitEditFlag(ApiConfig apiConfig) {
        Query query = new Query(Criteria.where("_id").is(apiConfig.getId()));

        Update update = new Update();
        update.set("UpdatorID", AuthContextUtil.getCurrentUser().getId());
        update.set("Updator", AuthContextUtil.getCurrentUser().getName());
        update.set("UpdateTime", LocalDateTime.now());
        update.set("LimitEditFlag", apiConfig.getLimitEditFlag());

        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    public void updateApiConfig(ApiConfig apiConfig) {
        Query query = new Query(Criteria.where("_id").is(apiConfig.getId()));

        Update update = new Update();
        update.set("UpdatorID", AuthContextUtil.getCurrentUser().getId());
        update.set("Updator", AuthContextUtil.getCurrentUser().getName());
        update.set("UpdateTime", LocalDateTime.now());
        update.set("BizID", apiConfig.getBizId());
        update.set("BizName", apiConfig.getBizName());
        update.set("UseType", apiConfig.getUseType());
        update.set("APIName", apiConfig.getApiName());
        update.set("Desc", apiConfig.getDesc());
        update.set("InnerApiUrl", apiConfig.getInnerApiUrl());
        update.set("InnerApiVersion", apiConfig.getInnerApiVersion());
        update.set("ApiUrl", apiConfig.getApiUrl());
        update.set("BizPath", apiConfig.getBizPath());
        update.set("VersionPath", apiConfig.getVersionPath());
        update.set("ActPath", apiConfig.getActPath());
        update.set("RequestType", apiConfig.getRequestType());
        update.set("ParamType", apiConfig.getParamType());
        update.set("ContentType", apiConfig.getContentType());
        update.set("RequestStr", apiConfig.getRequestStr());
        update.set("ReturnStr", apiConfig.getReturnStr());
        update.set("ExceptionStr", apiConfig.getExceptionStr());
        update.set("Remark", apiConfig.getRemark());
        update.set("ReadTimeout", apiConfig.getReadTimeout());
        update.set("Source", apiConfig.getSource());
        update.set("Method", apiConfig.getMethod());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    public void updateSimApiConfig(ApiConfig apiConfig) {
        Query query = new Query(Criteria.where("_id").is(apiConfig.getId()));

        Update update = new Update();
        update.set("UpdatorID", AuthContextUtil.getCurrentUser().getId());
        update.set("Updator", AuthContextUtil.getCurrentUser().getName());
        update.set("UpdateTime", LocalDateTime.now());
        // 接口一旦被发布过，则只允许编辑接口业务类别、使用属性、接口名称、接口描述、注意事项；
        update.set("BizID", apiConfig.getBizId());
        update.set("BizName", apiConfig.getBizName());
        update.set("UseType", apiConfig.getUseType());
        update.set("APIName", apiConfig.getApiName());
        update.set("Desc", apiConfig.getDesc());
        update.set("Remark", apiConfig.getRemark());

        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    public void updateDocumentId(Long id, Long docId) {
        Query query = new Query(Criteria.where("_id").is(id));

        Update update = new Update();
        update.set("UpdatorID", AuthContextUtil.getCurrentUser().getId());
        update.set("Updator", AuthContextUtil.getCurrentUser().getName());
        update.set("UpdateTime", LocalDateTime.now());
        update.set("DocId", docId);

        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

}

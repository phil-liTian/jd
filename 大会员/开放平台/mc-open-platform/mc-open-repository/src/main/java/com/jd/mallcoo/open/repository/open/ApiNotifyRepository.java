package com.jd.mallcoo.open.repository.open;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.open.contract.mpapi.GetApiNotifyListPageRequest;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.enums.StatusEnum;
import com.jd.mallcoo.open.model.mongo.open.constant.ModelConstant;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiNotify;
import com.jd.mallcoo.open.repository.base.OpenBaseMongoRepository;
import java.time.LocalDateTime;
import java.util.List;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.StringUtils;

/**
 * @author zhangzhiheng19
 */
@Repository
public class ApiNotifyRepository extends OpenBaseMongoRepository<ApiNotify, Long> {

    public ApiNotify getByCode(String code) {
        Criteria criteria = Criteria.where(ModelConstant.CODE).is(code)
        .and(ModelConstant.STATUS).is(3);
        Query query = new Query(criteria);
        return get(query);
    }

    public Pager<ApiNotify> pageList(GetApiNotifyListPageRequest request) {

        Criteria criteria = Criteria.where(ModelConstant.HIDE_FLAG).ne(true);

        if (StringUtils.hasLength(request.getName())) {
            criteria = criteria.and(ModelConstant.NAME).regex(request.getName());
        }

        if (request.getStatus() != null) {
            criteria = criteria.and(ModelConstant.STATUS).is(request.getStatus());
        } else {
            criteria = criteria.and(ModelConstant.STATUS).ne(StatusEnum.Deleted.getCode());
        }

        if (StringUtils.hasLength(request.getUpdator())) {
            criteria = criteria.and(ModelConstant.UPDATOR).regex(request.getUpdator());
        }

        if (request.getBizId() != null) {
            criteria = criteria.and("BizID").is(request.getBizId());
        }

        if (request.getUseType() != null) {
            criteria = criteria.and("UseType").is(request.getUseType());
        }

        if (request.getFirstOnlineDateTimeStart() != null && request.getFirstOnlineDateTimeEnd() != null) {
            criteria = criteria.andOperator(
            Criteria.where(ModelConstant.FIRST_ONLINE_TIME).gte(request.getFirstOnlineDateTimeStart()),
            Criteria.where(ModelConstant.FIRST_ONLINE_TIME).lte(request.getFirstOnlineDateTimeEnd()));
        }

        Query query = new Query(criteria);
        return getPageList(query, request.getPageIndex(), request.getPageSize(),
        Sort.by(Sort.Direction.DESC, ModelConstant.ID));
    }

    public List<ApiNotify> findListByStatus(Integer status) {
        Query query = new Query(Criteria.where(ModelConstant.HIDE_FLAG).ne(true)
        .and(ModelConstant.STATUS).is(status));
        query.with(Sort.by(Sort.Direction.DESC, ModelConstant.ID));
        return getList(query);
    }

    public List<ApiNotify> listAll() {
        Query query = new Query(Criteria.where(ModelConstant.STATUS).ne(StatusEnum.Deleted.getCode()));
        query.with(Sort.by(Sort.Direction.DESC, ModelConstant.ID));
        return getList(query);
    }

    public boolean existsByName(String name, Long id) {
        Criteria criteria = Criteria.where(ModelConstant.NAME).is(name).and(ModelConstant.STATUS).ne(StatusEnum.Deleted.getCode());

        if (id != null) {
            criteria.and(ModelConstant.ID).ne(id);
        }

        Query query = new Query(criteria);
        return count(query) > 0;
    }

    public boolean existsByCode(String code, Long id) {
        Criteria criteria = Criteria.where(ModelConstant.CODE).is(code).and(ModelConstant.STATUS).ne(StatusEnum.Deleted.getCode());

        if (id != null) {
            criteria.and(ModelConstant.ID).ne(id);
        }

        Query query = new Query(criteria);
        return count(query) > 0;
    }

    public List<ApiNotify> findListByCode(String code) {
        Query query = new Query(Criteria.where(ModelConstant.CODE).is(code).and(ModelConstant.STATUS).ne(StatusEnum.Deleted.getCode()));
        return getList(query);
    }

    public List<ApiNotify> findListByName(String name) {
        Query query = new Query(Criteria.where(ModelConstant.NAME).is(name).and(ModelConstant.STATUS).ne(StatusEnum.Deleted.getCode()));
        return getList(query);
    }

    public ApiNotify getById(Long id) {
        Query query = new Query(Criteria.where(ModelConstant.ID).is(id).and(ModelConstant.STATUS).ne(StatusEnum.Deleted.getCode()));
        return get(query);
    }

    public void deleteById(Long id) {
        Query query = new Query(Criteria.where(ModelConstant.ID).is(id));

        Update update = new Update();
        update.set(ModelConstant.UPDATOR_ID, AuthContextUtil.getCurrentUser().getId());
        update.set(ModelConstant.UPDATOR, AuthContextUtil.getCurrentUser().getName());
        update.set(ModelConstant.UPDATE_TIME, LocalDateTime.now());
        update.set(ModelConstant.STATUS, StatusEnum.Deleted.getCode());

        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    public ApiNotify addApiNotify(ApiNotify apiNotify) {
        var userName = AuthContextUtil.getCurrentUser().getName();
        var userId = AuthContextUtil.getCurrentUser().getId();
        var now = LocalDateTime.now();

        apiNotify.setCreateTime(now);
        apiNotify.setCreator(userName);
        apiNotify.setCreatorId(userId);
        apiNotify.setUpdateTime(now);
        apiNotify.setUpdator(userName);
        apiNotify.setUpdatorId(userId);
        return insertAndReturn(apiNotify);
    }

    public void updateStatus(ApiNotify apiNotify) {
        var now = LocalDateTime.now();
        Query query = new Query(Criteria.where(ModelConstant.ID).is(apiNotify.getId()));

        Update update = new Update();
        update.set(ModelConstant.UPDATOR_ID, AuthContextUtil.getCurrentUser().getId());
        update.set(ModelConstant.UPDATOR, AuthContextUtil.getCurrentUser().getName());
        update.set(ModelConstant.UPDATE_TIME, LocalDateTime.now());
        update.set(ModelConstant.STATUS, apiNotify.getStatus());

        if (apiNotify.getHideFlag() != null) {
            update.set(ModelConstant.HIDE_FLAG, apiNotify.getHideFlag());
        }

        if (apiNotify.getLimitEditFlag() != null) {
            update.set(ModelConstant.LIMIT_EDIT_FLAG, apiNotify.getLimitEditFlag());
        }

        // 上线
        if (apiNotify.getStatus() == 3 && apiNotify.getFirstOnlineTime() == null) {
            update.set(ModelConstant.FIRST_ONLINE_TIME, now);
        }

        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    public void updateApiNotify(ApiNotify apiNotify) {
        Query query = new Query(Criteria.where(ModelConstant.ID).is(apiNotify.getId()));

        Update update = new Update();
        update.set(ModelConstant.UPDATOR_ID, AuthContextUtil.getCurrentUser().getId());
        update.set(ModelConstant.UPDATOR, AuthContextUtil.getCurrentUser().getName());
        update.set(ModelConstant.UPDATE_TIME, LocalDateTime.now());
        update.set(ModelConstant.NAME, apiNotify.getName());
        update.set("BizID", apiNotify.getBizId());
        update.set("BizName", apiNotify.getBizName());
        update.set("UseType", apiNotify.getUseType());
        update.set("Desc", apiNotify.getDesc());
        update.set("Version", apiNotify.getVersion());
        update.set("DecryptDesc", apiNotify.getDecryptDesc());
        update.set("Source", apiNotify.getSource());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    public void updateDocumentId(Long id, Long docId) {
        Query query = new Query(Criteria.where(ModelConstant.ID).is(id));

        Update update = new Update();
        update.set(ModelConstant.UPDATOR_ID, AuthContextUtil.getCurrentUser().getId());
        update.set(ModelConstant.UPDATOR, AuthContextUtil.getCurrentUser().getName());
        update.set(ModelConstant.UPDATE_TIME, LocalDateTime.now());
        update.set("DocId", docId);

        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    public void updateLimitEditFlag(ApiNotify apiNotify) {
        Query query = new Query(Criteria.where(ModelConstant.ID).is(apiNotify.getId()));

        Update update = new Update();
        update.set(ModelConstant.UPDATOR_ID, AuthContextUtil.getCurrentUser().getId());
        update.set(ModelConstant.UPDATOR, AuthContextUtil.getCurrentUser().getName());
        update.set(ModelConstant.UPDATE_TIME, LocalDateTime.now());
        update.set(ModelConstant.LIMIT_EDIT_FLAG, apiNotify.getLimitEditFlag());

        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

}

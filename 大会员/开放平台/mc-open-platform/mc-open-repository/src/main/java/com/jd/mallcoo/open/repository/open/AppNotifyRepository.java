package com.jd.mallcoo.open.repository.open;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.open.enums.StatusEnum;
import com.jd.mallcoo.open.model.mongo.open.constant.ModelConstant;
import com.jd.mallcoo.open.model.mongo.open.entity.AppNotify;
import com.jd.mallcoo.open.repository.base.OpenBaseMongoRepository;
import java.time.LocalDateTime;
import java.util.Collection;
import java.util.List;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * 应用订阅通知管理
 *
 * @author zhangzhiheng19
 */
@Repository
public class AppNotifyRepository extends OpenBaseMongoRepository<AppNotify, Long> {

    public List<AppNotify> findListByAppIdAndNotifyIdAndStatus(String appId, long notifyId, Integer status) {
        Criteria criteria = Criteria.where(ModelConstant.APP_ID).is(appId)
        .and(ModelConstant.NOTIFY_ID).is(notifyId);

        if (status != null) {
            criteria = criteria.and(ModelConstant.STATUS).is(status);
        } else {
            criteria = criteria.and(ModelConstant.STATUS).ne(StatusEnum.Deleted.getCode());
        }

        Query query = new Query(criteria);
        return getList(query);
    }

    public List<AppNotify> findListByNotifyIdAndStatus(Long notifyId, Integer status) {
        Criteria criteria = Criteria.where(ModelConstant.NOTIFY_ID).is(notifyId);

        if (status != null) {
            criteria = criteria.and(ModelConstant.STATUS).is(status);
        } else {
            criteria = criteria.and(ModelConstant.STATUS).ne(StatusEnum.Deleted.getCode());
        }

        Query query = new Query(criteria);
        return getList(query);
    }

    public List<AppNotify> findListByNotifyIds(List<Long> notifyIdList) {
        Criteria criteria = Criteria.where(ModelConstant.STATUS).ne(StatusEnum.Deleted.getCode())
        .and(ModelConstant.NOTIFY_ID).in(notifyIdList);

        Query query = new Query(criteria);
        return getList(query);
    }

    public List<AppNotify> findListByAppId(String appId) {
        Query query = new Query(Criteria.where(ModelConstant.STATUS).ne(StatusEnum.Deleted.getCode()).and(ModelConstant.APP_ID).is(appId));
        query.with(Sort.by(Sort.Direction.DESC, ModelConstant.ID));
        return getList(query);
    }

    public AppNotify addAppNotify(AppNotify appNotify) {
        var userName = AuthContextUtil.getCurrentUser().getName();
        var userId = AuthContextUtil.getCurrentUser().getId();
        var now = LocalDateTime.now();

        appNotify.setCreateTime(now);
        appNotify.setCreator(userName);
        appNotify.setCreatorId(userId);
        appNotify.setUpdateTime(now);
        appNotify.setUpdator(userName);
        appNotify.setUpdatorId(userId);
        return insertAndReturn(appNotify);
    }

    public Collection<AppNotify> insertBatch(List<AppNotify> appNotifyList) {
        return insertAllAndReturn(appNotifyList);
    }

    public AppNotify updateStatus(AppNotify appNotify) {
        Query query = new Query(Criteria.where(ModelConstant.ID).is(appNotify.getId()));
        Update update = new Update();
        update.set(ModelConstant.UPDATOR_ID, AuthContextUtil.getCurrentUser().getId());
        update.set(ModelConstant.UPDATOR, AuthContextUtil.getCurrentUser().getName());
        update.set(ModelConstant.UPDATE_TIME, LocalDateTime.now());
        update.set(ModelConstant.STATUS, appNotify.getStatus());
        return findOneAndUpdate(query, update);
    }

    public AppNotify updateAppNotify(AppNotify appNotify) {
        Query query = new Query(Criteria.where(ModelConstant.ID).is(appNotify.getId()));
        Update update = new Update();
        update.set(ModelConstant.UPDATOR_ID, AuthContextUtil.getCurrentUser().getId());
        update.set(ModelConstant.UPDATOR, AuthContextUtil.getCurrentUser().getName());
        update.set(ModelConstant.UPDATE_TIME, LocalDateTime.now());
        update.set("NotifyUrl", appNotify.getNotifyUrl());
        return findOneAndUpdate(query, update);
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

    public void updateNotifyId(long newId, List<Long> idList) {
        Query query = new Query(Criteria.where(ModelConstant.NOTIFY_ID).in(idList));
        Update update = new Update();
        update.set(ModelConstant.UPDATOR_ID, AuthContextUtil.getCurrentUser().getId());
        update.set(ModelConstant.UPDATOR, AuthContextUtil.getCurrentUser().getName());
        update.set(ModelConstant.UPDATE_TIME, LocalDateTime.now());
        update.set(ModelConstant.NOTIFY_ID, newId);
        getMongoTemplate().updateMulti(query, update, getEntityClass());
    }

}

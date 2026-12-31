package com.jd.mallcoo.open.repository.open;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.open.enums.StatusEnum;
import com.jd.mallcoo.open.model.mongo.open.constant.ModelConstant;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiNotifyParam;
import com.jd.mallcoo.open.repository.base.OpenBaseMongoRepository;
import java.time.LocalDateTime;
import java.util.List;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * @author zhangzhiheng19
 */
@Repository
public class ApiNotifyParamRepository extends OpenBaseMongoRepository<ApiNotifyParam, Long> {

    /**
    * 根据 refNotifyId 查询参数
    */
    public List<ApiNotifyParam> findListByRefNotifyId(Long refNotifyId) {
        Query query = new Query(Criteria.where(ModelConstant.STATUS).ne(StatusEnum.Deleted.getCode()).and(ModelConstant.REF_NOTIFY_ID).is(refNotifyId));
        query.with(Sort.by(Sort.Direction.ASC, "SortNum"));
        return getList(query);
    }

    /**
    * 新增请求/返回参数
    */
    public ApiNotifyParam addApiNotifyParam(ApiNotifyParam apiNotifyParam) {
        var now = LocalDateTime.now();
        var userName = AuthContextUtil.getCurrentUser().getName();
        var userId = AuthContextUtil.getCurrentUser().getId();

        apiNotifyParam.setCreateTime(now);
        apiNotifyParam.setCreator(userName);
        apiNotifyParam.setCreatorId(userId);

        return insertAndReturn(apiNotifyParam);
    }

    /**
    * 删除参数
    */
    public void deleteByRefNotifyId(Long refNotifyId) {
        Query query = new Query(Criteria.where(ModelConstant.STATUS).ne(StatusEnum.Deleted.getCode()).and(ModelConstant.REF_NOTIFY_ID).is(refNotifyId));
        Update update = new Update();
        update.set(ModelConstant.UPDATOR_ID, AuthContextUtil.getCurrentUser().getId());
        update.set(ModelConstant.UPDATOR, AuthContextUtil.getCurrentUser().getName());
        update.set(ModelConstant.UPDATE_TIME, LocalDateTime.now());
        update.set(ModelConstant.STATUS, StatusEnum.Deleted.getCode());
        getMongoTemplate().updateMulti(query, update, getEntityClass());
    }

    /**
    * 接口上线时更新HotEditFlag字段
    */
    public void updateHotEditFlag(Long refNotifyId) {
        Query query = new Query(Criteria.where(ModelConstant.REF_NOTIFY_ID).is(refNotifyId).and(ModelConstant.STATUS).ne(StatusEnum.Deleted.getCode()));

        Update update = new Update();
        update.set(ModelConstant.UPDATOR_ID, AuthContextUtil.getCurrentUser().getId());
        update.set(ModelConstant.UPDATOR, AuthContextUtil.getCurrentUser().getName());
        update.set(ModelConstant.UPDATE_TIME, LocalDateTime.now());
        update.set(ModelConstant.HOT_EDIT, false);

        getMongoTemplate().updateMulti(query, update, getEntityClass());
    }

}

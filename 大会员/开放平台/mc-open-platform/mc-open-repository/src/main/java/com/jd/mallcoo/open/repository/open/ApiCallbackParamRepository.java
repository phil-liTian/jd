package com.jd.mallcoo.open.repository.open;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.open.model.mongo.open.constant.ModelConstant;
import com.jd.mallcoo.open.enums.StatusEnum;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiCallbackParam;
import com.jd.mallcoo.open.repository.base.OpenBaseMongoRepository;
import java.time.LocalDateTime;
import java.util.List;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * 回调参数管理
 *
 * @author zhangzhiheng19
 */
@Repository
public class ApiCallbackParamRepository extends OpenBaseMongoRepository<ApiCallbackParam, Long> {

    /**
    * 根据 refConfigId 查询参数
    */
    public List<ApiCallbackParam> findListByRefConfigId(Long refConfigId) {
        Query query = new Query(Criteria.where(ModelConstant.STATUS).ne(StatusEnum.Deleted.getCode()).and(ModelConstant.REF_CONFIG_ID).is(refConfigId));
        query.with(Sort.by(Sort.Direction.ASC, "SortNum"));
        return getList(query);
    }

    /**
    * 新增参数
    */
    public ApiCallbackParam addApiCallbackParam(ApiCallbackParam callbackParam) {
        var now = LocalDateTime.now();
        var userName = AuthContextUtil.getCurrentUser().getName();
        var userId = AuthContextUtil.getCurrentUser().getId();

        callbackParam.setCreateTime(now);
        callbackParam.setCreator(userName);
        callbackParam.setCreatorId(userId);

        return insertAndReturn(callbackParam);
    }

    /**
    * 删除参数
    */
    public void deleteByRefConfigId(Long refConfigId) {
        Query query = new Query(Criteria.where(ModelConstant.STATUS).ne(StatusEnum.Deleted.getCode()).and(ModelConstant.REF_CONFIG_ID).is(refConfigId));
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
    public void updateHotEditFlag(Long refConfigID) {
        Query query = new Query(Criteria.where(ModelConstant.REF_CONFIG_ID).is(refConfigID).and(ModelConstant.STATUS).ne(StatusEnum.Deleted.getCode()));

        Update update = new Update();
        update.set(ModelConstant.UPDATOR_ID, AuthContextUtil.getCurrentUser().getId());
        update.set(ModelConstant.UPDATOR, AuthContextUtil.getCurrentUser().getName());
        update.set(ModelConstant.UPDATE_TIME, LocalDateTime.now());
        update.set(ModelConstant.HOT_EDIT, false);

        getMongoTemplate().updateMulti(query, update, getEntityClass());
    }

}

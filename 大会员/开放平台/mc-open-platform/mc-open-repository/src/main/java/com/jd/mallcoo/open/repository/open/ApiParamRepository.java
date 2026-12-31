package com.jd.mallcoo.open.repository.open;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.open.enums.StatusEnum;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiParam;
import com.jd.mallcoo.open.repository.base.OpenBaseMongoRepository;
import java.time.LocalDateTime;
import java.util.Collection;
import java.util.List;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

@Repository
public class ApiParamRepository extends OpenBaseMongoRepository<ApiParam, Long> {

    public List<ApiParam> findListByRefConfigIdAndType(Long refConfigId, Integer type) {
        Criteria criteria = Criteria.where("Status").ne(StatusEnum.Deleted.getCode()).and("RefConfigID").is(refConfigId);

        if (type != null) {
            criteria.and("Type").is(type);
        }

        Query query = new Query(criteria);
        return getList(query);
    }

    public List<ApiParam> findListByRefConfigIdAndParentId(Long refConfigId, Long parentId, Integer type) {
        Criteria criteria = Criteria.where("Status").ne(StatusEnum.Deleted.getCode()).and("RefConfigID").is(refConfigId);

        if (type != null) {
            criteria.and("Type").is(type);
        }

        if (parentId == null) {
            criteria.and("ParentID").exists(false);
        } else {
            criteria.and("ParentID").is(parentId);
        }

        Query query = new Query(criteria);
        return getList(query);
    }

    public List<ApiParam> findListByParentId(Long parentId) {
        Criteria criteria = Criteria.where("Status").ne(StatusEnum.Deleted.getCode()).and("ParentID").is(parentId);
        Query query = new Query(criteria);
        return getList(query);
    }

    public List<ApiParam> findListByRefConfigId(Long refConfigId, Integer type) {
        Criteria criteria = Criteria.where("Status").ne(StatusEnum.Deleted.getCode()).and("RefConfigID").is(refConfigId);

        if (type != null) {
            criteria.and("Type").is(type);
        }

        Query query = new Query(criteria);
        return getList(query);
    }

    public void deleteByRefConfigIdAndType(Long refConfigId, Integer type) {
        Criteria criteria = Criteria.where("RefConfigID").is(refConfigId);

        if (type != null) {
            criteria.and("Type").is(type);
        }

        Query query = new Query(criteria);

        Update update = new Update();
        update.set("UpdatorID", AuthContextUtil.getCurrentUser().getId());
        update.set("Updator", AuthContextUtil.getCurrentUser().getName());
        update.set("UpdateTime", LocalDateTime.now());
        update.set("Status", StatusEnum.Deleted.getCode());

        getMongoTemplate().updateMulti(query, update, getEntityClass());
    }

    public Collection<ApiParam> insertBatch(List<ApiParam> apiParamList) {
        var now = LocalDateTime.now();
        var userName = AuthContextUtil.getCurrentUser().getName();
        var userId = AuthContextUtil.getCurrentUser().getId();

        apiParamList.forEach(apiParam -> {
            apiParam.setCreateTime(now);
            apiParam.setCreator(userName);
            apiParam.setCreatorId(userId);
        });

        return insertAllAndReturn(apiParamList);
    }

    public ApiParam addApiParam(ApiParam apiParam) {
        var now = LocalDateTime.now();
        var userName = AuthContextUtil.getCurrentUser().getName();
        var userId = AuthContextUtil.getCurrentUser().getId();

        apiParam.setCreateTime(now);
        apiParam.setCreator(userName);
        apiParam.setCreatorId(userId);

        return insertAndReturn(apiParam);
    }

    public void updateApiParamHotEditFlag(Long refConfigID) {
        Query query = new Query(Criteria.where("RefConfigID").is(refConfigID).and("Status").ne(StatusEnum.Deleted.getCode()));

        Update update = new Update();
        update.set("UpdatorID", AuthContextUtil.getCurrentUser().getId());
        update.set("Updator", AuthContextUtil.getCurrentUser().getName());
        update.set("UpdateTime", LocalDateTime.now());
        update.set("HotEdit", false);

        getMongoTemplate().updateMulti(query, update, getEntityClass());
    }

}

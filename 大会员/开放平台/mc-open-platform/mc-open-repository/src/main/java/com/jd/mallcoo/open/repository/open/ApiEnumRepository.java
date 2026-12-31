package com.jd.mallcoo.open.repository.open;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.open.enums.StatusEnum;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiEnum;
import com.jd.mallcoo.open.repository.base.OpenBaseMongoRepository;
import java.time.LocalDateTime;
import java.util.Collection;
import java.util.List;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

@Repository
public class ApiEnumRepository extends OpenBaseMongoRepository<ApiEnum, Long> {

    /**
    * 根据 refParamId 查询请求/返回参数的枚举
    */
    public List<ApiEnum> findListByRefParamId(Long refParamId) {
        Query query = new Query(Criteria.where("Status").ne(StatusEnum.Deleted.getCode()).and("RefParamID").is(refParamId));
        return getList(query);
    }

    /**
    * 删除枚举
    */
    public void deleteByRefConfigIdAndRefParamId(Long refConfigId, Long refParamId) {
        Criteria criteria = Criteria.where("Status").ne(StatusEnum.Deleted.getCode()).and("RefConfigID").is(refConfigId);

        if (refParamId != null) {
            criteria.and("RefParamID").is(refParamId);
        }

        Query query = new Query(criteria);

        Update update = new Update();
        update.set("UpdatorID", AuthContextUtil.getCurrentUser().getId());
        update.set("Updator", AuthContextUtil.getCurrentUser().getName());
        update.set("UpdateTime", LocalDateTime.now());
        update.set("Status", StatusEnum.Deleted.getCode());

        getMongoTemplate().updateMulti(query, update, getEntityClass());
    }

    /**
    * 批量新增枚举
    */
    public Collection<ApiEnum> insertBatch(List<ApiEnum> apiEnumList) {
        var now = LocalDateTime.now();
        var userName = AuthContextUtil.getCurrentUser().getName();
        var userId = AuthContextUtil.getCurrentUser().getId();

        apiEnumList.forEach(apiEnum -> {
            apiEnum.setCreateTime(now);
            apiEnum.setCreator(userName);
            apiEnum.setCreatorId(userId);
        });

        return insertAllAndReturn(apiEnumList);
    }

    /**
    * 根据 refParamId 查询请求/返回参数的枚举
    */
    public List<ApiEnum> findListByRefConfigId(Long refConfigID) {
        Query query = new Query(Criteria.where("Status").ne(StatusEnum.Deleted.getCode()).and("RefConfigID").is(refConfigID));
        query.with(Sort.by(Sort.Direction.ASC, "Value"));
        return getList(query);
    }

    /**
    * 接口上线时更新HotEditFlag字段
    */
    public void updateApiEnumHotEditFlag(Long refConfigID) {
        Query query = new Query(Criteria.where("RefConfigID").is(refConfigID).and("Status").ne(StatusEnum.Deleted.getCode()));

        Update update = new Update();
        update.set("UpdatorID", AuthContextUtil.getCurrentUser().getId());
        update.set("Updator", AuthContextUtil.getCurrentUser().getName());
        update.set("UpdateTime", LocalDateTime.now());
        update.set("HotEdit", false);

        getMongoTemplate().updateMulti(query, update, getEntityClass());
    }

}

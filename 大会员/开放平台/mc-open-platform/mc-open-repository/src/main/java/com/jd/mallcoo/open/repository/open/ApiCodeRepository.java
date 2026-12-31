package com.jd.mallcoo.open.repository.open;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.open.enums.StatusEnum;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiCode;
import com.jd.mallcoo.open.repository.base.OpenBaseMongoRepository;
import java.time.LocalDateTime;
import java.util.Collection;
import java.util.List;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

@Repository
public class ApiCodeRepository extends OpenBaseMongoRepository<ApiCode, Long> {

    public List<ApiCode> findListByRefConfigId(Long refConfigId) {
        Criteria criteria = Criteria.where("Status").ne(StatusEnum.Deleted.getCode()).and("RefConfigID").is(refConfigId);
        Query query = new Query(criteria);
        return getList(query);
    }

    public void deleteByRefConfigId(Long refConfigId) {
        Query query = new Query(Criteria.where("Status").ne(StatusEnum.Deleted.getCode()).and("RefConfigID").is(refConfigId));

        Update update = new Update();
        update.set("UpdatorID", AuthContextUtil.getCurrentUser().getId());
        update.set("Updator", AuthContextUtil.getCurrentUser().getName());
        update.set("UpdateTime", LocalDateTime.now());
        update.set("Status", StatusEnum.Deleted.getCode());

        getMongoTemplate().updateMulti(query, update, getEntityClass());
    }

    public Collection<ApiCode> insertBatch(List<ApiCode> apiCodeList) {
        var now = LocalDateTime.now();
        var userName = AuthContextUtil.getCurrentUser().getName();
        var userId = AuthContextUtil.getCurrentUser().getId();

        apiCodeList.forEach(apiCode -> {
            apiCode.setCreateTime(now);
            apiCode.setCreator(userName);
            apiCode.setCreatorId(userId);
        });

        return insertAllAndReturn(apiCodeList);
    }

    public void updateApiCodeHotEditFlag(Long refConfigID) {
        Query query = new Query(Criteria.where("RefConfigID").is(refConfigID).and("Status").ne(StatusEnum.Deleted.getCode()));

        Update update = new Update();
        update.set("UpdatorID", AuthContextUtil.getCurrentUser().getId());
        update.set("Updator", AuthContextUtil.getCurrentUser().getName());
        update.set("UpdateTime", LocalDateTime.now());
        update.set("HotEdit", false);

        getMongoTemplate().updateMulti(query, update, getEntityClass());
    }

}

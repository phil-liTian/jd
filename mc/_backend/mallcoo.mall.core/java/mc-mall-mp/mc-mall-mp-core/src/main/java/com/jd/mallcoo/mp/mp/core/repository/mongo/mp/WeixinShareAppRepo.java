package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.weixin.WeixinShareApp;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 多个商场共用一个微信公众号 Repository
 * 对应 .NET: WeixinShareAppRepo
 */
@Repository
public class WeixinShareAppRepo extends SPMallBaseRepository<WeixinShareApp, Long> {

    public void insert(WeixinShareApp entity, Long userID, String userName) {
        LocalDateTime now = LocalDateTime.now();
        entity.setCreateTime(now);
        entity.setCreatorID(userID);
        entity.setCreator(userName);
        entity.setUpdateTime(now);
        entity.setUpdatorID(userID);
        entity.setUpdator(userName);
        insert(entity);
    }

    public void update(WeixinShareApp entity, Long userID, String userName) {
        LocalDateTime now = LocalDateTime.now();
        entity.setUpdateTime(now);
        entity.setUpdatorID(userID);
        entity.setUpdator(userName);
        update(entity.getId(),entity);
    }

    public void delete(Long id, Long userID, String userName) {
        WeixinShareApp entity = findById(id);
        if (entity == null) {
            return;
        }
        LocalDateTime now = LocalDateTime.now();
        entity.setStatus(Status.Deleted.getCode());
        entity.setUpdateTime(now);
        entity.setUpdatorID(userID);
        entity.setUpdator(userName);
        update(entity.getId(),entity);
    }

    public List<WeixinShareApp> getList(Long mallID, Long appMallID, String sf, String sd, int pageIndex, int pageSize) {
        Criteria criteria = getListCriteria(mallID, appMallID);
        Query query = Query.query(criteria);
        query.with(Sort.by(sd.equals("desc") ? Sort.Order.desc("ID") : Sort.Order.asc("ID")));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    public long getCount(Long mallID, Long appMallID) {
        Criteria criteria = getListCriteria(mallID, appMallID);
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    public boolean exists(Long id, Long mallID) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("MallID").is(mallID));
        criteriaList.add(Criteria.where("Status").ne(Status.Deleted.getCode()));
        if (id != null && id > 0) {
            criteriaList.add(Criteria.where("ID").ne(id));
        }
        Criteria criteria = new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
        Query query = Query.query(criteria);
        return getMongoTemplate().exists(query, getEntityClass());
    }

    /**
     * 没有时返回自身
     */
    public Long getMasterMallID(Long subMallID) {
        Criteria criteria = Criteria.where("MallID").is(subMallID)
                .and("Status").is(Status.Normal.getCode());
        Query query = Query.query(criteria);
        WeixinShareApp model = getMongoTemplate().findOne(query, getEntityClass());
        return model != null ? model.getAppMallID() : subMallID;
    }

    private Criteria getListCriteria(Long mallID, Long appMallID) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("Status").ne(Status.Deleted.getCode()));
        if (mallID != null) {
            criteriaList.add(Criteria.where("MallID").is(mallID));
        }
        if (appMallID != null) {
            criteriaList.add(Criteria.where("AppMallID").is(appMallID));
        }
        return new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
    }
}

package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.index.MallSite;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 商场站点 Repository
 * 对应 .NET: MallSiteRepo
 */
@Repository
public class MallSiteRepo extends SPMallBaseRepository<MallSite, Long> {

    /**
     * 获取商场应用列表
     */
    public List<MallSite> getList(Long mallID, String name, Integer status, int pageIndex, int pageSize) {
        Criteria criteria = getListCriteria(mallID, name, status);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.asc("ID")));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    public long getCount(Long mallID, String name, Integer status) {
        Criteria criteria = getListCriteria(mallID, name, status);
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    private Criteria getListCriteria(Long mallID, String name, Integer status) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("MallID").is(mallID));
        if (name != null && !name.isEmpty()) {
            criteriaList.add(Criteria.where("Name").regex(name));
        }
        if (status != null) {
            criteriaList.add(Criteria.where("Status").is(status));
        }
        return new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
    }

    /**
     * 工作台取应用列表
     */
    public List<MallSite> getListByMallID(Long mallID) {
        Criteria criteria = Criteria.where("Status").is(Status.Normal.getCode())
                .and("MallID").is(mallID);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc("Rank"), Sort.Order.desc("UpdateTime")));
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 新增
     */
    public boolean insertMallSite(MallSite entity) {
        insert(entity);
        return entity.getID() != null && entity.getID() > 0;
    }

    /**
     * 修改
     */
    public boolean modifyMallSite(MallSite entity) {
        Criteria criteria = Criteria.where("ID").is(entity.getID());
        Query query = Query.query(criteria);
        Update update = new Update();
        update.set("Name", entity.getName());
        update.set("Url", entity.getUrl());
        update.set("Photo", entity.getPhoto());
        update.set("Rank", entity.getRank());
        update.set("UpdateTime", entity.getUpdateTime());
        update.set("UpdatorID", entity.getUpdatorID());
        update.set("Updator", entity.getUpdator());
        return getMongoTemplate().findAndModify(query, update, getEntityClass()) != null;
    }

    /**
     * 删除
     */
    public boolean updateStatus(Long id, Long updateId, String updateName) {
        Criteria criteria = Criteria.where("ID").is(id);
        Query query = Query.query(criteria);
        Update update = new Update();
        update.set("Status", Status.Deleted.getCode());
        update.set("UpdatorID", updateId);
        update.set("Updator", updateName);
        update.set("UpdateTime", LocalDateTime.now());
        return getMongoTemplate().findAndModify(query, update, getEntityClass()) != null;
    }

    /**
     * 根据Name查询是否存在
     */
    public boolean isExistsName(String name, Long mallID) {
        List<Criteria> criteriaList = new ArrayList<>();
        if (name != null && !name.isEmpty()) {
            criteriaList.add(Criteria.where("Name").is(name));
        }
        criteriaList.add(Criteria.where("Status").is(Status.Normal.getCode()));
        criteriaList.add(Criteria.where("MallID").is(mallID));
        Criteria criteria = new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass()) > 0;
    }

    public List<MallSite> getList(Long mallID) {
        return getList(Query.query(Criteria.where("MallID").is(mallID)));
    }
}

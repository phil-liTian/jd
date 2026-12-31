package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.common.enums.ics.RobotType;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.ics.IcsAccount;
import com.jd.mallcoo.mp.common.enums.ics.AppType;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 智能客服账号 Repository
 * 对应 .NET: AcountRepo
 */
@Repository
public class IcsAccountRepo extends SPMallBaseRepository<IcsAccount, Long> {

    /**
     * 列表
     */
    public List<IcsAccount> getList(Long mallId, Status status, RobotType robotType, int pageIndex, int pageSize) {
        Criteria criteria = getFilter(mallId, status, robotType);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc("ID")));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    public long getCount(Long mallId, Status status, RobotType robotType) {
        Criteria criteria = getFilter(mallId, status, robotType);
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    private Criteria getFilter(Long mallId, Status status, RobotType robotType) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("IsDel").is(false));
        if (mallId != null && mallId > 0) {
            criteriaList.add(Criteria.where("MallID").is(mallId));
        }
        if (status != null) {
            criteriaList.add(Criteria.where("Status").is(status.getCode()));
        }
        if (robotType != null) {
            criteriaList.add(Criteria.where("RobotType").is(robotType.getCode()));
        }
        return new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
    }

    /**
     * 启用账号
     */
    public boolean enable(Long id, Long updatorID, String updator) {
        Criteria criteria = Criteria.where("ID").is(id);
        Query query = Query.query(criteria);
        Update update = new Update();
        update.set("Status", Status.Normal.getCode());
        update.set("UpdatorID", updatorID);
        update.set("Updator", updator);
        update.set("UpdateTime", LocalDateTime.now());
        return getMongoTemplate().findAndModify(query, update, getEntityClass()) != null;
    }

    /**
     * 禁用账号
     */
    public boolean freeze(Long id, Long updatorID, String updator) {
        Criteria criteria = Criteria.where("ID").is(id);
        Query query = Query.query(criteria);
        Update update = new Update();
        update.set("Status", Status.Freezed.getCode());
        update.set("UpdatorID", updatorID);
        update.set("Updator", updator);
        update.set("UpdateTime", LocalDateTime.now());
        return getMongoTemplate().findAndModify(query, update, getEntityClass()) != null;
    }

    /**
     * 查看单条记录
     */
    public IcsAccount get(Long id) {
        Criteria criteria = Criteria.where("ID").is(id);
        Query query = Query.query(criteria);
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 新增
     */
    public void insert(IcsAccount entity) {
        insert(entity);
    }

    /**
     * 修改
     */
    public boolean modify(IcsAccount entity) {
        Criteria criteria = Criteria.where("ID").is(entity.getId());
        Query query = Query.query(criteria);
        Update update = new Update();
        update.set("RobotUrl", entity.getRobotUrl());
        update.set("AppType", entity.getAppType());
        update.set("RobotType", entity.getRobotType());
        update.set("UpdateTime", entity.getUpdateTime());
        update.set("UpdatorID", entity.getUpdatorID());
        update.set("Updator", entity.getUpdator());
        return getMongoTemplate().findAndModify(query, update, getEntityClass()) != null;
    }

    /**
     * 删除账号
     */
    public boolean delete(Long id, Long updatorID, String updator) {
        Criteria criteria = Criteria.where("ID").is(id);
        Query query = Query.query(criteria);
        Update update = new Update();
        update.set("IsDel", true);
        update.set("UpdatorID", updatorID);
        update.set("Updator", updator);
        update.set("UpdateTime", LocalDateTime.now());
        return getMongoTemplate().findAndModify(query, update, getEntityClass()) != null;
    }

    /**
     * 检查账号是否存在
     */
    public boolean checkIcsAccountExists(Long id, Long mallId, AppType appType) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("MallID").is(mallId));
        criteriaList.add(Criteria.where("AppType").is(appType.getValue()));
        criteriaList.add(Criteria.where("IsDel").is(false));
        if (id != null && id > 0) {
            criteriaList.add(Criteria.where("ID").ne(id));
        }
        Criteria criteria = new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
        Query query = Query.query(criteria);
        return getMongoTemplate().findOne(query, getEntityClass()) != null;
    }
}

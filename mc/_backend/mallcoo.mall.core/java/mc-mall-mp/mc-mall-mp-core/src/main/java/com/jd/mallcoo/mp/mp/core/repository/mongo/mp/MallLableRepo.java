package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.MallLable;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 商场标签 Repository
 * 对应 .NET: MallLableRepo
 */
@Repository
public class MallLableRepo extends SPMallBaseRepository<MallLable, Long> {

    /**
     * 获取列表（全部状态）
     */
    public List<MallLable> getListAll(Long mallId) {
        return getListAll(mallId, true);
    }

    /**
     * 获取列表
     */
    public List<MallLable> getListAll(Long mallId, boolean isAll) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("MallID").is(mallId));
        if (!isAll) {
            criteriaList.add(Criteria.where("Status").is(Status.Normal.getCode()));
        }
        Criteria criteria = new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
        Query query = Query.query(criteria);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 根据名称获取
     */
    public List<MallLable> getByName(String strName, Long mallId, boolean isDel) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("MallID").is(mallId));
        criteriaList.add(Criteria.where("LableName").is(strName));
        if (!isDel) {
            criteriaList.add(Criteria.where("Status").is(Status.Normal.getCode()));
        }
        Criteria criteria = new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
        Query query = Query.query(criteria);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 更新状态
     */
    public void updateStatus(Long id, Status status, Long userId) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update()
                .set("Status", status.getCode())
                .set("UpdatorID", userId)
                .set("UpdateTime", LocalDateTime.now());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
     * 插入标签
     */
    public void insert(MallLable mallLable) {
        super.insert(mallLable);
    }
}

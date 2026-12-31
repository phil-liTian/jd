package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.promotion.PromotionSignField;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

/**
 * 活动报名字段 Repository
 * 对应 .NET: PromotionSignFieldRepo
 */
@Repository
public class PromotionSignFieldRepo extends SPMallBaseRepository<PromotionSignField, Long> {

    /**
     * 获取所有预定义字段
     */
    public List<PromotionSignField> getAllPreset() {
        Criteria criteria = Criteria.where("FieldSource").is(1)
                .and("Status").is(Status.Normal.getCode());
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.asc("ID")));
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 获取字段
     */
    public List<PromotionSignField> getList(List<Long> ids) {
        Criteria criteria = Criteria.where("ID").in(ids)
                .and("Status").is(Status.Normal.getCode());
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc("Rank")));
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 获取字段
     */
    public List<PromotionSignField> getList(Long mallID) {
        Criteria criteria = Criteria.where("MallID").is(mallID)
                .and("Status").is(Status.Normal.getCode());
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc("Rank")));
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 验证是否存在
     */
    public boolean checkExists(Long mallID, String name, Long fid) {
        if (fid != null && fid > 0) {
            Criteria criteria = Criteria.where("ID").ne(fid)
                    .and("FieldSource").is(2)
                    .and("MallID").is(mallID)
                    .and("Desc").is(name)
                    .and("Status").is(Status.Normal.getCode());
            Query query = Query.query(criteria);
            return getMongoTemplate().exists(query, getEntityClass());
        } else {
            Criteria criteria = Criteria.where("FieldSource").is(2)
                    .and("MallID").is(mallID)
                    .and("Desc").is(name)
                    .and("Status").is(Status.Normal.getCode());
            Query query = Query.query(criteria);
            return getMongoTemplate().exists(query, getEntityClass());
        }
    }

    /**
     * 获取列表
     */
    public List<PromotionSignField> getList(Long mallID, String desc, Status status, Integer fieldSource, String sf, String sd, int pageIndex, int pageSize) {
        Criteria criteria = getFilter(mallID, desc, status, fieldSource);
        Query query = Query.query(criteria);
        query.with(getSort(sf, sd));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    public long getCount(Long mallID, String desc, Status status, Integer fieldSource) {
        Criteria criteria = getFilter(mallID, desc, status, fieldSource);
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    private Criteria getFilter(Long mallID, String desc, Status status, Integer fieldSource) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("Status").ne(Status.Deleted.getCode()));
        if (mallID != null) {
            criteriaList.add(Criteria.where("MallID").is(mallID));
        } else {
            criteriaList.add(Criteria.where("MallID").is(null));
        }
        if (desc != null && !desc.isEmpty()) {
            criteriaList.add(Criteria.where("Desc").regex(desc));
        }
        if (status != null) {
            criteriaList.add(Criteria.where("Status").is(status.getValue()));
        }
        if (fieldSource != null) {
            criteriaList.add(Criteria.where("FieldSource").is(fieldSource));
        }
        return new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
    }

    private Sort getSort(String sf, String sd) {
        boolean isDesc = "desc".equalsIgnoreCase(sd);
        if ("_id".equals(sf)) {
            return Sort.by(isDesc ? Sort.Order.desc("ID") : Sort.Order.asc("ID"));
        } else if ("Rank".equals(sf)) {
            return Sort.by(isDesc ? Sort.Order.desc("Rank") : Sort.Order.asc("Rank"));
        }
        return Sort.by(Sort.Order.desc("Rank"), Sort.Order.desc("CreateTime"));
    }

    /**
     * 修改状态
     */
    public boolean changeStatus(Long id, Status status) {
        Criteria criteria = Criteria.where("ID").is(id);
        Query query = Query.query(criteria);
        Update update = new Update();
        update.set("Status", status.getValue());
        return getMongoTemplate().findAndModify(query, update, getEntityClass()) != null;
    }
}

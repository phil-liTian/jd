package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.weixin.WeixinMaterial;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;
import java.util.Optional;

/**
 * 微信永久素材 Repository
 * 对应 .NET: WeixinMaterialRepo
 */
@Repository
public class WeixinMaterialRepo extends SPMallBaseRepository<WeixinMaterial, Long> {

    /**
     * 列表页面分页查询
     */
    public List<WeixinMaterial> getList(Long mallID, String type, String keyword, int pageIndex, int pageSize) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("MallID").is(mallID));
        criteriaList.add(Criteria.where("Type").is(type));
        if (keyword != null && !keyword.isEmpty()) {
            criteriaList.add(Criteria.where("Title").regex(keyword));
        }
        Criteria criteria = new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc("ID")));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    public WeixinMaterial getByMallAndType(Long mallID, String type, Long id) {
        Criteria criteria = Criteria.where("MallID").is(mallID)
                .and("ID").is(id)
                .and("Type").is(type)
                .and("Status").is(Status.Normal.getCode());
        Query query = Query.query(criteria);
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    public WeixinMaterial getByMall(Long mallID, Long id) {
        Criteria criteria = Criteria.where("MallID").is(mallID)
                .and("ID").is(id)
                .and("Status").is(Status.Normal.getCode());
        Query query = Query.query(criteria);
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 根据商场ID、类型、标题包含关键字和状态统计数量
     */
    public long countByMallIDAndTypeAndTitleContainingAndStatus(Long mallID, String type, String keyword, Status status) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("MallID").is(mallID));
        criteriaList.add(Criteria.where("Type").is(type));
        if (keyword != null && !keyword.isEmpty()) {
            criteriaList.add(Criteria.where("Title").regex(keyword));
        }
        if (status != null) {
            criteriaList.add(Criteria.where("Status").is(status.getValue()));
        }
        Criteria criteria = new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    /**
     * 根据商场ID、类型和状态统计数量
     */
    public long countByMallIDAndTypeAndStatus(Long mallID, String type, Status status) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("MallID").is(mallID));
        criteriaList.add(Criteria.where("Type").is(type));
        if (status != null) {
            criteriaList.add(Criteria.where("Status").is(status.getValue()));
        }
        Criteria criteria = new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    /**
     * 根据商场ID和ID查询
     */
    public WeixinMaterial findByMallIDAndId(Long mallID, Long id) {
        return getByMall(mallID, id);
    }

    /**
     * 根据ID、类型和状态查询
     */
    public Optional<WeixinMaterial> findByIdAndTypeAndStatus(Long id, String type, Status status) {
        Criteria criteria = Criteria.where("ID").is(id)
                .and("Type").is(type);
        if (status != null) {
            criteria = criteria.and("Status").is(status.getValue());
        }
        Query query = Query.query(criteria);
        WeixinMaterial entity = getMongoTemplate().findOne(query, getEntityClass());
        return Optional.ofNullable(entity);
    }

    /**
     * 根据商场ID、类型和关键字分页查询
     */
    public List<WeixinMaterial> findByMallIDAndTypeAndKeyword(Long mallID, String type, String keyword, int pageIndex, int pageSize) {
        return getList(mallID, type, keyword, pageIndex, pageSize);
    }

    /**
     * 根据商场ID和类型分页查询
     */
    public List<WeixinMaterial> findByMallIDAndType(Long mallID, String type, int pageIndex, int pageSize) {
        return getList(mallID, type, null, pageIndex, pageSize);
    }
}

package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.MallQAFastReply;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 商场问答快捷回复 Repository
 * 对应 .NET: MallQAFastReplyRepo
 */
@Repository
public class MallQAFastReplyRepo extends SPMallBaseRepository<MallQAFastReply, Long> {

    /**
     * 获取列表
     */
    public List<MallQAFastReply> getList(Long mallId, int pageIndex, int pageSize) {
        Criteria criteria = getFilter(mallId);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc("_id")));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 总数量
     */
    public long getCount(Long mallId) {
        Criteria criteria = getFilter(mallId);
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    private Criteria getFilter(Long mallId) {
        List<Criteria> criteriaList = new ArrayList<>();
        if (mallId != null) {
            criteriaList.add(Criteria.where("MallID").is(mallId));
        }
        criteriaList.add(Criteria.where("IsDel").is(false));
        criteriaList.add(Criteria.where("Status").is(1));
        return new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
    }

    /**
     * 根据商场ID、名称和排除ID查询
     */
    public MallQAFastReply findByMallIdAndNameAndNotId(Long mallId, String name, Long id) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("MallID").is(mallId));
        criteriaList.add(Criteria.where("Name").is(name));
        criteriaList.add(Criteria.where("IsDel").is(false));
        if (id != null) {
            criteriaList.add(Criteria.where("_id").ne(id));
        }
        Query query = new Query(new Criteria().andOperator(criteriaList.toArray(new Criteria[0])));
        return get(query);
    }

    /**
     * 根据商场ID和是否删除获取列表
     */
    public List<MallQAFastReply> getListByMallIdAndIsDel(Long mallId, Boolean isDel) {
        List<Criteria> criteriaList = new ArrayList<>();
        if (mallId != null) {
            criteriaList.add(Criteria.where("MallID").is(mallId));
        }
        criteriaList.add(Criteria.where("IsDel").is(isDel));
        Query query = new Query(new Criteria().andOperator(criteriaList.toArray(new Criteria[0])));
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 根据商场ID、名称和内容查询
     */
    public MallQAFastReply findByMallIdAndNameAndContent(Long mallId, String name, String content) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("MallID").is(mallId));
        criteriaList.add(Criteria.where("Name").is(name));
        criteriaList.add(Criteria.where("Content").is(content));
        Query query = new Query(new Criteria().andOperator(criteriaList.toArray(new Criteria[0])));
        return get(query);
    }

    /**
     * 批量插入
     */
    public void insertBatch(List<MallQAFastReply> list) {
        super.insertBatch(list);
    }

    /**
     * 根据ID软删除（同步修改Status）
     */
    public void deleteById(Long id, Long updatorId, String updator) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update()
                .set("IsDel", true)
                .set("Status", Status.Deleted.getCode())
                .set("UpdatorID", updatorId)
                .set("Updator", updator)
                .set("UpdateTime", LocalDateTime.now());
        getMongoTemplate().updateFirst(query, update, MallQAFastReply.class);
    }

    /**
     * 更新快捷回复
     */
    public void update(Long id, String name, String content, Long updatorId, String updator) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update()
                .set("Name", name)
                .set("Content", content)
                .set("UpdatorID", updatorId)
                .set("Updator", updator)
                .set("UpdateTime", LocalDateTime.now());
        getMongoTemplate().updateFirst(query, update, MallQAFastReply.class);
    }
}

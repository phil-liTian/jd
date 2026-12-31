package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.MallQA;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 商场问答 Repository
 * 对应 .NET: MallQARepo
 */
@Repository
public class MallQARepo extends SPMallBaseRepository<MallQA, Long> {

    /**
     * 获取列表
     */
    public List<MallQA> getList(Long mallId, Long uid, String userKeyWord, LocalDateTime beginTime, LocalDateTime endTime,
                          Boolean isReply, int status, Long labDrop, int sourceType, String phone, int pageIndex, int pageSize) {
        Criteria criteria = getFilter(mallId, uid, userKeyWord, beginTime, endTime, isReply, status, labDrop, null, sourceType, phone);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc("_id")));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 总条数
     */
    public int getCount(Long mallId, Long uid, String userKeyWord, LocalDateTime beginTime, LocalDateTime endTime,
                       Boolean isReply, int status, Long labDrop, int sourceType, String phone) {
        Criteria criteria = getFilter(mallId, uid, userKeyWord, beginTime, endTime, isReply, status, labDrop, null, sourceType, phone);
        Query query = Query.query(criteria);
        return (int) getMongoTemplate().count(query, getEntityClass());
    }

    private Criteria getFilter(Long mallId, Long uid, String userKeyWord, LocalDateTime beginTime, LocalDateTime endTime,
                              Boolean isReply, int status, Long labDrop, Long id, int sourceType, String phone) {
        List<Criteria> criteriaList = new ArrayList<>();
        if (mallId != null) {
            criteriaList.add(Criteria.where("MallID").is(mallId));
        }
        if (uid != null) {
            criteriaList.add(Criteria.where("UID").is(uid));
        } else if (phone != null && !phone.isEmpty()) {
            criteriaList.add(Criteria.where("UserMobile").is(phone));
        }
        if (userKeyWord != null && !userKeyWord.isEmpty()) {
            userKeyWord = userKeyWord.replace("+", "\\+");
            String finalUserKeyWord = userKeyWord;
            criteriaList.add(new Criteria().orOperator(
                    Criteria.where("UserNickName").regex(finalUserKeyWord),
                    Criteria.where("UserCardNo").regex(finalUserKeyWord),
                    Criteria.where("UserMobile").regex(finalUserKeyWord)
            ));
        }
        if (beginTime != null) {
            criteriaList.add(Criteria.where("CreateTime").gte(beginTime));
        }
        if (endTime != null) {
            LocalDateTime endtime = endTime.plusDays(1).minusSeconds(1);
            criteriaList.add(Criteria.where("CreateTime").lte(endtime));
        }
        if (isReply != null) {
            criteriaList.add(Criteria.where("IsReply").is(isReply));
        }
        if (status != 0) {
            if (status == 1) {
                criteriaList.add(Criteria.where("Status").is(Status.Normal.getCode()));
            } else if (status == -1) {
                criteriaList.add(Criteria.where("Status").is(Status.Deleted.getCode()));
            }
        }
        if (sourceType > 0) {
            criteriaList.add(Criteria.where("SourceType").is(sourceType));
        }
        if (id != null) {
            criteriaList.add(Criteria.where("ID").lt(id));
        }
        if (labDrop != null) {
            if (labDrop == 0) {
                criteriaList.add(Criteria.where("LableID").is(null));
            } else if (labDrop > 0) {
                criteriaList.add(Criteria.where("LableID").is(labDrop));
            }
        }
        return new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
    }

    /**
     * 导出列表
     */
    public List<MallQA> getListExport(Long mallId, String userKeyWord, LocalDateTime beginTime, LocalDateTime endTime,
                              Boolean isReply, int status, Long labDrop, int pageSize, Long id, int sourceType) {
        Criteria criteria = getFilter(mallId, null, userKeyWord, beginTime, endTime, isReply, status, labDrop, id, sourceType, "");
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc("_id")));
        query.limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 根据ID集合查询
     */
    public List<MallQA> getInById(List<Long> id) {
        Criteria criteria = Criteria.where("_id").in(id);
        Query query = Query.query(criteria);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 获取意见反馈数量
     */
    public long getMallQAReplyCount(Long mallId) {
        Criteria criteria = Criteria.where("MallID").is(mallId)
                .and("IsReply").is(false)
                .and("Status").is(Status.Normal.getCode());
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    /**
     * 更新标签ID
     */
    public void updateLableID(Long contentId, List<Long> ids) {
        Query query = new Query(Criteria.where("_id").is(contentId));
        org.springframework.data.mongodb.core.query.Update update = 
            new org.springframework.data.mongodb.core.query.Update()
                .set("LableID", ids)
                .set("UpdateTime", LocalDateTime.now());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    public MallQA findById(Long id) {
        Query query = new Query(Criteria.where("_id").is(id));
        return get(query);
    }

    /**
     * 更新 MallQA
     */
    public void update(MallQA mallQA) {
        Query query = new Query(Criteria.where("_id").is(mallQA.getId()));
        org.springframework.data.mongodb.core.query.Update update = new org.springframework.data.mongodb.core.query.Update()
                .set("IsRead", mallQA.getIsRead())
                .set("IsReply", mallQA.getIsReply())
                .set("ReContent", mallQA.getReContent())
                .set("RePhotoList", mallQA.getRePhotoList())
                .set("ReTime", mallQA.getReTime())
                .set("ReUserID", mallQA.getReUserID())
                .set("ReUserName", mallQA.getReUserName())
                .set("UpdateTime", LocalDateTime.now());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
     * 更新 MallQA 状态
     */
    public void updateStatus(Long id, Integer status, Long updatorId, String updator) {
        Query query = new Query(Criteria.where("_id").is(id));
        org.springframework.data.mongodb.core.query.Update update = new org.springframework.data.mongodb.core.query.Update()
                .set("Status", status)
                .set("UpdateTime", LocalDateTime.now())
                .set("UpdatorID", updatorId)
                .set("Updator", updator);
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }
}

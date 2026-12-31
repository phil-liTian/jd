package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.weixin.WeixinDefaultReplyInfo;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 微信默认回复信息 Repository
 * 对应 .NET: WeixinDefaultReplyInfoRepo
 */
@Repository
public class WeixinDefaultReplyInfoRepo extends SPMallBaseRepository<WeixinDefaultReplyInfo, Long> {

    /**
     * 活动列表页面分页查询
     */
    public List<WeixinDefaultReplyInfo> getList(Long mallID, LocalDateTime startTime, LocalDateTime endTime, Status status, String key, int pageIndex, int pageSize) {
        Criteria criteria = getListCriteria(mallID, startTime, endTime, status, key);
        Query query = Query.query(criteria);
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    public long getCount(Long mallID, LocalDateTime startTime, LocalDateTime endTime, Status status, String key) {
        Criteria criteria = getListCriteria(mallID, startTime, endTime, status, key);
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    private Criteria getListCriteria(Long mallID, LocalDateTime startTime, LocalDateTime endTime, Status status, String key) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("MallID").is(mallID));
        if (startTime != null) {
            criteriaList.add(Criteria.where("CreateTime").gte(startTime));
        }
        if (endTime != null) {
            criteriaList.add(Criteria.where("CreateTime").lte(endTime));
        }
        if (key != null && !key.isEmpty()) {
            criteriaList.add(Criteria.where("DefaultReply").regex(key));
        }
        if (status != null) {
            criteriaList.add(Criteria.where("Status").is(status.getValue()));
        }
        return new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
    }

    public WeixinDefaultReplyInfo getDefaultReplyByMallID(Long mallID) {
        Criteria criteria = Criteria.where("MallID").is(mallID)
                .and("Status").is(Status.Normal.getCode());
        Query query = Query.query(criteria);
        return getMongoTemplate().findOne(query, getEntityClass());
    }
}

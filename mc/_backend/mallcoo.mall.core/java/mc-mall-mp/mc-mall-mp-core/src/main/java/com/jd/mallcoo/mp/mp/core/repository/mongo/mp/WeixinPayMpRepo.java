package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.weixin.WeixinPayMp;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

/**
 * 微信支付公众号 Repository
 * 对应 .NET: WeixinPayMpRepo
 */
@Repository
public class WeixinPayMpRepo extends SPMallBaseRepository<WeixinPayMp, Long> {

    /**
     * 支付公众号分页查询
     */
    public List<WeixinPayMp> getList(Status status, String appID, Integer isAuthorized, String sf, String sd, int pageIndex, int pageSize) {
        Criteria criteria = getListCriteria(status, appID, isAuthorized);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc("UpdateTime")));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 支付公众号数量
     */
    public long getCount(Status status, String appID, Integer isAuthorized) {
        Criteria criteria = getListCriteria(status, appID, isAuthorized);
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    private Criteria getListCriteria(Status status, String appID, Integer isAuthorized) {
        List<Criteria> criteriaList = new ArrayList<>();
        if (status == null) {
            criteriaList.add(Criteria.where("Status").ne(Status.Deleted.getCode()));
        } else {
            criteriaList.add(Criteria.where("Status").is(status.getValue()));
        }
        if (appID != null && !appID.isEmpty()) {
            criteriaList.add(Criteria.where("AppID").is(appID));
        }
        if (isAuthorized != null) {
            criteriaList.add(Criteria.where("IsAuthorized").is(isAuthorized));
        }
        return new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
    }
}

package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.PageJson;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

/**
 * 页面JSON Repository
 * 对应 .NET: PageJsonRepo
 */
@Repository
public class PageJsonRepo extends SPMallBaseRepository<PageJson, Long> {

    public PageJson get(Long mallID, Integer pageType, Integer platForm, String appId) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("PageType").is(pageType));
        criteriaList.add(Criteria.where("PlatForm").is(platForm));
        criteriaList.add(Criteria.where("MallID").is(mallID));
        criteriaList.add(Criteria.where("Status").is(Status.Normal.getCode()));
        if (appId == null || appId.isEmpty()) {
            criteriaList.add(Criteria.where("AppId").is(""));
        } else {
            criteriaList.add(Criteria.where("AppId").is(appId));
        }
        Criteria criteria = new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
        Query query = Query.query(criteria);
        return getMongoTemplate().findOne(query, getEntityClass());
    }
}

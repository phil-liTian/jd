package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.app.AppInfo;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

/**
 * App信息 Repository
 * 对应 .NET: AppInfoRepo
 */
@Repository
public class AppInfoRepo extends SPMallBaseRepository<AppInfo, Long> {

    public List<AppInfo> getList(Long id, Long projectAppID, int pageIndex, int pageSize) {
        Criteria criteria = getFilter(id, projectAppID);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.asc("ID")));
        if (pageSize > 0) {
            query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        }
        return getMongoTemplate().find(query, getEntityClass());
    }

    public long getCount(Long id, Long projectAppID) {
        Criteria criteria = getFilter(id, projectAppID);
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    private Criteria getFilter(Long id, Long projectAppID) {
        List<Criteria> criteriaList = new ArrayList<>();
        if (id != null) {
            criteriaList.add(Criteria.where("ID").is(id));
        }
        if (projectAppID != null) {
            criteriaList.add(Criteria.where("ProjectAppID").is(projectAppID));
        }
        criteriaList.add(Criteria.where("Status").ne(Status.Deleted.getCode()));
        return new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
    }
}

package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.picks.PageMall;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * 页面商场 Repository
 * 对应 .NET: PageMallRepo
 */
@Repository
public class PageMallRepo extends SPMallBaseRepository<PageMall, Long> {
    public PageMall findOneByMallID(Long mallID) {
        return get(Query.query(Criteria.where("MallID").is(mallID)));
    }
    // 基础 CRUD 操作已继承自父类
}

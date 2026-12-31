package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.AppTemplete;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 应用模板 Repository
 * 对应 .NET: AppTempleteRepo
 */
@Repository
public class AppTempleteRepo extends SPMallBaseRepository<AppTemplete, Long> {
    
    /**
     * 根据状态和商场ID查询并按Rank排序
     * @param status 状态
     * @param mallID 商场ID
     * @return 应用模板列表
     */
    public List<AppTemplete> findByStatusAndMallIDOrderByRankAsc(Integer status, Long mallID) {
        Query query = new Query();
        query.addCriteria(Criteria.where("Status").is(status).and("MallID").is(mallID));
        query.with(org.springframework.data.domain.Sort.by(org.springframework.data.domain.Sort.Direction.ASC, "Rank"));
        return getMongoTemplate().find(query, AppTemplete.class);
    }
}

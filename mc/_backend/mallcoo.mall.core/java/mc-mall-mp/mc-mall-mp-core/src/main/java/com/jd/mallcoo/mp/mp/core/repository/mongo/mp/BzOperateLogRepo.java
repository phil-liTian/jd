package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.BzOperateLog;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 表业务操作记录 Repository
 * 对应 .NET: BzOperateLogRepo
 */
@Repository
public class BzOperateLogRepo extends SPMallBaseRepository<BzOperateLog, Long> {

    /**
     * 根据商场ID查询操作日志（按ID倒序）
     */
    public List<BzOperateLog> findByMallIDOrderByIdDesc(Long mallID) {
        Query query = new Query(Criteria.where("MallID").is(mallID));
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        return getMongoTemplate().find(query, getEntityClass());
    }
}

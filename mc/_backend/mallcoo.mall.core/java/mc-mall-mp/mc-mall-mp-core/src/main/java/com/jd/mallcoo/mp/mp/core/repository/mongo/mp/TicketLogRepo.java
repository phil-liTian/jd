package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.restaurant.TicketLog;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 排号小票日志 Repository
 * 对应 .NET: TicketLogRepo
 */
@Repository
public class TicketLogRepo extends SPMallBaseRepository<TicketLog, Long> {
    public List<TicketLog> findByTicketID(Long tid) {
        return getList(Query.query(Criteria.where("TicketID").is(tid)));
    }
    // 基础 CRUD 操作已继承自父类
}

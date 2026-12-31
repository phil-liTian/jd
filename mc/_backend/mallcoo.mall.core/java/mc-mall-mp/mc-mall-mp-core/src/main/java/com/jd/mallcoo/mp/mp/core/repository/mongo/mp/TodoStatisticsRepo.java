package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.index.TodoStatistics;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * 待办统计 Repository
 * 对应 .NET: TodoStatisticsRepo
 */
@Repository
public class TodoStatisticsRepo extends SPMallBaseRepository<TodoStatistics, Long> {

    /**
     * 删除
     */
    public boolean updateStatus(Long id) {
        Criteria criteria = Criteria.where("ID").is(id);
        Query query = Query.query(criteria);
        Update update = new Update();
        update.set("Status", Status.Deleted.getCode());
        return getMongoTemplate().findAndModify(query, update, getEntityClass()) != null;
    }
}

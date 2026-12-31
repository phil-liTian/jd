package com.jd.mallcoo.tuan.task.core.repository.mongo;

import com.jd.mallcoo.tuan.common.enums.TaskState;
import com.jd.mallcoo.tuan.pojo.mongo.ExportTask;
import com.jd.mallcoo.tuan.task.core.repository.mongo.base.TuanBaseRepository;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

@Repository
public class ExportTaskRepository extends TuanBaseRepository<ExportTask, String> {

    /**
     * 获取待执行的任务列表
     * @param limit 限制数量
     * @return 待执行任务列表
     */
    public List<ExportTask> getPreTasks(int limit) {
        Criteria criteria = Criteria.where("NextExeTime").lte(LocalDateTime.now())
                .and("Status").is(TaskState.Watting.getCode());
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.ASC, ID));
        query.limit(limit);
        return getList(query);
    }
}

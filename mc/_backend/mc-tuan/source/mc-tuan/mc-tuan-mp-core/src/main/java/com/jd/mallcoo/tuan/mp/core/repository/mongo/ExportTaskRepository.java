package com.jd.mallcoo.tuan.mp.core.repository.mongo;

import com.jd.mallcoo.tuan.common.enums.ExportEnum;
import com.jd.mallcoo.tuan.common.enums.TaskState;
import com.jd.mallcoo.tuan.mp.core.repository.mongo.base.TuanBaseRepository;
import com.jd.mallcoo.tuan.pojo.mongo.ExportTask;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.util.Pair;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Repository
public class ExportTaskRepository extends TuanBaseRepository<ExportTask, String> {

    public ExportTask getByCreatorAndQuery(long mallId, long creatorId, String queryModel, Integer exportType, LocalDateTime lastTime) {
        Query query = new Query(Criteria.where(MallId).is(mallId)
                .and(CreatorID).is(creatorId)
                .and("QueryModel").is(queryModel)
                .and("ExportType").is(exportType)
                .and(Status).ne(TaskState.OutOfRetry.getCode())
                .and(CreateTime).gt(lastTime));
        return get(query);
    }

    public Pair<List<ExportTask>, Long> getListPage(Long mallId, Long uid, Integer type, Integer status, LocalDateTime startTime, LocalDateTime endTime, int pageIndex, int pageSize) {
        Criteria criteria = Criteria.where(MallId).is(mallId).and("CreatorId").is(uid);

        if (type != ExportEnum.None.getCode()) {
            criteria.and("ExportType").is(type);
        }

        if (status != TaskState.None.getCode()) {
            criteria.and(Status).is(status);
        }

        if (startTime != null && endTime != null) {
            criteria.and(CreateTime).gt(startTime).lt(endTime);
        }else if(startTime != null && endTime == null){
            criteria.and(CreateTime).gt(startTime);
        }else if(startTime == null && endTime != null){
            criteria.and(CreateTime).lt(endTime);
        }
        Query query = new Query(criteria);
        long count = count(query);
        List<ExportTask> list = new ArrayList<>();
        if (count > 0) {
            query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
            query.with(Sort.by(Sort.Direction.DESC, ID));
            list = getList(query);
        }
        return Pair.of(list, count);
    }
}

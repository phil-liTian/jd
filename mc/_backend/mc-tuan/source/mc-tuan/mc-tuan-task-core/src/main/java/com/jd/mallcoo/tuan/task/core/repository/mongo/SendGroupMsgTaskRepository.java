package com.jd.mallcoo.tuan.task.core.repository.mongo;


import com.jd.mallcoo.tuan.common.enums.TaskState;
import com.jd.mallcoo.tuan.pojo.mongo.SendGroupMsgTask;
import com.jd.mallcoo.tuan.task.core.repository.mongo.base.TuanBaseRepository;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

@Repository
public class SendGroupMsgTaskRepository extends TuanBaseRepository<SendGroupMsgTask, String> {

    /**
     * 获取待执行的任务列表
     *
     * @param pageSize 页面大小
     * @return 待执行任务列表
     */
    public List<SendGroupMsgTask> getPreTask(int pageSize) {
        Criteria criteria = Criteria.where("NextExeTime").gt(LocalDateTime.now().minusHours(1))
                .and("NextExeTime").lt(LocalDateTime.now())
                .and("State").is(TaskState.Watting.getCode())
                .and("Enabled").is(true);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.ASC, "NextExeTime"));
        query.limit(pageSize);
        return getList(query);
    }

    public void incremCount(SendGroupMsgTask task,Integer status, String errMsg) {
        task.setRetryCount(task.getRetryCount() + 1);
        task.setState(status);
        if (status != TaskState.Success.getCode()) {
            int newInterval = Math.min(task.getInterval() * 2, 3600);
            task.setInterval(newInterval);

            if (!StringUtils.isBlank(errMsg)) {
                task.setErrMsg(task.getErrMsg() + errMsg + "\r\n");
            }

            task.setNextExeTime(LocalDateTime.now().plusSeconds(task.getInterval()));

            if (task.getRetryCount() > 5) {
                task.setState(TaskState.OutOfRetry.getCode());
            }
        }
        updateById(task);
    }
}

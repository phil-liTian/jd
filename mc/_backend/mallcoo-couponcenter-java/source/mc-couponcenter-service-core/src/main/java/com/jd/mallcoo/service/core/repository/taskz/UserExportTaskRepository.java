package com.jd.mallcoo.service.core.repository.taskz;

import com.jd.mallcoo.enums.taskz.ExportTaskStatus;
import com.jd.mallcoo.enums.taskz.ExportTaskType;
import com.jd.mallcoo.pojo.taskz.UserExportTask;
import com.jd.mallcoo.service.contract.dto.v1.taskz.param.UpdateUserExportTaskParam;
import com.jd.mallcoo.service.core.repository.base.CouponBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Repository
public class UserExportTaskRepository extends CouponBaseRepository<UserExportTask, Long> {

    /**
     * 获取一批指定类别下的待处理任务
     *
     * @param limit 一批次获取的数量
     * @param exportTaskType 获取的任务类别
     * @return 待处理任务列表
     */
    public List<UserExportTask> getWaitList(int limit, int exportTaskType) {
        Query query = new Query();
        query.addCriteria(Criteria.where("CreateTime").gte(LocalDateTime.now().minusDays(3))
                .and("Status").is(ExportTaskStatus.Queue.getCode())
                .and("ExportTaskType").is(exportTaskType));
        query.limit(limit);
        return getList(query);
    }

    /**
     * 新增一条导出任务
     *
     * @param entity 任务实体
     */
    public void addInfo(UserExportTask entity) {
        insert(entity);
    }

    /**
     * 修改指定任务信息
     *
     * @param request 更新参数
     * @return 更新后的任务实体
     */
    public UserExportTask updateInfo(UpdateUserExportTaskParam request) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").is(request.getID())
                .and("ExportTaskType").is(request.getExportTaskType()));

        Update update = getUpdateList(request);
        return super.findOneAndUpdate(query,update);
    }

    /**
     * 获取修改实体
     *
     * @param request 更新参数
     */
    private Update getUpdateList(UpdateUserExportTaskParam request) {
        Update update = new Update();
        if (request.getQueryString() != null) {
            update.set("QueryString", request.getQueryString());
        }
        if (request.getDownloadUrl() != null) {
            update.set("DownloadUrl", request.getDownloadUrl());
        }
        if (request.getStatus() != null) {
            update.set("Status", request.getStatus());
        }
        if (request.getDesc() != null) {
            update.set("Desc", request.getDesc());
        }
        if (request.getCount() != null) {
            update.set("Count", request.getCount());
        }
        if (request.getExportInTime() != null) {
            update.set("ExportInTime", request.getExportInTime());
        }

        return update;
    }
}

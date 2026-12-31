package com.jd.mallcoo.common.core.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.common.core.repository.dao.ApiInvokeTaskMapper;
import com.jd.mallcoo.crm.enums.TaskStatusEnum;
import com.jd.mallcoo.crm.pojo.ApiInvokeTask;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2021-08-02
 */
@Repository
public class ApiInvokeTaskRepository extends ServiceImpl<ApiInvokeTaskMapper, ApiInvokeTask> {

    @Autowired
    private ApiInvokeTaskMapper mapper;

    public ApiInvokeTask getLastTask(Integer requestType) {
        LambdaQueryWrapper<ApiInvokeTask> queryWrapper = new LambdaQueryWrapper<ApiInvokeTask>()
                .eq(ApiInvokeTask::getRequestType, requestType)
                .eq(ApiInvokeTask::getTaskStatus, TaskStatusEnum.READY.getCode())
                .orderByAsc(ApiInvokeTask::getCreateTime)
                .last("limit 1");
        return mapper.selectById(queryWrapper);
    }

    public List<ApiInvokeTask> getLastTaskList(Integer requestType, int limit) {
        LambdaQueryWrapper<ApiInvokeTask> queryWrapper = new LambdaQueryWrapper<ApiInvokeTask>()
                .eq(ApiInvokeTask::getRequestType, requestType)
                .eq(ApiInvokeTask::getTaskStatus, TaskStatusEnum.READY.getCode())
                .orderByAsc(ApiInvokeTask::getCreateTime)
                .last("limit " + limit);
        return mapper.selectList(queryWrapper);
    }
}

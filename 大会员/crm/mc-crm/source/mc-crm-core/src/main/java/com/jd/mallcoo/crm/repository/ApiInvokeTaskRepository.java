//package com.jd.mallcoo.crm.repository;
//
//import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
//import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
//import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
//import com.jd.mallcoo.crm.enums.TaskStatusEnum;
//import com.jd.mallcoo.crm.pojo.ApiInvokeTask;
//import com.jd.mallcoo.crm.repository.dao.ApiInvokeTaskMapper;
//
//import javax.annotation.Resource;
//
////@Repository
//public class ApiInvokeTaskRepository extends ServiceImpl<ApiInvokeTaskMapper, ApiInvokeTask> {
//    @Resource
//    private ApiInvokeTaskMapper mapper;
//
//    public int insert(ApiInvokeTask task) {
//        return mapper.insert(task);
//    }
//
//    public ApiInvokeTask getLastTask(Integer requestType) {
//        return mapper.selectLastTask(requestType);
//    }
//
//    public int updateReady2Running(ApiInvokeTask task) {
//        LambdaQueryWrapper<ApiInvokeTask> queryWrapper = new QueryWrapper<ApiInvokeTask>().lambda();
//        queryWrapper.eq(ApiInvokeTask::getId, task.getId())
//                .eq(ApiInvokeTask::getTaskStatus, TaskStatusEnum.READY.getCode());
//        return mapper.update(task, queryWrapper);
//    }
//
//    public int update(ApiInvokeTask task) {
//        return mapper.updateById(task);
//    }
//
//    public int delete(Long taskId) {
//        return mapper.deleteById(taskId);
//    }
//}

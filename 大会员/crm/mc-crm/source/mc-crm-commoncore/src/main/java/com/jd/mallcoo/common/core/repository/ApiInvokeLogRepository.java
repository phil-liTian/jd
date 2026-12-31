package com.jd.mallcoo.common.core.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.common.core.repository.dao.ApiInvokeLogMapper;
import com.jd.mallcoo.crm.enums.TaskStatusEnum;
import com.jd.mallcoo.crm.pojo.ApiInvokeLog;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author yuanchengman
 * @date 2021-08-02
 */
@Repository
public class ApiInvokeLogRepository extends ServiceImpl<ApiInvokeLogMapper, ApiInvokeLog> {
    @Autowired
    private ApiInvokeLogMapper mapper;

    public List<ApiInvokeLog> getRetryLogList(Long lastId) {
        LambdaQueryWrapper<ApiInvokeLog> queryWrapper = new LambdaQueryWrapper<ApiInvokeLog>()
                .eq(ApiInvokeLog::getTaskStatus, TaskStatusEnum.FAIL.getCode())
                .eq(ApiInvokeLog::getIsResend, 0)
                .gt(ApiInvokeLog::getId, lastId)
                .gt(ApiInvokeLog::getRetryTime, 0)
                .le(ApiInvokeLog::getNextInvokeTime, LocalDateTime.now())
                .last("limit 500");

        return mapper.selectList(queryWrapper);
    }

    public int removeOldLogs() {
        LambdaQueryWrapper<ApiInvokeLog> queryWrapper = new LambdaQueryWrapper<ApiInvokeLog>()
                .lt(ApiInvokeLog::getCreateTime, LocalDateTime.now().minusDays(90))
                //.orderByAsc(ApiInvokeLog::getId)
                .last("limit 1000");
        return mapper.delete(queryWrapper);
    }
}

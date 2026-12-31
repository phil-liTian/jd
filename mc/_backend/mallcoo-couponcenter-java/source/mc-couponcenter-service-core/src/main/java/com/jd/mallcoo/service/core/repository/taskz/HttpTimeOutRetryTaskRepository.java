package com.jd.mallcoo.service.core.repository.taskz;

import com.jd.mallcoo.pojo.taskz.HttpTimeOutRetryTask;
import com.jd.mallcoo.service.core.repository.base.CouponCenterBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.Date;

/**
 * 券中心调用券渠道接口超时重试任务 仓储
 */
@Repository
public class HttpTimeOutRetryTaskRepository extends CouponCenterBaseRepository<HttpTimeOutRetryTask, String> {

    /**
     * 新增一条接口超时任务
     *
     * @param type 接口超时任务类型
     * @param request 接口入参
     * @return HttpTimeOutRetryTask
     */
    public HttpTimeOutRetryTask add(int type, String request) {
        LocalDateTime nowTime = LocalDateTime.now();
        HttpTimeOutRetryTask entity = new HttpTimeOutRetryTask();
        entity.setType(type);
        entity.setRequest(request);
        entity.setCreateTime(nowTime);
        entity.setUpdateTime(nowTime);
        entity.setCount(0);
        entity.setLocked(false);
        entity.setFinished(false);
        entity.setResponse("");

        insert(entity);

        return entity;
    }
}

package com.jd.mallcoo.task.core.service;

import cn.hutool.json.JSONUtil;
import com.jd.mallcoo.common.apidto.hangfire.response.hangfire.JobResponse;
import com.jd.mallcoo.common.component.MqClientConfig;
import com.jd.mallcoo.common.utils.JsonUtil;
import com.jd.mallcoo.pojo.taskz.ShopRelationTask;
import com.jd.mallcoo.service.inner.contract.v1.taskz.model.ShopRelationMqModel;
import com.jd.mallcoo.task.core.objmapping.CouponMapping;
import com.jd.mallcoo.task.core.repository.taskz.ShopRelationTaskRepository;
import org.springframework.amqp.rabbit.core.RabbitTemplate;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 商户关系service
 */
@Service
public class ShopRelationService {

    @Autowired
    private ShopRelationTaskRepository shopRelationTaskRep;


    @Autowired
    private RabbitTemplate rabbitTemplate;

    @Autowired
    private MqClientConfig mqClientConfig;

    /**
     * 每批次获取的任务数量
     */
    private static final int LIMIT = 100;

    /**
     * 任务最大执行次数
     */
    private static final int MAX_COUNT = 3;

    /**
     * 商户关联关系通知业务任务
     *
     * @return
     */
    public JobResponse<String> inform() {
        // 获取一批待执行的任务
        List<ShopRelationTask> taskList = shopRelationTaskRep.getBatchWait(LIMIT, MAX_COUNT);
        if (taskList == null || taskList.isEmpty()) {
            return new JobResponse<>().ok("暂无待处理任务");
        }

        for (ShopRelationTask task : taskList) {
            boolean sendResult = sendToMQ(task);

            //结束此任务
            int taskStatus = sendResult ? 2 : 3;
            shopRelationTaskRep.finish(task.getId(), taskStatus, "执行结束");
        }

        return new JobResponse<>().ok(String.format("执行完成，本次共处理 %d 条任务", taskList.size()));
    }

    /**
     * 发送到mq
     *
     * @param task
     * @return
     */
    private boolean sendToMQ(ShopRelationTask task) {
        ShopRelationMqModel model = CouponMapping.INSTANCE.mapShopRelationTaskToShopRelationMqModel(task);

        rabbitTemplate.convertAndSend(mqClientConfig.getRabbitMqExchange(), mqClientConfig.getRabbitMqShopRelationRouteKey(), JsonUtil.obj2String(model));
        return true;
    }
}
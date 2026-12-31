package com.jd.mallcoo.tuan.task.core.mq;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.tuan.common.enums.TuanShareStatus;
import com.jd.mallcoo.tuan.common.enums.TuanShareType;
import com.jd.mallcoo.tuan.common.enums.TuanWithdrawStatus;
import com.jd.mallcoo.tuan.common.task.TaskConstant;
import com.jd.mallcoo.tuan.common.task.TaskInfo;
import com.jd.mallcoo.tuan.pojo.mongo.TuanShareDetail;
import com.jd.mallcoo.tuan.pojo.mongo.TuanShareOrder;
import com.jd.mallcoo.tuan.service.contract.request.PayOrderSharingResultNotify;
import com.jd.mallcoo.tuan.task.core.repository.mongo.OrderExtendRepository;
import com.jd.mallcoo.tuan.task.core.repository.mongo.TuanShareDetailRepository;
import com.jd.mallcoo.tuan.task.core.repository.mongo.TuanShareOrderRepository;
import com.jd.mallcoo.tuan.task.core.service.TaskCenter;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.amqp.rabbit.annotation.Exchange;
import org.springframework.amqp.rabbit.annotation.Queue;
import org.springframework.amqp.rabbit.annotation.QueueBinding;
import org.springframework.amqp.rabbit.annotation.RabbitListener;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.HashMap;
import java.util.Map;

@Service
public class MqOrderShareProfitResultSubJob {

    private final Logger logger = LoggerFactory.getLogger(MqOrderShareProfitResultSubJob.class);
    @Autowired
    private OrderExtendRepository orderExtendRep;
    @Autowired
    private TuanShareOrderRepository tuanShareOrderRepository;
    @Autowired
    private TuanShareDetailRepository tuanShareDetailRepository;
    @Autowired
    private TaskCenter taskCenter;

    @RabbitListener(bindings = @QueueBinding(value = @Queue("pay.profitsharing.result.notify.tuan"),
            exchange = @Exchange(value = "pay.profitsharing.result.notify", type = "direct"), key = "1"))
    public void mqOrderShareProfitResultSubJob(String message) {
        try {
            logger.info("MqOrderShareProfitResultSubJob : {}", message);
            PayOrderSharingResultNotify notifyData = JsonUtil.parseObject(message, PayOrderSharingResultNotify.class);
            if (notifyData != null && notifyData.getPayTargetId() == 1) {
                profitSharingResultProcessEvent(notifyData);
            }
        } catch (Exception e) {
            logger.error("MqOrderShareProfitResultSubJob", e);
        }
    }

    /**
     * 分账结果处理事件
     */
    private boolean profitSharingResultProcessEvent(PayOrderSharingResultNotify mqconsume) {

        if (mqconsume == null || StringUtils.isEmpty(mqconsume.getShareOrderNo()) || mqconsume.getMallId() <= 0) {
            return true;
        }

        TuanShareOrder shareOrder = tuanShareOrderRepository.get(mqconsume.getShareOrderNo());
        if (shareOrder == null || shareOrder.getShareStatus() == TuanShareStatus.Success.getCode()) {
            return true;
        }

        shareOrder.setShareStatus(TuanShareStatus.Success.getCode());
        shareOrder.setPayShareFlowId(mqconsume.getPayShareFlowId());
        shareOrder.setChannelShareOrderId(mqconsume.getChannelShareOrderId());
        LocalDateTime shareSuccessTime = LocalDateTime.now();
        if (!StringUtils.isEmpty(mqconsume.getShareCompletedTime())) {
            try {
                DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
                shareSuccessTime = LocalDateTime.parse(mqconsume.getShareCompletedTime(), formatter);
            } catch (Exception e) {
                // 解析失败使用当前时间
            }
            shareOrder.setShareSuccessTime(shareSuccessTime);
        }
        tuanShareOrderRepository.updateById(shareOrder);
        // 设置分账状态
        orderExtendRep.updateOrderExtendShareStatus(shareOrder.getTuanOrderId(), TuanShareStatus.PartialShared.getCode());

        if (shareOrder.getShareType() != TuanShareType.Commission.getCode()) {
            TuanShareDetail tuanShareDetail = tuanShareDetailRepository.getByTuanShareOrderId(mqconsume.getMallId(), mqconsume.getShareOrderNo());
            if (tuanShareDetail != null && tuanShareDetail.getShareStatus() != TuanShareStatus.Success.getCode()) {
                tuanShareDetail.setShareStatus(TuanShareStatus.Success.getCode());
                tuanShareDetail.setShareSuccessTime(shareSuccessTime);
                tuanShareDetail.setChannelShareOrderId(mqconsume.getChannelShareOrderId());
                tuanShareDetail.setWithdrawStatus(TuanWithdrawStatus.Withdrawable.getCode());
                tuanShareDetailRepository.updateById(tuanShareDetail);
            }
        }

        try {
            Map<String, Object> context = new HashMap<>();
            context.put("orderid", mqconsume.getOrderNo());

            // 创建分账明细券使用状态查询任务
            TaskInfo taskInfo = new TaskInfo();
            taskInfo.setId(mqconsume.getShareOrderNo());
            taskInfo.setKey(TaskConstant.OrderShareDetailCouponStatusTaskKey);
            taskInfo.setContext(context);
            taskInfo.setCustomRunTime(LocalDateTime.now().plusSeconds(10));
            taskInfo.setIsNeedGuid(true);

            taskCenter.createTask(taskInfo);
        } catch (Exception e) {
            // 忽略异常
        }
        return true;
    }
}

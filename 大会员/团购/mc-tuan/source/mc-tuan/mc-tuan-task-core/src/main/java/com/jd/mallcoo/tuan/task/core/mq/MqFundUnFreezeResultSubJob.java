package com.jd.mallcoo.tuan.task.core.mq;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.tuan.common.enums.FundFreezeStatus;
import com.jd.mallcoo.tuan.pojo.mongo.OrderExtend;
import com.jd.mallcoo.tuan.service.contract.request.PayFinishOrderSharingResultNotify;
import com.jd.mallcoo.tuan.task.core.repository.mongo.OrderExtendRepository;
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

@Service
public class MqFundUnFreezeResultSubJob {

    private final Logger logger = LoggerFactory.getLogger(MqFundUnFreezeResultSubJob.class);
    @Autowired
    private OrderExtendRepository orderExtendRep;

    @RabbitListener(bindings = @QueueBinding(value = @Queue("pay.finish.profitsharing.result.notify.tuan"),
            exchange = @Exchange(value = "pay.finish.profitsharing.result.notify", type = "direct"), key = "1"))
    public void mqFundUnFreezeResultSubJob(String message) {
        try {
            logger.info("MqFundUnFreezeResultSubJob : {}", message);
            PayFinishOrderSharingResultNotify notifyData = JsonUtil.parseObject(message, PayFinishOrderSharingResultNotify.class);
            if (notifyData != null && notifyData.getPayTargetId() == 1) {
                unFreezingFundResultProcessEvent(notifyData);
            }
        } catch (Exception e) {
            logger.error("MqFundUnFreezeResultSubJob", e);
        }
    }

    /**
     * 资金解冻结果处理事件
     */
    private boolean unFreezingFundResultProcessEvent(PayFinishOrderSharingResultNotify mqconsumeNotify) {
        if (mqconsumeNotify == null || StringUtils.isEmpty(mqconsumeNotify.getOrderNo()) || mqconsumeNotify.getMallId() <= 0 || mqconsumeNotify.getFinishSharingStatus() != 3) {
            return true;
        }
        // 获取订单扩展表
        OrderExtend orderExtend = orderExtendRep.getById(mqconsumeNotify.getOrderNo());
        // 如果已经解冻，则终结
        if (orderExtend == null || !orderExtend.getEnableShareProfit() || orderExtend.getFreezeStatus() == FundFreezeStatus.UnFreezed.getCode()) {
            return true;
        }

        // 变更完结分账状态
        orderExtend.setFreezeStatus(FundFreezeStatus.UnFreezed.getCode());
        LocalDateTime finishShareTime = LocalDateTime.now();
        try {
            DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
            finishShareTime = LocalDateTime.parse(mqconsumeNotify.getFinishSharingTime(), formatter);
        } catch (Exception e) {
            // 解析失败使用当前时间
        }
        orderExtend.setFinishShareTime(finishShareTime);
        orderExtendRep.updateUnFreezeSuccessInfo(orderExtend);

        return true;
    }
}

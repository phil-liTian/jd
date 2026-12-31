package com.jd.paas.custom.task.core.job;

import com.jd.paas.custom.pojo.mongo.pos.RefundCompensateOrder;
import com.jd.paas.custom.pojo.mongo.pos.RefundCompensateOrderLog;
import com.jd.paas.custom.task.core.repository.mongo.RefundCompensateOrderLogRepository;
import com.jd.paas.custom.task.core.repository.mongo.RefundCompensateOrderRepository;
import lombok.extern.slf4j.Slf4j;
import org.apache.commons.collections4.CollectionUtils;
import org.quartz.DisallowConcurrentExecution;
import org.quartz.JobExecutionContext;
import org.quartz.JobExecutionException;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.scheduling.quartz.QuartzJobBean;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;

/**
 * 退货补偿单定时任务
 *
 * @author penghaiqing3
 */
@DisallowConcurrentExecution
@Slf4j
public class RefundCompensateOrderJob extends QuartzJobBean {

    @Autowired
    private RefundCompensateOrderRepository refundCompensateOrderRepository;
    @Autowired
    private RefundCompensateOrderLogRepository refundCompensateOrderLogRepository;

    @Override
    protected void executeInternal(JobExecutionContext jobExecutionContext) throws JobExecutionException {
        // log.info("定时任务开始执行");
        // 执行具体的任务
        List<RefundCompensateOrder> refundCompensateOrders = refundCompensateOrderRepository.queryPayExpiredOrderList();
        if(CollectionUtils.isEmpty(refundCompensateOrders))
            return;
        for (RefundCompensateOrder refundCompensateOrder : refundCompensateOrders) {
            // 过期
            refundCompensateOrder.setPayStatus(1);
            refundCompensateOrder.setCompensateStatus(1);
            refundCompensateOrder = refundCompensateOrderRepository.findOneAndUpdatePayStatus(refundCompensateOrder);
            // 记录日志
            if(refundCompensateOrder!=null)
                createLog(refundCompensateOrder.getOrderNo(),"支付单超时未支付");
        }
    }

    private void createLog(String orderNo, String msg)
    {
        RefundCompensateOrderLog refundCompensateOrderLog = new RefundCompensateOrderLog();
        refundCompensateOrderLog.setOrderNo(orderNo);
        refundCompensateOrderLog.setRefNo("");
        refundCompensateOrderLog.setMessage(msg);
        refundCompensateOrderLog.setOperatorID(0);
        refundCompensateOrderLog.setOperatorName("定时任务");
        refundCompensateOrderLog.setOperatorTime(LocalDateTime.now());
        refundCompensateOrderLogRepository.insert(refundCompensateOrderLog);
    }
}

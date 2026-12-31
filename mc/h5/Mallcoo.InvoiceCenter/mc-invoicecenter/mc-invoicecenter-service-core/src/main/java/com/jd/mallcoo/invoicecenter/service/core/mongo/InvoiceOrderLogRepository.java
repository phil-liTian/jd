package com.jd.mallcoo.invoicecenter.service.core.mongo;

import com.jd.mallcoo.invoicecenter.common.enums.OrderLogEventEnum;
import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceOrder;
import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceOrderLog;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author : penghaiqing3
 * @date : 2023/7/26 14:57
 * @desc : 开票业务配置
 */
@Repository
public class InvoiceOrderLogRepository extends InvoicecenterBaseRepository<InvoiceOrderLog, Long> {

    /**
     * 添加日志
     * @param order
     * @param evt
     * @param thirdLog
     * @param op
     */
    public void addLog(InvoiceOrder order, OrderLogEventEnum evt,String thirdLog, String op) {
        var log = new InvoiceOrderLog();
        log.setOrderID(order.getId());
        log.setMallID(order.getMallID());
        log.setOrderNo(order.getInvoiceOrderNo());
        log.setOrderTime(order.getCreateTime());
        log.setLogEvent(evt);
        log.setInterfaceLog(thirdLog);
        log.setLogMsg(evt.getDesc());
        log.setLogTime(LocalDateTime.now());
        if (StringUtils.isNotBlank(op)) {
            log.setOperator(op+"(tsp)");
        }
        save(log);
    }
}

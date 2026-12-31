package com.jd.mallcoo.invoicecenter.mp.core.repository.mongo;

import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceOrder;
import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceOrderLog;
import org.springframework.stereotype.Repository;

/**
 * @author : penghaiqing3
 * @date : 2023/7/26 14:57
 * @desc : 开票业务配置
 */
@Repository
public class InvoiceOrderLogRepository extends InvoicecenterBaseRepository<InvoiceOrderLog, Long> {
}

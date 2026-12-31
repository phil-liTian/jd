package com.jd.mallcoo.invoicecenter.mp.core.repository.mongo;

import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceConfig;
import org.springframework.stereotype.Repository;
import com.jd.mallcoo.invoicecenter.pojo.mongo.User;

/**
 * @author : penghaiqing3
 * @date : 2023/7/26 14:57
 * @desc : 开票业务配置
 */
@Repository
public class InvoiceConfigRepository extends InvoicecenterBaseRepository<InvoiceConfig, Long> {
}

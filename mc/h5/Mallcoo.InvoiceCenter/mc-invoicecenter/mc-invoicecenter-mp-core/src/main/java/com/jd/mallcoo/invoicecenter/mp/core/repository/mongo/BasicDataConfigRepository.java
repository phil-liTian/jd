package com.jd.mallcoo.invoicecenter.mp.core.repository.mongo;

import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceConfig;
import com.jd.mallcoo.invoicecenter.pojo.mongo.basicconfig.BasicDataConfig;
import org.springframework.stereotype.Repository;

/**
 * @author : penghaiqing3
 * @date : 2023/10/16 14:57
 * @desc : 基础数据配置
 */
@Repository
public class BasicDataConfigRepository extends InvoicecenterBaseRepository<BasicDataConfig, Long> {
}

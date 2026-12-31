package com.jd.mallcoo.invoicecenter.service.core.mongo;

import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceConfig;
import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceOrder;
import com.jd.mallcoo.invoicecenter.service.contract.base.BaseResult;
import com.jd.mallcoo.invoicecenter.service.contract.base.BaseResultUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

/**
 * @author : penghaiqing3
 * @date : 2023/7/26 14:57
 * @desc : 开票业务配置
 */
@Repository
public class InvoiceConfigRepository extends InvoicecenterBaseRepository<InvoiceConfig, Long> {

    public InvoiceConfig getInvoiceConfig(long mid,int businessType,String businessNumber) {
        Criteria criteria = Criteria.where("IsDel").ne(true)
                .and("MallID").is(mid)
                .and("Status").is(1)
                .and("BusinessType").is(businessType);
        if (StringUtils.isNotBlank(businessNumber)) {
            criteria = criteria.and("BusinessNumber").is(businessNumber);
        }
        return get(criteria);
    }
}

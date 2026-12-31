package com.jd.mallcoo.invoicecenter.api.core.repository.mongo;

import com.jd.mallcoo.invoicecenter.common.enums.InvoiceStatusEnum;
import com.jd.mallcoo.invoicecenter.common.enums.SMSStatusEnum;
import com.jd.mallcoo.invoicecenter.pojo.mongo.AutoIncremented;
import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceOrder;
import com.jd.mallcoo.invoicecenter.pojo.mongo.base.DBConst;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;

/**
 * @author : penghaiqing3
 * @date : 2023/7/26 14:57
 * @desc : 开票业务配置
 */
@Repository
public class InvoiceOrderRepository extends InvoicecenterBaseRepository<InvoiceOrder, Long> {
    public InvoiceOrder getPreInvoiceOrder(long mallID, String businessOrderNo) {
        var nstatus = new ArrayList<Integer>();
        nstatus.add(-1);nstatus.add(-3);nstatus.add(-4);
        return get(Criteria.where("MallID").is(mallID)
                .and("BusinessOrderNo").is(businessOrderNo)
                .and("InvoiceStatus").nin(nstatus));

    }

    public InvoiceOrder FindOneAndUpdate(InvoiceOrder invoiceOrder) {
        var nstatus = new ArrayList<Integer>();
        nstatus.add(-1);nstatus.add(-3);nstatus.add(-4);
        var criteria = Criteria.where("MallID").is(invoiceOrder.getMallID())
                .and("BusinessOrderNo").is(invoiceOrder.getBusinessOrderNo())
                .and("InvoiceStatus").nin(nstatus);

        FindAndModifyOptions options = new FindAndModifyOptions();
        options.returnNew(true);
        options.upsert(true);
        return findOneAndUpdate(new Query(criteria),
                getUpdateByObject(invoiceOrder,true),true);
    }

    public InvoiceOrder updateInvoiceStatus(long id, InvoiceStatusEnum invoiceStatus) {
        Update update = new Update();
        update.set("InvoiceStatus",invoiceStatus);
        return findOneAndUpdate(new Query(Criteria.where(DBConst.ID).is(id)),update);
    }

    public InvoiceOrder updateEmailStatus(long id, SMSStatusEnum emailStatus,String email) {
        Update update = new Update();
        update.set("EmailStatus",emailStatus);
        if(StringUtils.isNotBlank(email)){
            update.set("Email",email);
        }
        return findOneAndUpdate(new Query(Criteria.where(DBConst.ID).is(id)),update);
    }
}

package com.jd.mallcoo.invoicecenter.service.core.mongo;

import com.jd.mallcoo.invoicecenter.common.enums.InvoiceStatusEnum;
import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceOrder;
import com.jd.mallcoo.invoicecenter.pojo.mongo.base.DBConst;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;

/**
 * @author : penghaiqing3
 * @date : 2023/7/26 14:57
 * @desc : 开票业务配置
 */
@Repository
public class InvoiceOrderRepository extends InvoicecenterBaseRepository<InvoiceOrder, Long> {
    public InvoiceOrder FindOneAndUpdate(InvoiceOrder invoiceOrder) {
        var nstatus = new ArrayList<Integer>();
        nstatus.add(-1);nstatus.add(-3);
        var criteria = Criteria.where("MallID").is(invoiceOrder.getMallID())
                .and("BusinessOrderNo").is(invoiceOrder.getBusinessOrderNo())
                .and("InvoiceStatus").nin(nstatus);

        FindAndModifyOptions options = new FindAndModifyOptions();
        options.returnNew(true);
        options.upsert(true);
        return findOneAndUpdate(new Query(criteria),
                getUpdateByObject(invoiceOrder,true),true);
    }

    /**
     * 更新开票状态
     * @param id
     * @param invoiceStatus
     * @return
     */
    public InvoiceOrder updateInvoiceStatus(long id, InvoiceStatusEnum invoiceStatus) {
        Update update = new Update();
        update.set("InvoiceStatus",invoiceStatus);
        update.set("LastUpdateTime", LocalDateTime.now());
        return findOneAndUpdate(new Query(Criteria.where(DBConst.ID).is(id)),update);

    }

    /**
     * 更新邮件发送状态
     * @param invoiceOrder
     * @return
     */
    public InvoiceOrder updateSendEmailStatus(InvoiceOrder invoiceOrder) {
        Update update = new Update();
        update.set("EmailStatus",invoiceOrder.getEmailStatus());
        update.set("LastUpdateTime", LocalDateTime.now());
        return findOneAndUpdate(new Query(Criteria.where(DBConst.ID).is(invoiceOrder.getId())),update);
    }

    public InvoiceOrder addRetryCount(long id, int rc) {
        Update update = new Update();
        update.inc("RetryCount",rc);
        update.set("LastUpdateTime", LocalDateTime.now());
        return findOneAndUpdate(new Query(Criteria.where(DBConst.ID).is(id)),update);
    }

    public void resetRetryCount(Query query) {
        Update update = new Update();
        update.inc("RetryCount",1);
        update.set("LastUpdateTime", LocalDateTime.now());
        updateMany(query,update);
    }
}

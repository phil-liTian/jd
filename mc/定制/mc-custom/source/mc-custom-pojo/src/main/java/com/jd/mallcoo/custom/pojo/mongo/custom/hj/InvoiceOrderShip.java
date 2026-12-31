package com.jd.mallcoo.custom.pojo.mongo.custom.hj;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 发票订单关联表
 */
@Document(collection = "InvoiceOrderShip")
public class InvoiceOrderShip extends BaseIDEntity {
    /**
     * 发票单号
     */
    private String invoiceOrderNo;

    /**
     * 业务单号
     */
    private String businessOrderNo;

    /**
     * 第三方单号(合并开票)
     */
    private List<String> billCodes;

    /**
     * 发票状态 0:未开票（开票失败） 1:开票中 2:开票成功
     */
    private int invoiceStatus = 0;

    /**
     * 申请时间
     */
    private LocalDateTime applyTime;

    /**
     * 出票时间
     */
    private LocalDateTime invoiceTime;

    public String getInvoiceOrderNo() {
        return invoiceOrderNo;
    }

    public void setInvoiceOrderNo(String invoiceOrderNo) {
        this.invoiceOrderNo = invoiceOrderNo;
    }

    public String getBusinessOrderNo() {
        return businessOrderNo;
    }

    public void setBusinessOrderNo(String businessOrderNo) {
        this.businessOrderNo = businessOrderNo;
    }

    public int getInvoiceStatus() {
        return invoiceStatus;
    }

    public void setInvoiceStatus(int invoiceStatus) {
        this.invoiceStatus = invoiceStatus;
    }

    public LocalDateTime getApplyTime() {
        return applyTime;
    }

    public void setApplyTime(LocalDateTime applyTime) {
        this.applyTime = applyTime;
    }

    public LocalDateTime getInvoiceTime() {
        return invoiceTime;
    }

    public void setInvoiceTime(LocalDateTime invoiceTime) {
        this.invoiceTime = invoiceTime;
    }

    public List<String> getBillCodes() {
        return billCodes;
    }

    public void setBillCodes(List<String> billCodes) {
        this.billCodes = billCodes;
    }
}

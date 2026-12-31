package com.jd.mallcoo.invoicecenter.pojo.mongo.model;

import cn.hutool.core.date.LocalDateTimeUtil;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceOrder;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @author : penghaiqing3
 * @date : 2023/11/3 19:30
 * @desc : 文件描述
 */
public class InvoiceOrderStatusChangeModel {

    public InvoiceOrderStatusChangeModel(){}
    public InvoiceOrderStatusChangeModel(InvoiceOrder order){
        this.BusinessOrderNo = order.getBusinessOrderNo();
        this.OrderNo = order.getInvoiceOrderNo();
        this.OrderId = order.getId();
        this.InvoiceStatus = order.getInvoiceStatus().getCode();
        this.OpTime = LocalDateTimeUtil.formatNormal(LocalDateTime.now());
        this.MallId = order.getMallID();
    }

    /**
     * mallid
     */
    @JsonProperty("MallId")
    public long MallId;

    /**
     * 发票订单ID
     */
    @JsonProperty("OrderId")
    public long OrderId;

    /**
     * 发票中心订单号
     */
    @JsonProperty("OrderNo")
    public String OrderNo;

    /**
     * 开票业务单号
     */
    @JsonProperty("BusinessOrderNo")
    public String BusinessOrderNo;

    /**
     * 开票状态 1：预下单成功，-1：预下单超时，-4：申请失败，
     * 2：开票中，-2：开票超时，3：开票成功，-3:开票失败
     */
    @JsonProperty("InvoiceStatus")
    public Integer InvoiceStatus;


    /**
     * 操作时间
     */
    @JsonProperty("OpTime")
    public String OpTime;
}

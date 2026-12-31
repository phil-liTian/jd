package com.jd.mallcoo.invoicecenter.api.contract.request;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invoicecenter.api.contract.base.BaseMallIdRequest;
import com.jd.mallcoo.invoicecenter.api.contract.response.BusinessOrderModel;
import com.jd.mallcoo.invoicecenter.api.contract.response.InvoiceProjectModel;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/10/23 15:53
 * @desc : 发票预下单
 */
public class CreateInvoiceOrderRequest extends BaseMallIdRequest {
    /**
     * 用户ID
     */
    @JsonProperty("UID")
    public long UID;

    /**
     * 开票业务
     */
    @JsonProperty("BusinessType")
    public Integer BusinessType;

    /**
     * 开票业务单号
     */
    @JsonProperty("BusinessOrderNo")
    public String BusinessOrderNo;

    /**
     * 合并开票的订单数
     */
    @JsonProperty("OrderNum")
    public int OrderNum;

    /**
     * 合计发票金额(分)
     */
    @JsonProperty("InvoiceAmount")
    public int InvoiceAmount;

    /**
     * 业务编号
     */
    @JsonProperty("Busnumber")
    public String Busnumber;

    /**
     * 合并单据信息
     */
    @JsonProperty("OrderList")
    public List<BusinessOrderModel> OrderList;

    /**
     * 开票项目
     */
    @JsonProperty("ProjectList")
    public List<InvoiceProjectModel> ProjectList;

    /**
     * 返回地址
     */
    @JsonProperty("ReturnUrl")
    public String ReturnUrl;

    /**
     * 超时时间(分钟)
     */
    @JsonProperty("ExpireMinutes")
    public int ExpireMinutes = 10;

    /**
     * 订单时间（最早：合并开票时间选择最早的的一笔订单时间，没有填写的情况下默认当前时间）
     */
    @JsonProperty("OrderTime")
    public String OrderTime;

    /**
     * 订单结束时间
     */
    @JsonProperty("OrderEndTime")
    public String OrderEndTime;

    /**
     * RefID
     */
    @JsonProperty("RefID")
    public String RefID;

    /**
     * 备用字段
     */
    @JsonProperty("Other")
    public String Other;

    /**
     * 商户ID
     */
    @JsonProperty("ShopID")
    public Long ShopID;

    /**
     * 开票用户类型
     */
    @JsonProperty("UserType")
    public Integer UserType = 1;

    /**
     * 使用发票中心开票商品配置
     */
    public boolean UseIncoiceCenterGoodsConfig = false;
}

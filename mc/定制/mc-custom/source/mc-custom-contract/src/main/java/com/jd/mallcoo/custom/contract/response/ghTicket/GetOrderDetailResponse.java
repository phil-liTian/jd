package com.jd.mallcoo.custom.contract.response.ghTicket;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class GetOrderDetailResponse {

    /**
     * 系统订单号
     */
    @ApiModelProperty(value = "系统订单号")
    private String orderNo;

    /**
     * 三方订单号
     */
    @ApiModelProperty(value = "三方订单号")
    private String distributorOrderNo;

    /**
     * 产品名称
     */
    @ApiModelProperty(value = "产品名称")
    private String productName;

    /**
     * 票种名称
     */
    @ApiModelProperty(value = "票种名称")
    private String ticketName;

    /**
     * 游玩日期
     */
    @ApiModelProperty(value = "游玩日期")
    private String useDate;

    /**
     * 预订数量
     */
    @ApiModelProperty(value = "预订数量")
    private int quantity;

    /**
     * 已退数量
     */
    @ApiModelProperty(value = "已退数量")
    private int refundQuantity;

    /**
     * 已使用数量
     */
    @ApiModelProperty(value = "已使用数量")
    private int usedQuantity;

    /**
     * 结算单价
     */
    @ApiModelProperty(value = "结算单价")
    private double settlePrice;

    /**
     * 结算金额
     */
    @ApiModelProperty(value = "结算金额")
    private double settleAmount;

    /**
     * 销售金额
     */
    @ApiModelProperty(value = "销售金额")
    private double saleAmount;

    /**
     * 场次名称
     */
    @ApiModelProperty(value = "场次名称")
    private String daypartName;

    /**
     * 场次开始时间
     */
    @ApiModelProperty(value = "场次开始时间")
    private String daypartStartTime;

    /**
     * 场次结束时间
     */
    @ApiModelProperty(value = "场次结束时间")
    private String daypartEndTime;

    /**
     * 预订人
     */
    @ApiModelProperty(value = "预订人")
    private String contactName;

    /**
     * 预订人手机
     */
    @ApiModelProperty(value = "预订人手机")
    private String contactMobile;

    /**
     * 预订人证件号
     */
    @ApiModelProperty(value = "预订人证件号")
    private String contactCertno;

    /**
     * 预订时间
     */
    @ApiModelProperty(value = "预订时间")
    private String bookTime;

    /**
     * 支付状态，0未支付 1已支付 2支付关闭 3已退款
     */
    @ApiModelProperty(value = "支付状态，0未支付 1已支付 2支付关闭 3已退款")
    private int payStatus;

    /**
     * 订单状态，0 待出票 1待检票 2已检票 3已过期 4退单中 5已退单 6已部分退 7部分使用  9已取消
     */
    @ApiModelProperty(value = "订单状态，0 待出票 1待检票 2已检票 3已过期 4退单中 5已退单 6已部分退 7部分使用  9已取消")
    private int orderStatus;

    /**
     * 备注
     */
    @ApiModelProperty(value = "备注")
    private String remark;

    /**
     * 消费凭证列表
     */
    @ApiModelProperty(value = "消费凭证列表")
    private List<ConsumeVoucherModel> consumeVoucherList;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getDistributorOrderNo() {
        return distributorOrderNo;
    }

    public void setDistributorOrderNo(String distributorOrderNo) {
        this.distributorOrderNo = distributorOrderNo;
    }

    public String getProductName() {
        return productName;
    }

    public void setProductName(String productName) {
        this.productName = productName;
    }

    public String getTicketName() {
        return ticketName;
    }

    public void setTicketName(String ticketName) {
        this.ticketName = ticketName;
    }

    public String getUseDate() {
        return useDate;
    }

    public void setUseDate(String useDate) {
        this.useDate = useDate;
    }

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int quantity) {
        this.quantity = quantity;
    }

    public int getRefundQuantity() {
        return refundQuantity;
    }

    public void setRefundQuantity(int refundQuantity) {
        this.refundQuantity = refundQuantity;
    }

    public int getUsedQuantity() {
        return usedQuantity;
    }

    public void setUsedQuantity(int usedQuantity) {
        this.usedQuantity = usedQuantity;
    }

    public double getSettlePrice() {
        return settlePrice;
    }

    public void setSettlePrice(double settlePrice) {
        this.settlePrice = settlePrice;
    }

    public double getSettleAmount() {
        return settleAmount;
    }

    public void setSettleAmount(double settleAmount) {
        this.settleAmount = settleAmount;
    }

    public double getSaleAmount() {
        return saleAmount;
    }

    public void setSaleAmount(double saleAmount) {
        this.saleAmount = saleAmount;
    }

    public String getDaypartName() {
        return daypartName;
    }

    public void setDaypartName(String daypartName) {
        this.daypartName = daypartName;
    }

    public String getDaypartStartTime() {
        return daypartStartTime;
    }

    public void setDaypartStartTime(String daypartStartTime) {
        this.daypartStartTime = daypartStartTime;
    }

    public String getDaypartEndTime() {
        return daypartEndTime;
    }

    public void setDaypartEndTime(String daypartEndTime) {
        this.daypartEndTime = daypartEndTime;
    }

    public String getContactName() {
        return contactName;
    }

    public void setContactName(String contactName) {
        this.contactName = contactName;
    }

    public String getContactMobile() {
        return contactMobile;
    }

    public void setContactMobile(String contactMobile) {
        this.contactMobile = contactMobile;
    }

    public String getContactCertno() {
        return contactCertno;
    }

    public void setContactCertno(String contactCertno) {
        this.contactCertno = contactCertno;
    }

    public String getBookTime() {
        return bookTime;
    }

    public void setBookTime(String bookTime) {
        this.bookTime = bookTime;
    }

    public int getPayStatus() {
        return payStatus;
    }

    public void setPayStatus(int payStatus) {
        this.payStatus = payStatus;
    }

    public int getOrderStatus() {
        return orderStatus;
    }

    public void setOrderStatus(int orderStatus) {
        this.orderStatus = orderStatus;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public List<ConsumeVoucherModel> getConsumeVoucherList() {
        return consumeVoucherList;
    }

    public void setConsumeVoucherList(List<ConsumeVoucherModel> consumeVoucherList) {
        this.consumeVoucherList = consumeVoucherList;
    }
}

package com.jd.mallcoo.custom.contract.response.hjLease;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

public class GetLeaseOrderListResponse {

    @ApiModelProperty(value = "客户端唯一ID")
    private String uuid;

    @ApiModelProperty(value = "订单编号")
    private String orderNo;

    @ApiModelProperty(value = "外部订单编号")
    private String refOrderNo;

    @ApiModelProperty(value = "物品名称")
    private String itemTitle;

    @ApiModelProperty(value = "归还类型")
    private Integer returnType;

    /**
     * 配置类型 HJ - LeaseDeviceTypeEnum
     */
    @ApiModelProperty(value = "配置类型")
    private Integer deviceType;

    @ApiModelProperty(value = "设备编号")
    private String deviceNo;

    @ApiModelProperty(value = "打开状态")
    private String openStatus;

    @ApiModelProperty(value = "下单时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTime;//DateTime 是 创建时间，格式 yyyyMMdd HH:mm:ss

    @ApiModelProperty(value = "租借时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime startTime;//DateTime 是 创建时间，格式 yyyyMMdd HH:mm:ss

    @ApiModelProperty(value = "归还时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endTime;// DateTime 否 归还时间，格式 yyyyMMdd HH:mm:ss

    @ApiModelProperty(value = "使用时长,分钟为单位")
    private Long useMinutes;//Int 否   使用时长，分钟为单位，如果未归还，则 为空

    @ApiModelProperty(value = "UserID")
    private Long userID;

    /**
     * 订单状态 LeaseOrderStatus
     */
    @ApiModelProperty(value = "OrderStatus")
    private Integer orderStatus;
//    private String orderStatusStr;


    @ApiModelProperty(value = "押金支付单ID")
    private String payOrderID;

    @ApiModelProperty(value = "使用费 支付单ID")
    private String ufPayOrderID;

    public String getPayOrderID() {
        return payOrderID;
    }

    public void setPayOrderID(String payOrderID) {
        this.payOrderID = payOrderID;
    }

    public String getUfPayOrderID() {
        return ufPayOrderID;
    }

    public void setUfPayOrderID(String ufPayOrderID) {
        this.ufPayOrderID = ufPayOrderID;
    }

    public Integer getReturnType() {
        return returnType;
    }

    public void setReturnType(Integer returnType) {
        this.returnType = returnType;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public String getUuid() {
        return uuid;
    }

    public void setUuid(String uuid) {
        this.uuid = uuid;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getRefOrderNo() {
        return refOrderNo;
    }

    public void setRefOrderNo(String refOrderNo) {
        this.refOrderNo = refOrderNo;
    }

    public String getItemTitle() {
        return itemTitle;
    }

    public void setItemTitle(String itemTitle) {
        this.itemTitle = itemTitle;
    }

    public Integer getDeviceType() {
        return deviceType;
    }

    public void setDeviceType(Integer deviceType) {
        this.deviceType = deviceType;
    }

    public String getDeviceNo() {
        return deviceNo;
    }

    public void setDeviceNo(String deviceNo) {
        this.deviceNo = deviceNo;
    }

    public String getOpenStatus() {
        return openStatus;
    }

    public void setOpenStatus(String openStatus) {
        this.openStatus = openStatus;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public Long getUseMinutes() {
        return useMinutes;
    }

    public void setUseMinutes(Long useMinutes) {
        this.useMinutes = useMinutes;
    }

    public Long getUserID() {
        return userID;
    }

    public void setUserID(Long userID) {
        this.userID = userID;
    }

    public Integer getOrderStatus() {
        return orderStatus;
    }

    public void setOrderStatus(Integer orderStatus) {
        this.orderStatus = orderStatus;
    }

//    public String getOrderStatusStr() {
//        return orderStatusStr;
//    }
//
//    public void setOrderStatusStr(String orderStatusStr) {
//        this.orderStatusStr = orderStatusStr;
//    }
}

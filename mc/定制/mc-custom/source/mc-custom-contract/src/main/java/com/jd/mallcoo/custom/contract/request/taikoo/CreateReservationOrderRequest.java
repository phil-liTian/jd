package com.jd.mallcoo.custom.contract.request.taikoo;

import com.jd.mallcoo.custom.contract.base.ICustomValidate;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 创建预约订单请求
 */
public class CreateReservationOrderRequest{

    @ApiModelProperty(value = "会员卡号", required = true)
    private String mallCardNo;

    @ApiModelProperty(value = "会员姓名", required = true)
    private String realName;

    @ApiModelProperty(value = "会员手机号", required = true)
    private String userPhone;

    @ApiModelProperty(value = "桌面id", required = true)
    private Long deskId;

    @ApiModelProperty(value = "就餐人数", required = true)
    private Integer deskPeople;

    @ApiModelProperty(value = "订单号", required = true)
    private String orderId;

    @ApiModelProperty(value = "预约状态", required = true)
    private Integer dueStatus;

    @ApiModelProperty(value = "预约时间", required = true)
    private LocalDateTime dueTime;

    @ApiModelProperty(value = "离场时间")
    private LocalDateTime departureTime;

    @ApiModelProperty(value = "订单备注")
    private String mark;

    @ApiModelProperty(value = "商品明细", required = true)
    private List<ProductItem> products;

    public String getMallCardNo() {
        return mallCardNo;
    }

    public void setMallCardNo(String mallCardNo) {
        this.mallCardNo = mallCardNo;
    }

    public String getRealName() {
        return realName;
    }

    public void setRealName(String realName) {
        this.realName = realName;
    }

    public String getUserPhone() {
        return userPhone;
    }

    public void setUserPhone(String userPhone) {
        this.userPhone = userPhone;
    }

    public Long getDeskId() {
        return deskId;
    }

    public void setDeskId(Long deskId) {
        this.deskId = deskId;
    }

    public Integer getDeskPeople() {
        return deskPeople;
    }

    public void setDeskPeople(Integer deskPeople) {
        this.deskPeople = deskPeople;
    }

    public String getOrderId() {
        return orderId;
    }

    public void setOrderId(String orderId) {
        this.orderId = orderId;
    }

    public Integer getDueStatus() {
        return dueStatus;
    }

    public void setDueStatus(Integer dueStatus) {
        this.dueStatus = dueStatus;
    }

    public LocalDateTime getDueTime() {
        return dueTime;
    }

    public void setDueTime(LocalDateTime dueTime) {
        this.dueTime = dueTime;
    }

    public LocalDateTime getDepartureTime() {
        return departureTime;
    }

    public void setDepartureTime(LocalDateTime departureTime) {
        this.departureTime = departureTime;
    }

    public String getMark() {
        return mark;
    }

    public void setMark(String mark) {
        this.mark = mark;
    }

    public List<ProductItem> getProducts() {
        return products;
    }

    public void setProducts(List<ProductItem> products) {
        this.products = products;
    }
}
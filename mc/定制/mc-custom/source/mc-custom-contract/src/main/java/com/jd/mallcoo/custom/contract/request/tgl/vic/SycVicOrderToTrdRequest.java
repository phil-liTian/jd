package com.jd.mallcoo.custom.contract.request.tgl.vic;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/10/14 14:12
 * @Desc TODO
 */
public class SycVicOrderToTrdRequest {
    /**
     * 会员卡号
     */
    @JsonProperty("mallCardNo")
    private String mallCardNo;

    /**
     * 真实姓名
     */
    @JsonProperty("realName")
    private String realName;

    /**
     * 用户手机号
     */
    @JsonProperty("userPhone")
    private String userPhone;

    /**
     * 桌台ID
     */
    @JsonProperty("deskId")
    private long deskId;

    /**
     * 用餐人数
     */
    @JsonProperty("deskPeople")
    private Integer deskPeople;

    /**
     * 订单ID
     */
    @JsonProperty("orderId")
    private String orderId;

    /**
     * 到店状态：1-预约中，2-取消预约，3-已完成 4-已过期
     */
    @JsonProperty("dueStatus")
    private Integer dueStatus;

    /**
     * 预约到店时间
     */
    @JsonProperty("dueTime")
    private long dueTime;

    /**
     * 离店时间
     */
    @JsonProperty("departureTime")
    @JsonFormat(pattern = "yyyy-MM-dd'T'HH:mm:ss")
    private LocalDateTime departureTime;

    /**
     * 备注信息
     */
    @JsonProperty("mark")
    private String mark;

    /**
     * 产品列表
     */
    @JsonProperty("productList")
    private List<OrderProduct> productList;

    public static class  OrderProduct{
        /**
         * 产品ID
         */
        @JsonProperty("productId")
        private String productId;

        /**
         * 产品数量
         */
        @JsonProperty("number")
        private Integer number;

        public String getProductId() {
            return productId;
        }

        public void setProductId(String productId) {
            this.productId = productId;
        }

        public Integer getNumber() {
            return number;
        }

        public void setNumber(Integer number) {
            this.number = number;
        }

    }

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

    public long getDeskId() {
        return deskId;
    }

    public void setDeskId(long deskId) {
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

    public long getDueTime() {
        return dueTime;
    }

    public void setDueTime(long dueTime) {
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

    public List<OrderProduct> getProductList() {
        return productList;
    }

    public void setProductList(List<OrderProduct> productList) {
        this.productList = productList;
    }
}


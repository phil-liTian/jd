package com.jd.mallcoo.custom.mp.contract.dto.suning;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2024/6/12 17:01
 * @desc : 文件描述
 */
public class MemberTradeRecordDto {
    /**
     * ID
     */
    @ApiModelProperty(value = "ID", name = "ID")
    @JsonProperty("ID")
    private Long id;

    /**
     * 创建时间
     */
    @ApiModelProperty(value = "创建时间", name = "CreateTime")
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    /**
     * 更新时间
     */
    @ApiModelProperty(value = "更新时间", name ="UpdateTime" )
    @JsonProperty("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 记录单号
     */
    private String recordNo;

    /**
     * 交易状态 0：交易中  1：交易完成  2:已退款
     */
    private Integer tradeStatus = 0;

    /**
     * 是否可以直接退款
     */
    private Boolean canDirectRefund = false;

    //region 会员信息
    /**
     * 用户ID
     */
    private long userId;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 用户名
     */
    private String userName;

    /**
     * 卡号
     */
    private String cardNo;
    //endregion

    //region 消费信息

    /**
     * 猫酷关联业务单号
     */
    private String mcRefId;

    /**
     * 商户id
     */
    private long shopId;

    /**
     * 商户Code
     */
    private String shopCode;

    /**
     * 商户名称
     */
    private String shopName;

    /**
     * 订单号
     */
    private String orderNo;

    /**
     * 支付金额 =支付金额+优惠金额
     */
    private double payAmount;

    /**
     * 总金额
     */
    private double totalAmount;

    /**
     * 消费积分
     */
    private double bonus;

    /**
     * 消费时间
     */
    private LocalDateTime tradeTime;
    //endregion

    //region 核销券信息
    /**
     * 核销券信息
     */
    private List<VerifyCouponDto> coupons;
    //endregion

    /**
     * 原因
     */
    private String reason;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public Integer getTradeStatus() {
        return tradeStatus;
    }

    public void setTradeStatus(Integer tradeStatus) {
        this.tradeStatus = tradeStatus;
    }

    public Boolean getCanDirectRefund() {
        return canDirectRefund;
    }

    public void setCanDirectRefund(Boolean canDirectRefund) {
        this.canDirectRefund = canDirectRefund;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMcRefId() {
        return mcRefId;
    }

    public void setMcRefId(String mcRefId) {
        this.mcRefId = mcRefId;
    }

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public double getPayAmount() {
        return payAmount;
    }

    public void setPayAmount(double payAmount) {
        this.payAmount = payAmount;
    }

    public double getTotalAmount() {
        return totalAmount;
    }

    public void setTotalAmount(double totalAmount) {
        this.totalAmount = totalAmount;
    }

    public double getBonus() {
        return bonus;
    }

    public void setBonus(double bonus) {
        this.bonus = bonus;
    }

    public LocalDateTime getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(LocalDateTime tradeTime) {
        this.tradeTime = tradeTime;
    }

    public List<VerifyCouponDto> getCoupons() {
        return coupons;
    }

    public void setCoupons(List<VerifyCouponDto> coupons) {
        this.coupons = coupons;
    }

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }
}

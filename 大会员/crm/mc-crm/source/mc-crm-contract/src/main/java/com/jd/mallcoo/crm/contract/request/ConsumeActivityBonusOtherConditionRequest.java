package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModel;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author liangjuntang
 */
@ApiModel("获取消费活动积分的其他条件集合请求参数")
public class ConsumeActivityBonusOtherConditionRequest {
    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getUserRefId() {
        return userRefId;
    }

    public void setUserRefId(String userRefId) {
        this.userRefId = userRefId;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public LocalDateTime getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(LocalDateTime tradeTime) {
        this.tradeTime = tradeTime;
    }

    public String GetSearchKey()
    {
        return String.format("mid:{0}", projectId);
    }

    /***
     * 交易金额
     */
    private BigDecimal amount;

    /***
     * 商场ID
     */
    private Long projectId;

    /***
     * 用户ID
     */
    private Long userId;

    /**
     * 用户外部编号
     */
    private String userRefId;

    /***
     * 商户ID
     */
    private Long shopId;

    /***
     * 第三方商户编号
     */
    private String shopCode;

    /***
     * 交易时间
     */
    private LocalDateTime tradeTime;
}

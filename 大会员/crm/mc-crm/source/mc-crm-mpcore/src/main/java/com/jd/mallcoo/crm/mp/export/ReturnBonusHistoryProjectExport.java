package com.jd.mallcoo.crm.mp.export;

import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.enums.SensitiveTypeEnum;
import com.jd.mallcoo.crm.mp.export.converters.LocalDateTimeConverter;
import com.jd.mallcoo.crm.mp.export.converters.ReturnChannelConverter;
import com.jd.mallcoo.crm.mp.export.converters.SyncStateConverter;

import java.math.BigDecimal;
import java.time.LocalDateTime;

public class ReturnBonusHistoryProjectExport {
    /**
     * 退积分编号
     */
    @ExcelProperty(value = "退积分编号")
    private Long id;
    /**
     * 会员卡号
     */
    @ExcelProperty(value = "会员卡号")
    private String cardNo;
    /**
     * 用户手机号
     */
    @ExcelProperty(value = "手机号")
    @Desensitized(SensitiveTypeEnum.MOBILE_PHONE)
    private String mobile;
    /**
     * 消费时间
     */
    @ExcelProperty(value = "消费时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime tradeTime;
    /**
     * 消费单号
     */
    @ExcelProperty(value = "消费单号")
    private String tradeNo;
    /**
     * 消费金额
     */
    @ExcelProperty(value = "消费金额")
    private BigDecimal consumeAmount;
    /**
     * 业态
     */
    @ExcelProperty(value = "业态")
    private String commercialTypeName;
    /**
     * 商户
     */
    @ExcelProperty(value = "商户")
    private String shopName;
    /**
     * 退积分时间
     */
    @ExcelProperty(value = "退积分时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime createTime;
    /**
     * 退货金额
     */
    @ExcelProperty(value = "退货金额")
    private BigDecimal returnAmount;
    /**
     * 应退积分值
     */
    @ExcelProperty(value = "应退积分值")
    private BigDecimal consumeBonus;
    /**
     * 实退积分值
     */
    @ExcelProperty(value = "实退积分值")
    private BigDecimal realBonus;
    /**
     * 积分差价
     */
    @ExcelProperty(value = "积分差价")
    private BigDecimal bonusAmountDifference;
    /**
     * 操作人
     */
    @ExcelProperty(value = "操作人")
    private String updater;
    /**
     * 操作渠道
     */
    @ExcelProperty(value = "操作渠道",converter = ReturnChannelConverter.class)
    private Integer channel;
    /**
     * 处理状态
     */
    @ExcelProperty(value = "处理状态",converter = SyncStateConverter.class)
    private Integer syncState;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public LocalDateTime getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(LocalDateTime tradeTime) {
        this.tradeTime = tradeTime;
    }

    public String getTradeNo() {
        return tradeNo;
    }

    public void setTradeNo(String tradeNo) {
        this.tradeNo = tradeNo;
    }

    public BigDecimal getConsumeAmount() {
        return consumeAmount;
    }

    public void setConsumeAmount(BigDecimal consumeAmount) {
        this.consumeAmount = consumeAmount;
    }

    public String getCommercialTypeName() {
        return commercialTypeName;
    }

    public void setCommercialTypeName(String commercialTypeName) {
        this.commercialTypeName = commercialTypeName;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public BigDecimal getReturnAmount() {
        return returnAmount;
    }

    public void setReturnAmount(BigDecimal returnAmount) {
        this.returnAmount = returnAmount;
    }

    public BigDecimal getConsumeBonus() {
        return consumeBonus;
    }

    public void setConsumeBonus(BigDecimal consumeBonus) {
        this.consumeBonus = consumeBonus;
    }

    public BigDecimal getRealBonus() {
        return realBonus;
    }

    public void setRealBonus(BigDecimal realBonus) {
        this.realBonus = realBonus;
    }

    public BigDecimal getBonusAmountDifference() {
        return bonusAmountDifference;
    }

    public void setBonusAmountDifference(BigDecimal bonusAmountDifference) {
        this.bonusAmountDifference = bonusAmountDifference;
    }

    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }

    public Integer getChannel() {
        return channel;
    }

    public void setChannel(Integer channel) {
        this.channel = channel;
    }

    public Integer getSyncState() {
        return syncState;
    }

    public void setSyncState(Integer syncState) {
        this.syncState = syncState;
    }
}

package com.jd.mallcoo.crm.mp.export;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.crm.mp.export.converters.GradeTypeConverter;
import com.jd.mallcoo.crm.mp.export.converters.LocalDateTimeConverter;
import com.jd.mallcoo.crm.mp.export.converters.PosTicketBonusStatusConverter;

import java.math.BigDecimal;
import java.time.LocalDateTime;

public class CsTicketBonusExport {
    /**
     * 记录id
     */
    @ExcelIgnore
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
    private String mobile;
    /**
     * 消费时间
     */
    @ExcelProperty(value = "消费时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime tradeTime;
    /**
     * 商户id
     */
    @ExcelProperty(value = "商户id")
    private String shopId;
    /**
     * 商户code
     */
    @ExcelProperty(value = "商户code")
    private String shopCode;
    /**
     * 商户
     */
    @ExcelProperty(value = "商户")
    private String shopName;
    /**
     * 消费金额
     */
    @ExcelProperty(value = "消费金额")
    private BigDecimal amount;
    /**
     * 获得积分
     */
    @ExcelProperty(value = "获得积分")
    private BigDecimal bonus;
    /**
     * 处理时间
     */
    @ExcelProperty(value = "处理时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime verifyTime;
    /**
     * POS机号
     */
    @ExcelProperty(value = "POS机号")
    private String deviceId;
    /**
     * 支付明细
     */
    @ExcelProperty(value = "支付明细")
    private String consumePayList;
    /**
     * 优惠明细
     */
    @ExcelProperty(value = "优惠明细")
    private String consumePromotionList;
    /**
     * 小票图片地址
     */
    @ExcelProperty(value = "小票图片地址")
    private String csTicketPhoto;
    /**
     * 状态
     */
    @ExcelProperty(value = "状态",converter = PosTicketBonusStatusConverter.class)
    private Integer posTicketBonusStatus;

    /**
     * 失败原因
     */
    @ExcelProperty(value = "失败原因")
    private String verifyMsg;
    /**
     * 来源
     */
    @ExcelProperty(value = "来源")
    private Long consBonusOrigin;
    /**
     * 录入人
     */
    @ExcelProperty(value = "录入人")
    private String creater;
    /**
     * 录入时间
     */
    @ExcelProperty(value = "录入时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime createTime;
    /**
     * 备注
     */
    @ExcelProperty(value = "备注")
    private String remark;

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

    public String getShopId() {
        return shopId;
    }

    public void setShopId(String shopId) {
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

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public LocalDateTime getVerifyTime() {
        return verifyTime;
    }

    public void setVerifyTime(LocalDateTime verifyTime) {
        this.verifyTime = verifyTime;
    }

    public String getDeviceId() {
        return deviceId;
    }

    public void setDeviceId(String deviceId) {
        this.deviceId = deviceId;
    }

    public String getConsumePayList() {
        return consumePayList;
    }

    public void setConsumePayList(String consumePayList) {
        this.consumePayList = consumePayList;
    }

    public String getConsumePromotionList() {
        return consumePromotionList;
    }

    public void setConsumePromotionList(String consumePromotionList) {
        this.consumePromotionList = consumePromotionList;
    }

    public String getCsTicketPhoto() {
        return csTicketPhoto;
    }

    public void setCsTicketPhoto(String csTicketPhoto) {
        this.csTicketPhoto = csTicketPhoto;
    }

    public Integer getPosTicketBonusStatus() {
        return posTicketBonusStatus;
    }

    public void setPosTicketBonusStatus(Integer posTicketBonusStatus) {
        this.posTicketBonusStatus = posTicketBonusStatus;
    }

    public String getVerifyMsg() {
        return verifyMsg;
    }

    public void setVerifyMsg(String verifyMsg) {
        this.verifyMsg = verifyMsg;
    }

    public Long getConsBonusOrigin() {
        return consBonusOrigin;
    }

    public void setConsBonusOrigin(Long consBonusOrigin) {
        this.consBonusOrigin = consBonusOrigin;
    }

    public String getCreater() {
        return creater;
    }

    public void setCreater(String creater) {
        this.creater = creater;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}

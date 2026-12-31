package com.jd.mallcoo.crm.mp.export;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.crm.mp.export.converters.ConsBonusOriginConverter;
import com.jd.mallcoo.crm.mp.export.converters.LocalDateTimeConverter;

import java.math.BigDecimal;
import java.time.LocalDateTime;

public class ConsBonusHistoryProjectExport {
    /**
     * 消费记录id
     */
    @ExcelIgnore
    private Long id;
    /**
     * 消费唯一识别单号
     */
    @ExcelProperty(value = "消费唯一识别单号")
    private String tradeNo;

    /**
     * 内部交易编号
     */
    @ExcelProperty(value = "内部交易编号")
    private String tradeId;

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
     * 创建时间
     */
    @ExcelProperty(value = "创建时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime createTime;
    /**
     * 消费时间
     */
    @ExcelProperty(value = "消费时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime tradeTime;
    /**
     * 业态Id
     */
    @ExcelProperty(value = "业态Id")
    private Long commericalTypeId;
    /**
     * 业态
     */
    @ExcelProperty(value = "业态")
    private String commericalTypeName;
    /**
     * 商户id
     */
    @ExcelProperty(value = "商户id")
    private String shopId;
    /**
     * 商户
     */
    @ExcelProperty(value = "商户")
    private String shopName;
    /**
     * 订单总金额
     */
    @ExcelProperty(value = "订单总金额")
    private BigDecimal totalAmount;
    /**
     * 消费金额
     */
    @ExcelProperty(value = "积分金额")
    private BigDecimal amount;
    /**
     * 交易流水号
     */
    @ExcelProperty(value = "交易流水号")
    private String tradeSerialNo;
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
     * 消费凭证图片地址
     */
    @ExcelProperty(value = "消费凭证图片地址")
    private String consumePhotoList;
    /**
     * 积分渠道
     */
    @ExcelProperty(value = "积分渠道", converter = ConsBonusOriginConverter.class)
    private Integer consBonusOrigin;
    /**
     * 会员卡级
     */
    @ExcelProperty(value = "会员卡级")
    private String cardTypeTitle;
    /**
     * 获得积分
     */
    @ExcelProperty(value = "获得积分")
    private BigDecimal bonus;
    /**
     * 积分池名称
     */
    @ExcelProperty(value = "积分池名称")
    private String bonusPoolName;
    /**
     * 积分池id
     */
    @ExcelProperty(value = "积分池id")
    private Long bonusPoolId;
    /**
     * 剩余可退金额
     */
    @ExcelProperty(value = "剩余可退金额")
    private BigDecimal realAmount;
    /**
     * 剩余可退积分
     */
    @ExcelProperty(value = "剩余可退积分")
    private BigDecimal realBonus;
    /**
     * 创建人
     */
    @ExcelProperty(value = "创建人")
    private String creater;

    /**
     * 备注
     */
    @ExcelProperty(value = "备注")
    private String cbgRemark;
    /**
     * 业务ID
     */
    @ExcelProperty(value = "业务ID")
    private String businessSourceId;
    /**
     * 业务参数
     */
    @ExcelProperty(value = "业务参数")
    private String businessSourceData;
    /**
     * 支付方式
     */
    //@ExcelProperty(value = "支付方式", converter = PayTypeConverter.class)
    @ExcelIgnore
    private Integer payType;
    /**
     * 更新人Id
     */
    @ExcelProperty(value = "操作人账号Id")
    private Long updaterId;
    /**
     * 更新人名称
     */
    @ExcelProperty(value = "操作人账号")
    private String updater;
    /**
     * 积分计算详情
     */
    @ExcelProperty(value = "积分计算详情")
    private String bonusCalculateDetail;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getTradeNo() {
        return tradeNo;
    }

    public void setTradeNo(String tradeNo) {
        this.tradeNo = tradeNo;
    }

    public String getTradeId() {
        return this.tradeId;
    }

    public void setTradeId(String tradeId) {
        this.tradeId = tradeId;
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

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(LocalDateTime tradeTime) {
        this.tradeTime = tradeTime;
    }

    public Long getCommericalTypeId() {
        return commericalTypeId;
    }

    public void setCommericalTypeId(Long commericalTypeId) {
        this.commericalTypeId = commericalTypeId;
    }

    public String getCommericalTypeName() {
        return commericalTypeName;
    }

    public void setCommericalTypeName(String commericalTypeName) {
        this.commericalTypeName = commericalTypeName;
    }

    public String getShopId() {
        return shopId;
    }

    public void setShopId(String shopId) {
        this.shopId = shopId;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public BigDecimal getTotalAmount() {
        return totalAmount;
    }

    public void setTotalAmount(BigDecimal totalAmount) {
        this.totalAmount = totalAmount;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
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

    public String getConsumePhotoList() {
        return consumePhotoList;
    }

    public void setConsumePhotoList(String consumePhotoList) {
        this.consumePhotoList = consumePhotoList;
    }

    public Integer getConsBonusOrigin() {
        return consBonusOrigin;
    }

    public void setConsBonusOrigin(Integer consBonusOrigin) {
        this.consBonusOrigin = consBonusOrigin;
    }

    public String getCardTypeTitle() {
        return cardTypeTitle;
    }

    public void setCardTypeTitle(String cardTypeTitle) {
        this.cardTypeTitle = cardTypeTitle;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public String getBonusPoolName() {
        return bonusPoolName;
    }

    public void setBonusPoolName(String bonusPoolName) {
        this.bonusPoolName = bonusPoolName;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public BigDecimal getRealAmount() {
        return realAmount;
    }

    public void setRealAmount(BigDecimal realAmount) {
        this.realAmount = realAmount;
    }

    public BigDecimal getRealBonus() {
        return realBonus;
    }

    public void setRealBonus(BigDecimal realBonus) {
        this.realBonus = realBonus;
    }

    public String getCreater() {
        return creater;
    }

    public void setCreater(String creater) {
        this.creater = creater;
    }

    public String getCbgRemark() {
        return cbgRemark;
    }

    public void setCbgRemark(String cbgRemark) {
        this.cbgRemark = cbgRemark;
    }

    public String getBusinessSourceId() {
        return businessSourceId;
    }

    public void setBusinessSourceId(String businessSourceId) {
        this.businessSourceId = businessSourceId;
    }

    public String getBusinessSourceData() {
        return businessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        this.businessSourceData = businessSourceData;
    }

    public Integer getPayType() {
        return payType;
    }

    public void setPayType(Integer payType) {
        this.payType = payType;
    }

    public Long getUpdaterId() {
        return updaterId;
    }

    public void setUpdaterId(Long updaterId) {
        this.updaterId = updaterId;
    }

    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }

    public String getBonusCalculateDetail() {
        return bonusCalculateDetail;
    }

    public void setBonusCalculateDetail(String bonusCalculateDetail) {
        this.bonusCalculateDetail = bonusCalculateDetail;
    }
}

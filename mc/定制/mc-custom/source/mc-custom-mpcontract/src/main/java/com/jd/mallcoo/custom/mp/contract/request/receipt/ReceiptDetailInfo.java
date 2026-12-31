package com.jd.mallcoo.custom.mp.contract.request.receipt;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.format.annotation.DateTimeFormat;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 小票详情信息
 */
@ApiModel(value = "小票详情信息")
public class ReceiptDetailInfo {

    @ApiModelProperty(value = "小票ID")
    private Long id;

    /**
     * 消费时间
     */
    @ApiModelProperty(value = "消费时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime consumptionTime;

    /**
     * 消费金额
     */
    @ApiModelProperty(value = "消费金额")
    private BigDecimal consumptionAmount;

    /**
     * 消费店铺Id
     */
    @ApiModelProperty(value = "消费店铺Id")
    private Long consumptionStoreId;

    /**
     * 消费店铺名称
     */
    @ApiModelProperty(value = "消费店铺名称")
    private String consumptionStoreName;

    /**
     * 交易流水号
     */
    @ApiModelProperty(value = "交易流水号")
    private String transactionSerialNumber;

    /**
     * POS机号
     */
    @ApiModelProperty(value = "POS机号")
    private String pos;

    /**
     * 是否积分
     */
    @ApiModelProperty(value = "是否积分")
    private Boolean isBonus;

    /**
     * 是否定金单
     */
    @ApiModelProperty(value = "是否定金单")
    private Boolean isDepositForm;

/**
     * 自领/代领类型
     * 1: 自领, 2: 代领
     */
    @ApiModelProperty(value = "自领/代领类型，1: 自领, 2: 代领")
    private Integer receiveType;
    /**
     * 小票
     */
    @ApiModelProperty(value = "小票URL")
    private String receiptUrl;

    /**
     * 备注
     */
    @ApiModelProperty(value = "备注")
    private String desc;

    /**
     * 数据唯一标识哈希值
     * 由消费时间+消费金额+消费店铺ID+活动ID进行MD5加密生成
     */
    @ApiModelProperty(value = "数据唯一标识哈希值")
    private String dataHash;

    // Getter and Setter methods
    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public LocalDateTime getConsumptionTime() {
        return consumptionTime;
    }

    public void setConsumptionTime(LocalDateTime consumptionTime) {
        this.consumptionTime = consumptionTime;
    }

    public BigDecimal getConsumptionAmount() {
        return consumptionAmount;
    }

    public void setConsumptionAmount(BigDecimal consumptionAmount) {
        this.consumptionAmount = consumptionAmount;
    }

    public Long getConsumptionStoreId() {
        return consumptionStoreId;
    }

    public void setConsumptionStoreId(Long consumptionStoreId) {
        this.consumptionStoreId = consumptionStoreId;
    }

    public String getConsumptionStoreName() {
        return consumptionStoreName;
    }

    public void setConsumptionStoreName(String consumptionStoreName) {
        this.consumptionStoreName = consumptionStoreName;
    }

    public String getTransactionSerialNumber() {
        return transactionSerialNumber;
    }

    public void setTransactionSerialNumber(String transactionSerialNumber) {
        this.transactionSerialNumber = transactionSerialNumber;
    }

    public String getPos() {
        return pos;
    }

    public void setPos(String pos) {
        this.pos = pos;
    }

    public Boolean getIsBonus() {
        return isBonus;
    }

    public void setIsBonus(Boolean isBonus) {
        this.isBonus = isBonus;
    }

    public Boolean getIsDepositForm() {
        return isDepositForm;
    }

    public void setIsDepositForm(Boolean isDepositForm) {
        this.isDepositForm = isDepositForm;
    }

    public String getReceiptUrl() {
        return receiptUrl;
    }

    public void setReceiptUrl(String receiptUrl) {
        this.receiptUrl = receiptUrl;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getDataHash() {
        return dataHash;
    }

    public void setDataHash(String dataHash) {
        this.dataHash = dataHash;
    }
public Integer getReceiveType() {
        return receiveType;
    }

    public void setReceiveType(Integer receiveType) {
        this.receiveType = receiveType;
    }
}
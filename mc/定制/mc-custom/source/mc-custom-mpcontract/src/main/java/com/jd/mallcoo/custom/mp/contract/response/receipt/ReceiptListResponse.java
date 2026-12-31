package com.jd.mallcoo.custom.mp.contract.response.receipt;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 消费小票列表响应
 */
@ApiModel(value = "消费小票列表响应")
public class ReceiptListResponse {

    @ApiModelProperty(value = "ID")
    private Long id;

    @ApiModelProperty(value = "录入ID")
    private String enterId;

    @ApiModelProperty(value = "会员卡号")
    private String cardNo;

    @ApiModelProperty(value = "手机号")
    private String mobile;

    @ApiModelProperty(value = "小票活动ID")
    private String receiptActivityId;

    @ApiModelProperty(value = "小票活动名称")
    private String receiptActivityName;

    @ApiModelProperty(value = "消费时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime consumptionTime;

    @ApiModelProperty(value = "消费金额")
    private BigDecimal consumptionAmount;

    @ApiModelProperty(value = "消费店铺Id")
    private Long consumptionStoreId;

    @ApiModelProperty(value = "消费店铺")
    private String consumptionStoreName;

    @ApiModelProperty(value = "交易流水号")
    private String transactionSerialNumber;

    @ApiModelProperty(value = "POS机号")
    private String pos;

    @ApiModelProperty(value = "是否积分")
    private Boolean isBonus;

    @ApiModelProperty(value = "是否定金单")
    private Boolean isDepositForm;

    @ApiModelProperty(value = "自领/代领类型，1: 自领, 2: 代领")
    private Integer receiveType;
    @ApiModelProperty(value = "小票图片URL")
    private String receiptUrl;

    @ApiModelProperty(value = "状态")
    private Integer status;

    @ApiModelProperty(value = "创建时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTime;

    @ApiModelProperty(value = "创建人")
    private String creator;

    @ApiModelProperty(value = "备注")
    private String desc;

    @ApiModelProperty(value = "用户ID")
    private Long userId;

    @ApiModelProperty(value = "计划id")
    private Long planId;

    @ApiModelProperty(value = "项目id")
    private Long projectID;

    @ApiModelProperty(value = "交易id")
    private String dataHash;

    @ApiModelProperty(value = "是否返回库存")
    private Boolean returnStock;

    //region

    /**
     * 录入NO
     */
    @ApiModelProperty(value = "录入NO")
    private String enterNo;

    /**
     * 消费金额（分）
     */
    @ApiModelProperty(value = "消费金额（分）")
    private Long consumptionAmountLong;
    /**
     * 实际营销金额（分）
     */
    @ApiModelProperty(value = "实际营销金额（分）")
    private Long marketingAmountLong;

    @ApiModelProperty(value = "营销金额")
    private BigDecimal marketingAmount;

    /**
     * 礼宾台ID
     */
    @ApiModelProperty(value = "礼宾台ID")
    private Long conciergeId;

    /**
     * 礼宾台名称
     */
    @ApiModelProperty(value = "礼宾台名称")
    private String conciergeName;

    /**
     * 活动分类ID
     */
    @ApiModelProperty(value = "活动分类ID")
    private Long classifyId;
    /**
     * 活动分类名称
     */
    @ApiModelProperty(value = "活动分类名称")
    private String classifyName;

    //endregion


    public Long getClassifyId() {
        return classifyId;
    }

    public void setClassifyId(Long classifyId) {
        this.classifyId = classifyId;
    }

    public String getClassifyName() {
        return classifyName;
    }

    public void setClassifyName(String classifyName) {
        this.classifyName = classifyName;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getEnterId() {
        return enterId;
    }

    public void setEnterId(String enterId) {
        this.enterId = enterId;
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

    public String getReceiptActivityId() {
        return receiptActivityId;
    }

    public void setReceiptActivityId(String receiptActivityId) {
        this.receiptActivityId = receiptActivityId;
    }

    public String getReceiptActivityName() {
        return receiptActivityName;
    }

    public void setReceiptActivityName(String receiptActivityName) {
        this.receiptActivityName = receiptActivityName;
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

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public Integer getReceiveType() {
        return receiveType;
    }

    public void setReceiveType(Integer receiveType) {
        this.receiveType = receiveType;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getPlanId() {
        return planId;
    }

    public void setPlanId(Long planId) {
        this.planId = planId;
    }

    public Long getProjectID() {
        return projectID;
    }

    public void setProjectID(Long projectID) {
        this.projectID = projectID;
    }

    public String getDataHash() {
        return dataHash;
    }

    public void setDataHash(String dataHash) {
        this.dataHash = dataHash;
    }

    public Boolean getReturnStock() {
        return returnStock;
    }

    public void setReturnStock(Boolean returnStock) {
        this.returnStock = returnStock;
    }

    public Long getMarketingAmountLong() {
        return marketingAmountLong;
    }

    public void setMarketingAmountLong(Long marketingAmountLong) {
        if(marketingAmountLong != null){
            this.marketingAmount = new BigDecimal(marketingAmountLong).divide(new BigDecimal(100), 2, BigDecimal.ROUND_HALF_UP);
        }
        this.marketingAmountLong = marketingAmountLong;
    }

    public Long getConciergeId() {
        return conciergeId;
    }

    public void setConciergeId(Long conciergeId) {
        this.conciergeId = conciergeId;
    }

    public String getConciergeName() {
        return conciergeName;
    }

    public void setConciergeName(String conciergeName) {
        this.conciergeName = conciergeName;
    }

    public Long getConsumptionAmountLong() {
        return consumptionAmountLong;
    }

    public void setConsumptionAmountLong(Long consumptionAmountLong) {
        this.consumptionAmountLong = consumptionAmountLong;
    }

    public String getEnterNo() {
        return enterNo;
    }

    public void setEnterNo(String enterNo) {
        this.enterNo = enterNo;
    }

    public BigDecimal getMarketingAmount() {
        return marketingAmount;
    }

    public void setMarketingAmount(BigDecimal marketingAmount) {
        this.marketingAmount = marketingAmount;
    }
}
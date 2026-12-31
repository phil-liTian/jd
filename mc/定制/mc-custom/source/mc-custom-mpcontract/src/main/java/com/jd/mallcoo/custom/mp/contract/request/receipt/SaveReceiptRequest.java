package com.jd.mallcoo.custom.mp.contract.request.receipt;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.format.annotation.DateTimeFormat;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 录入小票请求
 */
@ApiModel(value = "录入小票请求")
public class SaveReceiptRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "ID")
    @NotNull(message = "ID不能为空")
    private Long id;

    @ApiModelProperty(value = "录入Id", required = true)
    @NotBlank(message = "录入Id不能为空")
    private String enterId;
    @ApiModelProperty(value = "用户ID", required = true)
    @NotNull(message = "用户ID不能为空")
    private Long userId;

    @ApiModelProperty(value = "会员卡号", required = true)
    @NotBlank(message = "会员卡号不能为空")
    private String cardNo;

    @ApiModelProperty(value = "手机号", required = true)
    @NotBlank(message = "手机号不能为空")
    private String mobile;

    @ApiModelProperty(value = "小票活动ID", required = true)
    @NotNull(message = "小票活动Id不能为空")
    private Long receiptActivityId;

    @ApiModelProperty(value = "小票活动名称")
    private String receiptActivityName;

    @ApiModelProperty(value = "消费金额", required = true)
    @NotNull(message = "消费金额不能为空")
    private BigDecimal consumptionAmount;

    @ApiModelProperty(value = "消费店铺Id", required = true)
    @NotNull(message = "消费店铺Id不能为空")
    private Long consumptionStoreId;


    @ApiModelProperty(value = "消费店铺名称", required = true)
    @NotNull(message = "消费店铺名称不能为空")
    private String consumptionStoreName;

    @ApiModelProperty(value = "交易流水号")
    private String transactionSerialNumber;

    @ApiModelProperty(value = "POS机号")
    private String pos;

    @ApiModelProperty(value = "消费时间", required = true)
    @NotNull(message = "消费时间不能为空")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime consumptionTime;

    @ApiModelProperty(value = "是否积分")
    private Boolean isBonus;

    @ApiModelProperty(value = "是否定金单")
    private Boolean isDepositForm;

    @ApiModelProperty(value = "小票URL")
    private String receiptUrl;

    @ApiModelProperty(value = "备注")
    private String desc;

    @ApiModelProperty(value = "自领/代领标识：1-自领，2-代领")
    private Integer receiveType;

    @ApiModelProperty(value = "计划id")
    private Long planId;

    @ApiModelProperty(value = "项目id")
    private Long projectID;

    @ApiModelProperty(value = "礼宾台id", required = true)
    @NotNull(message = "礼宾台Id不能为空")
    private Long conciergeId;

    @ApiModelProperty(value = "活动分类id", required = true)
    @NotNull(message = "活动分类Id不能为空")
    private Long classifyId;

    public Long getClassifyId() {
        return classifyId;
    }

    public void setClassifyId(Long classifyId) {
        this.classifyId = classifyId;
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

    public Long getReceiptActivityId() {
        return receiptActivityId;
    }

    public void setReceiptActivityId(Long receiptActivityId) {
        this.receiptActivityId = receiptActivityId;
    }

    public String getReceiptActivityName() {
        return receiptActivityName;
    }

    public void setReceiptActivityName(String receiptActivityName) {
        this.receiptActivityName = receiptActivityName;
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

    public LocalDateTime getConsumptionTime() {
        return consumptionTime;
    }

    public void setConsumptionTime(LocalDateTime consumptionTime) {
        this.consumptionTime = consumptionTime;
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

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Integer getReceiveType() {
        return receiveType;
    }

    public void setReceiveType(Integer receiveType) {
        this.receiveType = receiveType;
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

    public Long getConciergeId() {
        return conciergeId;
    }

    public void setConciergeId(Long conciergeId) {
        this.conciergeId = conciergeId;
    }
}
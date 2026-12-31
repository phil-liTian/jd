package com.jd.mallcoo.custom.mp.contract.request.receipt;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.format.annotation.DateTimeFormat;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 消费小票分页查询请求
 */
@ApiModel(value = "消费小票分页查询请求")
public class ReceiptListPageRequest extends BasePageRequest {

    @ApiModelProperty(value = "会员卡号")
    private String cardNo;

    @ApiModelProperty(value = "手机号")
    private String mobile;

    @ApiModelProperty(value = "小票活动名称")
    private String receiptActivityName;

    @ApiModelProperty(value = "消费金额最小值")
    private Integer consumptionAmountMin;

    @ApiModelProperty(value = "消费金额最大值")
    private Integer consumptionAmountMax;

    @ApiModelProperty(value = "消费店铺")
    private String consumptionStoreName;

    @ApiModelProperty(value = "消费时间开始")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime consumptionStartTime;

    @ApiModelProperty(value = "消费时间结束")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime consumptionEndTime;

    @ApiModelProperty(value = "创建时间开始")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createStartTime;

    @ApiModelProperty(value = "创建时间结束")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createEndTime;

    @ApiModelProperty(value = "是否积分")
    private Boolean isBonus;

    @ApiModelProperty(value = "是否定金单")
    private Boolean isDepositForm;

    @ApiModelProperty(value = "自领/代领类型，1: 自领, 2: 代领")
    private Integer receiveType;

    @ApiModelProperty(value = "营销状态")
    private Integer status;

    @ApiModelProperty(value = "礼宾台ID")
    private Long conciergeId;

    @ApiModelProperty(value = "分类ID")
    private Long classifyId;

    public Long getClassifyId() {
        return classifyId;
    }

    public void setClassifyId(Long classifyId) {
        this.classifyId = classifyId;
    }

    public Long getConciergeId() {
        return conciergeId;
    }

    public void setConciergeId(Long conciergeId) {
        this.conciergeId = conciergeId;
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

    public String getReceiptActivityName() {
        return receiptActivityName;
    }

    public void setReceiptActivityName(String receiptActivityName) {
        this.receiptActivityName = receiptActivityName;
    }

    public Integer getConsumptionAmountMin() {
        return consumptionAmountMin;
    }

    public void setConsumptionAmountMin(Integer consumptionAmountMin) {
        this.consumptionAmountMin = consumptionAmountMin;
    }

    public Integer getConsumptionAmountMax() {
        return consumptionAmountMax;
    }

    public void setConsumptionAmountMax(Integer consumptionAmountMax) {
        this.consumptionAmountMax = consumptionAmountMax;
    }

    public String getConsumptionStoreName() {
        return consumptionStoreName;
    }

    public void setConsumptionStoreName(String consumptionStoreName) {
        this.consumptionStoreName = consumptionStoreName;
    }

    public LocalDateTime getConsumptionStartTime() {
        return consumptionStartTime;
    }

    public void setConsumptionStartTime(LocalDateTime consumptionStartTime) {
        this.consumptionStartTime = consumptionStartTime;
    }

    public LocalDateTime getConsumptionEndTime() {
        return consumptionEndTime;
    }

    public void setConsumptionEndTime(LocalDateTime consumptionEndTime) {
        this.consumptionEndTime = consumptionEndTime;
    }

    public LocalDateTime getCreateStartTime() {
        return createStartTime;
    }

    public void setCreateStartTime(LocalDateTime createStartTime) {
        this.createStartTime = createStartTime;
    }

    public LocalDateTime getCreateEndTime() {
        return createEndTime;
    }

    public void setCreateEndTime(LocalDateTime createEndTime) {
        this.createEndTime = createEndTime;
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

    public Integer getReceiveType() {
        return receiveType;
    }

    public void setReceiveType(Integer receiveType) {
        this.receiveType = receiveType;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
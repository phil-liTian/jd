package com.jd.mallcoo.custom.mp.contract.dto.receipt;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 消费小票列表导出DTO
 */
public class ReceiptListExportDto {

    /**
     * ID
     */
    @ExcelIgnore
    private Long id;

    /**
     * 录入ID
     */
    @ExcelIgnore
    private String enterId;

    /**
     * 会员卡号
     */
    @ExcelAttribute(order = 0, headerName = "会员卡号")
    @ExcelProperty(value = "会员卡号")
    private String cardNo;

    /**
     * 手机号
     */
    @ExcelAttribute(order = 1, headerName = "手机号")
    @ExcelProperty(value = "手机号")
    private String mobile;

    /**
     * 小票活动ID
     */
    @ExcelIgnore
    private String receiptActivityId;

    /**
     * 小票活动名称
     */
    @ExcelAttribute(order = 2, headerName = "小票活动名称")
    @ExcelProperty(value = "小票活动名称")
    private String receiptActivityName;

    @ExcelProperty(value = "礼宾台名称")
    private String conciergeName;

    @ExcelProperty(value = "小票分类名称")
    private String classifyName;

    /**
     * 消费时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ExcelIgnore
    private LocalDateTime consumptionTime;

    /**
     * 消费时间
     */
    @ExcelAttribute(order = 3, headerName = "消费时间")
    @ExcelProperty(value = "消费时间")
    private String consumptionTimeStr;

    /**
     * 消费金额
     */
    @ExcelAttribute(order = 4, headerName = "消费金额")
    @ExcelProperty(value = "消费金额")
    private BigDecimal consumptionAmount;

    /**
     * 实际营销金额
     */
    @ExcelProperty(value = "营销金额")
    private BigDecimal marketingAmount;


    /**
     * 消费店铺Id
     */
    @ExcelIgnore
    private Long consumptionStoreId;

    /**
     * 消费店铺
     */
    @ExcelAttribute(order = 5, headerName = "消费店铺")
    @ExcelProperty(value = "消费店铺")
    private String consumptionStoreName;

    /**
     * 交易流水号
     */
    @ExcelAttribute(order = 6, headerName = "交易流水号")
    @ExcelProperty(value = "交易流水号")
    private String transactionSerialNumber;

    /**
     * POS机号
     */
    @ExcelAttribute(order = 7, headerName = "POS机号")
    @ExcelProperty(value = "POS机号")
    private String pos;

    /**
     * 是否积分
     */
    @ExcelIgnore
    private Boolean isBonus;

    /**
     * 是否积分
     */
    @ExcelAttribute(order = 8, headerName = "是否积分")
    @ExcelProperty(value = "是否积分")
    private String isBonusStr;

    /**
     * 是否定金单
     */
    @ExcelIgnore
    private Boolean isDepositForm;

    /**
     * 是否定金单
     */
    @ExcelAttribute(order = 9, headerName = "是否定金单")
    @ExcelProperty(value = "是否定金单")
    private String isDepositFormStr;

    /**
     * 小票图片URL
     */
    @ExcelAttribute(order = 10, headerName = "小票")
    @ExcelProperty(value = "小票")
    private String receiptUrl;

    /**
     * 自领/代领类型
     * 1：自领
     * 2：代领
     */
    @ExcelIgnore
    private Integer receiveType;

    /**
     * 自领/代领类型
     */
    @ExcelAttribute(order = 11, headerName = "自领/代领")
    @ExcelProperty(value = "自领/代领")
    private String receiveTypeStr;

    @ExcelAttribute(order = 12, headerName = "备注")
    @ExcelProperty(value = "备注")
    private String desc;


    /**
     * 录入NO
     */
    @ExcelProperty(value = "提交批次ID")
    private String enterNo;

    /**
     * 创建时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ExcelIgnore
    private LocalDateTime createTime;

    /**
     * 创建时间
     */
    @ExcelAttribute(order = 13, headerName = "录入时间")
    @ExcelProperty(value = "录入时间")
    private String createTimeStr;

    /**
     * 创建人
     */
    @ExcelAttribute(order = 14, headerName = "录入人")
    @ExcelProperty(value = "录入人")
    private String creator;

    /**
     * 状态
     * 1：营销成功
     * 2：营销失败
     * 3：累计中
     * 4：未返回
     * 0：保存失败
     */
    @ExcelIgnore
    private Integer status;

    /**
     * 状态
     */
    @ExcelAttribute(order = 15, headerName = "状态")
    @ExcelProperty(value = "状态")
    private String statusStr;

    /**
     * 用户ID
     */
    @ExcelIgnore
    private Long userId;

    /**
     * 计划id
     */
    @ExcelIgnore
    private Long planId;

    /**
     * 项目id
     */
    @ExcelIgnore
    private Long projectID;

    /**
     * 交易id
     */
    @ExcelIgnore
    private String dataHash;

    /**
     * 是否返回库存
     */
    @ExcelIgnore
    private Boolean returnStock;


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
        try {
            this.consumptionTimeStr = DateTimeUtil.getLocalDateTimeToStr(consumptionTime, "yyyy-MM-dd HH:mm:ss");
        } catch (Exception ex) {
            this.consumptionTimeStr = "--";
        }
    }

    public String getConsumptionTimeStr() {
        return consumptionTimeStr;
    }

    public BigDecimal getConsumptionAmount() {
        return consumptionAmount;
    }

    public void setConsumptionAmount(BigDecimal consumptionAmount) {
        this.consumptionAmount = consumptionAmount;
    }

    public String getConsumptionStoreName() {
        return consumptionStoreName;
    }

    public Long getConsumptionStoreId() {
        return consumptionStoreId;
    }

    public void setConsumptionStoreId(Long consumptionStoreId) {
        this.consumptionStoreId = consumptionStoreId;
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
        if (isBonus != null) {
            this.isBonusStr = isBonus ? "是" : "否";
        } else {
            this.isBonusStr = "--";
        }
    }

    public String getIsBonusStr() {
        return isBonusStr;
    }

    public Boolean getIsDepositForm() {
        return isDepositForm;
    }

    public void setIsDepositForm(Boolean isDepositForm) {
        this.isDepositForm = isDepositForm;
        if (isDepositForm != null) {
            this.isDepositFormStr = isDepositForm ? "是" : "否";
        } else {
            this.isDepositFormStr = "--";
        }
    }

    public String getIsDepositFormStr() {
        return isDepositFormStr;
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
        if (status == null) {
            this.statusStr = "--";
            return;
        }
        switch (status) {
            case 1:
                this.statusStr = "营销成功";
                break;
            case 2:
                this.statusStr = "营销失败";
                break;
            case 3:
                this.statusStr = "累计中";
                break;
            case 4:
                this.statusStr = "未返回";
                break;
            case 0:
                this.statusStr = "保存失败";
                break;
            default:
                this.statusStr = "--";
                break;
        }
    }

    public String getStatusStr() {
        return statusStr;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
        try {
            this.createTimeStr = DateTimeUtil.getLocalDateTimeToStr(createTime, "yyyy-MM-dd HH:mm:ss");
        } catch (Exception ex) {
            this.createTimeStr = "--";
        }
    }

    public String getCreateTimeStr() {
        return createTimeStr;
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
        switch (receiveType) {
            case 2:
                this.receiveTypeStr = "代领";
                break;
            case 1:
                this.receiveTypeStr = "自领";
                break;
            default:
                this.receiveTypeStr = "--";
                break;
        }
    }

    public String getReceiveTypeStr() {
        return receiveTypeStr;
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

    public String getConciergeName() {
        return conciergeName;
    }

    public void setConciergeName(String conciergeName) {
        this.conciergeName = conciergeName;
    }

    public BigDecimal getMarketingAmount() {
        return marketingAmount;
    }

    public void setMarketingAmount(BigDecimal marketingAmount) {
        this.marketingAmount = marketingAmount;
    }

    public String getEnterNo() {
        return enterNo;
    }

    public void setEnterNo(String enterNo) {
        this.enterNo = enterNo;
    }
}
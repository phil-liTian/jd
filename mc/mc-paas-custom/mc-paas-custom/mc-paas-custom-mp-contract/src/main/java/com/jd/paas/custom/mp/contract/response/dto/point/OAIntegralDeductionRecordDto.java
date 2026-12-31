package com.jd.paas.custom.mp.contract.response.dto.point;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.paas.custom.common.utils.DateTimeUtil;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.util.List;
public class OAIntegralDeductionRecordDto {

    @ApiModelProperty(value = "商场ID")
    @ExcelIgnore
    private Long mallid;

    public Long getMallid() {
        return mallid;
    }

    public void setMallid(Long mallid) {
        this.mallid = mallid;
    }

    @ApiModelProperty(value = "需要上传小票")
    private Boolean hasUploadImage;

    public Boolean getHasUploadImage() {
        return hasUploadImage;
    }

    public void setHasUploadImage(Boolean hasUploadImage) {
        this.hasUploadImage = hasUploadImage;
    }

    @ApiModelProperty(value = "抵扣编号")
    @ExcelProperty("抵扣编号")
    private String orderNo;

    @ApiModelProperty(value = "抵扣规则名称")
    @ExcelProperty("抵扣规则名称")
    private String ruleName;

    @ApiModelProperty(value = "抵扣规则ID")
    @ExcelProperty("抵扣规则ID")
    private long ruleID;

    @ApiModelProperty(value = "会员卡名称")
    @ExcelProperty("会员卡名称")
    private String mallCardTitle;

    @ApiModelProperty(value = "用户昵称")
    @ExcelProperty("用户昵称")
    private String nickName;

    @ApiModelProperty(value = "手机号")
    @ExcelProperty("手机号")
    private String mobile;

    @ApiModelProperty(value = "店铺名称")
    @ExcelProperty("店铺名称")
    private String shopName;

    @ApiModelProperty(value = "消费金额")
    @ExcelProperty("消费金额")
    private double amount;

    @ApiModelProperty(value = "抵扣金额")
    @ExcelProperty("抵扣金额")
    private double deductionAmount;

    @ApiModelProperty(value = "消耗积分")
    @ExcelProperty("消耗积分")
    private double useBonus;

    @ExcelProperty("抵扣状态")
    private String statusStr;

    @ExcelProperty("抵扣时间")
    private String createTimeStr;

    @ExcelProperty("消费小票")
    private List<String> imageListStr;

    /**
     * 创建时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "创建时间")
    @ExcelIgnore
    private LocalDateTime createTime;

    @ApiModelProperty(value = "消费小票")
    @ExcelIgnore
    private List<String> imageList;

    @ApiModelProperty(value = "店铺ID")
    @ExcelIgnore
    private long shopID;

    @ApiModelProperty(value = "用户ID")
    @ExcelIgnore
    private long userID;

    @ApiModelProperty(value = "会员卡号")
    @ExcelIgnore
    private String cardNo;

    @ApiModelProperty(value = "会员卡等级ID")
    @ExcelIgnore
    private long mallCardTypeID;

    @ApiModelProperty(value = "交易流水号")
    @ExcelIgnore
    private String tradeSerialNo;

    @ApiModelProperty(value = "抵现比例")
    @ExcelIgnore
    private double cashInRatio;

    @ApiModelProperty(value = "撤销类型-2: 整单撤销-3: 部分撤销")
    @ExcelIgnore
    private int refundType;

    @ApiModelProperty(value = "是否已退单")
    @ExcelIgnore
    private boolean hasReturn;

    @ApiModelProperty(value = "积分调整单号 -关联唯一单号 RefID")
    @ExcelIgnore
    private String modifyBonusRefID;

    /**
     * 记录状态
     * 0: 抵扣失败
     * 1: 抵扣成功
     * 2: 已撤销
     * 3: 部分撤销
     */
    @ApiModelProperty(value = "记录状态-0: 抵扣失败-1: 抵扣成功-2: 已撤销-3: 部分撤销")
    @ExcelIgnore
    private int status;

    @ApiModelProperty(value = "活动开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ExcelIgnore
    private LocalDateTime activityBegin;

    @ApiModelProperty(value = "活动结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ExcelIgnore
    private LocalDateTime activityEnd;

    public double getCashInRatio() {
        return cashInRatio;
    }

    public void setCashInRatio(double cashInRatio) {
        this.cashInRatio = cashInRatio;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public long getShopID() {
        return shopID;
    }

    public void setShopID(long shopID) {
        this.shopID = shopID;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public long getMallCardTypeID() {
        return mallCardTypeID;
    }

    public void setMallCardTypeID(long mallCardTypeID) {
        this.mallCardTypeID = mallCardTypeID;
    }

    public String getMallCardTitle() {
        return mallCardTitle;
    }

    public void setMallCardTitle(String mallCardTitle) {
        this.mallCardTitle = mallCardTitle;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public long getRuleID() {
        return ruleID;
    }

    public void setRuleID(long ruleID) {
        this.ruleID = ruleID;
    }

    public double getAmount() {
        return amount;
    }

    public void setAmount(double amount) {
        this.amount = amount;
    }

    public double getUseBonus() {
        return useBonus;
    }

    public void setUseBonus(double useBonus) {
        this.useBonus = useBonus;
    }

    public double getDeductionAmount() {
        return deductionAmount;
    }

    public void setDeductionAmount(double deductionAmount) {
        this.deductionAmount = deductionAmount;
    }

    public int getRefundType() {
        return refundType;
    }

    public void setRefundType(int refundType) {
        this.refundType = refundType;
    }

    public boolean isHasReturn() {
        return hasReturn;
    }

    public void setHasReturn(boolean hasReturn) {
        this.hasReturn = hasReturn;
    }

    public String getModifyBonusRefID() {
        return modifyBonusRefID;
    }

    public void setModifyBonusRefID(String modifyBonusRefID) {
        this.modifyBonusRefID = modifyBonusRefID;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        String statusStr = "";
        switch (status)
        {
            case 0:
                statusStr = "抵扣失败";
                break;
            case 1:
                statusStr ="抵扣成功";
                break;
            case 2:
                statusStr ="已撤销";
                break;
            case 3:
                statusStr ="部分撤销";
                break;
            default:
                statusStr ="--";
                break;
        }
        this.statusStr = statusStr;
        this.status = status;
    }

    public String getRuleName() {
        return ruleName;
    }

    public void setRuleName(String ruleName) {
        this.ruleName = ruleName;
    }

    public String getStatusStr() {
        return statusStr;
    }

    public void setStatusStr(String statusStr) {
        this.statusStr = statusStr;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        if(createTime != null){
            this.createTimeStr = DateTimeUtil.getLocalDateTimeToStr(createTime,"");
        }
        this.createTime = createTime;
    }

    public String getCreateTimeStr() {
        return createTimeStr;
    }

    public void setCreateTimeStr(String createTimeStr) {
        this.createTimeStr = createTimeStr;
    }

    public List<String> getImageList() {
        return imageList;
    }

    public void setImageList(List<String> imageList) {
        this.imageList = imageList;
    }

    public List<String> getImageListStr() {
        return imageListStr;
    }

    public void setImageListStr(List<String> imageListStr) {
        this.imageListStr = imageListStr;
    }

    public LocalDateTime getActivityBegin() {
        return activityBegin;
    }

    public void setActivityBegin(LocalDateTime activityBegin) {
        this.activityBegin = activityBegin;
    }

    public LocalDateTime getActivityEnd() {
        return activityEnd;
    }

    public void setActivityEnd(LocalDateTime activityEnd) {
        this.activityEnd = activityEnd;
    }


}

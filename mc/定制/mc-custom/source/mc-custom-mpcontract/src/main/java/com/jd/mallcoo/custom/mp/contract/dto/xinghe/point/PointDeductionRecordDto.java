package com.jd.mallcoo.custom.mp.contract.dto.xinghe.point;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

public class PointDeductionRecordDto extends BaseDto {

    @ExcelIgnore
    private Long mallid;

    @ExcelProperty("项目名称")
    private String mallName;

    @ApiModelProperty(value = "抵扣编号")
    @ExcelIgnore
    private String orderNo;

    @ApiModelProperty(value = "店铺ID")
    @ExcelIgnore
    private long shopID;

    @ApiModelProperty(value = "店铺名称")
    @ExcelProperty("商户名称")
    private String shopName;

    @ApiModelProperty(value = "抵扣规则名称")
    @ExcelIgnore
    private String ruleName;

    @ApiModelProperty(value = "抵扣规则ID")
    @ExcelIgnore
    private long ruleID;

    @ApiModelProperty(value = "会员卡号")
    @ExcelProperty("会员卡号")
    private String cardNo;

    @ApiModelProperty(value = "会员卡等级ID")
    @ExcelIgnore
    private long mallCardTypeID;

    @ApiModelProperty(value = "会员卡名称")
    @ExcelProperty("卡级")
    private String mallCardTitle;

    @ApiModelProperty(value = "用户ID")
    @ExcelIgnore
    private long userID;

    @ApiModelProperty(value = "用户昵称")
    @ExcelIgnore
    private String nickName;

    @ApiModelProperty(value = "手机号")
    @ExcelIgnore
    private String mobile;

    @ApiModelProperty(value = "交易流水号")
    @ExcelProperty("订单编号")
    private String tradeSerialNo;


    @ExcelProperty("交易时间")
    private String createTimeStr;


    @ApiModelProperty(value = "消费金额")
    @ExcelProperty("交易金额")
    private double amount;


    @ApiModelProperty(value = "支付方式")
    @ExcelProperty("支付方式")
    private String payTypeStr;

    @ApiModelProperty(value = "支付金额")
    @ExcelProperty("支付金额")
    private double payAmount;


    @ApiModelProperty(value = "消耗积分")
    @ExcelProperty("积分抵扣值")
    private double useBonus;

    @ApiModelProperty(value = "抵扣金额")
    @ExcelProperty("积分抵扣金额")
    private double deductionAmount;

    @ApiModelProperty(value = "抵现比例")
    @ExcelProperty("积分抵现比例")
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

    @ExcelProperty("抵扣状态")
    private String statusStr;

    @ApiModelProperty(value = "消费小票")
    @ExcelIgnore
    private List<String> imageList;
    @ExcelIgnore
    private List<String> imageListStr;

    @ApiModelProperty(value = "活动开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ExcelIgnore
    private LocalDateTime activityBegin;

    @ApiModelProperty(value = "活动结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ExcelIgnore
    private LocalDateTime activityEnd;

    public String getPayTypeStr() {
        return payTypeStr;
    }

    public void setPayTypeStr(String payTypeStr) {
        this.payTypeStr = payTypeStr;
    }

    public Long getMallid() {
        return mallid;
    }

    public void setMallid(Long mallid) {
        this.mallid = mallid;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public double getPayAmount() {
        return payAmount;
    }

    public void setPayAmount(double payAmount) {
        this.payAmount = payAmount;
    }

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

    @Override
    public void setCreateTime(LocalDateTime createTime){
        this.createTimeStr = DateTimeUtil.getLocalDateTimeToStr(createTime,"");
        super.setCreateTime(createTime);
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

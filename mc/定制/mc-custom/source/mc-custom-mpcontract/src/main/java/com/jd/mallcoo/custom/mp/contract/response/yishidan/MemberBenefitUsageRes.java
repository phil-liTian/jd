package com.jd.mallcoo.custom.mp.contract.response.yishidan;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDate;
import java.time.LocalDateTime;

/**
 * 天津伊势丹会员停车权益使用记录响应类
 */
public class MemberBenefitUsageRes extends BaseDto {

    /**
     * 用户ID
     */
    @ApiModelProperty(value = "用户ID")
    @ExcelProperty(value = "用户ID")
    private String userId;
    @ApiModelProperty(value = "用户名")
    @ExcelProperty(value = "用户名")
    private String userName;

    @ApiModelProperty(value = "用户昵称")
    @ExcelProperty(value = "用户昵称")
    private String nickName;

    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号")
    @ExcelProperty(value = "手机号")
    private String mobile;

    /**
     * 会员卡号
     */
    @ApiModelProperty(value = "会员卡号")
    @ExcelProperty(value = "会员卡号")
    private String cardNo;

    /**
     * 卡类型ID
     */
    @ApiModelProperty(value = "卡类型ID")
    @ExcelIgnore
    private Integer cardTypeID;

    /**
     * 卡级标题
     */
    @ApiModelProperty(value = "卡级标题")
    @ExcelProperty(value = "卡级标题")
    private String cardTitle;

    /**
     * 卡等级
     */
    @ApiModelProperty(value = "卡等级")
    @ExcelIgnore
    private Integer cardLevel;

    /**
     * 权益配置ID
     */
    @ApiModelProperty(value = "权益配置ID")
    @ExcelIgnore
    private String benefitConfigId;

    /**
     * 优惠金额
     */
    @ApiModelProperty(value = "优惠金额")
    @ExcelProperty(value = "优惠金额")
    private BigDecimal discountAmount;

    /**
     * 可用日期
     */
    @ApiModelProperty(value = "可用日期")
    @JsonFormat(pattern = "yyyy-MM-dd", timezone = "GMT+8")
    @ExcelIgnore
    private LocalDate usageDate;

    @ExcelProperty(value = "可用日期")
    private String usageDateStr;

    /**
     * 权益核销唯一码
     */
    @ApiModelProperty(value = "权益核销唯一码")
    @ExcelProperty(value = "权益核销唯一码")
    private String vCode;

    /**
     * 权益使用时间
     */
    @ApiModelProperty(value = "权益使用时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @ExcelIgnore
    private LocalDateTime usageTime;

    @ExcelProperty(value = "权益使用时间")
    private String usageTimeStr;

    /**
     * 记录状态: -2:回退失败 -1:使用失败 0:待使用 1:已使用 2:回退成功
     */
    @ApiModelProperty(value = "记录状态: -2:回退失败 -1:使用失败 0:待使用 1:已使用 2:回退成功")
    @ExcelIgnore
    private Integer status;

    @ExcelProperty(value = "记录状态")
    private String statusStr;

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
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

    public Integer getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Integer cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public String getBenefitConfigId() {
        return benefitConfigId;
    }

    public void setBenefitConfigId(String benefitConfigId) {
        this.benefitConfigId = benefitConfigId;
    }

    public BigDecimal getDiscountAmount() {
        return discountAmount;
    }

    public void setDiscountAmount(BigDecimal discountAmount) {
        this.discountAmount = discountAmount;
    }

    public LocalDate getUsageDate() {
        return usageDate;
    }

    public void setUsageDate(LocalDate usageDate) {
        if (usageDate != null) {
            this.usageDateStr = usageDate.toString();
        }
        this.usageDate = usageDate;
    }

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

    public LocalDateTime getUsageTime() {
        return usageTime;
    }

    public void setUsageTime(LocalDateTime usageTime) {
        if (usageTime != null) {
            this.usageTimeStr = DateTimeUtil.getLocalDateTimeToStr(usageTime, "");
        }
        this.usageTime = usageTime;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        if (status != null) {
            String statusStr = "";
            switch (status) {
                case -2:
                    statusStr = "回退失败";
                    break;
                case -1:
                    statusStr = "使用失败";
                    break;
                case 0:
                    statusStr = "待使用";
                    break;
                case 1:
                    statusStr = "已使用";
                    break;
                case 2:
                    statusStr = "回退成功";
                    break;
                default:
                    break;
            }
            this.statusStr = statusStr;
        }
        this.status = status;
    }

    public String getUsageDateStr() {
        return usageDateStr;
    }

    public void setUsageDateStr(String usageDateStr) {
        this.usageDateStr = usageDateStr;
    }

    public String getUsageTimeStr() {
        return usageTimeStr;
    }

    public void setUsageTimeStr(String usageTimeStr) {
        this.usageTimeStr = usageTimeStr;
    }

    public String getStatusStr() {
        return statusStr;
    }

    public void setStatusStr(String statusStr) {
        this.statusStr = statusStr;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }
}
package com.jd.mallcoo.custom.mp.contract.response.yidigang;

import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;
import org.springframework.format.annotation.DateTimeFormat;

import java.math.BigDecimal;
import java.time.LocalDateTime;


public class QryPayOrderInfoPageRes extends BaseDto {

    @ApiModelProperty(value = "订单编号")
    @ExcelAttribute(order = 1, headerName = "订单编号")
    private String orderNum;

    private long userId;

    @ApiModelProperty(value = "会员卡号")
    @ExcelAttribute(order = 2, headerName = "会员卡号")
    private String memberCard;

    @ApiModelProperty(value = "会员手机号")
    @ExcelAttribute(order = 3, headerName = "会员手机号")
    private String phone;

    @ApiModelProperty(value = "车牌号1")
    @ExcelAttribute(order = 4, headerName = "车牌号1")
    private String carNumOne;

    @ApiModelProperty(value = "车牌号2")
    @ExcelAttribute(order = 5, headerName = "车牌号2")
    private String carNumTwo;

    @ApiModelProperty(value = "价格类型")
    private Integer priceType;

    @ApiModelProperty(value = "价格类型字符串")
    @ExcelAttribute(order = 6, headerName = "价格类型")
    private String priceTypeStr;

    @ApiModelProperty(value = "时长")
    private Long duration;

    @ApiModelProperty(value = "时长字符串")
    @ExcelAttribute(order = 7, headerName = "时长")
    private String durationStr;

    @ApiModelProperty(value = "订单总金额")
    private BigDecimal totalAmount;

    @ApiModelProperty(value = "订单总金额字符串")
    @ExcelAttribute(order = 8, headerName = "订单总金额")
    private String totalAmountStr;

    @ApiModelProperty(value = "生效时间")
    private LocalDateTime effectTime;

    @ApiModelProperty(value = "生效时间字符串")
    @ExcelAttribute(order = 9, headerName = "生效时间")
    private String effectTimeStr;

    @ApiModelProperty(value = "失效时间")
    private LocalDateTime invalidTime;

    @ApiModelProperty(value = "失效时间字符串")
    @ExcelAttribute(order = 10, headerName = "失效时间")
    private String invalidTimeStr;

    @ApiModelProperty(value = "支付方式")
    private Integer payType;

    @ApiModelProperty(value = "支付方式字符串")
    @ExcelAttribute(order = 11, headerName = "支付方式")
    private String payTypeStr;

    @ApiModelProperty(value = "支付时间")
    private LocalDateTime payTime;

    @ApiModelProperty(value = "支付时间字符串")
    @ExcelAttribute(order = 12, headerName = "支付时间")
    private String payTimeStr;

    @ApiModelProperty(value = "支付状态")
    private Integer payStatus;

    @ApiModelProperty(value = "支付状态字符串")
    @ExcelAttribute(order = 13, headerName = "支付状态")
    private String payStatusStr;

    @ApiModelProperty(value = "车牌更新时间")
    private LocalDateTime carNumChangeTime;

    @ApiModelProperty(value = "车牌更新时间")
    @ExcelAttribute(order = 14, headerName = "车牌更新时间")
    private String carNumChangeTimeStr;

    @ApiModelProperty(value = "订单状态")
    @ExcelAttribute(order = 15, headerName = "订单状态")
    private String payOrderStatus;

    @ExcelAttribute(order = 16, headerName = "长租卡ID")
    private String tJD_cardId;
    private Integer unit;

    @ExcelAttribute(order = 17, headerName = "楼栋")
    private String buildName;

    /**
     * 公司
     */
    @ExcelAttribute(order = 18, headerName = "公司")
    private String company;

    private Integer buildId;

    public String getCompany() {
        return company;
    }

    public void setCompany(String company) {
        this.company = company;
    }

    public String getBuildName() {
        return buildName;
    }

    public void setBuildName(String buildName) {
        this.buildName = buildName;
    }

    public Integer getBuildId() {
        return buildId;
    }

    public void setBuildId(Integer buildId) {
        this.buildId = buildId;
    }

    public Integer getUnit() {
        return unit;
    }

    public void setUnit(Integer unit) {
        this.unit = unit;
    }

    public String gettJD_cardId() {
        return tJD_cardId;
    }

    public void settJD_cardId(String tJD_cardId) {
        this.tJD_cardId = tJD_cardId;
    }

    public String getDurationStr() {
        return durationStr;
    }

    public void setDurationStr(String durationStr) {
        this.durationStr = durationStr;
    }

    public String getTotalAmountStr() {
        return totalAmountStr;
    }

    public void setTotalAmountStr(String totalAmountStr) {
        this.totalAmountStr = totalAmountStr;
    }

    public String getEffectTimeStr() {
        return effectTimeStr;
    }

    public void setEffectTimeStr(String effectTimeStr) {
        this.effectTimeStr = effectTimeStr;
    }

    public String getInvalidTimeStr() {
        return invalidTimeStr;
    }

    public void setInvalidTimeStr(String invalidTimeStr) {
        this.invalidTimeStr = invalidTimeStr;
    }

    public String getPayTimeStr() {
        return payTimeStr;
    }

    public void setPayTimeStr(String payTimeStr) {
        this.payTimeStr = payTimeStr;
    }

    public String getPayStatusStr() {
        return payStatusStr;
    }

    public String getCarNumChangeTimeStr() {
        return carNumChangeTimeStr;
    }

    public void setCarNumChangeTimeStr(String carNumChangeTimeStr) {
        this.carNumChangeTimeStr = carNumChangeTimeStr;
    }

    public String getPayTypeStr() {
        return payTypeStr;
    }

    public String getPriceTypeStr() {
        return priceTypeStr;
    }

    public void setPriceTypeStr(String priceTypeStr) {
        this.priceTypeStr = priceTypeStr;
    }

    public void setPayTypeStr(String payTypeStr) {
        this.payTypeStr = payTypeStr;
    }

    public void setPayStatusStr(String payStatusStr) {
        this.payStatusStr = payStatusStr;
    }

    public String getOrderNum() {
        return orderNum;
    }

    public void setOrderNum(String orderNum) {
        this.orderNum = orderNum;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getMemberCard() {
        return memberCard;
    }

    public void setMemberCard(String memberCard) {
        this.memberCard = memberCard;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public String getCarNumOne() {
        return carNumOne;
    }

    public void setCarNumOne(String carNumOne) {
        this.carNumOne = carNumOne;
    }

    public String getCarNumTwo() {
        return carNumTwo;
    }

    public void setCarNumTwo(String carNumTwo) {
        this.carNumTwo = carNumTwo;
    }

    public Integer getPriceType() {
        return priceType;
    }

    public void setPriceType(Integer priceType) {
        this.priceType = priceType;
    }

    public Long getDuration() {
        return duration;
    }

    public void setDuration(Long duration) {
        this.duration = duration;
    }

    public BigDecimal getTotalAmount() {
        return totalAmount;
    }

    public void setTotalAmount(BigDecimal totalAmount) {
        this.totalAmount = totalAmount;
    }

    public LocalDateTime getEffectTime() {
        return effectTime;
    }

    public void setEffectTime(LocalDateTime effectTime) {
        this.effectTime = effectTime;
    }

    public LocalDateTime getInvalidTime() {
        return invalidTime;
    }

    public void setInvalidTime(LocalDateTime invalidTime) {
        this.invalidTime = invalidTime;
    }

    public Integer getPayType() {
        return payType;
    }

    public void setPayType(Integer payType) {
        this.payType = payType;
    }

    public LocalDateTime getPayTime() {
        return payTime;
    }

    public void setPayTime(LocalDateTime payTime) {
        this.payTime = payTime;
    }

    public Integer getPayStatus() {
        return payStatus;
    }

    public void setPayStatus(Integer payStatus) {
        this.payStatus = payStatus;
    }

    public LocalDateTime getCarNumChangeTime() {
        return carNumChangeTime;
    }

    public void setCarNumChangeTime(LocalDateTime carNumChangeTime) {
        this.carNumChangeTime = carNumChangeTime;
    }

    public String getPayOrderStatus() {
        return payOrderStatus;
    }

    public void setPayOrderStatus(String payOrderStatus) {
        this.payOrderStatus = payOrderStatus;
    }

    
}

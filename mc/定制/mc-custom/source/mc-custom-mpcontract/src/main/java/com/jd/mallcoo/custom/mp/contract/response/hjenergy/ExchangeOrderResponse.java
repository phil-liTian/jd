package com.jd.mallcoo.custom.mp.contract.response.hjenergy;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.custom.common.enums.hj.ExchangeTypeEnum;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class ExchangeOrderResponse extends BaseDto {

    @ExcelProperty("订单编号")
    @ApiModelProperty(value = "订单编号，兑换编号")
    private String exchangeNo;

    @ApiModelProperty(value = "用户ID")
    @ExcelProperty("用户ID")
    private Long userId;

    @ApiModelProperty(value = "手机号")
    @ExcelProperty("手机号")
    private String mobile;

    @ApiModelProperty(value = "兑换类型")
    @ExcelIgnore
    private Integer exchangeType;

    @ApiModelProperty(value = "兑换类型描述")
    @ExcelProperty("兑换类型描述")
    private String exchangeTypeDes;

    @ApiModelProperty(value = "兑换内容")
    @ExcelProperty("兑换内容")
    private String exchangeContent;

    @ApiModelProperty(value = "能量值")
    @ExcelProperty("能量值")
    private Integer energyValue;

    @ApiModelProperty(value = "兑换值")
    @ExcelProperty("兑换值")
    private Double exchangeValue;

    @ApiModelProperty(value = "兑换时间")
    @ExcelIgnore
    private LocalDateTime exchangeTime;

    @ExcelProperty("兑换时间")
    private String exchangeTimeStr;

    public String getExchangeNo() {
        return exchangeNo;
    }

    public void setExchangeNo(String exchangeNo) {
        this.exchangeNo = exchangeNo;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getExchangeType() {
        return exchangeType;
    }

    public void setExchangeType(Integer exchangeType) {
        this.exchangeType = exchangeType;
        if(exchangeType != null){
            this.exchangeTypeDes = ExchangeTypeEnum.getDesc(exchangeType);
        }
    }

    public String getExchangeContent() {
        return exchangeContent;
    }

    public void setExchangeContent(String exchangeContent) {
        this.exchangeContent = exchangeContent;
    }

    public Integer getEnergyValue() {
        return energyValue;
    }

    public void setEnergyValue(Integer energyValue) {
        this.energyValue = energyValue;
    }

    public Double getExchangeValue() {
        return exchangeValue;
    }

    public void setExchangeValue(Double exchangeValue) {
        this.exchangeValue = exchangeValue;
    }

    public LocalDateTime getExchangeTime() {
        return exchangeTime;
    }

    public void setExchangeTime(LocalDateTime exchangeTime) {
        this.exchangeTime = exchangeTime;
        if(exchangeTime!=null){
            this.exchangeTimeStr = DateTimeUtil.getLocalDateTimeToStr(exchangeTime,null);
        }
    }

    public String getExchangeTypeDes() {
        return exchangeTypeDes;
    }

    public void setExchangeTypeDes(String exchangeTypeDes) {
        this.exchangeTypeDes = exchangeTypeDes;
    }

    public String getExchangeTimeStr() {
        return exchangeTimeStr;
    }

    public void setExchangeTimeStr(String exchangeTimeStr) {
        this.exchangeTimeStr = exchangeTimeStr;
    }
}

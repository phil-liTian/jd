package com.jd.mallcoo.custom.contract.dto.yidigang;

import java.time.LocalDateTime;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.contract.base.BaseDto;

import io.swagger.annotations.ApiModelProperty;

public class MonthCardOrder extends BaseDto implements Comparable<MonthCardOrder> {
    /**
     * 生效时间
     */
    @ApiModelProperty(value = "生效时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime effectTime;

    /**
     * 失效时间
     */
    @ApiModelProperty(value = "失效时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime invalidTime;

    /**
     * 车牌号1
     */
    @ApiModelProperty(value = "车牌号1")
    private String carNumOne;

    /**
     * 车牌号2
     */
    @ApiModelProperty(value = "车牌号2")
    private String carNumTwo;

    private Long priceType;
    private String userTypeName;

    private String usergroupId;
    private Integer payStatus;

    public Integer getPayStatus() {
        return payStatus;
    }

    public void setPayStatus(Integer payStatus) {
        this.payStatus = payStatus;
    }

    public String getUserTypeName() {
        return userTypeName;
    }

    public void setUserTypeName(String userTypeName) {
        this.userTypeName = userTypeName;
    }

    public String getUsergroupId() {
        return usergroupId;
    }

    public void setUsergroupId(String usergroupId) {
        this.usergroupId = usergroupId;
    }

    public Long getPriceType() {
        return priceType;
    }

    public void setPriceType(Long priceType) {
        this.priceType = priceType;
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

    @ApiModelProperty(value = "订单状态：0生效中，1未生效，2失效,-1待支付")
    public Integer getOrderStatus() {
        if (payStatus == 0) {
            return -1;
        }
        var now = LocalDateTime.now();
        if (now.isBefore(effectTime)) {
            return 1;// 未生效
        }
        if (now.isAfter(effectTime) && now.isBefore(invalidTime)) {
            return 0;// 生效中
        }
        if (now.isAfter(invalidTime)) {
            return 2;// 失效
        }
        return 2;
    }

    @Override
    public int compareTo(MonthCardOrder o) {
        return this.getOrderStatus().compareTo(o.getOrderStatus());
    }
}

package com.jd.mallcoo.custom.contract.dto.yidigang;

import java.math.BigDecimal;
import java.time.LocalDateTime;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class CreateOrderRequest extends BaseUserIdRequest {
    @ApiModelProperty(value = "当前页面地址")
    private String callbackUrl;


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
    /**
     * 时长
     */
    @ApiModelProperty(value = "时长")
    private Long duration;
    /**
     * 订单总金额
     */
    @ApiModelProperty(value = "订单总金额")
    private BigDecimal totalAmount;

    /**
     * 生效时间
     */
    @ApiModelProperty(value = "生效时间")
    private LocalDateTime effectTime;

    /**
     * 失效时间
     */
    @ApiModelProperty(value = "失效时间")
    private LocalDateTime invalidTime_self;

    public String getCallbackUrl() {
        return callbackUrl;
    }

    public void setCallbackUrl(String callbackUrl) {
        this.callbackUrl = callbackUrl;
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

    @JsonFormat(pattern = "yyyy.MM.dd HH:mm:ss",timezone = "GMT+8")
    public void setEffectTime(LocalDateTime effectTime) {
        this.effectTime = effectTime;
    }

    public LocalDateTime getInvalidTime() {
        if(invalidTime_self!=null){
            return invalidTime_self;
        }
        return effectTime.plusDays(getDuration()*30).plusSeconds(-1);
//        return invalidTime;
    }

//    @JsonFormat(pattern = "yyyy.MM.dd HH:mm:ss",timezone = "GMT+8")
//    public void setInvalidTime_self(LocalDateTime invalidTime) {
//        this.invalidTime_self = invalidTime_self;
//    }


    public void setInvalidTime_self(LocalDateTime invalidTime_self) {
        this.invalidTime_self = invalidTime_self;
    }

    @Override
    public String validate() {
        if (getUserId() <= 0) {
            return "用户id错误";
        }
        if (StrUtil.isEmpty(carNumOne) && StrUtil.isEmpty(carNumTwo)) {
            return "至少填写一个车牌信息";
        }
        if(StrUtil.isEmpty(carNumOne)&&!StrUtil.isEmpty(carNumTwo)){
            carNumOne=carNumTwo;
            carNumTwo=null;
        }
        return super.validate();
    }

}

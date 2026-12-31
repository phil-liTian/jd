package com.jd.mallcoo.custom.contract.dto.wuyue;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 月租车订单
 * @author yeshuaihui
 * @date 2022-01-14
 */
public class ParkOrderResponse extends BaseDto {

    /**
     * 申请单id
     */
    @ApiModelProperty(value = "申请单id")
    private Long applyId;
    /**
     * 车牌号
     */
    @ApiModelProperty(value = "车牌号")
    private String carNum;
    /**
     * 申请单编号
     */
    @ApiModelProperty(value = "申请单编号")
    private String formId;
    /**
     * 缴费单号
     */
    @ApiModelProperty(value = "缴费单号")
    private String payOrderNum;
    /**
     * 支付总金额
     */
    @ApiModelProperty(value = "支付总金额")
    private BigDecimal payTotalAmount;
    /**
     * 支付状态
     */
    @ApiModelProperty(value = "支付状态")
    private Integer payStatus;

    /**
     * 支付时间
     */
    @ApiModelProperty(value = "支付时间")
    private LocalDateTime payTime;

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    public LocalDateTime getPayTime() {
        return payTime;
    }

    /**
     * 开票状态
     */
    @ApiModelProperty(value = "开票状态")
    private  Integer invaiceStatus;

    public Integer getInvaiceStatus() {
        return invaiceStatus;
    }

    public void setInvaiceStatus(Integer invaiceStatus) {
        this.invaiceStatus = invaiceStatus;
    }

    public void setPayTime(LocalDateTime payTime) {
        this.payTime = payTime;
    }

    public Long getApplyId() {
        return applyId;
    }

    public void setApplyId(Long applyId) {
        this.applyId = applyId;
    }

    public String getCarNum() {
        return carNum;
    }

    public void setCarNum(String carNum) {
        this.carNum = carNum;
    }

    public String getFormId() {
        return formId;
    }

    public void setFormId(String formId) {
        this.formId = formId;
    }

    public String getPayOrderNum() {
        return payOrderNum;
    }

    public void setPayOrderNum(String payOrderNum) {
        this.payOrderNum = payOrderNum;
    }

    public BigDecimal getPayTotalAmount() {
        return payTotalAmount;
    }

    public void setPayTotalAmount(BigDecimal payTotalAmount) {
        this.payTotalAmount = payTotalAmount;
    }

    public Integer getPayStatus() {
        return payStatus;
    }

    public void setPayStatus(Integer payStatus) {
        this.payStatus = payStatus;
    }
}

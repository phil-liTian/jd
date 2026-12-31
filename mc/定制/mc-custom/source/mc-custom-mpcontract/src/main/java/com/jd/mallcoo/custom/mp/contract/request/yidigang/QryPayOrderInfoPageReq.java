package com.jd.mallcoo.custom.mp.contract.request.yidigang;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;
import org.springframework.format.annotation.DateTimeFormat;

import java.time.LocalDateTime;

public class QryPayOrderInfoPageReq extends BasePageRequest {

    @ApiModelProperty(value = "订单编号")
    private String orderNum;

    @ApiModelProperty(value = "会员卡号")
    private String memberCard;

    @ApiModelProperty(value = "手机号")
    private String phone;

    @ApiModelProperty(value = "车牌号")
    private String carNum;

    @ApiModelProperty(value = "价格类型")
    private Integer priceType;

    @ApiModelProperty(value = "生效时间 开始")
//    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private String effectTimeStart;

    @ApiModelProperty(value = "生效时间 结束")
//    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private String effectTimeEnd;

    @ApiModelProperty(value = "失效时间 开始")
//    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private String invalidTimeStart;

    @ApiModelProperty(value = "失效时间 结束")
//    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private String invalidTimeEnd;

    @ApiModelProperty(value = "支付方式")
    private Integer payType;

    @ApiModelProperty(value = "支付时间 开始")
//    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private String payTimeStart;

    @ApiModelProperty(value = "支付时间 结束")
//    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private String payTimeEnd;

    @ApiModelProperty(value = "支付状态")
    private Integer payStatus;

    @ApiModelProperty(value = "车牌更新时间 开始")
//    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private String carNumChangeTimeStart;

    @ApiModelProperty(value = "车牌更新时间 结束")
//    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private String carNumChangeTimeEnd;
    private Integer buildId;

    public Integer getBuildId() {
        return buildId;
    }

    public void setBuildId(Integer buildId) {
        this.buildId = buildId;
    }

    public String getOrderNum() {
        return orderNum;
    }

    public void setOrderNum(String orderNum) {
        this.orderNum = orderNum;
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

    public String getCarNum() {
        return carNum;
    }

    public void setCarNum(String carNum) {
        this.carNum = carNum;
    }

    public Integer getPriceType() {
        return priceType;
    }

    public void setPriceType(Integer priceType) {
        this.priceType = priceType;
    }

    public String getEffectTimeStart() {
        return effectTimeStart;
    }

    public void setEffectTimeStart(String effectTimeStart) {
        this.effectTimeStart = effectTimeStart;
    }

    public String getEffectTimeEnd() {
        return effectTimeEnd;
    }

    public void setEffectTimeEnd(String effectTimeEnd) {
        this.effectTimeEnd = effectTimeEnd;
    }

    public String getInvalidTimeStart() {
        return invalidTimeStart;
    }

    public void setInvalidTimeStart(String invalidTimeStart) {
        this.invalidTimeStart = invalidTimeStart;
    }

    public String getInvalidTimeEnd() {
        return invalidTimeEnd;
    }

    public void setInvalidTimeEnd(String invalidTimeEnd) {
        this.invalidTimeEnd = invalidTimeEnd;
    }

    public Integer getPayType() {
        return payType;
    }

    public void setPayType(Integer payType) {
        this.payType = payType;
    }

    public String getPayTimeStart() {
        return payTimeStart;
    }

    public void setPayTimeStart(String payTimeStart) {
        this.payTimeStart = payTimeStart;
    }

    public String getPayTimeEnd() {
        return payTimeEnd;
    }

    public void setPayTimeEnd(String payTimeEnd) {
        this.payTimeEnd = payTimeEnd;
    }

    public Integer getPayStatus() {
        return payStatus;
    }

    public void setPayStatus(Integer payStatus) {
        this.payStatus = payStatus;
    }

    public String getCarNumChangeTimeStart() {
        return carNumChangeTimeStart;
    }

    public void setCarNumChangeTimeStart(String carNumChangeTimeStart) {
        this.carNumChangeTimeStart = carNumChangeTimeStart;
    }

    public String getCarNumChangeTimeEnd() {
        return carNumChangeTimeEnd;
    }

    public void setCarNumChangeTimeEnd(String carNumChangeTimeEnd) {
        this.carNumChangeTimeEnd = carNumChangeTimeEnd;
    }
}

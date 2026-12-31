package com.jd.mallcoo.custom.contract.response.yishidan;

import io.swagger.annotations.ApiModelProperty;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.util.List;

/**
 * 权益详情
 */
public class CouponInfo {

    @ApiModelProperty(value = "权益ID")
    private Long couponID;

    @ApiModelProperty(value = "权益标题(名称)")
    private String couponName;

    @ApiModelProperty(value = "券码")
    private String vCode;

    @ApiModelProperty("优惠金额")
    private double discountAmount;

    @ApiModelProperty(value = "启用时间")
    private String enableTime;

    @ApiModelProperty(value = "过期时间")
    private String overdueTime;

    @ApiModelProperty(value = "周可用时段集合(存储：1 [代表周一]，2 [代表周二]…)")
    private List<Integer> partTimeList;

    @ApiModelProperty(value = "每日可用时段")
    private List<DPTInfoDto> dptList;

    public Long getCouponID() {
        return couponID;
    }

    public void setCouponID(Long couponID) {
        this.couponID = couponID;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

    public double getDiscountAmount() {
        return discountAmount;
    }

    public void setDiscountAmount(double discountAmount) {
        this.discountAmount = discountAmount;
    }

    public String getEnableTime() {
        return enableTime;
    }

    public void setEnableTime(String enableTime) {
        this.enableTime = enableTime;
    }

    public String getOverdueTime() {
        return overdueTime;
    }

    public void setOverdueTime(String overdueTime) {
        this.overdueTime = overdueTime;
    }

    public List<Integer> getPartTimeList() {
        return partTimeList;
    }

    public void setPartTimeList(List<Integer> partTimeList) {
        this.partTimeList = partTimeList;
    }

    public List<DPTInfoDto> getDptList() {
        return dptList;
    }

    public void setDptList(List<DPTInfoDto> dptList) {
        this.dptList = dptList;
    }
}
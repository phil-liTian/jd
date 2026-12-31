package com.jd.mallcoo.custom.contract.response.hjenergy;

import io.swagger.annotations.ApiModelProperty;
import org.springframework.data.mongodb.core.mapping.Field;

public class GetUserEnergyInfoResponse {

    @ApiModelProperty(value = "用户ID")
    private Long userId;

    @ApiModelProperty(value = "手机号")
    private String mobile;

    @ApiModelProperty(value = "昵称")
    private String nickName;

    @ApiModelProperty(value = "用户名")
    private String userName;

    @ApiModelProperty(value = "头像")
    private String avatar;

    @ApiModelProperty(value = "累积能量值")
    private long totalEnergyValue;

    @ApiModelProperty(value = "剩余能量值")
    private long remainingEnergyValue;

    @ApiModelProperty(value = "碳总值：单位 kg")
    private double totalCarbonValue;

    @ApiModelProperty(value = "激活时长(天)")
    private Long totalDay;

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

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }

    public long getTotalEnergyValue() {
        return totalEnergyValue;
    }

    public void setTotalEnergyValue(long totalEnergyValue) {
        this.totalEnergyValue = totalEnergyValue;
    }

    public double getTotalCarbonValue() {
        return totalCarbonValue;
    }

    public void setTotalCarbonValue(double totalCarbonValue) {
        this.totalCarbonValue = totalCarbonValue;
    }

    public Long getTotalDay() {
        return totalDay;
    }

    public void setTotalDay(Long totalDay) {
        this.totalDay = totalDay;
    }

    public long getRemainingEnergyValue() {
        return remainingEnergyValue;
    }

    public void setRemainingEnergyValue(long remainingEnergyValue) {
        this.remainingEnergyValue = remainingEnergyValue;
    }
}

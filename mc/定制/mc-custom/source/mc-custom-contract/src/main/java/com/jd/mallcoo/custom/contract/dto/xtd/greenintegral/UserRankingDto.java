package com.jd.mallcoo.custom.contract.dto.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

public class UserRankingDto {
    /**
     * 头像
     */
    @ApiModelProperty(value = "头像",name = "Avatar")
    @JsonProperty("Avatar")
    private String avatar;
    /**
     * 用户ID
     */
    @ApiModelProperty(value = "用户ID",name = "UserId")
    @JsonProperty(value = "UserId")
    private long userId;
    /**
     * 用户昵称
     */
    @ApiModelProperty(value = "昵称",name = "NickName")
    @JsonProperty("NickName")
    private String nickName;
    /**
     * 总积分
     */
    @ApiModelProperty(value = "总积分",name = "Integral")
    @JsonProperty(value = "Integral")
    private long integral;
    /**
     * 可用积分
     */
    @ApiModelProperty(value = "可用积分",name = "UsableIntegral")
    @JsonProperty(value = "UsableIntegral")
    private long usableIntegral;
    /**
     * 周积分
     */
    @ApiModelProperty(value = "周积分",name = "WeeklyIntegral")
    @JsonProperty(value = "WeeklyIntegral")
    private long weeklyIntegral;
    /**
     * 证书
     */
    @ApiModelProperty(value = "证书",name = "Certificate")
    @JsonProperty(value = "Certificate")
    private long certificate;
    /**
     * 贡献积分
     */
    @ApiModelProperty(value = "贡献积分",name = "DonateIntegral")
    @JsonProperty(value = "DonateIntegral")
    private long donateIntegral;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public long getIntegral() {
        return integral;
    }

    public void setIntegral(long integral) {
        this.integral = integral;
    }

    public long getUsableIntegral() {
        return usableIntegral;
    }

    public void setUsableIntegral(long usableIntegral) {
        this.usableIntegral = usableIntegral;
    }

    public long getWeeklyIntegral() {
        return weeklyIntegral;
    }

    public void setWeeklyIntegral(long weeklyIntegral) {
        this.weeklyIntegral = weeklyIntegral;
    }

    public long getCertificate() {
        return certificate;
    }

    public void setCertificate(long certificate) {
        this.certificate = certificate;
    }

    public long getDonateIntegral() {
        return donateIntegral;
    }

    public void setDonateIntegral(long donateIntegral) {
        this.donateIntegral = donateIntegral;
    }

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }
}

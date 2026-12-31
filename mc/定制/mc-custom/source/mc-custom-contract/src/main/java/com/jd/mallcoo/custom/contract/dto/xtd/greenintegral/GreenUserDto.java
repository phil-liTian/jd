package com.jd.mallcoo.custom.contract.dto.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.time.temporal.ChronoUnit;

/**
 * @author liuxiaoqing45
 * @date 2022-08-10
 */
@ApiModel(value = "参加绿色用户的值")
public class GreenUserDto {
    /**
     * 头像
     */
    @ApiModelProperty(value = "头像",name = "Avatar")
    @JsonProperty("Avatar")
    private String avatar;
    /**
     * 昵称
     */
    @ApiModelProperty(value = "昵称",name = "NickName")
    @JsonProperty("NickName")
    private String nickName;
    /**
     * 总积分
     */
    @JsonProperty(value = "Integral")
    @ApiModelProperty(value = "总积分",name = "Integral")
    private long integral;
    /**
     *可用积分
     */
    @JsonProperty(value = "UsableIntegral")
    @ApiModelProperty(value = "可用积分",name = "UsableIntegral")
    private long usableIntegral;
    /**
     * 证书数量
     */
    @ApiModelProperty(value = "证书数量",name = "CertificateNum")
    @JsonProperty("CertificateNum")
    private long certificateNum;
    /**
     * 贡献积分数
     */
    @ApiModelProperty(value = "贡献积分数",name = "DonateIntegral")
    @JsonProperty("DonateIntegral")
    private long donateIntegral;
    /**
     * 参与绿色值的总人数
     */
    @ApiModelProperty(value = "参与绿色值的总人数",name = "JoinTotal")
    @JsonProperty("JoinTotal")
    private long joinTotal;
    /**
     * 总积分排名
     */
    @ApiModelProperty(value = "积分排名",name = "IntegralRanking")
    @JsonProperty("IntegralRanking")
    private String integralRanking;
    /**
     *周积分排名
     */
    @ApiModelProperty(value = "周积分排名",name = "WeeklyIntegralRanking")
    @JsonProperty("WeeklyIntegralRanking")
    private String weeklyIntegralRanking;
    /**
     *贡献积分排名
     */
    @ApiModelProperty(value = "贡献积分排名",name = "DonateIntegralRanking")
    @JsonProperty("DonateIntegralRanking")
    private String donateIntegralRanking;
    /**
     * 记录创建时间
     */
    @ApiModelProperty(value = "加入的时间",name = "CreateTime")
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime createTime;
    /**
     * 加入的天数
     */
    @ApiModelProperty(value = "加入的天数",name = "JoinDay")
    @JsonProperty("JoinDay")
    private long joinDay;

    public long getJoinDay() {
        return joinDay;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
        try {
            this.joinDay=createTime.until(LocalDateTime.now(), ChronoUnit.DAYS)+1;
        }catch (Exception ex){
           this.joinDay=1;
        }

    }

    public long getDonateIntegral() {
        return donateIntegral;
    }

    public void setDonateIntegral(long donateIntegral) {
        this.donateIntegral = donateIntegral;
    }

    public String getIntegralRanking() {
        return integralRanking;
    }

    public void setIntegralRanking(String integralRanking) {
        this.integralRanking = integralRanking;
    }

    public String getWeeklyIntegralRanking() {
        return weeklyIntegralRanking;
    }

    public void setWeeklyIntegralRanking(String weeklyIntegralRanking) {
        this.weeklyIntegralRanking = weeklyIntegralRanking;
    }

    public String getDonateIntegralRanking() {
        return donateIntegralRanking;
    }

    public void setDonateIntegralRanking(String donateIntegralRanking) {
        this.donateIntegralRanking = donateIntegralRanking;
    }

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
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

    public long getCertificateNum() {
        return certificateNum;
    }

    public void setCertificateNum(long certificateNum) {
        this.certificateNum = certificateNum;
    }
//
//    public long getCouponNum() {
//        return couponNum;
//    }
//
//    public void setCouponNum(long couponNum) {
//        this.couponNum = couponNum;
//    }

    public long getJoinTotal() {
        return joinTotal;
    }

    public void setJoinTotal(long joinTotal) {
        this.joinTotal = joinTotal;
    }
}

package com.jd.mallcoo.custom.mp.contract.request.metazx;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2024-11-05
 */
public class UpdateMemberRequest extends BaseMallIDRequest {
    /**
     * 旧的userId
     */
    @JsonProperty("OldUserId")
    private String oldUserId;
    /**
     * 旧的用户创建时间
     */
    @JsonProperty("OldCreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime oldCreateTime;
    /**
     * 旧站点匹配我们mp站点的卡等级ID
     */
    @JsonProperty("OldCardTypeId")
    private long oldCardTypeID;

    /**
     * 旧站点匹配我们mp站点的卡等级名称
     */
    @JsonProperty("OldCardTitle")
    private String oldCardTitle;
    /**
     * 旧会员积分
     */
    @JsonProperty("Integral")
    private double integral;
    /**
     *    小程序openid
     */
    @JsonProperty("MiniOpenId")
    private String miniOpenId;

    public String getOldUserId() {
        return oldUserId;
    }

    public void setOldUserId(String oldUserId) {
        this.oldUserId = oldUserId;
    }

    public LocalDateTime getOldCreateTime() {
        return oldCreateTime;
    }

    public void setOldCreateTime(LocalDateTime oldCreateTime) {
        this.oldCreateTime = oldCreateTime;
    }

    public long getOldCardTypeID() {
        return oldCardTypeID;
    }

    public void setOldCardTypeID(long oldCardTypeID) {
        this.oldCardTypeID = oldCardTypeID;
    }

    public String getOldCardTitle() {
        return oldCardTitle;
    }

    public void setOldCardTitle(String oldCardTitle) {
        this.oldCardTitle = oldCardTitle;
    }

    public double getIntegral() {
        return integral;
    }

    public void setIntegral(double integral) {
        this.integral = integral;
    }

    public String getMiniOpenId() {
        return miniOpenId;
    }

    public void setMiniOpenId(String miniOpenId) {
        this.miniOpenId = miniOpenId;
    }
}

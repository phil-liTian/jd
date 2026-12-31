package com.jd.mallcoo.custom.pojo.mongo.custom.metazx;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-11-05
 */
@Document(collection = "MetaZXOldMember")
public class MetaZXOldMember  extends BaseMallIdEntity {
    /**
     * 旧的userId
     */
    @Field("OldUserId")
    private String oldUserId;
    /**
     * 旧的用户创建时间
     */
    @Field("OldCreateTime")
    private LocalDateTime oldCreateTime;
    /**
     * 旧站点匹配我们mp站点的卡等级ID
     */
    @Field("OldCardTypeId")
    private long oldCardTypeID;

    /**
     * 旧站点匹配我们mp站点的卡等级名称
     */
    @Field("OldCardTitle")
    private String oldCardTitle;

    /**
     *  会员卡等级 [0~10 数字越大等级越高]
     */
    @JsonProperty("OldCardLevel")
    private Integer oldCardLevel ;
    /**
     * 旧会员积分
     */
    @Field("Integral")
    private double integral;
    /**
     *    小程序openid
     */
    @Field("MiniOpenId")
    private String miniOpenId;
    /**
     * 手机号
     */
    @Field("Mobile")
    private  String mobile;
    /**
     * mp的用户id
     */

    @Field("UserId")
    private long userId;
    /**
     * 绑定时 的卡等级ID
     */
    @Field("CurrentCardTypeId")
    private long currentCardTypeID;
    /**
     * 绑定时的卡等级名称
     */
    @Field("CurrentCardTitle")
    private String currentCardTitle;

    /**
     * 会员卡等级 [0~10 数字越大等级越高]
     */
    @Field("CurrentCardLevel")
    private Integer currentCardLevel ;
    /**
     * 是否绑定
     */
    @Field("IsBind")
    private boolean hasBind;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog> logs;

    public Integer getCurrentCardLevel() {
        return currentCardLevel;
    }

    public void setCurrentCardLevel(Integer currentCardLevel) {
        this.currentCardLevel = currentCardLevel;
    }

    public Integer getOldCardLevel() {
        return oldCardLevel;
    }

    public void setOldCardLevel(Integer oldCardLevel) {
        this.oldCardLevel = oldCardLevel;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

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

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public long getCurrentCardTypeID() {
        return currentCardTypeID;
    }

    public void setCurrentCardTypeID(long currentCardTypeID) {
        this.currentCardTypeID = currentCardTypeID;
    }

    public String getCurrentCardTitle() {
        return currentCardTitle;
    }

    public void setCurrentCardTitle(String currentCardTitle) {
        this.currentCardTitle = currentCardTitle;
    }

    public boolean isHasBind() {
        return hasBind;
    }

    public void setHasBind(boolean hasBind) {
        this.hasBind = hasBind;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }
}

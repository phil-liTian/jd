package com.jd.mallcoo.custom.mp.contract.request.xjzx;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import java.time.LocalDateTime;

/**
 * 新嘉中心 - 保存活动配置请求
 */
public class XJZXSaveQRUpgradeConfigRequest extends BaseMallIDRequest {

    /**
     * Id: 0=新增, >0=编辑
     */
    @JsonProperty("Id")
    private long id;

    /**
     * 活动名称
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 活动开始时间
     */
    @JsonProperty("StartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime startTime;

    /**
     * 活动结束时间
     */
    @JsonProperty("EndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endTime;

    /**
     * 目标卡等级ID
     */
    @JsonProperty("TargetCardTypeId")
    private Long targetCardTypeId;

    /**
     * 目标卡等级名称
     */
    @JsonProperty("TargetCardTypeName")
    private String targetCardTypeName;

    /**
     * 目标卡等级 Level（数值，0~20），用于与用户卡级 CardLevel 进行等比比对
     */
    @JsonProperty("TargetCardTypeLevel")
    private Integer targetCardTypeLevel;

    /**
     * 赠送积分值（扫码成功后赠送的积分数量；为空或0表示不赠送）
     * 积分备注固定为：积分礼遇
     */
    @JsonProperty("PointValue")
    private Integer pointValue;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public Long getTargetCardTypeId() {
        return targetCardTypeId;
    }

    public void setTargetCardTypeId(Long targetCardTypeId) {
        this.targetCardTypeId = targetCardTypeId;
    }

    public String getTargetCardTypeName() {
        return targetCardTypeName;
    }

    public void setTargetCardTypeName(String targetCardTypeName) {
        this.targetCardTypeName = targetCardTypeName;
    }

    public Integer getTargetCardTypeLevel() {
        return targetCardTypeLevel;
    }

    public void setTargetCardTypeLevel(Integer targetCardTypeLevel) {
        this.targetCardTypeLevel = targetCardTypeLevel;
    }

    public Integer getPointValue() {
        return pointValue;
    }

    public void setPointValue(Integer pointValue) {
        this.pointValue = pointValue;
    }
}
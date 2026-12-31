package com.jd.mallcoo.custom.pojo.mongo.custom.xjzx;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 新嘉中心 - 扫码升级会员等级活动配置
 */
@Document(collection = "XJZXQRUpgradeConfig")
public class XJZXQRUpgradeConfig extends BaseMallIdEntity {

    /**
     * 活动名称
     */
    @Field("Name")
    private String name;

    /**
     * 活动开始时间
     */
    @Field("StartTime")
    private LocalDateTime startTime;

    /**
     * 活动结束时间
     */
    @Field("EndTime")
    private LocalDateTime endTime;

    /**
     * 目标卡等级ID
     */
    @Field("TargetCardTypeId")
    private Long targetCardTypeId;

    /**
     * 目标卡等级名称
     */
    @Field("TargetCardTypeName")
    private String targetCardTypeName;

    /**
     * 目标卡等级 Level（数值，0~20），用于与用户卡级 CardLevel 进行等比比对
     */
    @Field("TargetCardTypeLevel")
    private Integer targetCardTypeLevel;

    /**
     * 已导出二维码总数
     */
    @Field("ExportedNum")
    private int exportedNum;

    /**
     * 状态: 1=启用, 0=禁用
     */
    @Field("Status")
    private int status;

    /**
     * 赠送积分值（扫码成功后赠送的积分数量，0 或 null 表示不赠送）
     * 积分备注固定为：积分礼遇
     */
    @Field("PointValue")
    private Integer pointValue;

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

    public int getExportedNum() {
        return exportedNum;
    }

    public void setExportedNum(int exportedNum) {
        this.exportedNum = exportedNum;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public Integer getPointValue() {
        return pointValue;
    }

    public void setPointValue(Integer pointValue) {
        this.pointValue = pointValue;
    }
}
package com.jd.mallcoo.custom.mp.contract.dto.tianhuan.xingdong;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;

/**
 * 型动计划权益分类DTO
 * @author liuxiaoqing45
 * @date 2026-01-08
 */
public class XingdongRightsCategoryDto {

    /**
     * 分类ID
     */
    @JsonProperty("Id")
    private long id;

    /**
     * 分类名称
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 分类图标
     */
    @JsonProperty("Icon")
    private String icon;


    /**
     * 排序权重
     */
    @JsonProperty("Rank")
    private long rank;
    /**
     * 活动ID
     */
    @JsonProperty("ActivityId")
    private  long activityId;

    /**
     * 活动名称
     */
    @JsonProperty("ActivityName")
    private String activityName;
    /**
     * 层级
     */
    @JsonProperty("Level")
    private int level;

    /**
     * 层级名称
     */
    @JsonProperty("LevelName")
    private String levelName;

    /**
     * 类型
     * 1.全民惠券
     * 2.猫酷券
     */
    @JsonProperty("Type")
    private int type;

    /**
     * 类型
     * 1.全民惠券
     * 2.猫酷券
     */
    @JsonProperty("TypeName")
    private String typeName;
    /**
     * 分类状态 1:启用 2:禁用
     */
    @JsonProperty("Status")
    private int status;

    /**
     * 状态名称
     */
    @JsonProperty("StatusName")
    private String statusName;

    /**
     * 记录创建时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime createTime;

    /**
     * 记录更新时间
     */
    @JsonProperty("UpdateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime updateTime;

    public String getTypeName() {
        if (this.type == 1) {
            return "全民惠券";
        } else if (this.type == 2) {
            return "猫酷券";
        } else {
            return "";
        }
    }

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

    public int getLevel() {
        return level;
    }

    public void setLevel(int level) {
        this.level = level;
    }

    public String getLevelName() {
        return levelName;
    }

    public void setLevelName(String levelName) {
        this.levelName = levelName;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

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

    public String getIcon() {
        return icon;
    }

    public void setIcon(String icon) {
        this.icon = icon;
    }


    public long getRank() {
        return rank;
    }

    public void setRank(long rank) {
        this.rank = rank;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getStatusName() {
        if (this.status == 1) {
            return "正常";
        } else if (this.status == 2) {
            return "冻结";
        } else {
            return "";
        }
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
}
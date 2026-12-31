package com.jd.mallcoo.custom.contract.dto.tianhuan.xingdong;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2026-01-14
 * 权益分类
 */
public class XingdongRightsCategoryDto {
    /**
     * 分类Id
     */
    @JsonProperty("Id")
    @ApiModelProperty(value = "分类Id", name = "Id")
    private String id;
    /**
     * 分类名称
     */
    @JsonProperty("Name")
    @ApiModelProperty(value = "分类名称", name = "Name")
    private String name;

    /**
     * 分类图标
     */
    @JsonProperty("Icon")
    @ApiModelProperty(value = "分类图标", name = "Icon")
    private String icon;

    /**
     * 排序权重
     */
    @JsonProperty("Rank")
    @ApiModelProperty(value = "排序权重", name = "Rank")
    private long rank;

    /**
     * 分类状态 1:启用 2:禁用
     */
    @JsonProperty("Status")
    @ApiModelProperty(value = "分类状态 1:启用 2:禁用", name = "Status")
    private int status;

    /**
     * 活动ID
     */
    @JsonProperty("ActivityId")
    @ApiModelProperty(value = "活动ID", name = "ActivityId")
    private long activityId;

    /**
     * 活动名称
     */
    @JsonProperty("ActivityName")
    @ApiModelProperty(value = "活动名称", name = "ActivityName")
    private String activityName;

    /**
     * 层级
     */
    @JsonProperty("Level")
    @ApiModelProperty(value = "层级", name = "Level")
    private int level;

    /**
     * 层级名称
     */
    @JsonProperty("LevelName")
    @ApiModelProperty(value = "层级名称", name = "LevelName")
    private String levelName;

    /**
     * 类型
     * 1.全民惠券
     * 2.猫酷券
     */
    @JsonProperty("Type")
    @ApiModelProperty(value = "类型 1.全民惠券 2.猫酷券", name = "Type")
    private int type;

    public String getId() {
        return id;
    }

    public void setId(String id) {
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
}
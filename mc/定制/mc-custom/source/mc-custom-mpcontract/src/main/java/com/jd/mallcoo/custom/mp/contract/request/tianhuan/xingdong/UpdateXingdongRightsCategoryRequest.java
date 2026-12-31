package com.jd.mallcoo.custom.mp.contract.request.tianhuan.xingdong;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;

/**
 * 更新型动计划权益分类请求
 * @author liuxiaoqing45
 * @date 2026-01-08
 */
public class UpdateXingdongRightsCategoryRequest extends BaseIdRequest {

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
     * 分类状态 1:启用 2:禁用
     */
    @JsonProperty("Status")
    private int status;

    /**
     * 活动ID
     */
    @JsonProperty("ActivityId")
    private  long activityId;
    /**
     * 层级
     */
    @JsonProperty("Level")
    private int level;

    /**
     * 类型
     */
    @JsonProperty("Type")
    private int type;

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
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

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public int getLevel() {
        return level;
    }

    public void setLevel(int level) {
        this.level = level;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public long getRank() {
        return rank;
    }

    public void setRank(long rank) {
        this.rank = rank;
    }
}
package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.xingdong;

import com.beust.jcommander.IStringConverter;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 型动计划权益分类实体类
 * @author liuxiaoqing45
 * @date 2026-01-07
 */
@Document(collection = "THXingdongRightsCategory")
public class XingdongRightsCategory extends BaseMallIdEntity {

    /**
     * 分类名称
     */
    @Field("Name")
    private String name;

    /**
     * 分类图标
     */
    @Field("Icon")
    private String icon;

    /**
     * 排序权重
     */
    @Field("Rank")
    private long rank;

    /**
     * 分类状态 1:启用 2:禁用
     */
    @Field("Status")
    private int status;

    /**
     * 活动ID
     */
    @Field("ActivityId")
    private  long activityId;

    /**
     * 活动名称
     */
    @Field("ActivityName")
    private String activityName;
    /**
     * 层级
     */
    @Field("Level")
    private int level;

    /**
     * 层级名称
     */
    @Field("LevelName")
    private String levelName;

    /**
     * 类型
     * 1.全民惠券
     * 2.猫酷券
     */
    @Field("Type")
    private int type;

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

    public String getLevelName() {
        return levelName;
    }

    public void setLevelName(String levelName) {
        this.levelName = levelName;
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
}
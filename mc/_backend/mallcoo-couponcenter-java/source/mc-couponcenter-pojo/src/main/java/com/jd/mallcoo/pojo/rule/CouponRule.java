package com.jd.mallcoo.pojo.rule;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 券模板表实体
 */
@Document(collection = "CouponRule")
public class CouponRule {

    // 常量

    /**
     * 卡券模板ID
     */
    public static final String CVRID = "CVRID";

    /**
     * 卡券模板ID（主键）
     */
    @AutoIncKey
    @Id
    private long id;

    /**
     * 卡券模板编号（券中心）
     */
    @Field("RuleNo")
    private String ruleNo;

    /**
     * 卡券券模板ID（各券模块自己的ID）
     */
    @Field("PlatformID")
    private long platformID;

    /**
     * 卡券模板编号（各券模块自己的编号）
     */
    @Field("PlatformRuleNo")
    private String platformRuleNo;

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallID;

    /**
     * 集团ID
     */
    @Field("GroupID")
    private long groupID;

    /**
     * 商户ID（商户券有值）
     */
    @Field("ShopID")
    private long shopID;

    /**
     * 券名称(标题)【临时】
     */
    @Field("Name")
    private String name;

    /**
     * 副标题【临时】
     */
    @Field("Subtitle")
    private String subtitle;

    /**
     * 卡券类型【临时】
     * 枚举类型 CardVoucherType 转换为 int
     */
    @Field("Type")
    private int type;

    /**
     * 券平台类别
     * 枚举类型 PlatformType 转换为 int
     */
    @Field("PlatformType")
    private int platformType;

    /**
     * 券所属层级
     * 枚举类型 LevelType 转换为 int
     */
    @Field("LevelType")
    private int levelType;

    /**
     * 券层级创建类别
     * 枚举类型 CreateLevelType 转换为 int
     */
    @Field("CreateLevelType")
    private int createLevelType;

    // Getters and Setters

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public long getPlatformID() {
        return this.platformID;
    }

    public void setPlatformID(long platformID) {
        this.platformID = platformID;
    }

    public String getPlatformRuleNo() {
        return platformRuleNo;
    }

    public void setPlatformRuleNo(String platformRuleNo) {
        this.platformRuleNo = platformRuleNo;
    }

    public long getMallID() {
        return this.mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public long getGroupID() {
        return this.groupID;
    }

    public void setGroupID(long groupID) {
        this.groupID = groupID;
    }

    public long getShopID() {
        return this.shopID;
    }

    public void setShopID(long shopID) {
        this.shopID = shopID;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getSubtitle() {
        return subtitle;
    }

    public void setSubtitle(String subtitle) {
        this.subtitle = subtitle;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public int getPlatformType() {
        return platformType;
    }

    public void setPlatformType(int platformType) {
        this.platformType = platformType;
    }

    public int getLevelType() {
        return levelType;
    }

    public void setLevelType(int levelType) {
        this.levelType = levelType;
    }

    public int getCreateLevelType() {
        return createLevelType;
    }

    public void setCreateLevelType(int createLevelType) {
        this.createLevelType = createLevelType;
    }
}

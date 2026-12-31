package com.jd.mallcoo.pojo.modul;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 卡券模板信息实体
 */
@Document(collection = "CardVoucherRule")
public class CardVoucherRule {

    /**
     * 卡券模板ID【必填】
     */
    @AutoIncKey
    @Id
    private long id;

    /**
     * 卡券模板编号【渠道内唯一】【必填】
     */
    @Field("RuleNo")
    private String ruleNo;

    /**
     * 商场ID【必填】
     */
    @Field("MallID")
    private long mallID;

    /**
     * 剩余库存【必填】
     */
    @Field("StoreOverCount")
    private int storeOverCount;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）【必填】
     * 枚举类型：VerificationType
     */
    @Field("Verification")
    private int verification;

    /**
     * 核销商户版本ID【必填】
     */
    @Field("VerifiRuleVersionID")
    private long verifiRuleVersionID;

    /**
     * 卡券类型【选填】
     * 枚举类型：CardVoucherType
     */
    @Field("Type")
    private int type;

    /**
     * 状态【必填】
     * 枚举类型：State
     */
    @Field("State")
    private int state;

    /**
     * 集团ID【集团券有值】
     */
    @Field("GroupID")
    private long groupID;

    /**
     * 集团券模板ID【仅集团券模板分配到商场去的此列有值】
     */
    @Field("GroupRuleID")
    private long groupRuleID;

    /**
     * 集团券模板编号【仅集团券模板分配到商场去的此列有值】
     */
    @Field("GroupRuleNo")
    private String groupRuleNo;

    /**
     * 券所属层级
     * 枚举类型：LevelType
     */
    @Field("LevelType")
    private int levelType;

    /**
     * 券层级创建类别
     * 枚举类型：CreateLevelType
     */
    @Field("CreateLevelType")
    private int createLevelType;

    /**
     * 商户ID（商户券有值）
     */
    @Field("ShopID")
    private long shopID;

    /**
     * 券激活状态
     * 枚举类型：ActiveStatus
     */
    @Field("ActiveStatus")
    private int activeStatus;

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

    public long getMallID() {
        return this.mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public int getStoreOverCount() {
        return storeOverCount;
    }

    public void setStoreOverCount(int storeOverCount) {
        this.storeOverCount = storeOverCount;
    }

    public int getVerification() {
        return verification;
    }

    public void setVerification(int verification) {
        this.verification = verification;
    }

    public long getVerifiRuleVersionID() {
        return this.verifiRuleVersionID;
    }

    public void setVerifiRuleVersionID(long verifiRuleVersionID) {
        this.verifiRuleVersionID = verifiRuleVersionID;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public int getState() {
        return state;
    }

    public void setState(int state) {
        this.state = state;
    }

    public long getGroupID() {
        return this.groupID;
    }

    public void setGroupID(long groupID) {
        this.groupID = groupID;
    }

    public long getGroupRuleID() {
        return this.groupRuleID;
    }

    public void setGroupRuleID(long groupRuleID) {
        this.groupRuleID = groupRuleID;
    }

    public String getGroupRuleNo() {
        return groupRuleNo;
    }

    public void setGroupRuleNo(String groupRuleNo) {
        this.groupRuleNo = groupRuleNo;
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

    public long getShopID() {
        return this.shopID;
    }

    public void setShopID(long shopID) {
        this.shopID = shopID;
    }

    public int getActiveStatus() {
        return activeStatus;
    }

    public void setActiveStatus(int activeStatus) {
        this.activeStatus = activeStatus;
    }
}

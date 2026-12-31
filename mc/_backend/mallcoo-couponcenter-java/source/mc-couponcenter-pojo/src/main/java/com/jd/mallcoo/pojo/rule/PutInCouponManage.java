package com.jd.mallcoo.pojo.rule;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 投放券管理实体
 */
@Document(collection = "PutInCouponManage")
public class PutInCouponManage {

    // 常量

    /**
     * 投放券模板ID
     */
    public static final String PICMID = "PICMID";

    /**
     * 第三方ID子项ID(比如优惠的奖励计划ID)
     */
    public static final String TPIID = "TPIID";

    /**
     * 投放券模板ID
     */
    @AutoIncKey
    @Id
    private long id;

    /**
     * 卡券模板ID（券模块的卡券模板ID）
     */
    @Field("CVRID")
    private long cardVoucherRuleID;

    /**
     * 卡券模板ID（券中心的卡券模板ID）
     */
    @Field("CouponCenterRuleID")
    private long couponCenterRuleID;

    /**
     * 卡券类型
     * 枚举类型 CardVoucherType 转换为 int
     */
    @Field("Type")
    private int type;

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallID;

    /**
     * 商场名
     */
    @Field("MallName")
    private String mallName;

    /**
     * 投放渠道ID
     */
    @Field("PICID")
    private long putInChannelID;

    /**
     * 投放渠道编号
     */
    @Field("PutInChannelNo")
    private String putInChannelNo;

    /**
     * 投放渠道名称 
     */
    @Field("PutInChannelName")
    private String putInChannelName;

    /**
     * 库存总数(大于等于0)
     */
    @Field("StoreCount")
    private int storeCount;

    /**
     * 剩余库存
     */
    @Field("StoreOverGount")
    private int storeOverGount;

    /**
     * 撤销数量
     */
    @Field("CancelCount")
    private int cancelCount;

    /**
     * 第三方ID
     */
    @Field("ThirdPartyID")
    private String thirdPartyID;

    /**
     * 第三方名称
     */
    @Field("ThirdPartyName")
    private String thirdPartyName;

    /**
     * 第三方ID子项ID(比如优惠的奖励计划ID)
     */
    @Field("TPIID")
    private String thirdPartyItemID;

    /**
     * 每人最多领取数量（输入数字正整数）
     */
    @Field("EPMaxGet")
    private int epMaxGet;

    /**
     * 是否开启每人无限领取
     */
    @Field("IsEPMaxGetInfinite")
    private boolean isEPMaxGetInfinite;

    /**
     * 每日最多领取数量（输入数字正整数）
     */
    @Field("EDMaxGet")
    private int edMaxGet;

    /**
     * 是否开启每日无限领取
     */
    @Field("IsEDMaxGetInfinite")
    private boolean isEDMaxGetInfinite;

    /**
     * 每人每日最多领取数量（输入数字正整数）
     */
    @Field("EPEDMaxGet")
    private int epedMaxGet;

    /**
     * 是否开启每人每日无限领取（加"?"是为了兼容老的数据和操作）
     */
    @Field("IsEPEDMaxGetInfinite")
    private Boolean isEPEDMaxGetInfinite;

    /**
     * 券平台类别
     * 枚举类型 PlatformType 转换为 int
     */
    @Field("PlatformType")
    private int platformType;

    /**
     * 集团ID【集团券投放有值】
     */
    @Field("GroupID")
    private long groupID;

    /**
     * 集团券模板ID【集团券分配至商场投放有值】
     */
    @Field("GroupRuleID")
    private long groupRuleID;

    /**
     * 券所属层级【冗余券模板】
     * 枚举类型 LevelType 转换为 int
     */
    @Field("LevelType")
    private int levelType;

    /**
     * 券层级创建类别【冗余券模板】
     * 枚举类型 CreateLevelType 转换为 int
     */
    @Field("CreateLevelType")
    private int createLevelType;

    /**
     * 券投放主体类型
     * 枚举类型 PutInLevelType 转换为 int
     */
    @Field("PutInLevelType")
    private int putInLevelType;

    /**
     * 商户ID（商户券有值）
     */
    @Field("ShopID")
    private long shopID;

    // 创建及修改信息
    /**
     * 创建人ID
     */
    @Field("CreateID")
    private long createID;

    /**
     * 创建人名称
     */
    @Field("CreateName")
    private String createName;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 最后修改人ID[后台用户]
     */
    @Field("UpdateID")
    private long updateID;

    /**
     * 最后修改人名称[后台用户]
     */
    @Field("UpdateName")
    private String updateName;

    /**
     * 最后修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 状态
     * 枚举类型 State 转换为 int
     */
    @Field("State")
    private int state;

    /**
     * 默认构造函数
     */
    public PutInCouponManage() {
        this.state = 3; // 假设 State.Normal 的值为 0
    }

    // Getters and Setters

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getCardVoucherRuleID() {
        return this.cardVoucherRuleID;
    }

    public void setCardVoucherRuleID(long cardVoucherRuleID) {
        this.cardVoucherRuleID = cardVoucherRuleID;
    }

    public long getCouponCenterRuleID() {
        return this.couponCenterRuleID;
    }

    public void setCouponCenterRuleID(long couponCenterRuleID) {
        this.couponCenterRuleID = couponCenterRuleID;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public long getMallID() {
        return this.mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public long getPutInChannelID() {
        return this.putInChannelID;
    }

    public void setPutInChannelID(long putInChannelID) {
        this.putInChannelID = putInChannelID;
    }

    public String getPutInChannelNo() {
        return putInChannelNo;
    }

    public void setPutInChannelNo(String putInChannelNo) {
        this.putInChannelNo = putInChannelNo;
    }

    public String getPutInChannelName() {
        return putInChannelName;
    }

    public void setPutInChannelName(String putInChannelName) {
        this.putInChannelName = putInChannelName;
    }

    public int getStoreCount() {
        return storeCount;
    }

    public void setStoreCount(int storeCount) {
        this.storeCount = storeCount;
    }

    public int getStoreOverGount() {
        return storeOverGount;
    }

    public void setStoreOverGount(int storeOverGount) {
        this.storeOverGount = storeOverGount;
    }

    public int getCancelCount() {
        return cancelCount;
    }

    public void setCancelCount(int cancelCount) {
        this.cancelCount = cancelCount;
    }

    public String getThirdPartyID() {
        return this.thirdPartyID;
    }

    public void setThirdPartyID(String thirdPartyID) {
        this.thirdPartyID = thirdPartyID;
    }

    public String getThirdPartyName() {
        return thirdPartyName;
    }

    public void setThirdPartyName(String thirdPartyName) {
        this.thirdPartyName = thirdPartyName;
    }

    public String getThirdPartyItemID() {
        return this.thirdPartyItemID;
    }

    public void setThirdPartyItemID(String thirdPartyItemID) {
        this.thirdPartyItemID = thirdPartyItemID;
    }

    public int getEPMaxGet() {
        return epMaxGet;
    }

    public void setEPMaxGet(int epMaxGet) {
        this.epMaxGet = epMaxGet;
    }

    public boolean getIsEPMaxGetInfinite() {
        return isEPMaxGetInfinite;
    }

    public void setIsEPMaxGetInfinite(boolean isEpMaxGetInfinite) {
        this.isEPMaxGetInfinite = isEpMaxGetInfinite;
    }

    public int getEDMaxGet() {
        return edMaxGet;
    }

    public void setEDMaxGet(int edMaxGet) {
        this.edMaxGet = edMaxGet;
    }

    public boolean getIsEDMaxGetInfinite() {
        return isEDMaxGetInfinite;
    }

    public void setIsEDMaxGetInfinite(boolean isEdMaxGetInfinite) {
        this.isEDMaxGetInfinite = isEdMaxGetInfinite;
    }

    public int getEPEDMaxGet() {
        return epedMaxGet;
    }

    public void setEPEDMaxGet(int epedMaxGet) {
        this.epedMaxGet = epedMaxGet;
    }

    public Boolean getIsEPEDMaxGetInfinite() {
        return isEPEDMaxGetInfinite;
    }

    public void setIsEPEDMaxGetInfinite(Boolean isEpedMaxGetInfinite) {
        this.isEPEDMaxGetInfinite = isEpedMaxGetInfinite;
    }

    public int getPlatformType() {
        return platformType;
    }

    public void setPlatformType(int platformType) {
        this.platformType = platformType;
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

    public int getPutInLevelType() {
        return putInLevelType;
    }

    public void setPutInLevelType(int putInLevelType) {
        this.putInLevelType = putInLevelType;
    }

    public long getShopID() {
        return this.shopID;
    }

    public void setShopID(long shopID) {
        this.shopID = shopID;
    }

    public long getCreateID() {
        return this.createID;
    }

    public void setCreateID(long createID) {
        this.createID = createID;
    }

    public String getCreateName() {
        return createName;
    }

    public void setCreateName(String createName) {
        this.createName = createName;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public long getUpdateID() {
        return this.updateID;
    }

    public void setUpdateID(long updateID) {
        this.updateID = updateID;
    }

    public String getUpdateName() {
        return updateName;
    }

    public void setUpdateName(String updateName) {
        this.updateName = updateName;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public int getState() {
        return state;
    }

    public void setState(int state) {
        this.state = state;
    }
}

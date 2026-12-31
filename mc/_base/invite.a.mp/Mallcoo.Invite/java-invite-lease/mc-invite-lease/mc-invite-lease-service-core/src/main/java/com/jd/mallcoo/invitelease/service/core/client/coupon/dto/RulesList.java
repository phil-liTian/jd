package com.jd.mallcoo.invitelease.service.core.client.coupon.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;
import java.util.List;

public class RulesList {

    @JsonProperty("ID")
    private long iD;
    @JsonProperty("PlatformID")
    private long platformID;
    @JsonProperty("PlatformName")
    private String platformName;
    @JsonProperty("RuleNo")
    private String ruleNo;
    @JsonProperty("PlatformRuleNo")
    private String platformRuleNo;
    @JsonProperty("MallID")
    private long mallID;
    @JsonProperty("Name")
    private String name;
    @JsonProperty("Subtitle")
    private String subtitle;
    @JsonProperty("Type")
    private int type;
    @JsonProperty("TypeName")
    private String typeName;
    @JsonProperty("SingleCosts")
    private double singleCosts;
    @JsonProperty("Subsidy")
    private double subsidy;
    @JsonProperty("ReduceMoney")
    private double reduceMoney;
    @JsonProperty("Deductible")
    private double deductible;
    @JsonProperty("DiscountAmount")
    private double discountAmount;
    @JsonProperty("Verification")
    private int verification;
    @JsonProperty("ShopIDList")
    private List<Integer> shopIDList;
    @JsonProperty("ShopNameList")
    private String shopNameList;
    @JsonProperty("YXQ")
    private String yXQ;
    @JsonProperty("StoreCount")
    private int storeCount;
    @JsonProperty("StoreOverCount")
    private int storeOverCount;
    @JsonProperty("IsThirdVCode")
    private boolean isThirdVCode;
    @JsonProperty("IsPwdForVerify")
    private boolean isPwdForVerify;
    @JsonProperty("MallOrShopName")
    private String mallOrShopName;
    @JsonProperty("JoinMallList")
    private List<MallList> joinMallList;
    @JsonProperty("JoinShopList")
    private List<ShopList> joinShopList;
    @JsonProperty("InsteadMoney")
    private double insteadMoney;
    @JsonProperty("InsteadTime")
    private long insteadTime;
    @JsonProperty("UpdateName")
    private String updateName;
    @JsonProperty("UpdateTime")
    private LocalDateTime updateTime;
    @JsonProperty("IndateType")
    private int indateType;
    @JsonProperty("FixedDateBegin")
    @JsonFormat(pattern= "yyyy/MM/dd HH:mm:ss",timezone ="GMT+8" )
    private LocalDateTime fixedDateBegin;
    @JsonProperty("FixedDateEnd")
    @JsonFormat(pattern= "yyyy/MM/dd HH:mm:ss",timezone ="GMT+8" )
    private LocalDateTime fixedDateEnd;
    @JsonProperty("GroupID")
    private long groupID;
    @JsonProperty("GroupRuleID")
    private long groupRuleID;
    @JsonProperty("GroupRuleNo")
    private String groupRuleNo;
    @JsonProperty("LevelType")
    private int levelType;
    @JsonProperty("CreateLevelType")
    private int createLevelType;
    @JsonProperty("ShopID")
    private long shopID;

    public long getiD() {
        return iD;
    }

    public void setiD(long iD) {
        this.iD = iD;
    }

    public long getPlatformID() {
        return platformID;
    }

    public void setPlatformID(long platformID) {
        this.platformID = platformID;
    }

    public String getPlatformName() {
        return platformName;
    }

    public void setPlatformName(String platformName) {
        this.platformName = platformName;
    }

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public String getPlatformRuleNo() {
        return platformRuleNo;
    }

    public void setPlatformRuleNo(String platformRuleNo) {
        this.platformRuleNo = platformRuleNo;
    }

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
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

    public String getTypeName() {
        return typeName;
    }

    public void setTypeName(String typeName) {
        this.typeName = typeName;
    }

    public double getSingleCosts() {
        return singleCosts;
    }

    public void setSingleCosts(double singleCosts) {
        this.singleCosts = singleCosts;
    }

    public double getSubsidy() {
        return subsidy;
    }

    public void setSubsidy(double subsidy) {
        this.subsidy = subsidy;
    }

    public double getReduceMoney() {
        return reduceMoney;
    }

    public void setReduceMoney(double reduceMoney) {
        this.reduceMoney = reduceMoney;
    }

    public double getDeductible() {
        return deductible;
    }

    public void setDeductible(double deductible) {
        this.deductible = deductible;
    }

    public double getDiscountAmount() {
        return discountAmount;
    }

    public void setDiscountAmount(double discountAmount) {
        this.discountAmount = discountAmount;
    }

    public int getVerification() {
        return verification;
    }

    public void setVerification(int verification) {
        this.verification = verification;
    }

    public List<Integer> getShopIDList() {
        return shopIDList;
    }

    public void setShopIDList(List<Integer> shopIDList) {
        this.shopIDList = shopIDList;
    }

    public String getShopNameList() {
        return shopNameList;
    }

    public void setShopNameList(String shopNameList) {
        this.shopNameList = shopNameList;
    }

    public String getyXQ() {
        return yXQ;
    }

    public void setyXQ(String yXQ) {
        this.yXQ = yXQ;
    }

    public int getStoreCount() {
        return storeCount;
    }

    public void setStoreCount(int storeCount) {
        this.storeCount = storeCount;
    }

    public int getStoreOverCount() {
        return storeOverCount;
    }

    public void setStoreOverCount(int storeOverCount) {
        this.storeOverCount = storeOverCount;
    }

    public boolean isThirdVCode() {
        return isThirdVCode;
    }

    public void setThirdVCode(boolean thirdVCode) {
        isThirdVCode = thirdVCode;
    }

    public boolean isPwdForVerify() {
        return isPwdForVerify;
    }

    public void setPwdForVerify(boolean pwdForVerify) {
        isPwdForVerify = pwdForVerify;
    }

    public String getMallOrShopName() {
        return mallOrShopName;
    }

    public void setMallOrShopName(String mallOrShopName) {
        this.mallOrShopName = mallOrShopName;
    }

    public List<MallList> getJoinMallList() {
        return joinMallList;
    }

    public void setJoinMallList(List<MallList> joinMallList) {
        this.joinMallList = joinMallList;
    }

    public List<ShopList> getJoinShopList() {
        return joinShopList;
    }

    public void setJoinShopList(List<ShopList> joinShopList) {
        this.joinShopList = joinShopList;
    }

    public double getInsteadMoney() {
        return insteadMoney;
    }

    public void setInsteadMoney(double insteadMoney) {
        this.insteadMoney = insteadMoney;
    }

    public long getInsteadTime() {
        return insteadTime;
    }

    public void setInsteadTime(long insteadTime) {
        this.insteadTime = insteadTime;
    }

    public String getUpdateName() {
        return updateName;
    }

    public void setUpdateName(String updateName) {
        this.updateName = updateName;
    }

    @JsonFormat(pattern= "yyyy-MM-dd HH:mm:ss",timezone ="GMT+8" )
    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    @JsonFormat(pattern= "yyyy/MM/dd HH:mm:ss",timezone ="GMT+8" )
    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public int getIndateType() {
        return indateType;
    }

    public void setIndateType(int indateType) {
        this.indateType = indateType;
    }

    public LocalDateTime getFixedDateBegin() {
        return fixedDateBegin;
    }

    public void setFixedDateBegin(LocalDateTime fixedDateBegin) {
        this.fixedDateBegin = fixedDateBegin;
    }

    public LocalDateTime getFixedDateEnd() {
        return fixedDateEnd;
    }

    public void setFixedDateEnd(LocalDateTime fixedDateEnd) {
        this.fixedDateEnd = fixedDateEnd;
    }

    public long getGroupID() {
        return groupID;
    }

    public void setGroupID(long groupID) {
        this.groupID = groupID;
    }

    public long getGroupRuleID() {
        return groupRuleID;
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
        return shopID;
    }

    public void setShopID(long shopID) {
        this.shopID = shopID;
    }
    public static class MallList{

        @JsonProperty("ID")
        private long iD;
        @JsonProperty("Name")
        private String name;
        @JsonProperty("Logo")
        private String logo;

        public long getiD() {
            return iD;
        }

        public void setiD(long iD) {
            this.iD = iD;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public String getLogo() {
            return logo;
        }

        public void setLogo(String logo) {
            this.logo = logo;
        }
    }
    public static class ShopList {
        @JsonProperty("MallID")
        private long mallID;
        @JsonProperty("ID")
        private long iD;
        @JsonProperty("Name")
        private String name;
        @JsonProperty("Logo")
        private String logo;
        @JsonProperty("CompenScale")
        private double compenScale;
        public long getMallID() {
            return mallID;
        }
        public void setMallID(long mallID) {
            this.mallID = mallID;
        }
        public long getiD() {
            return iD;
        }
        public void setiD(long iD) {
            this.iD = iD;
        }
        public String getName() {
            return name;
        }
        public void setName(String name) {
            this.name = name;
        }
        public String getLogo() {
            return logo;
        }
        public void setLogo(String logo) {
            this.logo = logo;
        }
        public double getCompenScale() {
            return compenScale;
        }
        public void setCompenScale(double compenScale) {
            this.compenScale = compenScale;
        }
    }

}

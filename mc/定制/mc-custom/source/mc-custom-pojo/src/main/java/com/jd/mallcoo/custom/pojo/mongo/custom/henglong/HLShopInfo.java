package com.jd.mallcoo.custom.pojo.mongo.custom.henglong;

import com.jd.mallcoo.custom.pojo.mongo.base.ActivityInfo;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ProductInfo;
import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfo;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 商户详情
 */
@Document(collection = "HLShopInfo")
public class HLShopInfo extends BaseMallIdEntity {

    /**
     * 商户编码
     */
    @Field(value = "ShopInfoNo")
    private String shopInfoNo;

    /**
     * 商户ID
     */
    @Field(value = "ShopID")
    private Long shopID;

    /**
     * 商户名称
     */
    @Field(value = "ShopName")
    private String shopName;

    /**
     * 商户拼音
     */
    @Field(value = "ShopPinYin")
    private String shopPinYin;

    @Field(value = "Initial")
    private String initial;

    /**
     * 商户自定义编号
     */
    @Field(value = "ShopCode")
    private String shopCode;

    //
    // 摘要:
    //     街区ID
    @Field(value = "BlockID")
    private Integer blockID;
    /**
     * 街区名称
     */
    @Field(value = "BlockName")
    private String blockName;

    //
    // 摘要:
    //     楼层系统id
    @Field(value = "FloorID")
    private Integer floorID;
    //
    // 摘要:
    //     所在楼层
    @Field(value = "FloorName")
    private String floorName;

    //
    // 摘要:
    //     铺位号
    @Field(value = "DoorNo")
    private String doorNo ;

    //
    // 摘要:
    //     商铺和楼层多对多关系列表
    @Field(value = "ShopFloorList")
    private List<ShopFloor> shopFloorList;

    /**
     * 积分兑换比例
     */
    @Field(value = "PointsRatio")
    private Integer pointsRatio;

    //
    // 摘要:
    //     营业时间
    @Field(value = "BusinessHours")
    private String businessHours;
    //
    // 摘要:
    //     商户电话列表
    @Field(value = "TelPhoneList")
    private List<String> telPhoneList;
    //
    // 摘要:
    //     业态ID 一级
    @Field(value = "CommercialTypeID")
    private int commercialTypeID;
    //
    // 摘要:
    //     业态名称 一级
    @Field(value = "CommercialTypeName")
    private String commercialTypeName;
    //
    // 摘要:
    //     业态ID 二级
    @Field(value = "SubCommercialTypeID")
    private int subCommercialTypeID;
    //
    // 摘要:
    //     业态名称 二级
    @Field(value = "SubCommercialTypeName")
    private String subCommercialTypeName;
    /**
     * 主题业态ID 三级
     */
    @Field(value = "ThemeCommercialTypeID")
    private int themeCommercialTypeID;
    /**
     * 主题业态 三级
     */
    @Field(value = "ThemeCommercialTypeName")
    private String themeCommercialTypeName;

    /**
     * 主题ID
     */
    @Field(value = "ShopThemeID")
    private int shopThemeID;
    /**
     * 主题名称
     */
    @Field(value = "ShopThemeName")
    private String shopThemeName;

    /**
     * 图例 / 存入图例ID
     */
    @Field(value = "LegendList")
    private List<Integer> legendList;

    /**
     * 分类标签
     */
    @Field(value = "CategoryTagList")
    private List<Integer> categoryTagList;

    //
    // 摘要:
    //     简介
    @Field(value = "Desc")
    private String desc;
    //
    // 摘要:
    //     Logo
    @Field(value = "Logo")
    private String logo;

    /**
     * 商户Banner图
     */
    @Field(value = "BannerList")
    private List<String> bannerList;

    /**
     * 关联商户 推荐商户
     */
    @Field(value = "RecommendShopList")
    private List<ShopInfo> recommendShopList;

    /**
     * 关联活动 推荐活动
     */
    @Field(value = "RecommendActivityList")
    private List<ActivityInfo> recommendActivityList;

    /**
     * 关联菜品 推荐菜品
     */
    @Field(value = "RecommendDishes")
    private List<ProductInfo> recommendDishes;

    /**
     * 新增：0：异常
     * 状态 值为1表示启用，值为2表示停用
     */
    @Field(value = "Status")
    private Integer status;

    /**
     * 下架：1
     * 上架：0/ null
     */
    @Field(value = "HiddenStatus")
    private Integer hiddenStatus;

    /**
     * 数据同步状态
     * 1-正常：MP商户列表、CRM系统数据创建/更新同步均成功
     * 2-MP创建失败：MP商户列表创建/更新同步失败（MP失败则不继续向CRM创建）
     * 3-更新失败：MP更新失败
     * 说明：记录状态以创建失败为主状态（即当MP创建成功，CRM创建失败后重新保存时，如MP更新成功但CRM创建失败，则记录为CRM创建失败）；
     * 仅当MP及CRM均创建成功，但有保存出现更新失败时才记录“更新失败”
     */
    @Field(value = "SyncStatus")
    private Integer syncStatus;

    /**
     * 数据同步状态
     * 新增：0：未同步
     * 1-正常：MP商户列表、CRM系统数据创建/更新同步均成功
     * 2-CRM同步失败：CRM系统创建
     * // 3-更新失败：MP或CRM任一更新失败
     * 说明：记录状态以创建失败为主状态（即当MP创建成功，CRM创建失败后重新保存时，如MP更新成功但CRM创建失败，则记录为CRM创建失败）；
     * 仅当MP及CRM均创建成功，但有保存出现更新失败时才记录“更新失败”
     */
    @Field(value = "CrmSyncStatus")
    private Integer crmSyncStatus;

    /**
     * 当前 ShopID 是否已向 CRM 创建商户
     */
//    @Field(value = "HasCreateTenant")
//    private Boolean hasCreateTenant;

    /**
     * 权重
     */
    @Field(value = "Rank")
    private Integer rank;
    /**
     * 客户类型
     */
    @Field(value = "CustomerType")
    private Integer customerType;
    /**
     * 客户编号 MP : ShopID
     */
    @Field(value = "AccountNumber")
    private String accountNumber;
    /**
     * 客户名称
     */
    @Field(value = "StoreName")
    private String storeName;
//    /**
//     * 商户名称 ShopName
//     */
//    @Field(value = "TenantName")
//    private String tenantName;
    /**
     * 商户英文名称
     */
    @Field(value = "TenantNameEN")
    private String tenantNameEN;
    /**
     * 商户简体名称
     */
    @Field(value = "TenantNameCH")
    private String tenantNameCH;
    /**
     * 商户繁体名称
     */
    @Field(value = "TenantNameCHT")
    private String tenantNameCHT;
//    /**
//     * 商户名称拼音 PinYin
//     */
//    @Field(value = "TenantNameP")
//    private String tenantNameP;
    /**
     * 商户类型
     */
    @Field(value = "StoreType")
    private Integer storeType;
    /**
     * 品牌类别
     */
    @Field(value = "BrandCategory")
    private Integer brandCategory;
//    /**
//     * 状态
//     */
//    @Field(value = "StatusCode")
//    private Integer statusCode;
    /**
     * 使用SmartPos小票商户
     */
    @Field(value = "IsSmartPosTenant")
    private Integer isSmartPosTenant;
    /**
     * 允许拍照上传商户
     */
    @Field(value = "IsMallcooTenant")
    private Integer isMallcooTenant;
//    /**
//     * 楼层
//     */
//    @Field(value = "Floor")
//    private String floor;
//    /**
//     * 门牌号
//     */
//    @Field(value = "HouseNumber")
//    private String houseNumber;
    /**
     * 是否复式
     */
    @Field(value = "WhetherLoft")
    private Integer whetherLoft;
//    /**
//     * 联系电话
//     */
//    @Field(value = "AddressPhone")
//    private String addressPhone;
    /**
     * 是否参与活动
     */
    @Field(value = "WhetherParticipateInTheActivity")
    private Integer whetherParticipateInTheActivity;
    /**
     * 最大积分
     */
    @Field(value = "MaxPoint")
    private Double maxPoint;
    /**
     * (x)元/1积分
     */
    @Field(value = "PerPointMoney")
    private Double perPointMoney;
//    /**
//     * (X)积分/元
//     */
//    @Field(value = "AccountPointExchange")
//    private Double accountPointExchange;
    /**
     * 备注
     */
    @Field(value = "Description")
    private String description;
    /**
     * 传真
     */
    @Field(value = "Fax")
    private String fax;
    /**
     * 母公司
     */
    @Field(value = "ParentCompany")
    private String parentCompany;
    /**
     * 网站
     */
    @Field(value = "WebSiteUrl")
    private String webSiteUrl;
    /**
     * 客户英文名称
     */
    @Field(value = "AccountEnglish")
    private String accountEnglish;
    /**
     * 电话
     */
    @Field(value = "Telephone")
    private String telephone;

    /**
     * 卡优惠
     */
    @Field(value = "CardOffer")
    private String cardOffer;

    /**
     * 商户别名
     */
    @Field(value = "SecondaryName")
    private String secondaryName;

    public Integer getHiddenStatus() {
        return hiddenStatus;
    }

    public void setHiddenStatus(Integer hiddenStatus) {
        this.hiddenStatus = hiddenStatus;
    }

    public String getShopInfoNo() {
        return shopInfoNo;
    }

    public void setShopInfoNo(String shopInfoNo) {
        this.shopInfoNo = shopInfoNo;
    }

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getShopPinYin() {
        return shopPinYin;
    }

    public void setShopPinYin(String shopPinYin) {
        this.shopPinYin = shopPinYin;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public Integer getBlockID() {
        return blockID;
    }

    public void setBlockID(Integer blockID) {
        this.blockID = blockID;
    }

    public void setFloorID(Integer floorID) {
        this.floorID = floorID;
    }

    public Integer getFloorID() {
        return floorID;
    }

    public String getBlockName() {
        return blockName;
    }

    public void setBlockName(String blockName) {
        this.blockName = blockName;
    }

    public String getFloorName() {
        return floorName;
    }

    public void setFloorName(String floorName) {
        this.floorName = floorName;
    }

    public List<ShopFloor> getShopFloorList() {
        return shopFloorList;
    }

    public void setShopFloorList(List<ShopFloor> shopFloorList) {
        this.shopFloorList = shopFloorList;
    }

    public Integer getPointsRatio() {
        return pointsRatio;
    }

    public void setPointsRatio(Integer pointsRatio) {
        this.pointsRatio = pointsRatio;
    }

    public String getBusinessHours() {
        return businessHours;
    }

    public void setBusinessHours(String businessHours) {
        this.businessHours = businessHours;
    }

    public List<String> getTelPhoneList() {
        return telPhoneList;
    }

    public void setTelPhoneList(List<String> telPhoneList) {
        this.telPhoneList = telPhoneList;
    }

    public int getCommercialTypeID() {
        return commercialTypeID;
    }

    public void setCommercialTypeID(int commercialTypeID) {
        this.commercialTypeID = commercialTypeID;
    }

    public String getCommercialTypeName() {
        return commercialTypeName;
    }

    public void setCommercialTypeName(String commercialTypeName) {
        this.commercialTypeName = commercialTypeName;
    }

    public int getSubCommercialTypeID() {
        return subCommercialTypeID;
    }

    public void setSubCommercialTypeID(int subCommercialTypeID) {
        this.subCommercialTypeID = subCommercialTypeID;
    }

    public String getSubCommercialTypeName() {
        return subCommercialTypeName;
    }

    public void setSubCommercialTypeName(String subCommercialTypeName) {
        this.subCommercialTypeName = subCommercialTypeName;
    }

    public int getThemeCommercialTypeID() {
        return themeCommercialTypeID;
    }

    public void setThemeCommercialTypeID(int themeCommercialTypeID) {
        this.themeCommercialTypeID = themeCommercialTypeID;
    }

    public String getThemeCommercialTypeName() {
        return themeCommercialTypeName;
    }

    public void setThemeCommercialTypeName(String themeCommercialTypeName) {
        this.themeCommercialTypeName = themeCommercialTypeName;
    }

    public int getShopThemeID() {
        return shopThemeID;
    }

    public void setShopThemeID(int shopThemeID) {
        this.shopThemeID = shopThemeID;
    }

    public String getShopThemeName() {
        return shopThemeName;
    }

    public void setShopThemeName(String shopThemeName) {
        this.shopThemeName = shopThemeName;
    }

    public List<Integer> getLegendList() {
        return legendList;
    }

    public void setLegendList(List<Integer> legendList) {
        this.legendList = legendList;
    }

    public List<Integer> getCategoryTagList() {
        return categoryTagList;
    }

    public void setCategoryTagList(List<Integer> categoryTagList) {
        this.categoryTagList = categoryTagList;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getLogo() {
        return logo;
    }

    public void setLogo(String logo) {
        this.logo = logo;
    }

    public List<String> getBannerList() {
        return bannerList;
    }

    public void setBannerList(List<String> bannerList) {
        this.bannerList = bannerList;
    }

    public List<ShopInfo> getRecommendShopList() {
        return recommendShopList;
    }

    public void setRecommendShopList(List<ShopInfo> recommendShopList) {
        this.recommendShopList = recommendShopList;
    }

    public List<ActivityInfo> getRecommendActivityList() {
        return recommendActivityList;
    }

    public void setRecommendActivityList(List<ActivityInfo> recommendActivityList) {
        this.recommendActivityList = recommendActivityList;
    }

    public List<ProductInfo> getRecommendDishes() {
        return recommendDishes;
    }

    public void setRecommendDishes(List<ProductInfo> recommendDishes) {
        this.recommendDishes = recommendDishes;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getRank() {
        return rank;
    }

    public void setRank(Integer rank) {
        this.rank = rank;
    }

    public String getDoorNo() {
        return doorNo;
    }

    public void setDoorNo(String doorNo) {
        this.doorNo = doorNo;
    }

    public String getInitial() {
        return initial;
    }

    public void setInitial(String initial) {
        this.initial = initial;
    }

    public Integer getCustomerType() {
        return customerType;
    }

    public void setCustomerType(Integer customerType) {
        this.customerType = customerType;
    }

    public String getAccountNumber() {
        return accountNumber;
    }

    public void setAccountNumber(String accountNumber) {
        this.accountNumber = accountNumber;
    }

    public String getStoreName() {
        return storeName;
    }

    public void setStoreName(String storeName) {
        this.storeName = storeName;
    }

    public String getTenantNameEN() {
        return tenantNameEN;
    }

    public void setTenantNameEN(String tenantNameEN) {
        this.tenantNameEN = tenantNameEN;
    }

    public String getTenantNameCH() {
        return tenantNameCH;
    }

    public void setTenantNameCH(String tenantNameCH) {
        this.tenantNameCH = tenantNameCH;
    }

    public String getTenantNameCHT() {
        return tenantNameCHT;
    }

    public void setTenantNameCHT(String tenantNameCHT) {
        this.tenantNameCHT = tenantNameCHT;
    }

    public Integer getStoreType() {
        return storeType;
    }

    public void setStoreType(Integer storeType) {
        this.storeType = storeType;
    }

    public Integer getBrandCategory() {
        return brandCategory;
    }

    public void setBrandCategory(Integer brandCategory) {
        this.brandCategory = brandCategory;
    }

    public Integer getIsSmartPosTenant() {
        return isSmartPosTenant;
    }

    public void setIsSmartPosTenant(Integer isSmartPosTenant) {
        this.isSmartPosTenant = isSmartPosTenant;
    }

    public Integer getIsMallcooTenant() {
        return isMallcooTenant;
    }

    public void setIsMallcooTenant(Integer isMallcooTenant) {
        this.isMallcooTenant = isMallcooTenant;
    }

    public Integer getWhetherLoft() {
        return whetherLoft;
    }

    public void setWhetherLoft(Integer whetherLoft) {
        this.whetherLoft = whetherLoft;
    }

    public Integer getWhetherParticipateInTheActivity() {
        return whetherParticipateInTheActivity;
    }

    public void setWhetherParticipateInTheActivity(Integer whetherParticipateInTheActivity) {
        this.whetherParticipateInTheActivity = whetherParticipateInTheActivity;
    }

    public Double getMaxPoint() {
        return maxPoint;
    }

    public void setMaxPoint(Double maxPoint) {
        this.maxPoint = maxPoint;
    }

    public Double getPerPointMoney() {
        return perPointMoney;
    }

    public void setPerPointMoney(Double perPointMoney) {
        this.perPointMoney = perPointMoney;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public String getFax() {
        return fax;
    }

    public void setFax(String fax) {
        this.fax = fax;
    }

    public String getParentCompany() {
        return parentCompany;
    }

    public void setParentCompany(String parentCompany) {
        this.parentCompany = parentCompany;
    }

    public String getWebSiteUrl() {
        return webSiteUrl;
    }

    public void setWebSiteUrl(String webSiteUrl) {
        this.webSiteUrl = webSiteUrl;
    }

    public String getAccountEnglish() {
        return accountEnglish;
    }

    public void setAccountEnglish(String accountEnglish) {
        this.accountEnglish = accountEnglish;
    }

    public String getTelephone() {
        return telephone;
    }

    public void setTelephone(String telephone) {
        this.telephone = telephone;
    }

    public Integer getSyncStatus() {
        return syncStatus;
    }

    public void setSyncStatus(Integer syncStatus) {
        this.syncStatus = syncStatus;
    }

    public Integer getCrmSyncStatus() {
        return crmSyncStatus;
    }

    public void setCrmSyncStatus(Integer crmSyncStatus) {
        this.crmSyncStatus = crmSyncStatus;
    }

//    public Boolean getHasCreateTenant() {
//        return hasCreateTenant;
//    }
//
//    public void setHasCreateTenant(Boolean hasCreateTenant) {
//        this.hasCreateTenant = hasCreateTenant;
//    }

    public String getCardOffer() {
        return cardOffer;
    }

    public void setCardOffer(String cardOffer) {
        this.cardOffer = cardOffer;
    }

    public String getSecondaryName() {
        return secondaryName;
    }

    public void setSecondaryName(String secondaryName) {
        this.secondaryName = secondaryName;
    }

    public static class ShopFloor {
        @Field(value = "FloorID")
        private Integer floorID;

        @Field(value = "FloorName")
        private String floorName;

        @Field(value = "DoorNo")
        private String doorNo;

        public Integer getFloorID() {
            return floorID;
        }

        public void setFloorID(Integer floorID) {
            this.floorID = floorID;
        }

        public String getFloorName() {
            return floorName;
        }

        public void setFloorName(String floorName) {
            this.floorName = floorName;
        }

        public String getDoorNo() {
            return doorNo;
        }

        public void setDoorNo(String doorNo) {
            this.doorNo = doorNo;
        }
    }


}

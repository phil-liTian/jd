package com.jd.mallcoo.custom.mp.contract.response.henglong;

import com.jd.mallcoo.custom.mp.contract.base.ShopInfoV2;
import com.jd.mallcoo.custom.mp.contract.dto.community.ActivityInfoDto;
import com.jd.mallcoo.custom.mp.contract.dto.community.ProductInfoDto;
import com.jd.mallcoo.custom.mp.contract.dto.community.ShopFloorDto;
import com.jd.mallcoo.custom.mp.contract.dto.community.ShopInfoDto;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class GetShopDetailRes extends GetShopListRes {

    /**
     * 商户编码
     */
    @ApiModelProperty(value = "ShopInfoNo")
    private String shopInfoNo;

    /**
     * 商户拼音
     */
    @ApiModelProperty(value = "ShopPinYin")
    private String shopPinYin;

    //
    // 摘要:
    //     街区ID
    @ApiModelProperty(value = "BlockID")
    private Integer blockID;
    /**
     * 街区名称
     */
    @ApiModelProperty(value = "BlockName")
    private String blockName;

    //
    // 摘要:
    //     楼层系统id
    @ApiModelProperty(value = "FloorID")
    private Integer floorID;
    //
    // 摘要:
    //     所在楼层
    @ApiModelProperty(value = "FloorName")
    private String floorName;

    //
    // 摘要:
    //     铺位号
    @ApiModelProperty(value = "DoorNo")
    private String doorNo ;

    //
    // 摘要:
    //     商铺和楼层多对多关系列表
    @ApiModelProperty(value = "ShopFloorList")
    private List<ShopFloorDto> shopFloorList;

    /**
     * 积分兑换比例
     */
    @ApiModelProperty(value = "PointsRatio")
    private Integer pointsRatio;

    //
    // 摘要:
    //     营业时间
    @ApiModelProperty(value = "BusinessHours")
    private String businessHours;
    //
    // 摘要:
    //     商户电话列表
    @ApiModelProperty(value = "TelPhoneList")
    private List<String> telPhoneList;


    /**
     * 图例 / 存入图例ID
     */
    @ApiModelProperty(value = "LegendList")
    private List<Integer> legendList;

    /**
     * 分类标签
     */
    @ApiModelProperty(value = "CategoryTagList")
    private List<Integer> categoryTagList;

    //
    // 摘要:
    //     简介
    @ApiModelProperty(value = "Desc")
    private String desc;
    //
    // 摘要:
    //     Logo
    @ApiModelProperty(value = "Logo")
    private String logo;

    /**
     * 商户Banner图
     */
    @ApiModelProperty(value = "BannerList")
    private List<String> bannerList;

    /**
     * 关联商户 推荐商户
     */
    @ApiModelProperty(value = "RecommendShopList")
    private List<ShopInfoV2> recommendShopList;

    /**
     * 关联活动 推荐活动
     */
    @ApiModelProperty(value = "RecommendActivityList")
    private List<ActivityInfoDto> recommendActivityList;

    /**
     * 关联菜品 推荐菜品
     */
    @ApiModelProperty(value = "RecommendDishes")
    private List<ProductInfoDto> recommendDishes;

    /**
     * 状态 值为1表示启用，值为2表示停用
     */
    @ApiModelProperty(value = "Status")
    private Integer status;

    /**
     * 数据同步状态
     * 1-正常：MP商户列表、CRM系统数据创建/更新同步均成功
     * 2-MP创建失败：MP商户列表创建/更新同步失败（MP失败则不继续向CRM创建）
     * 3-更新失败：MP更新失败
     * 说明：记录状态以创建失败为主状态（即当MP创建成功，CRM创建失败后重新保存时，如MP更新成功但CRM创建失败，则记录为CRM创建失败）；
     * 仅当MP及CRM均创建成功，但有保存出现更新失败时才记录“更新失败”
     */
    @ApiModelProperty(value = "SyncStatus")
    private Integer syncStatus;

    /**
     * 数据同步状态
     * 1-正常：MP商户列表、CRM系统数据创建/更新同步均成功
     * 2-CRM创建失败：CRM系统创建
     * 3-更新失败：MP或CRM任一更新失败
     * 说明：记录状态以创建失败为主状态（即当MP创建成功，CRM创建失败后重新保存时，如MP更新成功但CRM创建失败，则记录为CRM创建失败）；
     * 仅当MP及CRM均创建成功，但有保存出现更新失败时才记录“更新失败”
     */
    @ApiModelProperty(value = "CrmSyncStatus")
    private Integer crmSyncStatus;

    /**
     * 当前 ShopID 是否已向 CRM 创建商户
     */
    @ApiModelProperty(value = "HasCreateTenant")
    private Boolean hasCreateTenant;

    /**
     * 客户类型
     */
    @ApiModelProperty(value = "CustomerType")
    private Integer customerType;
    /**
     * 客户编号 MP : ShopID
     */
    @ApiModelProperty(value = "AccountNumber")
    private String accountNumber;
    /**
     * 客户名称
     */
    @ApiModelProperty(value = "StoreName")
    private String storeName;

    /**
     * 商户英文名称
     */
    @ApiModelProperty(value = "TenantNameEN")
    private String tenantNameEN;
    /**
     * 商户简体名称
     */
    @ApiModelProperty(value = "TenantNameCH")
    private String tenantNameCH;
    /**
     * 商户繁体名称
     */
    @ApiModelProperty(value = "TenantNameCHT")
    private String tenantNameCHT;

    /**
     * 商户类型
     */
    @ApiModelProperty(value = "StoreType")
    private Integer storeType;
    /**
     * 品牌类别
     */
    @ApiModelProperty(value = "BrandCategory")
    private Integer brandCategory;

    /**
     * 使用SmartPos小票商户
     */
    @ApiModelProperty(value = "IsSmartPosTenant")
    private Integer isSmartPosTenant;
    /**
     * 允许拍照上传商户
     */
    @ApiModelProperty(value = "IsMallcooTenant")
    private Integer isMallcooTenant;

    /**
     * 是否复式
     */
    @ApiModelProperty(value = "WhetherLoft")
    private Integer whetherLoft;

    /**
     * 是否参与活动
     */
    @ApiModelProperty(value = "WhetherParticipateInTheActivity")
    private Integer whetherParticipateInTheActivity;
    /**
     * 最大积分
     */
    @ApiModelProperty(value = "MaxPoint")
    private Double maxPoint;
    /**
     * (x)元/1积分
     */
    @ApiModelProperty(value = "PerPointMoney")
    private Double perPointMoney;

    /**
     * 备注
     */
    @ApiModelProperty(value = "Description")
    private String description;
    /**
     * 传真
     */
    @ApiModelProperty(value = "Fax")
    private String fax;
    /**
     * 母公司
     */
    @ApiModelProperty(value = "ParentCompany")
    private String parentCompany;
    /**
     * 网站
     */
    @ApiModelProperty(value = "WebSiteUrl")
    private String webSiteUrl;
    /**
     * 客户英文名称
     */
    @ApiModelProperty(value = "AccountEnglish")
    private String accountEnglish;
    /**
     * 电话
     */
    @ApiModelProperty(value = "Telephone")
    private String telephone;

    /**
     * 卡优惠
     */
    @ApiModelProperty(value = "CardOffer")
    private String cardOffer;

    /**
     * 商户别名
     */
    @ApiModelProperty(value = "SecondaryName")
    private String secondaryName;


    public String getShopInfoNo() {
        return shopInfoNo;
    }

    public void setShopInfoNo(String shopInfoNo) {
        this.shopInfoNo = shopInfoNo;
    }

    public String getShopPinYin() {
        return shopPinYin;
    }

    public void setShopPinYin(String shopPinYin) {
        this.shopPinYin = shopPinYin;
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

    public String getDoorNo() {
        return doorNo;
    }

    public void setDoorNo(String doorNo) {
        this.doorNo = doorNo;
    }

    public List<ShopFloorDto> getShopFloorList() {
        return shopFloorList;
    }

    public void setShopFloorList(List<ShopFloorDto> shopFloorList) {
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

    public List<ShopInfoV2> getRecommendShopList() {
        return recommendShopList;
    }

    public void setRecommendShopList(List<ShopInfoV2> recommendShopList) {
        this.recommendShopList = recommendShopList;
    }

    public List<ActivityInfoDto> getRecommendActivityList() {
        return recommendActivityList;
    }

    public void setRecommendActivityList(List<ActivityInfoDto> recommendActivityList) {
        this.recommendActivityList = recommendActivityList;
    }

    public List<ProductInfoDto> getRecommendDishes() {
        return recommendDishes;
    }

    public void setRecommendDishes(List<ProductInfoDto> recommendDishes) {
        this.recommendDishes = recommendDishes;
    }

    @Override
    public Integer getStatus() {
        return status;
    }

    @Override
    public void setStatus(Integer status) {
        this.status = status;
    }

    @Override
    public Integer getSyncStatus() {
        return syncStatus;
    }

    @Override
    public void setSyncStatus(Integer syncStatus) {
        this.syncStatus = syncStatus;
    }

    @Override
    public Integer getCrmSyncStatus() {
        return crmSyncStatus;
    }

    @Override
    public void setCrmSyncStatus(Integer crmSyncStatus) {
        this.crmSyncStatus = crmSyncStatus;
    }

    public Boolean getHasCreateTenant() {
        return hasCreateTenant;
    }

    public void setHasCreateTenant(Boolean hasCreateTenant) {
        this.hasCreateTenant = hasCreateTenant;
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
}

package com.jd.mallcoo.custom.mp.contract.request.henglong;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.ShopInfoV2;
import com.jd.mallcoo.custom.mp.contract.dto.community.ActivityInfoDto;
import com.jd.mallcoo.custom.mp.contract.dto.community.ProductInfoDto;
import com.jd.mallcoo.custom.mp.contract.dto.community.ShopFloorDto;
import com.jd.mallcoo.custom.mp.contract.dto.community.ShopInfoDto;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class UpdateShopInfoRequest extends BaseMallIDRequest {

    /*ID*/
    @ApiModelProperty(value = "ID")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    /**
     * 商户编码
     */
    @ApiModelProperty(value = "商户编码")
    private String shopInfoNo;

    /**
     * 商户ID
     */
    @ApiModelProperty(value = "商户ID")
    private Long shopID;

    /**
     * 商户名称
     */
    @ApiModelProperty(value = "商户名称")
    private String shopName;

    /**
     * 商户拼音
     */
    @ApiModelProperty(value = "商户拼音")
    private String shopPinYin;

    /**
     * 首字母
     */
    @ApiModelProperty(value = "首字母")
    private String initial;


    /**
     * 商户自定义编号
     */
    @ApiModelProperty(value = "商户自定义编号")
    private String shopCode;

    //
    // 摘要:
    //     街区ID
    @ApiModelProperty(value = "街区ID")
    private Integer blockID;
    /**
     * 街区名称
     */
    @ApiModelProperty(value = "街区名称")
    private String blockName;

    //
    // 摘要:
    //     楼层系统id
    @ApiModelProperty(value = "楼层系统id")
    private Integer floorID;

    //
    // 摘要:
    //     所在楼层
    @ApiModelProperty(value = "所在楼层")
    private String floorName;

    //
    // 摘要:
    //     铺位号
    @ApiModelProperty(value = "铺位号")
    private String doorNo ;

    //
    // 摘要:
    //     商铺和楼层多对多关系列表
    @ApiModelProperty(value = "商铺和楼层多对多关系列表")
    private List<ShopFloorDto> shopFloorList;

    /**
     * 积分兑换比例
     */
    @ApiModelProperty(value = "积分兑换比例")
    private Integer pointsRatio;

    //
    // 摘要:
    //     营业时间
    @ApiModelProperty(value = "营业时间")
    private String businessHours;
    //
    // 摘要:
    //     商户电话列表
    @ApiModelProperty(value = "商户电话列表")
    private List<String> telPhoneList;
    //
    // 摘要:
    //     业态ID 一级
    @ApiModelProperty(value = "业态ID")
    private int commercialTypeID;
    //
    // 摘要:
    //     业态名称 一级
    @ApiModelProperty(value = "业态名称")
    private String commercialTypeName;
    //
    // 摘要:
    //     业态ID 二级
    @ApiModelProperty(value = "业态ID")
    private int subCommercialTypeID;
    //
    // 摘要:
    //     业态名称 二级
    @ApiModelProperty(value = "业态名称")
    private String subCommercialTypeName;
    /**
     * 主题业态ID 三级
     */
    @ApiModelProperty(value = "主题业态ID")
    private int themeCommercialTypeID;
    /**
     * 主题业态 三级
     */
    @ApiModelProperty(value = "主题业态")
    private String themeCommercialTypeName;

    /**
     * 主题ID
     */
    @ApiModelProperty(value = "主题名称ID")
    private int shopThemeID;
    /**
     * 主题名称
     */
    @ApiModelProperty(value = "主题名称")
    private String shopThemeName;

    /**
     * 图例 / 存入图例ID
     */
    @ApiModelProperty(value = "图例")
    private List<Integer> legendList;

    /**
     * 分类标签
     */
    @ApiModelProperty(value = "分类标签")
    private List<Integer> categoryTagList;

    //
    // 摘要:
    //     简介
    @ApiModelProperty(value = "简介")
    private String desc;
    //
    // 摘要:
    //     Logo
    @ApiModelProperty(value = "Logo")
    private String logo;

    /**
     * 商户Banner图
     */
    @ApiModelProperty(value = "商户详情轮播图")
    private List<String> bannerList;

    /**
     * 关联商户 推荐商户
     */
    @ApiModelProperty(value = "推荐商户")
    private List<ShopInfoV2> recommendShopList;

    /**
     * 关联活动 推荐活动
     */
    @ApiModelProperty(value = "推荐活动")
    private List<ActivityInfoDto> recommendActivityList;

    /**
     * 关联菜品 推荐菜品
     */
    @ApiModelProperty(value = "推荐菜品")
    private List<ProductInfoDto> recommendDishes;

    /**
     * 状态 值为1表示启用，值为2表示停用
     */
    @ApiModelProperty(value = "状态 值为1表示启用，值为2表示停用")
    private Integer status;

    @ApiModelProperty(value = "上下架状态 值为1表示下架，值为0表示上架")
    private Integer hiddenStatus;

    /**
     * 权重
     */
    @ApiModelProperty(value = "Rank")
    private Integer rank;

    private Integer customerType;
    private String accountNumber;
    private String storeName;

    private String tenantNameEN;
    private String tenantNameCH;
    private String tenantNameCHT;
    private Integer storeType;
    private Integer brandCategory;

    private Integer isSmartPosTenant;
    private Integer isMallcooTenant;
    private Integer whetherLoft;
    private Integer whetherParticipateInTheActivity;
    private Double maxPoint;
    private Double perPointMoney;
    private String description;

    //客户类型为“集团”是显示配置
    private String fax;
    private String parentCompany;
    private String webSiteUrl;
    private String accountEnglish;
    private String telephone; //

    /**
     * 卡优惠
     */
    @ApiModelProperty(value = "卡优惠")
    private String cardOffer;

    /**
     * 商户别名
     */
    @ApiModelProperty(value = "商户别名")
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

    public String getInitial() {
        return initial;
    }

    public void setInitial(String initial) {
        this.initial = initial;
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

    public Integer getFloorID() {
        return floorID;
    }

    public void setFloorID(Integer floorID) {
        this.floorID = floorID;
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

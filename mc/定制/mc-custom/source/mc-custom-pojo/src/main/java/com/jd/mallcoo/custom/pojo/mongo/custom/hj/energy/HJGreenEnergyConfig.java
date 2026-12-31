package com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfo;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 绿能基础配置
 */
@Document(collection = "HJGreenEnergyConfig")
public class HJGreenEnergyConfig extends BaseMallIdEntity {

    /**
     * 首页Banner
     */
    @Field(value = "HomeBanners")
    private List<BannerItemModel> homeBanners;

    /**
     * 个人中心Banner
     */
    @Field(value = "CenterBanners")
    private List<BannerItemModel> centerBanners;

    /**
     * 遮罩广告 ADBanner
     */
    @Field(value = "ADBanners")
    private List<BannerItemModel> adBanners;

    /**
     * 皮肤
     * EnergySkinTypeEnum
     */
    @Field(value = "EnergySkinType")
    private Integer energySkinType;

    /**
     * 种子
     */
    @Field(value = "SeedImage")
    private String seedImage;

    /**
     * 树苗
     */
    @Field(value = "SaplingImage")
    private String saplingImage;

    /**
     * 大树
     */
    @Field(value = "TreeImage")
    private String treeImage;

    /**
     * 全局分享配置
     */
    @Field(value = "ShareImage")
    private String shareImage;
    @Field(value = "ShareTitle")
    private String shareTitle;
    @Field(value = "ShareContent")
    private String shareContent;

    /**
     * 活动攻略
     */
    @Field(value = "ActivityGuide")
    private String activityGuide;


    /**
     * 树苗 所需能量
     */
    @Field(value = "SaplingEnergy")
    private Integer saplingEnergy;

    /**
     * 大树 所需能量
     */
    @Field(value = "TreeEnergy")
    private Integer treeEnergy;

    /**
     * 能量有效期(天)
     */
    @Field(value = "EnergyLife")
    private Integer energyLife;

    /**
     * 过期提醒时效(小时)
     */
    @Field(value = "ExpirationReminder")
    private Integer expirationReminder;

    /**
     * 任务活跃提醒
     */
    @Field(value = "TaskActiveReminder")
    private Integer taskActiveReminder;

    /**
     * 单位积分
     */
    @Field(value = "UnitBonus")
    private Integer unitBonus;

    /**
     * 单位能量
     */
    @Field(value = "UnitEnergy")
    private Integer unitEnergy;

    /**
     * 树苗兑换所需值
     */
    @Field(value = "SaplingRedemption")
    private Integer saplingRedemption;

    /**
     * 拍照商户配置
     */
    @Field(value = "PhotoShopList")
    private List<ShopInfo> photoShopList;

    /**
     * 积分商户配置
     */
    @Field(value = "BonusShopList")
    private List<ShopInfo> bonusShopList;

    /**
     * GPS 半径范围
     */
    @Field(value = "GPSRadius")
    private Integer gpsRadius;

    /**
     * 绿能清零规则配置
     */
    @Field(value = "ClearRule")
    private EnergyClearRuleModel clearRule;



    /**
     * 公益金 单位能量
     */
    @Field(value = "UnitFundEnergy")
    private Integer unitFundEnergy;

    /**
     * 公益金 单位金额
     */
    @Field(value = "UnitFund")
    private Integer unitFund;

    /**
     * 公益金 说明
     */
    @Field(value = "FundDes")
    private String fundDes;

    /**
     * 排行榜 说明
     */
    @Field(value = "RankDes")
    private String rankDes;


    /**
     * 树苗及奖励配置
     */
    @Field(value = "TreeSaplingModelList")
    private List<TreeSaplingModel> treeSaplingModelList;

    public List<TreeSaplingModel> getTreeSaplingModelList() {
        return treeSaplingModelList;
    }

    public void setTreeSaplingModelList(List<TreeSaplingModel> treeSaplingModelList) {
        this.treeSaplingModelList = treeSaplingModelList;
    }

    public String getRankDes() {
        return rankDes;
    }

    public void setRankDes(String rankDes) {
        this.rankDes = rankDes;
    }

    public String getFundDes() {
        return fundDes;
    }

    public void setFundDes(String fundDes) {
        this.fundDes = fundDes;
    }

    public Integer getUnitFundEnergy() {
        return unitFundEnergy;
    }

    public void setUnitFundEnergy(Integer unitFundEnergy) {
        this.unitFundEnergy = unitFundEnergy;
    }

    public Integer getUnitFund() {
        return unitFund;
    }

    public void setUnitFund(Integer unitFund) {
        this.unitFund = unitFund;
    }

    public List<BannerItemModel> getHomeBanners() {
        return homeBanners;
    }

    public void setHomeBanners(List<BannerItemModel> homeBanners) {
        this.homeBanners = homeBanners;
    }

    public List<BannerItemModel> getCenterBanners() {
        return centerBanners;
    }

    public void setCenterBanners(List<BannerItemModel> centerBanners) {
        this.centerBanners = centerBanners;
    }

    public List<BannerItemModel> getAdBanners() {
        return adBanners;
    }

    public void setAdBanners(List<BannerItemModel> adBanners) {
        this.adBanners = adBanners;
    }

    public Integer getEnergySkinType() {
        return energySkinType;
    }

    public void setEnergySkinType(Integer energySkinType) {
        this.energySkinType = energySkinType;
    }

    public String getSeedImage() {
        return seedImage;
    }

    public void setSeedImage(String seedImage) {
        this.seedImage = seedImage;
    }

    public String getSaplingImage() {
        return saplingImage;
    }

    public void setSaplingImage(String saplingImage) {
        this.saplingImage = saplingImage;
    }

    public String getTreeImage() {
        return treeImage;
    }

    public void setTreeImage(String treeImage) {
        this.treeImage = treeImage;
    }

    public String getShareImage() {
        return shareImage;
    }

    public void setShareImage(String shareImage) {
        this.shareImage = shareImage;
    }

    public String getShareTitle() {
        return shareTitle;
    }

    public void setShareTitle(String shareTitle) {
        this.shareTitle = shareTitle;
    }

    public String getShareContent() {
        return shareContent;
    }

    public void setShareContent(String shareContent) {
        this.shareContent = shareContent;
    }

    public String getActivityGuide() {
        return activityGuide;
    }

    public void setActivityGuide(String activityGuide) {
        this.activityGuide = activityGuide;
    }

    public Integer getSaplingEnergy() {
        return saplingEnergy;
    }

    public void setSaplingEnergy(Integer saplingEnergy) {
        this.saplingEnergy = saplingEnergy;
    }

    public Integer getTreeEnergy() {
        return treeEnergy;
    }

    public void setTreeEnergy(Integer treeEnergy) {
        this.treeEnergy = treeEnergy;
    }

    public Integer getEnergyLife() {
        return energyLife;
    }

    public void setEnergyLife(Integer energyLife) {
        this.energyLife = energyLife;
    }

    public Integer getExpirationReminder() {
        return expirationReminder;
    }

    public void setExpirationReminder(Integer expirationReminder) {
        this.expirationReminder = expirationReminder;
    }

    public Integer getTaskActiveReminder() {
        return taskActiveReminder;
    }

    public void setTaskActiveReminder(Integer taskActiveReminder) {
        this.taskActiveReminder = taskActiveReminder;
    }

    public Integer getUnitBonus() {
        return unitBonus;
    }

    public void setUnitBonus(Integer unitBonus) {
        this.unitBonus = unitBonus;
    }

    public Integer getUnitEnergy() {
        return unitEnergy;
    }

    public void setUnitEnergy(Integer unitEnergy) {
        this.unitEnergy = unitEnergy;
    }

    public Integer getSaplingRedemption() {
        return saplingRedemption;
    }

    public void setSaplingRedemption(Integer saplingRedemption) {
        this.saplingRedemption = saplingRedemption;
    }

    public List<ShopInfo> getPhotoShopList() {
        return photoShopList;
    }

    public void setPhotoShopList(List<ShopInfo> photoShopList) {
        this.photoShopList = photoShopList;
    }

    public List<ShopInfo> getBonusShopList() {
        return bonusShopList;
    }

    public void setBonusShopList(List<ShopInfo> bonusShopList) {
        this.bonusShopList = bonusShopList;
    }

    public Integer getGpsRadius() {
        return gpsRadius;
    }

    public void setGpsRadius(Integer gpsRadius) {
        this.gpsRadius = gpsRadius;
    }

    public EnergyClearRuleModel getClearRule() {
        return clearRule;
    }

    public void setClearRule(EnergyClearRuleModel clearRule) {
        this.clearRule = clearRule;
    }


}

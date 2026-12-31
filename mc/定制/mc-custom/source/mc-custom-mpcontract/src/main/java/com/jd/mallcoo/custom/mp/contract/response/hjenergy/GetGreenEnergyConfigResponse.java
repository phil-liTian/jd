package com.jd.mallcoo.custom.mp.contract.response.hjenergy;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.base.ShopInfoDto;
import com.jd.mallcoo.custom.mp.contract.request.huiju.energy.BannerItemModelDto;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class GetGreenEnergyConfigResponse {

    @ApiModelProperty(value = "首页Banner")
    private List<BannerItemModelDto> homeBanners;

    @ApiModelProperty(value = "个人中心Banner")
    private List<BannerItemModelDto> centerBanners;

    @ApiModelProperty(value = "遮罩广告 ADBanner")
    private List<BannerItemModelDto> adBanners;

    /**
     * 皮肤
     * EnergySkinTypeEnum
     */
    @ApiModelProperty(value = "皮肤")
    private Integer energySkinType;

    @ApiModelProperty(value = "种子图片")
    private String seedImage;

    @ApiModelProperty(value = "树苗图片")
    private String saplingImage;

    @ApiModelProperty(value = "大树图片")
    private String treeImage;

    /**
     * 全局分享配置
     */
    @ApiModelProperty(value = "分享图")
    private String shareImage;
    @ApiModelProperty(value = "分享标题")
    private String shareTitle;
    @ApiModelProperty(value = "分享内容")
    private String shareContent;

    @ApiModelProperty(value = "活动攻略")
    private String activityGuide;

    @ApiModelProperty(value = "树苗 所需能量")
    private Integer saplingEnergy;

    @ApiModelProperty(value = "大树 所需能量")
    private Integer treeEnergy;

    @ApiModelProperty(value = "能量有效期(天)")
    private Integer energyLife;

    @ApiModelProperty(value = "过期提醒时效(小时)")
    private Integer expirationReminder;

    @ApiModelProperty(value = "任务活跃提醒")
    private Integer taskActiveReminder;

    @ApiModelProperty(value = "单位积分")
    private Integer unitBonus;

    @ApiModelProperty(value = "单位能量")
    private Integer unitEnergy;

    @ApiModelProperty(value = "树苗兑换所需值")
    private Integer saplingRedemption;

    @ApiModelProperty(value = "拍照商户配置")
    private List<ShopInfoDto> photoShopList;

    @ApiModelProperty(value = "积分商户配置")
    private List<ShopInfoDto> bonusShopList;

    @ApiModelProperty(value = "GPS 半径范围")
    private Integer gpsRadius;

    @ApiModelProperty(value = "公益金 单位能量")
    private Integer unitFundEnergy;

    @ApiModelProperty(value = "公益金 单位金额")
    private Integer unitFund;

    @ApiModelProperty(value = "公益金 说明")
    private String fundDes;

    @ApiModelProperty(value = "排行榜 说明")
    private String rankDes;

    @ApiModelProperty(value = "树苗及奖励配置")
    private List<TreeSaplingModelDto> treeSaplingModelList;

    public List<TreeSaplingModelDto> getTreeSaplingModelList() {
        return treeSaplingModelList;
    }

    public void setTreeSaplingModelList(List<TreeSaplingModelDto> treeSaplingModelList) {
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

    public List<BannerItemModelDto> getHomeBanners() {
        return homeBanners;
    }

    public void setHomeBanners(List<BannerItemModelDto> homeBanners) {
        this.homeBanners = homeBanners;
    }

    public List<BannerItemModelDto> getCenterBanners() {
        return centerBanners;
    }

    public void setCenterBanners(List<BannerItemModelDto> centerBanners) {
        this.centerBanners = centerBanners;
    }

    public List<BannerItemModelDto> getAdBanners() {
        return adBanners;
    }

    public void setAdBanners(List<BannerItemModelDto> adBanners) {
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

    public List<ShopInfoDto> getPhotoShopList() {
        return photoShopList;
    }

    public void setPhotoShopList(List<ShopInfoDto> photoShopList) {
        this.photoShopList = photoShopList;
    }

    public List<ShopInfoDto> getBonusShopList() {
        return bonusShopList;
    }

    public void setBonusShopList(List<ShopInfoDto> bonusShopList) {
        this.bonusShopList = bonusShopList;
    }

    public Integer getGpsRadius() {
        return gpsRadius;
    }

    public void setGpsRadius(Integer gpsRadius) {
        this.gpsRadius = gpsRadius;
    }
}

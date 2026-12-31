package com.jd.mallcoo.custom.mp.contract.response.hjenergy;

import com.jd.mallcoo.custom.mp.contract.response.huiju.CouponInformationModel;
import io.swagger.annotations.ApiModelProperty;

public class TreeSaplingModelDto {

    @ApiModelProperty(value = "树苗编号")
    private String treeNo;

    @ApiModelProperty(value = "树等级")
    private Integer treeLevel;
    @ApiModelProperty(value = "树名")
    private String treeName;

    @ApiModelProperty(value = "树苗 绿能")
    private String saplingEnergy;

    @ApiModelProperty(value = "树苗 图片")
    private String saplingImage;

    @ApiModelProperty(value = "幼树 小树 绿能")
    private String youngTreeEnergy;

    @ApiModelProperty(value = "幼树 小树 图片")
    private String youngTreeImage;

    @ApiModelProperty(value = "大树 所需能量")
    private Integer treeEnergy;

    @ApiModelProperty(value = "大树 图片")
    private String treeImage;


    /**
     * 奖励类型 TreeRewardTypeEnum
     *     None(0, "无奖励"),
     *     Energy(1, "绿能奖励"),
     *     Sapling(2, "树苗奖励"),
     *     Coupon(3, "券奖励");
     */
    @ApiModelProperty(value = "奖励类型")
    private int rewardType;

    @ApiModelProperty(value = "奖励名称")
    private String rewardTitle;

    @ApiModelProperty(value = "奖励副标题")
    private String rewardSubTitle;

    @ApiModelProperty(value = "奖励绿能值")
    private Integer rewardEnergy;

    /**
     * 赠送券配置 - 投放渠道
     */
    @ApiModelProperty(value = "赠送券配置")
    private CouponInformationModel rewardCouponInfo;

    public Integer getTreeLevel() {
        return treeLevel;
    }

    public void setTreeLevel(Integer treeLevel) {
        this.treeLevel = treeLevel;
    }

    public String getTreeNo() {
        return treeNo;
    }

    public void setTreeNo(String treeNo) {
        this.treeNo = treeNo;
    }

    public String getTreeName() {
        return treeName;
    }

    public void setTreeName(String treeName) {
        this.treeName = treeName;
    }

    public String getSaplingEnergy() {
        return saplingEnergy;
    }

    public void setSaplingEnergy(String saplingEnergy) {
        this.saplingEnergy = saplingEnergy;
    }

    public String getSaplingImage() {
        return saplingImage;
    }

    public void setSaplingImage(String saplingImage) {
        this.saplingImage = saplingImage;
    }

    public String getYoungTreeEnergy() {
        return youngTreeEnergy;
    }

    public void setYoungTreeEnergy(String youngTreeEnergy) {
        this.youngTreeEnergy = youngTreeEnergy;
    }

    public String getYoungTreeImage() {
        return youngTreeImage;
    }

    public void setYoungTreeImage(String youngTreeImage) {
        this.youngTreeImage = youngTreeImage;
    }

    public Integer getTreeEnergy() {
        return treeEnergy;
    }

    public void setTreeEnergy(Integer treeEnergy) {
        this.treeEnergy = treeEnergy;
    }

    public String getTreeImage() {
        return treeImage;
    }

    public void setTreeImage(String treeImage) {
        this.treeImage = treeImage;
    }

    public int getRewardType() {
        return rewardType;
    }

    public void setRewardType(int rewardType) {
        this.rewardType = rewardType;
    }

    public String getRewardTitle() {
        return rewardTitle;
    }

    public void setRewardTitle(String rewardTitle) {
        this.rewardTitle = rewardTitle;
    }

    public String getRewardSubTitle() {
        return rewardSubTitle;
    }

    public void setRewardSubTitle(String rewardSubTitle) {
        this.rewardSubTitle = rewardSubTitle;
    }

    public Integer getRewardEnergy() {
        return rewardEnergy;
    }

    public void setRewardEnergy(Integer rewardEnergy) {
        this.rewardEnergy = rewardEnergy;
    }

    public CouponInformationModel getRewardCouponInfo() {
        return rewardCouponInfo;
    }

    public void setRewardCouponInfo(CouponInformationModel rewardCouponInfo) {
        this.rewardCouponInfo = rewardCouponInfo;
    }
}

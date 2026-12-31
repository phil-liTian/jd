package com.jd.mallcoo.custom.contract.response.hjenergy;

import io.swagger.annotations.ApiModelProperty;


public class TreeSaplingModelDto {

    /**
     *
     */
    @ApiModelProperty(value = "树名")
    private String treeName;

    /**
     *
     */
    @ApiModelProperty(value = "树苗 绿能")
    private String saplingEnergy;

    /**
     *
     */
    @ApiModelProperty(value = "树苗 图片")
    private String saplingImage;

    /**
     * 幼树 小树 绿能
     */
    @ApiModelProperty(value = "幼树 小树 绿能")
    private String youngTreeEnergy;

    /**
     * 幼树 小树 图片
     */
    @ApiModelProperty(value = "幼树 小树 图片")
    private String youngTreeImage;

    /**
     * 大树 所需能量
     */
    @ApiModelProperty(value = "大树 所需能量")
    private Integer treeEnergy;


    /**
     * 大树 图片
     */
    @ApiModelProperty(value = "大树 图片")
    private String treeImage;


    /**
     * 奖励类型 TreeRewardTypeEnum
     *     None(0, "无奖励"),
     *     Energy(1, "绿能奖励"),
     *     Sapling(2, "树苗奖励"),
     *     Coupon(3, "券奖励");
     */
    @ApiModelProperty(value = "奖励类型:1, 绿能奖励; 2,树苗奖励; 3,券奖励")
    private int rewardType;

    /**
     * 奖励名称
     */
    @ApiModelProperty(value = "奖励名称")
    private String rewardTitle;

    /**
     * 奖励副标题
     */
    @ApiModelProperty(value = "奖励副标题")
    private String rewardSubTitle;

    /**
     * 奖励绿能值
     */
    @ApiModelProperty(value = "奖励绿能值")
    private Integer rewardEnergy;

    /**
     * 赠送券配置 - 投放渠道
     */
    @ApiModelProperty(value = "赠送券配置")
    private EnergyCouponInfoModelDto rewardCouponInfo;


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

    public EnergyCouponInfoModelDto getRewardCouponInfo() {
        return rewardCouponInfo;
    }

    public void setRewardCouponInfo(EnergyCouponInfoModelDto rewardCouponInfo) {
        this.rewardCouponInfo = rewardCouponInfo;
    }
}

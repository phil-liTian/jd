package com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy;

import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;
import org.springframework.data.mongodb.core.mapping.Field;


public class TreeSaplingModel {

    /**
     * 树苗编号
     */
    @Field(value = "TreeNo")
    private String treeNo;

    @Field(value = "TreeLevel")
    private Integer treeLevel;

    /**
     * 树名
     */
    @Field(value = "TreeName")
    private String treeName;

    /**
     * 树苗 绿能
     */
    @Field(value = "SaplingEnergy")
    private Integer saplingEnergy;

    /**
     * 树苗 图片
     */
    @Field(value = "SaplingImage")
    private String saplingImage;

    /**
     * 幼树 小树 绿能
     */
    @Field(value = "YoungTreeEnergy")
    private Integer youngTreeEnergy;

    /**
     * 幼树 小树 图片
     */
    @Field(value = "YoungTreeImage")
    private String youngTreeImage;

    /**
     * 大树 所需能量
     */
    @Field(value = "TreeEnergy")
    private Integer treeEnergy;


    /**
     * 大树 图片
     */
    @Field(value = "TreeImage")
    private String treeImage;


    /**
     * 奖励类型 TreeRewardTypeEnum
     *     None(0, "无奖励"),
     *     Energy(1, "绿能奖励"),
     *     Sapling(2, "树苗奖励"),
     *     Coupon(3, "券奖励");
     */
    @Field(value = "RewardType")
    private int rewardType;

    /**
     * 奖励名称
     */
    @Field(value = "RewardTitle")
    private String rewardTitle;

    /**
     * 奖励副标题
     */
    @Field(value = "RewardSubTitle")
    private String rewardSubTitle;

    /**
     * 奖励绿能值
     */
    @Field(value = "RewardEnergy")
    private Integer rewardEnergy;

    /**
     * 赠送券配置 - 投放渠道
     */
    @Field(value = "RewardCouponInfo")
    private CouponInfoModel rewardCouponInfo;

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


    public String getSaplingImage() {
        return saplingImage;
    }

    public void setSaplingImage(String saplingImage) {
        this.saplingImage = saplingImage;
    }

    public Integer getSaplingEnergy() {
        return saplingEnergy;
    }

    public void setSaplingEnergy(Integer saplingEnergy) {
        this.saplingEnergy = saplingEnergy;
    }

    public Integer getYoungTreeEnergy() {
        return youngTreeEnergy;
    }

    public void setYoungTreeEnergy(Integer youngTreeEnergy) {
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

    public CouponInfoModel getRewardCouponInfo() {
        return rewardCouponInfo;
    }

    public void setRewardCouponInfo(CouponInfoModel rewardCouponInfo) {
        this.rewardCouponInfo = rewardCouponInfo;
    }
}

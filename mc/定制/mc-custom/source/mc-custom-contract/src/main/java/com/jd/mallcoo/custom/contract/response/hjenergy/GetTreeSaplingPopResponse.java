package com.jd.mallcoo.custom.contract.response.hjenergy;

import io.swagger.annotations.ApiModelProperty;
import org.springframework.data.mongodb.core.mapping.Field;

public class GetTreeSaplingPopResponse {

    private long id;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    @ApiModelProperty(value = "记录编号")
    private String recordNo;

    @ApiModelProperty(value = "树苗编号")
    private String treeNo;
    @ApiModelProperty(value = "树等级")
    private Integer treeLevel;
    @ApiModelProperty(value = "树名")
    private String treeName;

    @ApiModelProperty(value = "树 图片")
    private String treeImage;

    @ApiModelProperty(value = "树状态 * 1：树苗  * 2：幼树  * 3：大树")
    private Integer treeState;

    /**
     * 奖励类型 TreeRewardTypeEnum
     *     None(0, "无奖励"),
     *     Energy(1, "绿能奖励"),
     *     Sapling(2, "树苗奖励"),
     *     Coupon(3, "券奖励");
     */
    @ApiModelProperty(value = "奖励类型：1, 绿能奖励；2, 树苗奖励；3, 券奖励")
    private Integer type;

    @ApiModelProperty(value = "奖励名称")
    private String title;

    @ApiModelProperty(value = "奖励副标题")
    private String subTitle;

    @ApiModelProperty(value = "奖励绿能值")
    private Integer energy;

    @ApiModelProperty(value = "券名称")
    private String name;

    @ApiModelProperty(value = "券规则ID")
    private long ruleID;

    @ApiModelProperty(value = "记录状态： 0： 未展示；1： 已展示")
    private int status;

    public Integer getTreeLevel() {
        return treeLevel;
    }

    public void setTreeLevel(Integer treeLevel) {
        this.treeLevel = treeLevel;
    }

    public Integer getTreeState() {
        return treeState;
    }

    public void setTreeState(Integer treeState) {
        this.treeState = treeState;
    }

    public String getTreeName() {
        return treeName;
    }

    public void setTreeName(String treeName) {
        this.treeName = treeName;
    }

    public String getTreeImage() {
        return treeImage;
    }

    public void setTreeImage(String treeImage) {
        this.treeImage = treeImage;
    }

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public String getTreeNo() {
        return treeNo;
    }

    public void setTreeNo(String treeNo) {
        this.treeNo = treeNo;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getSubTitle() {
        return subTitle;
    }

    public void setSubTitle(String subTitle) {
        this.subTitle = subTitle;
    }

    public Integer getEnergy() {
        return energy;
    }

    public void setEnergy(Integer energy) {
        this.energy = energy;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public long getRuleID() {
        return ruleID;
    }

    public void setRuleID(long ruleID) {
        this.ruleID = ruleID;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}

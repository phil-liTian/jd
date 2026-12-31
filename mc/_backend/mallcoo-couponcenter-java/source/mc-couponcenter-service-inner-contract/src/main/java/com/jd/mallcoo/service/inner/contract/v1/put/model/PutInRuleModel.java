package com.jd.mallcoo.service.inner.contract.v1.put.model;

import java.util.List;

import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.JoinShopDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 投放规则模型
 */
@ApiModel("投放规则模型")
public class PutInRuleModel {

    @ApiModelProperty(value = "卡券模板ID【券中心的券模板ID】", required = false)
    private long ID;

    @ApiModelProperty(value = "卡券模板编号【券中心的券模板ID】", required = false)
    private String RuleNo;

    @ApiModelProperty(value = "券模块的券模板ID", required = false)
    private long PlatformID;

    @ApiModelProperty(value = "卡券模板编号（各券模块自己的编号）", required = false)
    private String PlatformRuleNo;

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "剩余库存", required = false)
    private int StoreOverCount;

    @ApiModelProperty(value = "核销方（1:不用核销 2：商场 3：商家）", required = false)
    private int Verification;

    @ApiModelProperty(value = "参与商家集合（核销商户）", required = false)
    private List<JoinShopDto> JoinShopList;

    @ApiModelProperty(value = "状态", required = false)
    private int State;

    @ApiModelProperty(value = "卡券类型", required = false)
    private int Type;

    @ApiModelProperty(value = "券平台类别", required = false)
    private int PlatformType;

    @ApiModelProperty(value = "集团ID【集团券有值】", required = false)
    private long GroupID;

    @ApiModelProperty(value = "集团券模板ID【仅集团券模板分配到商场去的此列有值】", required = false)
    private long GroupRuleID;

    @ApiModelProperty(value = "集团券模板编号【仅集团券模板分配到商场去的此列有值】", required = false)
    private String GroupRuleNo;

    @ApiModelProperty(value = "券所属层级", required = false)
    private int LevelType;

    @ApiModelProperty(value = "券层级创建类别", required = false)
    private int CreateLevelType;

    @ApiModelProperty(value = "商户ID（商户券有值）", required = false)
    private long ShopID;

    @ApiModelProperty(value = "券激活状态", required = false)
    private int ActiveStatus;

    public long getID() {
        return ID;
    }

    public void setID(long ID) {
        this.ID = ID;
    }

    public String getRuleNo() {
        return RuleNo;
    }

    public void setRuleNo(String RuleNo) {
        this.RuleNo = RuleNo;
    }

    public long getPlatformID() {
        return PlatformID;
    }

    public void setPlatformID(long PlatformID) {
        this.PlatformID = PlatformID;
    }

    public String getPlatformRuleNo() {
        return PlatformRuleNo;
    }

    public void setPlatformRuleNo(String PlatformRuleNo) {
        this.PlatformRuleNo = PlatformRuleNo;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public int getStoreOverCount() {
        return StoreOverCount;
    }

    public void setStoreOverCount(int StoreOverCount) {
        this.StoreOverCount = StoreOverCount;
    }

    public int getVerification() {
        return Verification;
    }

    public void setVerification(int Verification) {
        this.Verification = Verification;
    }

    public List<JoinShopDto> getJoinShopList() {
        return JoinShopList;
    }

    public void setJoinShopList(List<JoinShopDto> JoinShopList) {
        this.JoinShopList = JoinShopList;
    }

    public int getState() {
        return State;
    }

    public void setState(int State) {
        this.State = State;
    }

    public int getType() {
        return Type;
    }

    public void setType(int Type) {
        this.Type = Type;
    }

    public int getPlatformType() {
        return PlatformType;
    }

    public void setPlatformType(int PlatformType) {
        this.PlatformType = PlatformType;
    }

    public long getGroupID() {
        return GroupID;
    }

    public void setGroupID(long GroupID) {
        this.GroupID = GroupID;
    }

    public long getGroupRuleID() {
        return GroupRuleID;
    }

    public void setGroupRuleID(long GroupRuleID) {
        this.GroupRuleID = GroupRuleID;
    }

    public String getGroupRuleNo() {
        return GroupRuleNo;
    }

    public void setGroupRuleNo(String GroupRuleNo) {
        this.GroupRuleNo = GroupRuleNo;
    }

    public int getLevelType() {
        return LevelType;
    }

    public void setLevelType(int LevelType) {
        this.LevelType = LevelType;
    }

    public int getCreateLevelType() {
        return CreateLevelType;
    }

    public void setCreateLevelType(int CreateLevelType) {
        this.CreateLevelType = CreateLevelType;
    }

    public long getShopID() {
        return ShopID;
    }

    public void setShopID(long ShopID) {
        this.ShopID = ShopID;
    }

    public int getActiveStatus() {
        return ActiveStatus;
    }

    public void setActiveStatus(int ActiveStatus) {
        this.ActiveStatus = ActiveStatus;
    }
}

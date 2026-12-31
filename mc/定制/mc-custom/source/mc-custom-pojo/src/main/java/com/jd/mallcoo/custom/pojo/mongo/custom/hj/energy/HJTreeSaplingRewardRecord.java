package com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 荟聚 树苗奖励记录
 */
@Document(collection = "HJTreeSaplingRewardRecord")
public class HJTreeSaplingRewardRecord extends BaseIDEntity {
    /**
     * 记录编号
     */
    @Field(value = "RecordNo")
    private String recordNo;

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
     * 树状态
     * 1：树苗
     * 2：幼树
     * 3：大树
     */
    @Field(value = "TreeState")
    private Integer treeState;

    /**
     * 树 图片
     */
    @Field(value = "TreeImage")
    private String treeImage;

    /**
     * UserID
     */
    @Field(value = "UserID")
    private long userID;

    /**
     * 奖励类型 TreeRewardTypeEnum
     *     None(0, "无奖励"),
     *     Energy(1, "绿能奖励"),
     *     Sapling(2, "树苗奖励"),
     *     Coupon(3, "券奖励");
     */
    @Field(value = "Type")
    private Integer type;

    /**
     * 奖励名称
     */
    @Field(value = "Title")
    private String title;

    /**
     * 奖励副标题
     */
    @Field(value = "SubTitle")
    private String subTitle;

    /**
     * 奖励绿能值
     */
    @Field(value = "Energy")
    private Integer energy;

    /**
     * 券名称
     */
    @Field(value = "Name")
    private String name;

    /**
     * 规则ID
     */
    @Field(value = "RuleID")
    private long ruleID;

    /**
     * 券投放ID
     */
    @Field(value = "PutID")
    private long putID;

    /**
     * 券码
     */
    @Field(value = "VCode")
    private String vCode;

    /**
     * 数量
     */
    @Field(value = "Count")
    private Integer count;

    /**
     * 记录状态
     *  0： 未展示
     *  1： 已展示
     */
    @Field(value = "Status")
    private int status;

    /**
     * 奖励状态状态
     * -1:失败
     *  0： 未
     *  1： 已
     */
    @Field(value = "RewardStatus")
    private int rewardStatus;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<ConciseOperateLog> logs;

    /**
     * 奖励券 : TraceID
     */
    @Field(value = "RefID")
    private String refID;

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

    public int getRewardStatus() {
        return rewardStatus;
    }

    public void setRewardStatus(int rewardStatus) {
        this.rewardStatus = rewardStatus;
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

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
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

    public long getPutID() {
        return putID;
    }

    public void setPutID(long putID) {
        this.putID = putID;
    }

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public List<ConciseOperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<ConciseOperateLog> logs) {
        this.logs = logs;
    }

    public String getRefID() {
        return refID;
    }

    public void setRefID(String refID) {
        this.refID = refID;
    }
}

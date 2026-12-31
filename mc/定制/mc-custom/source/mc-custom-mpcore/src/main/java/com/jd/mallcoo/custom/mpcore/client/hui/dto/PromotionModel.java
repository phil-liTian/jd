package com.jd.mallcoo.custom.mpcore.client.hui.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-07-05
 */
public class PromotionModel {
    @JsonProperty("ID")
    private long id ;

    /**
     * 名称
     */
    @JsonProperty("Name")
    private String name ;

    /**
     * 副标题
     */
    @JsonProperty("SubTitle")
    private String subTitle ;

    /**
     * 一级分类ID
     */
    @JsonProperty("CategoryID")
    private Long categoryID ;

    /**
     *   二级分类ID
     */
    @JsonProperty("SubCategoryID")
    private Long subCategoryID ;

    /**
     * 规则
     */
    @JsonProperty("Pact")
    private String pact ;

    /**
     * 活动开始时间
     */
    @JsonProperty("StartTime")
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime startTime ;

    /**
     * 活动结束时间
     */
    @JsonProperty("EndTime")
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime endTime ;

    /**
     * 展示开始时间
     */
    @JsonProperty("ShowStartTime")
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime showStartTime ;

    /**
     * 展示结束时
     */
    @JsonProperty("ShowEndTime")
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime showEndTime ;

    /**
     *   排序权重
     */
    @JsonProperty("Rank")
    private int rank ;

    /**
     * 头图
     */
    @JsonProperty("Photo")
    private String photo ;

    /**
     * 图片用于列表(小图)
     */
    @JsonProperty("PhotoForList")
    private String photoForList ;

    /**
     * 活动详情（富文本框）
     */
    @JsonProperty("Article")
    private String article ;

    /**
     * 活动状态 1|进行中，2|即将开始，3|已结束
     */
    @JsonProperty("State")
    private int state ;

    @JsonProperty("UsedForType")
    private int usedForType ;

    /**
     * 是否需要报名
     */
    @JsonProperty("IsNeedSign")
    private boolean hasNeedSign ;

    /**
     * 报名开始时间
     */
    @JsonProperty("SignStartTime")
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime SignStartTime ;

    /**
     * 报名结束时间
     */
    @JsonProperty("SignEndTime")
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime SignEndTime ;

    /**
     * 是否需要审核
     */
    @JsonProperty("IsAudit")
    private boolean hasAudit ;

    /**
     * 是否需要绑定手机号
     */
    @JsonProperty("IsBindMobile")
    private boolean hasBindMobile ;

    /**
     * 是否需要扣减积分
     */
    @JsonProperty("IsDeductionBonus")
    private boolean hasDeductionBonus ;

    /**
     * 扣减的积分值，与IsDeductionBonus组合使用（正数）
     */
    @JsonProperty("DeductionBonus")
    private double deductionBonus ;

    /**
     * 是否限制会员等级
     */
    @JsonProperty("IsNeedCardType")
    private boolean hasNeedCardType ;

    /**
     *  是否选择了所有会员等级（前提是IsNeedCardType=ture（限制了会员等级））
     */
    @JsonProperty("IsAllCardType")
    private boolean hasAllCardType ;

    /**
     * 参与商场会员卡类型ID
     */
    @JsonProperty("MallCardTypeIDList")
    private List<Long> mallCardTypeIDList ;

    /**
     *    参与商场会员卡类型名称,逗号分隔
     */
    @JsonProperty("MallCardTypeName")
    private String mallCardTypeName ;

    /**
     * 总人数限制
     */
    @JsonProperty("totalCountLimit")
    private Integer totalCountLimit ;

    /**
     * 奖励计划集合
     */
    @JsonProperty("RewardPlanList")
    private List<RewardPlan> rewardPlanList ;

    /**
     * 活动创建时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime createTime ;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getSubTitle() {
        return subTitle;
    }

    public void setSubTitle(String subTitle) {
        this.subTitle = subTitle;
    }

    public Long getCategoryID() {
        return categoryID;
    }

    public void setCategoryID(Long categoryID) {
        this.categoryID = categoryID;
    }

    public Long getSubCategoryID() {
        return subCategoryID;
    }

    public void setSubCategoryID(Long subCategoryID) {
        this.subCategoryID = subCategoryID;
    }

    public String getPact() {
        return pact;
    }

    public void setPact(String pact) {
        this.pact = pact;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public LocalDateTime getShowStartTime() {
        return showStartTime;
    }

    public void setShowStartTime(LocalDateTime showStartTime) {
        this.showStartTime = showStartTime;
    }

    public LocalDateTime getShowEndTime() {
        return showEndTime;
    }

    public void setShowEndTime(LocalDateTime showEndTime) {
        this.showEndTime = showEndTime;
    }

    public int getRank() {
        return rank;
    }

    public void setRank(int rank) {
        this.rank = rank;
    }

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }

    public String getPhotoForList() {
        return photoForList;
    }

    public void setPhotoForList(String photoForList) {
        this.photoForList = photoForList;
    }

    public String getArticle() {
        return article;
    }

    public void setArticle(String article) {
        this.article = article;
    }

    public int getState() {
        return state;
    }

    public void setState(int state) {
        this.state = state;
    }

    public int getUsedForType() {
        return usedForType;
    }

    public void setUsedForType(int usedForType) {
        this.usedForType = usedForType;
    }

    public boolean isHasNeedSign() {
        return hasNeedSign;
    }

    public void setHasNeedSign(boolean hasNeedSign) {
        this.hasNeedSign = hasNeedSign;
    }

    public LocalDateTime getSignStartTime() {
        return SignStartTime;
    }

    public void setSignStartTime(LocalDateTime signStartTime) {
        SignStartTime = signStartTime;
    }

    public LocalDateTime getSignEndTime() {
        return SignEndTime;
    }

    public void setSignEndTime(LocalDateTime signEndTime) {
        SignEndTime = signEndTime;
    }

    public boolean isHasAudit() {
        return hasAudit;
    }

    public void setHasAudit(boolean hasAudit) {
        this.hasAudit = hasAudit;
    }

    public boolean isHasBindMobile() {
        return hasBindMobile;
    }

    public void setHasBindMobile(boolean hasBindMobile) {
        this.hasBindMobile = hasBindMobile;
    }

    public boolean isHasDeductionBonus() {
        return hasDeductionBonus;
    }

    public void setHasDeductionBonus(boolean hasDeductionBonus) {
        this.hasDeductionBonus = hasDeductionBonus;
    }

    public double getDeductionBonus() {
        return deductionBonus;
    }

    public void setDeductionBonus(double deductionBonus) {
        this.deductionBonus = deductionBonus;
    }

    public boolean isHasNeedCardType() {
        return hasNeedCardType;
    }

    public void setHasNeedCardType(boolean hasNeedCardType) {
        this.hasNeedCardType = hasNeedCardType;
    }

    public boolean isHasAllCardType() {
        return hasAllCardType;
    }

    public void setHasAllCardType(boolean hasAllCardType) {
        this.hasAllCardType = hasAllCardType;
    }

    public List<Long> getMallCardTypeIDList() {
        return mallCardTypeIDList;
    }

    public void setMallCardTypeIDList(List<Long> mallCardTypeIDList) {
        this.mallCardTypeIDList = mallCardTypeIDList;
    }

    public String getMallCardTypeName() {
        return mallCardTypeName;
    }

    public void setMallCardTypeName(String mallCardTypeName) {
        this.mallCardTypeName = mallCardTypeName;
    }

    public Integer getTotalCountLimit() {
        return totalCountLimit;
    }

    public void setTotalCountLimit(Integer totalCountLimit) {
        this.totalCountLimit = totalCountLimit;
    }

    public List<RewardPlan> getRewardPlanList() {
        return rewardPlanList;
    }

    public void setRewardPlanList(List<RewardPlan> rewardPlanList) {
        this.rewardPlanList = rewardPlanList;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
}

package com.jd.mallcoo.custom.mpcore.client.hui.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-07-07
 */
public  class PromotionMPModel {
    @JsonProperty("ID")
    private long id ;

    /**
     * 所在商场ID
     */
    @JsonProperty("MallID")
    private long mallId ;

    /**
     * 所在商场名称
     */
    @JsonProperty("MallName")
    private String mallName ;

    /**
     * 活动用途
     */
    @JsonProperty("UsedForType")
    private int usedForType ;

    /**
     *  自定义分类ID(一级)
     */
    @JsonProperty("CategoryID")
    private Long categoryId ;

    /**
     *  自定义分类名称(一级)
     */
    @JsonProperty("CategoryName")
    private String categoryName ;

    /**
     *  自定义分类ID(二级)
     */
    @JsonProperty("SubCategoryID")
    private Long subCategoryId ;

    /**
     *  自定义分类名称(二级)
     */
    @JsonProperty("SubCategoryName")
    private String subCategoryName ;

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
     * 展示结束时间
     */
    @JsonProperty("ShowEndTime")
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime showEndTime ;

    /**
     *   发布时间（开始，在APP上显示的时间）
     */
    @JsonProperty("PublishStartTime")
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime publishStartTime ;

    /**
     *   发布时间（结束，在APP上取消显示的时间）
     */
    @JsonProperty("PublishEndTime")
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime publishEndTime ;

    /**
     * 排序权重
     */
    @JsonProperty("Rank")
    private int rank ;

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
    private LocalDateTime signStartTime ;

    /**
     * 报名结束时间
     */
    @JsonProperty("SignEndTime")
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime signEndTime ;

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
     * 自动不通过时间
     */
    @JsonProperty("NoPassTime")
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime noPassTime ;

    /**
     *  是否需要填写报名信息（RI：registration information）
     */
    @JsonProperty("IsWriteRI")
    private boolean hasWriteRI ;

    /**
     * 是否限制会员等级
     */
    @JsonProperty("IsNeedCardType")
    private boolean hasNeedCardType ;

    /**
     * 是否选择了所有会员等级（前提是IsNeedCardType=ture（限制了会员等级））
     */
    @JsonProperty("IsAllCardType")
    private boolean hasAllCardType ;

    /**
     * 参与商场会员卡类型ID
     */
    @JsonProperty("MallCardTypeIDList")
    private List<Long> mallCardTypeIDList ;

    /**
     * 是否包含付费会员
     */
    @JsonProperty("IsIncludeVipCard")
    private boolean hasIncludeVipCard ;

    /**
     *  参与商场会员卡类型名称,逗号分隔
     */
    @JsonProperty("MallCardTypeName")
    private String mallCardTypeName ;

    /**
     * 总人数限制
     */
    @JsonProperty("TotalCountLimit")
    private Integer totalCountLimit ;

    /**
     * 报名总人数
     */
    @JsonProperty("TotalSignCount")
    private int totalSignCount ;

    /**
     * 头图
     */
    @JsonProperty("Photo")
    private String photo ;

    /**
     *  图片用于列表(小图)
     */
    @JsonProperty("PhotoForList")
    private String photoForList ;

    /**
     * 图片用于列表(中图)
     */
    @JsonProperty("MidPhotoForList")
    private String midPhotoForList ;

    /**
     * 活动详情（富文本框）
     */
    @JsonProperty("Article")
    private String Article ;

    /**
     * 不在活动列表中展示（true不展示，false才展示）
     */
    @JsonProperty("NotShowInList")
    private boolean notShowInList ;

    /**
     * 用户可否分享与转发
     */
    @JsonProperty("CanWeixinShare")
    private boolean canWeixinShare ;

/**
 *  分享次数条件（每多少次得多少积分）
 */
    @JsonProperty("ShareCount")
    private Long shareCount ;

    /**
     *  分享获得积分（每多少次得多少积分，整数）
     */
    @JsonProperty("ShareBonus")
    private Long shareBonus ;

/**
 * 分享最多可获得积分
 */
@JsonProperty("MaxShareBonus")
    private Long maxShareBonus ;

    /**
     *  1.猫酷券系统 2.集团券系统(印力券)
     */
    @JsonProperty("CouponSysType")
    private int couponSysType ;

    /**
     * 是否用户大礼包
     */
    @JsonProperty("IsGiftPackage")
    private boolean hasGiftPackage ;

    /**
     * 状态
     */
    @JsonProperty("Status")
    private int status ;

    /**
     * 记录创建时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime createTime ;

    /**
     * 记录创建人ID
     */
    @JsonProperty("CreatorID")
    private long creatorId ;

    /**
     * 创建人
     */
    @JsonProperty("Creator")
    private String Creator ;

    /**
     * 最后一次修改时间
     */
    @JsonProperty("UpdateTime")
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime updateTime ;

    /**
     * 修改人ID
     */
    @JsonProperty("UpdatorID")
    private long updatorId ;

    /**
     * 修改人
     */
    @JsonProperty("Updator")
    private String updator ;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public int getUsedForType() {
        return usedForType;
    }

    public void setUsedForType(int usedForType) {
        this.usedForType = usedForType;
    }

    public Long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(Long categoryId) {
        this.categoryId = categoryId;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public Long getSubCategoryId() {
        return subCategoryId;
    }

    public void setSubCategoryId(Long subCategoryId) {
        this.subCategoryId = subCategoryId;
    }

    public String getSubCategoryName() {
        return subCategoryName;
    }

    public void setSubCategoryName(String subCategoryName) {
        this.subCategoryName = subCategoryName;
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

    public LocalDateTime getPublishStartTime() {
        return publishStartTime;
    }

    public void setPublishStartTime(LocalDateTime publishStartTime) {
        this.publishStartTime = publishStartTime;
    }

    public LocalDateTime getPublishEndTime() {
        return publishEndTime;
    }

    public void setPublishEndTime(LocalDateTime publishEndTime) {
        this.publishEndTime = publishEndTime;
    }

    public int getRank() {
        return rank;
    }

    public void setRank(int rank) {
        this.rank = rank;
    }

    public boolean isHasNeedSign() {
        return hasNeedSign;
    }

    public void setHasNeedSign(boolean hasNeedSign) {
        this.hasNeedSign = hasNeedSign;
    }

    public LocalDateTime getSignStartTime() {
        return signStartTime;
    }

    public void setSignStartTime(LocalDateTime signStartTime) {
        this.signStartTime = signStartTime;
    }

    public LocalDateTime getSignEndTime() {
        return signEndTime;
    }

    public void setSignEndTime(LocalDateTime signEndTime) {
        this.signEndTime = signEndTime;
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

    public LocalDateTime getNoPassTime() {
        return noPassTime;
    }

    public void setNoPassTime(LocalDateTime noPassTime) {
        this.noPassTime = noPassTime;
    }

    public boolean isHasWriteRI() {
        return hasWriteRI;
    }

    public void setHasWriteRI(boolean hasWriteRI) {
        this.hasWriteRI = hasWriteRI;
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

    public boolean isHasIncludeVipCard() {
        return hasIncludeVipCard;
    }

    public void setHasIncludeVipCard(boolean hasIncludeVipCard) {
        this.hasIncludeVipCard = hasIncludeVipCard;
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

    public int getTotalSignCount() {
        return totalSignCount;
    }

    public void setTotalSignCount(int totalSignCount) {
        this.totalSignCount = totalSignCount;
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

    public String getMidPhotoForList() {
        return midPhotoForList;
    }

    public void setMidPhotoForList(String midPhotoForList) {
        this.midPhotoForList = midPhotoForList;
    }

    public String getArticle() {
        return Article;
    }

    public void setArticle(String article) {
        Article = article;
    }

    public boolean isNotShowInList() {
        return notShowInList;
    }

    public void setNotShowInList(boolean notShowInList) {
        this.notShowInList = notShowInList;
    }

    public boolean isCanWeixinShare() {
        return canWeixinShare;
    }

    public void setCanWeixinShare(boolean canWeixinShare) {
        this.canWeixinShare = canWeixinShare;
    }

    public Long getShareCount() {
        return shareCount;
    }

    public void setShareCount(Long shareCount) {
        this.shareCount = shareCount;
    }

    public Long getShareBonus() {
        return shareBonus;
    }

    public void setShareBonus(Long shareBonus) {
        this.shareBonus = shareBonus;
    }

    public Long getMaxShareBonus() {
        return maxShareBonus;
    }

    public void setMaxShareBonus(Long maxShareBonus) {
        this.maxShareBonus = maxShareBonus;
    }

    public int getCouponSysType() {
        return couponSysType;
    }

    public void setCouponSysType(int couponSysType) {
        this.couponSysType = couponSysType;
    }

    public boolean isHasGiftPackage() {
        return hasGiftPackage;
    }

    public void setHasGiftPackage(boolean hasGiftPackage) {
        this.hasGiftPackage = hasGiftPackage;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public long getCreatorId() {
        return creatorId;
    }

    public void setCreatorId(long creatorId) {
        this.creatorId = creatorId;
    }

    public String getCreator() {
        return Creator;
    }

    public void setCreator(String creator) {
        Creator = creator;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public long getUpdatorId() {
        return updatorId;
    }

    public void setUpdatorId(long updatorId) {
        this.updatorId = updatorId;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }
}

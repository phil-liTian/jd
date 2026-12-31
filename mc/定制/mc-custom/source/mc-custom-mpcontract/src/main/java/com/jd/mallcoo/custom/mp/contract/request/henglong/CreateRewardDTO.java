package com.jd.mallcoo.custom.mp.contract.request.henglong;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.math.BigDecimal;
import java.util.List;

/// <summary>
/// 奖赏信息
/// </summary>
public class CreateRewardDTO {
    /// <summary>
    /// Mallcoo奖赏编码
    /// </summary>
    @JsonProperty("MallcooRewardCode")
    private String mallcooRewardCode;

    /// <summary>
    /// 奖赏类型
    /// </summary>
    @JsonProperty("RewardType")
    private Integer rewardType;

    /// <summary>
    /// 奖赏名称
    /// </summary>
    @JsonProperty("RewardName")
    private String rewardName;

    /// <summary>
    /// 奖赏名称英文
    /// </summary>
    @JsonProperty("RewardNameEN")
    private String rewardNameEN;

    /// <summary>
    /// 奖赏名称繁体
    /// </summary>
    @JsonProperty("RewardDescription")
    private String rewardDescription;

    /// <summary>
    /// 展示优先级
    /// </summary>
    @JsonProperty("DisplayPriorityLevel")
    private Integer displayPriorityLevel;

    /// <summary>
    /// 兑换条款
    /// </summary>
    @JsonProperty("RedempClause")
    private String redempClause;

    /// <summary>
    /// 奖赏子类型
    /// </summary>
    @JsonProperty("RewardDetailTypeName")
    private List<String> rewardDetailTypeName;

    /// <summary>
    /// 允许无消费客户领取
    /// </summary>
    @JsonProperty("NonConsumptionClaim")
    private Integer nonConsumptionClaim;

    /// <summary>
    /// 在小程序隐藏
    /// </summary>
    @JsonProperty("SmallProgramHiding")
    private Integer smallProgramHiding;

    /// <summary>
    /// 在CSP隐藏
    /// </summary>
    @JsonProperty("CSPHiding")
    private Integer cspHiding;

    /// <summary>
    /// 奖赏描述
    /// </summary>
    @JsonProperty("RedempDesc")
    private String redempDesc;

    /// <summary>
    /// 奖赏描述（英文）
    /// </summary>
    @JsonProperty("RewardDescriptionEN")
    private String rewardDescriptionEN;

    /// <summary>
    /// 奖赏描述（繁体）
    /// </summary>
    @JsonProperty("RewardNameTraditional")
    private String rewardNameTraditional;

    /// <summary>
    /// 状态
    /// </summary>
    @JsonProperty("StatusCode")
    private Integer statusCode;

    /// <summary>
    /// 奖赏用途
    /// </summary>
    @JsonProperty("RewardUse")
    private Integer rewardUse;

    /// <summary>
    /// 会员课堂时间
    /// </summary>
    @JsonProperty("MemberClassTime")
    private String memberClassTime;

    /// <summary>
    /// 会员课堂地址
    /// </summary>
    @JsonProperty("MemberClassAddress")
    private String memberClassAddress;

    /// <summary>
    /// 使用开始时间
    /// </summary>
    @JsonProperty("UseStartTime")
    private String useStartTime;

    /// <summary>
    /// 使用结束时间
    /// </summary>
    @JsonProperty("UseEndTime")
    private String useEndTime;

    /// <summary>
    /// 面值
    /// </summary>
    @JsonProperty("Value")
    private Integer value;

    /// <summary>
    /// 优惠可用商城
    /// </summary>
    @JsonProperty("DiscountAvailableStore")
    private Integer discountAvailableStore;

    /// <summary>
    /// 兑换开始时间
    /// </summary>
    @JsonProperty("RedempBeginDate")
    private String redempBeginDate;

    /// <summary>
    /// 兑换结束时间
    /// </summary>
    @JsonProperty("RedempEndDate")
    private String redempEndDate;

    /// <summary>
    /// 所需积分
    /// </summary>
    @JsonProperty("RequestPointsAmount")
    private Integer requestPointsAmount;

    /// <summary>
    /// 限制期间类型
    /// </summary>
    @JsonProperty("LimitationPeriodType")
    private Integer limitationPeriodType;

    /// <summary>
    /// 限制兑换总数
    /// </summary>
    @JsonProperty("LimitedRedeemTimes")
    private Integer limitedRedeemTimes;

    /// <summary>
    /// 可否取消领取
    /// </summary>
    @JsonProperty("WhetherCancelCollection")
    private Integer whetherCancelCollection;

    /// <summary>
    /// 每次最多兑换数
    /// </summary>
    @JsonProperty("MaxRedemptionPerTime")
    private Integer maxRedemptionPerTime;

    /// <summary>
    /// 允许非会员参与
    /// </summary>
    @JsonProperty("NonMemberParticipation")
    private Integer nonMemberParticipation;

    /// <summary>
    /// 预留期模式
    /// </summary>
    @JsonProperty("ReservePeriodModel")
    private Integer reservePeriodModel;

    /// <summary>
    /// 预留期（X）天
    /// </summary>
    @JsonProperty("RetentionPeriod")
    private Integer retentionPeriod;

    /// <summary>
    /// 预留日期
    /// </summary>
    @JsonProperty("RetentionDate")
    private String retentionDate;

    /// <summary>
    /// 奖赏数量
    /// </summary>
    @JsonProperty("InventoryQuantity")
    private Integer inventoryQuantity;

    /**
     * 剩余奖赏数量，创建时等于 InventoryQuantity
     */
    @JsonProperty("RestReward")
    private Integer restReward;

    /// <summary>
    /// 奖赏来源
    /// </summary>
    @JsonProperty("RewardSource")
    private Integer rewardSource;

    /// <summary>
    /// 合作商名称
    /// </summary>
    @JsonProperty("PartnerName")
    private String partnerName;

    /// <summary>
    /// 商户编号
    /// </summary>
    @JsonProperty("SourceTenant")
    private String sourceTenant;

    /// <summary>
    /// 停车计费类型
    /// </summary>
    @JsonProperty("ParkingFeeType")
    private Integer parkingFeeType;

    /// <summary>
    /// 停车小时数
    /// </summary>
    @JsonProperty("ParkingHours")
    private Integer parkingHours;

    /// <summary>
    /// 停车金额
    /// </summary>
    @JsonProperty("ParkingAmount")
    private BigDecimal parkingAmount;

    /// <summary>
    /// MallCoo券编码
    /// </summary>
    @JsonProperty("MallCooCoupon")
    private String mallCooCoupon;

    /// <summary>
    /// PICMID
    /// </summary>
    @JsonProperty("PICMID")
    private String picmid;

    /// <summary>
    /// 是否可以积分兑换
    /// </summary>
    @JsonProperty("RedemptionByPoint")
    private Integer redemptionByPoint;

    /// <summary>
    /// HOME MALL 限定等級
    /// </summary>
    @JsonProperty("HomeMallQualifiedGradeList")
    private List<String> homeMallQualifiedGradeList;

    /// <summary>
    /// 跨mall限定等级
    /// </summary>
    @JsonProperty("SpanMallQualifiedGradeList")
    private List<String> spanMallQualifiedGradeList;

    /// <summary>
    /// 指定商城
    /// </summary>
    @JsonProperty("DesignatedMallList")
    private List<String> designatedMallList;

    /// <summary>
    /// 奖赏数量变动
    /// </summary>
    @JsonProperty("NumberChange")
    private Integer numberChange;

    /// <summary>
    /// 图片列表
    /// </summary>
    @JsonProperty("RewardImages")
    private List<RewardImage> rewardImages;

    @JsonProperty("RewardTag")
    private String rewardTag;

    // Getters and Setters


    public Integer getRestReward() {
        return restReward;
    }

    public void setRestReward(Integer restReward) {
        this.restReward = restReward;
    }

    public String getRewardTag() {
        return rewardTag;
    }

    public void setRewardTag(String rewardTag) {
        this.rewardTag = rewardTag;
    }

    public String getMallcooRewardCode() {
        return mallcooRewardCode;
    }

    public void setMallcooRewardCode(String mallcooRewardCode) {
        this.mallcooRewardCode = mallcooRewardCode;
    }

    public Integer getRewardType() {
        return rewardType;
    }

    public void setRewardType(Integer rewardType) {
        this.rewardType = rewardType;
    }

    public String getRewardName() {
        return rewardName;
    }

    public void setRewardName(String rewardName) {
        this.rewardName = rewardName;
    }

    public String getRewardNameEN() {
        return rewardNameEN;
    }

    public void setRewardNameEN(String rewardNameEN) {
        this.rewardNameEN = rewardNameEN;
    }

    public String getRewardDescription() {
        return rewardDescription;
    }

    public void setRewardDescription(String rewardDescription) {
        this.rewardDescription = rewardDescription;
    }

    public Integer getDisplayPriorityLevel() {
        return displayPriorityLevel;
    }

    public void setDisplayPriorityLevel(Integer displayPriorityLevel) {
        this.displayPriorityLevel = displayPriorityLevel;
    }

    public String getRedempClause() {
        return redempClause;
    }

    public void setRedempClause(String redempClause) {
        this.redempClause = redempClause;
    }

    public List<String> getRewardDetailTypeName() {
        return rewardDetailTypeName;
    }

    public void setRewardDetailTypeName(List<String> rewardDetailTypeName) {
        this.rewardDetailTypeName = rewardDetailTypeName;
    }

    public Integer getNonConsumptionClaim() {
        return nonConsumptionClaim;
    }

    public void setNonConsumptionClaim(Integer nonConsumptionClaim) {
        this.nonConsumptionClaim = nonConsumptionClaim;
    }

    public Integer getSmallProgramHiding() {
        return smallProgramHiding;
    }

    public void setSmallProgramHiding(Integer smallProgramHiding) {
        this.smallProgramHiding = smallProgramHiding;
    }

    public Integer getCspHiding() {
        return cspHiding;
    }

    public void setCspHiding(Integer cspHiding) {
        this.cspHiding = cspHiding;
    }

    public String getRedempDesc() {
        return redempDesc;
    }

    public void setRedempDesc(String redempDesc) {
        this.redempDesc = redempDesc;
    }

    public String getRewardDescriptionEN() {
        return rewardDescriptionEN;
    }

    public void setRewardDescriptionEN(String rewardDescriptionEN) {
        this.rewardDescriptionEN = rewardDescriptionEN;
    }

    public String getRewardNameTraditional() {
        return rewardNameTraditional;
    }

    public void setRewardNameTraditional(String rewardNameTraditional) {
        this.rewardNameTraditional = rewardNameTraditional;
    }

    public Integer getStatusCode() {
        return statusCode;
    }

    public void setStatusCode(Integer statusCode) {
        this.statusCode = statusCode;
    }

    public Integer getRewardUse() {
        return rewardUse;
    }

    public void setRewardUse(Integer rewardUse) {
        this.rewardUse = rewardUse;
    }

    public String getMemberClassTime() {
        return memberClassTime;
    }

    public void setMemberClassTime(String memberClassTime) {
        this.memberClassTime = memberClassTime;
    }

    public String getMemberClassAddress() {
        return memberClassAddress;
    }

    public void setMemberClassAddress(String memberClassAddress) {
        this.memberClassAddress = memberClassAddress;
    }

    public String getUseStartTime() {
        return useStartTime;
    }

    public void setUseStartTime(String useStartTime) {
        this.useStartTime = useStartTime;
    }

    public String getUseEndTime() {
        return useEndTime;
    }

    public void setUseEndTime(String useEndTime) {
        this.useEndTime = useEndTime;
    }

    public Integer getValue() {
        return value;
    }

    public void setValue(Integer value) {
        this.value = value;
    }

    public Integer getDiscountAvailableStore() {
        return discountAvailableStore;
    }

    public void setDiscountAvailableStore(Integer discountAvailableStore) {
        this.discountAvailableStore = discountAvailableStore;
    }

    public String getRedempBeginDate() {
        return redempBeginDate;
    }

    public void setRedempBeginDate(String redempBeginDate) {
        this.redempBeginDate = redempBeginDate;
    }

    public String getRedempEndDate() {
        return redempEndDate;
    }

    public void setRedempEndDate(String redempEndDate) {
        this.redempEndDate = redempEndDate;
    }

    public Integer getRequestPointsAmount() {
        return requestPointsAmount;
    }

    public void setRequestPointsAmount(Integer requestPointsAmount) {
        this.requestPointsAmount = requestPointsAmount;
    }

    public Integer getLimitationPeriodType() {
        return limitationPeriodType;
    }

    public void setLimitationPeriodType(Integer limitationPeriodType) {
        this.limitationPeriodType = limitationPeriodType;
    }

    public Integer getLimitedRedeemTimes() {
        return limitedRedeemTimes;
    }

    public void setLimitedRedeemTimes(Integer limitedRedeemTimes) {
        this.limitedRedeemTimes = limitedRedeemTimes;
    }

    public Integer getWhetherCancelCollection() {
        return whetherCancelCollection;
    }

    public void setWhetherCancelCollection(Integer whetherCancelCollection) {
        this.whetherCancelCollection = whetherCancelCollection;
    }

    public Integer getMaxRedemptionPerTime() {
        return maxRedemptionPerTime;
    }

    public void setMaxRedemptionPerTime(Integer maxRedemptionPerTime) {
        this.maxRedemptionPerTime = maxRedemptionPerTime;
    }

    public Integer getNonMemberParticipation() {
        return nonMemberParticipation;
    }

    public void setNonMemberParticipation(Integer nonMemberParticipation) {
        this.nonMemberParticipation = nonMemberParticipation;
    }

    public Integer getReservePeriodModel() {
        return reservePeriodModel;
    }

    public void setReservePeriodModel(Integer reservePeriodModel) {
        this.reservePeriodModel = reservePeriodModel;
    }

    public Integer getRetentionPeriod() {
        return retentionPeriod;
    }

    public void setRetentionPeriod(Integer retentionPeriod) {
        this.retentionPeriod = retentionPeriod;
    }

    public String getRetentionDate() {
        return retentionDate;
    }

    public void setRetentionDate(String retentionDate) {
        this.retentionDate = retentionDate;
    }

    public Integer getInventoryQuantity() {
        return inventoryQuantity;
    }

    public void setInventoryQuantity(Integer inventoryQuantity) {
        this.inventoryQuantity = inventoryQuantity;
    }

    public Integer getRewardSource() {
        return rewardSource;
    }

    public void setRewardSource(Integer rewardSource) {
        this.rewardSource = rewardSource;
    }

    public String getPartnerName() {
        return partnerName;
    }

    public void setPartnerName(String partnerName) {
        this.partnerName = partnerName;
    }

    public String getSourceTenant() {
        return sourceTenant;
    }

    public void setSourceTenant(String sourceTenant) {
        this.sourceTenant = sourceTenant;
    }

    public Integer getParkingFeeType() {
        return parkingFeeType;
    }

    public void setParkingFeeType(Integer parkingFeeType) {
        this.parkingFeeType = parkingFeeType;
    }

    public Integer getParkingHours() {
        return parkingHours;
    }

    public void setParkingHours(Integer parkingHours) {
        this.parkingHours = parkingHours;
    }

    public BigDecimal getParkingAmount() {
        return parkingAmount;
    }

    public void setParkingAmount(BigDecimal parkingAmount) {
        this.parkingAmount = parkingAmount;
    }

    public String getMallCooCoupon() {
        return mallCooCoupon;
    }

    public void setMallCooCoupon(String mallCooCoupon) {
        this.mallCooCoupon = mallCooCoupon;
    }

    public String getPicmid() {
        return picmid;
    }

    public void setPicmid(String picmid) {
        this.picmid = picmid;
    }

    public Integer getRedemptionByPoint() {
        return redemptionByPoint;
    }

    public void setRedemptionByPoint(Integer redemptionByPoint) {
        this.redemptionByPoint = redemptionByPoint;
    }

    public List<String> getHomeMallQualifiedGradeList() {
        return homeMallQualifiedGradeList;
    }

    public void setHomeMallQualifiedGradeList(List<String> homeMallQualifiedGradeList) {
        this.homeMallQualifiedGradeList = homeMallQualifiedGradeList;
    }

    public List<String> getSpanMallQualifiedGradeList() {
        return spanMallQualifiedGradeList;
    }

    public void setSpanMallQualifiedGradeList(List<String> spanMallQualifiedGradeList) {
        this.spanMallQualifiedGradeList = spanMallQualifiedGradeList;
    }

    public List<String> getDesignatedMallList() {
        return designatedMallList;
    }

    public void setDesignatedMallList(List<String> designatedMallList) {
        this.designatedMallList = designatedMallList;
    }

    public Integer getNumberChange() {
        return numberChange;
    }

    public void setNumberChange(Integer numberChange) {
        this.numberChange = numberChange;
    }

    public List<RewardImage> getRewardImages() {
        return rewardImages;
    }

    public void setRewardImages(List<RewardImage> rewardImages) {
        this.rewardImages = rewardImages;
    }

    public static class RewardImage {

        /**
         * 图片名称
         *
         * @required
         */
        @JsonProperty("ImageName")
        private String imageName;

        /**
         * 适用平台
         * 图片适用的平台。值100000000为PC端，值100000001为移动端
         *
         * @required
         */
        @JsonProperty("UsePlatform")
        private Integer usePlatform;

        /**
         * 图片类型
         * 图片类型。值100000000为列表页面图片，值100000001为内容页面图片
         *
         * @required
         */
        @JsonProperty("ImageType")
        private Integer imageType;

        /**
         * 图片数据
         * 图片转成的Base64字符串。调用方将奖赏上传的图片文件直接传给CRM系统时用此参数。
         */
        @JsonProperty("ImageData")
        private String imageData;

        /**
         * 图片Url
         * 图片文件的Url。调用方将奖赏上传的图片文件先保存在本地服务器上，再传给CRM系统时用此参数。
         */
        @JsonProperty("ImageUrl")
        private String imageUrl;

        // Getters and Setters

        public String getImageName() {
            return imageName;
        }

        public void setImageName(String imageName) {
            this.imageName = imageName;
        }

        public Integer getUsePlatform() {
            return usePlatform;
        }

        public void setUsePlatform(Integer usePlatform) {
            this.usePlatform = usePlatform;
        }

        public Integer getImageType() {
            return imageType;
        }

        public void setImageType(Integer imageType) {
            this.imageType = imageType;
        }

        public String getImageData() {
            return imageData;
        }

        public void setImageData(String imageData) {
            this.imageData = imageData;
        }

        public String getImageUrl() {
            return imageUrl;
        }

        public void setImageUrl(String imageUrl) {
            this.imageUrl = imageUrl;
        }
    }
}


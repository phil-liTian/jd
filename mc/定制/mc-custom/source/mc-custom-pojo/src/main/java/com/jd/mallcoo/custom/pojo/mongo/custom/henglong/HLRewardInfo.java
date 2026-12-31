package com.jd.mallcoo.custom.pojo.mongo.custom.henglong;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfoV2;
import com.jd.mallcoo.custom.pojo.mongo.common.GameModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 创建更新奖赏清单
 * 方法名称: CreateReward
 * 说明：此接口调用之后创建出奖赏清单。
 */
@Document(collection = "HLRewardInfo")
public class HLRewardInfo extends BaseMallIdEntity {

    /**
     * Mallcoo奖赏编码
     * 传入mallcoo创建奖赏后生成的编号，此编码必须唯一
     */
    @Field(value = "MallcooRewardCode")
    private String mallcooRewardCode;

    /**
     * 奖赏类型
     * 选项，具体看下方明细表
     */
    @Field(value = "RewardType")
    private Integer rewardType;

    /**
     * 奖赏名称
     */
    @Field(value = "RewardName")
    private String rewardName;

    /**
     * 奖赏名称英文
     */
    @Field(value = "RewardNameEN")
    private String rewardNameEN;

    /**
     * 奖赏名称繁体
     */
    @Field(value = "RewardDescription")
    private String rewardDescription;

    /**
     * 展示优先级
     * 选项，具体看下方明细表
     */
    @Field(value = "DisplayPriorityLevel")
    private Integer displayPriorityLevel;

    /**
     * 兑换条款
     */
    @Field(value = "RedempClause")
    private String redempClause;

    /**
     * 奖赏子类型
     * 需传入通过2.38查询奖赏分类接口获取的详细分类名称文本
     */
    @Field(value = "RewardDetailTypeName")
    private List<String> rewardDetailTypeName;

    /**
     * 允许无消费客户领取
     * 值为1表示是，值为2表示否。
     */
    @Field(value = "NonConsumptionClaim")
    private Integer nonConsumptionClaim;

    /**
     * 在小程序隐藏
     * 值为1表示是，值为2表示否。
     */
    @Field(value = "SmallProgramHiding")
    private Integer smallProgramHiding;

    /**
     * 在CSP隐藏
     * 值为1表示是，值为2表示否。
     */
    @Field(value = "CSPHiding")
    private Integer cspHiding;

    /**
     * 奖赏描述
     */
    @Field(value = "RedempDesc")
    private String redempDesc;

    /**
     * 奖赏描述（英文）
     */
    @Field(value = "RewardDescriptionEN")
    private String rewardDescriptionEN;

    /**
     * 奖赏描述（繁体）
     */
    @Field(value = "RewardNameTraditional")
    private String rewardNameTraditional;

    /**
     * 状态
     * 选项，具体看下方明细表
     * 100000000	草稿  == MP 后台 异常状态
     * 100000001	启用
     * 100000002	停用
     */
    @Field(value = "StatusCode")
    private Integer statusCode;

    /**
     * 数据同步状态
     * 1-正常：CRM系统数据创建/更新同步均成功
     * 2-CRM同步失败：CRM系统创建
     */
    @Field(value = "CrmSyncStatus")
    private Integer crmSyncStatus;

    /**
     * 奖赏用途
     * 选项，具体看下方明细表
     */
    @Field(value = "RewardUse")
    private Integer rewardUse;

    /**
     * 会员课堂时间
     */
    @Field(value = "MemberClassTime")
    private String memberClassTime;

    /**
     * 会员课堂地址
     */
    @Field(value = "MemberClassAddress")
    private String memberClassAddress;

    /**
     * 使用开始时间
     * 时间格式：yyyy-MM-dd HH:mm:ss
     */
    @Field(value = "UseStartTime")
    private LocalDateTime useStartTime;

    /**
     * 使用结束时间
     * 时间格式：yyyy-MM-dd HH:mm:ss
     */
    @Field(value = "UseEndTime")
    private LocalDateTime useEndTime;

    /**
     * 面值
     * 整形，须大于0，不能有小数点
     */
    @Field(value = "Value")
    private Integer value;


    /**
     * 兑换开始时间
     * 时间格式：yyyy-MM-dd HH:mm:ss
     */
    @Field(value = "RedempBeginDate")
    private LocalDateTime redempBeginDate;

    /**
     * 兑换结束时间
     * 时间格式：yyyy-MM-dd HH:mm:ss
     */
    @Field(value = "RedempEndDate")
    private LocalDateTime redempEndDate;

    /**
     * 所需积分
     */
    @Field(value = "RequestPointsAmount")
    private Integer requestPointsAmount;

    /**
     * 限制期间类型
     * 选项，具体看下方明细表
     */
    @Field(value = "LimitationPeriodType")
    private Integer limitationPeriodType;

    /**
     * 限制兑换总数
     */
    @Field(value = "LimitedRedeemTimes")
    private Integer limitedRedeemTimes;

    /**
     * 可否取消领取
     * 值为1表示是，值为2表示否。
     */
    @Field(value = "WhetherCancelCollection")
    private Integer whetherCancelCollection;

    /**
     * 每次最多兑换数
     */
    @Field(value = "MaxRedemptionPerTime")
    private Integer maxRedemptionPerTime;

    /**
     * 允许非会员参与
     * 值为1表示是，值为2表示否。
     */
    @Field(value = "NonMemberParticipation")
    private Integer nonMemberParticipation;

    /**
     * 预留期模式
     * 选项，具体看下方明细表
     */
    @Field(value = "ReservePeriodModel")
    private Integer reservePeriodModel;

    /**
     * 预留期（X）天
     * 当预留模式为天数必填
     */
    @Field(value = "RetentionPeriod")
    private Integer retentionPeriod;

    /**
     * 预留日期
     * 当预留模式为日期必填，格式“YYYY-MM-DD”
     */
    @Field(value = "RetentionDate")
    private LocalDate retentionDate;

    /**
     * 奖赏来源
     * 选项，具体看下方明细表
     */
    @Field(value = "RewardSource")
    private Integer rewardSource;

    /**
     * 合作商名称
     * 当奖赏来源为合作商时填写
     */
    @Field(value = "PartnerName")
    private String partnerName;

    /**
     * 商户编号
     * 当奖赏来源为商户时填写，填写商户编号
     */
    @Field(value = "SourceTenant")
    private String sourceTenant;

    @Field(value = "ShopInfo")
    private ShopInfoV2 shopInfo;

    /**
     * 停车计费类型
     * 当奖赏类型为停车券的时候可填
     */
    @Field(value = "ParkingFeeType")
    private Integer parkingFeeType;

    /**
     * 停车小时数
     * 当奖赏类型为停车券的时候可填，单张停车券可抵扣的停车小时数。
     */
    @Field(value = "ParkingHours")
    private Integer parkingHours;

    /**
     * 停车金额
     * 当奖赏类型为停车券的时候可填，单张停车券可抵扣的停车金额。
     */
    @Field(value = "ParkingAmount")
    private BigDecimal parkingAmount;

    /**
     * 奖赏数量
     */
    @Field(value = "InventoryQuantity")
    private Integer inventoryQuantity;

//    /**
//     * 奖赏数量变动
//     * 当库存数量变动量，需要传入，比如增加库存（传：100），扣减库存（传：-100）
//     */
//    @Field(value = "NumberChange")
//    private Integer numberChange;

//    /**
//     * MallCoo券编码
//     * 当奖赏类型为MallCoo券或抽奖券的时候可填
//     */
//    @Field(value = "MallCooCoupon")
//    private String mallCooCoupon;
//
//    /**
//     * PICMID 投放ID
//     * 当奖赏类型为MallCoo券的时候可填
//     */
//    @Field(value = "PICMID")
//    private String picmid;

    /**
     * 券信息
     */
    @Field(value = "CouponInfo")
    private CouponInfoModel couponInfo;


    /**
     * 游戏信息
     */
    @Field("GameInfo")
    private GameModel gameInfo;

    /**
     * 是否可以积分兑换
     * 当奖赏类型为MallCoo券的时候可填
     */
    @Field(value = "RedemptionByPoint")
    private Integer redemptionByPoint;


    /**
     * 优惠可用商城
     * 选项，具体看下方明细表
     */
    @Field(value = "DiscountAvailableStore")
    private Integer discountAvailableStore;

    /**
     * HOME MALL 限定等級
     * 需传入通过2.19查询会员等级接口获取的等级编码文本
     */
    @Field(value = "HomeMallQualifiedGradeList")
    private List<String> homeMallQualifiedGradeList;

    /**
     * 跨mall限定等级
     * 当优惠可用商城不是“只限homemall”时填写，需传入通过2.19查询会员等级接口获取的等级编码文本
     */
    @Field(value = "SpanMallQualifiedGradeList")
    private List<String> spanMallQualifiedGradeList;

    /**
     * 指定商城
     * 当优惠可用商城为“指定商城”时填写
     */
    @Field(value = "DesignatedMallList")
    private List<Integer> designatedMallList;


    /**
     * 图片列表
     */
    @Field(value = "RewardImages")
    private List<RewardImage> rewardImages;

    @Field(value = "RewardTag")
    private String rewardTag;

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

    public Integer getCrmSyncStatus() {
        return crmSyncStatus;
    }

    public void setCrmSyncStatus(Integer crmSyncStatus) {
        this.crmSyncStatus = crmSyncStatus;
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

    public LocalDateTime getUseStartTime() {
        return useStartTime;
    }

    public void setUseStartTime(LocalDateTime useStartTime) {
        this.useStartTime = useStartTime;
    }

    public LocalDateTime getUseEndTime() {
        return useEndTime;
    }

    public void setUseEndTime(LocalDateTime useEndTime) {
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

    public LocalDateTime getRedempBeginDate() {
        return redempBeginDate;
    }

    public void setRedempBeginDate(LocalDateTime redempBeginDate) {
        this.redempBeginDate = redempBeginDate;
    }

    public LocalDateTime getRedempEndDate() {
        return redempEndDate;
    }

    public void setRedempEndDate(LocalDateTime redempEndDate) {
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

    public LocalDate getRetentionDate() {
        return retentionDate;
    }

    public void setRetentionDate(LocalDate retentionDate) {
        this.retentionDate = retentionDate;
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

    public Integer getInventoryQuantity() {
        return inventoryQuantity;
    }

    public void setInventoryQuantity(Integer inventoryQuantity) {
        this.inventoryQuantity = inventoryQuantity;
    }

//    public String getMallCooCoupon() {
//        return mallCooCoupon;
//    }
//
//    public void setMallCooCoupon(String mallCooCoupon) {
//        this.mallCooCoupon = mallCooCoupon;
//    }
//
//    public String getPicmid() {
//        return picmid;
//    }
//
//    public void setPicmid(String picmid) {
//        this.picmid = picmid;
//    }

    public CouponInfoModel getCouponInfo() {
        return couponInfo;
    }

    public void setCouponInfo(CouponInfoModel couponInfo) {
        this.couponInfo = couponInfo;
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

    public List<Integer> getDesignatedMallList() {
        return designatedMallList;
    }

    public void setDesignatedMallList(List<Integer> designatedMallList) {
        this.designatedMallList = designatedMallList;
    }

//    public Integer getNumberChange() {
//        return numberChange;
//    }
//
//    public void setNumberChange(Integer numberChange) {
//        this.numberChange = numberChange;
//    }

    public List<RewardImage> getRewardImages() {
        return rewardImages;
    }

    public void setRewardImages(List<RewardImage> rewardImages) {
        this.rewardImages = rewardImages;
    }

    public ShopInfoV2 getShopInfo() {
        return shopInfo;
    }

    public void setShopInfo(ShopInfoV2 shopInfo) {
        this.shopInfo = shopInfo;
    }

    public GameModel getGameInfo() {
        return gameInfo;
    }

    public void setGameInfo(GameModel gameInfo) {
        this.gameInfo = gameInfo;
    }

    /**
     * 图片列表对象
     */
    public static class RewardImage {

        /**
         * 图片名称
         *
         * @required
         */
        @Field(value = "ImageName")
        private String imageName;

        /**
         * 适用平台
         * 图片适用的平台。值100000000为PC端，值100000001为移动端
         *
         * @required
         */
        @Field(value = "UsePlatform")
        private Integer usePlatform;

        /**
         * 图片类型
         * 图片类型。值100000000为列表页面图片，值100000001为内容页面图片
         *
         * @required
         */
        @Field(value = "ImageType")
        private Integer imageType;

        /**
         * 图片数据
         * 图片转成的Base64字符串。调用方将奖赏上传的图片文件直接传给CRM系统时用此参数。
         */
        @Field(value = "ImageData")
        private String imageData;

        /**
         * 图片Url
         * 图片文件的Url。调用方将奖赏上传的图片文件先保存在本地服务器上，再传给CRM系统时用此参数。
         */
        @Field(value = "ImageUrl")
        private String imageUrl;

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


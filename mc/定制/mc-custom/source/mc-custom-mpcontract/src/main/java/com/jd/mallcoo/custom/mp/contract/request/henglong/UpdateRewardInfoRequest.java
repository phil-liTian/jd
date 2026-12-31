package com.jd.mallcoo.custom.mp.contract.request.henglong;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.GameModel;
import com.jd.mallcoo.custom.mp.contract.base.ShopInfoV2;
import com.jd.mallcoo.custom.mp.contract.response.henglong.GetRewardDetailImage;
import com.jd.mallcoo.custom.mp.contract.response.huiju.CouponInformationModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.List;

public class UpdateRewardInfoRequest extends BaseMallIDRequest {

    /*ID*/
    @ApiModelProperty(value = "ID")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }


    /**
     * Mallcoo奖赏编码
     * 传入mallcoo创建奖赏后生成的编号，此编码必须唯一
     */
    @ApiModelProperty(value = "Mallcoo奖赏编码")
    private String mallcooRewardCode;

    /**
     * 奖赏类型
     * 选项，具体看下方明细表
     */
    @ApiModelProperty(value = "奖赏类型")
    private Integer rewardType;

    /**
     * 奖赏名称
     */
    @ApiModelProperty(value = "奖赏名称")
    private String rewardName;

    /**
     * 奖赏名称英文
     */
    @ApiModelProperty(value = "奖赏名称英文")
    private String rewardNameEN;

    /**
     * 奖赏名称繁体
     */
    @ApiModelProperty(value = "奖赏名称繁体")
    private String rewardDescription;

    /**
     * 展示优先级
     * 选项，具体看下方明细表
     */
    @ApiModelProperty(value = "展示优先级")
    private Integer displayPriorityLevel;

    /**
     * 兑换条款
     */
    @ApiModelProperty(value = "兑换条款")
    private String redempClause;

    /**
     * 奖赏子类型
     * 需传入通过2.38查询奖赏分类接口获取的详细分类名称文本
     */
    @ApiModelProperty(value = "奖赏子类型")
    private List<String> rewardDetailTypeName;

    /**
     * 允许无消费客户领取
     * 值为1表示是，值为2表示否。
     */
    @ApiModelProperty(value = "允许无消费客户领取")
    private Integer nonConsumptionClaim;

    /**
     * 在小程序隐藏
     * 值为1表示是，值为2表示否。
     */
    @ApiModelProperty(value = "在小程序隐藏")
    private Integer smallProgramHiding;

    /**
     * 在CSP隐藏
     * 值为1表示是，值为2表示否。
     */
    @ApiModelProperty(value = "在CSP隐藏")
    private Integer cspHiding;

    /**
     * 奖赏描述
     */
    @ApiModelProperty(value = "奖赏描述")
    private String redempDesc;

    /**
     * 奖赏描述（英文）
     */
    @ApiModelProperty(value = "奖赏描述（英文）")
    private String rewardDescriptionEN;

    /**
     * 奖赏描述（繁体）
     */
    @ApiModelProperty(value = "奖赏描述（繁体）")
    private String rewardNameTraditional;

    /**
     * 状态
     * 选项，具体看下方明细表
     * 100000000	草稿  == MP 后台 异常状态
     * 100000001	启用
     * 100000002	停用
     */
    @ApiModelProperty(value = "状态")
    private Integer statusCode;

    /**
     * 奖赏用途
     * 选项，具体看下方明细表
     */
    @ApiModelProperty(value = "奖赏用途")
    private Integer rewardUse;

    /**
     * 会员课堂时间
     */
    @ApiModelProperty(value = "会员课堂时间")
    private String memberClassTime;

    /**
     * 会员课堂地址
     */
    @ApiModelProperty(value = "会员课堂地址")
    private String memberClassAddress;

    /**
     * 使用开始时间
     * 时间格式：yyyy-MM-dd HH:mm:ss
     */
    @ApiModelProperty(value = "使用开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime useStartTime;

    /**
     * 使用结束时间
     * 时间格式：yyyy-MM-dd HH:mm:ss
     */
    @ApiModelProperty(value = "使用结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime useEndTime;

    /**
     * 面值
     * 整形，须大于0，不能有小数点
     */
    @ApiModelProperty(value = "面值")
    private Integer value;

    /**
     * 兑换开始时间
     * 时间格式：yyyy-MM-dd HH:mm:ss
     */
    @ApiModelProperty(value = "兑换开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime redempBeginDate;

    /**
     * 兑换结束时间
     * 时间格式：yyyy-MM-dd HH:mm:ss
     */
    @ApiModelProperty(value = "兑换结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime redempEndDate;

    /**
     * 所需积分
     */
    @ApiModelProperty(value = "所需积分")
    private Integer requestPointsAmount;

    /**
     * 限制期间类型
     * 选项，具体看下方明细表
     */
    @ApiModelProperty(value = "限制期间类型")
    private Integer limitationPeriodType;

    /**
     * 限制兑换总数
     */
    @ApiModelProperty(value = "限制兑换总数")
    private Integer limitedRedeemTimes;

    /**
     * 可否取消领取
     * 值为1表示是，值为2表示否。
     */
    @ApiModelProperty(value = "可否取消领取")
    private Integer whetherCancelCollection;

    /**
     * 每次最多兑换数
     */
    @ApiModelProperty(value = "每次最多兑换数")
    private Integer maxRedemptionPerTime;

    /**
     * 允许非会员参与
     * 值为1表示是，值为2表示否。
     */
    @ApiModelProperty(value = "允许非会员参与")
    private Integer nonMemberParticipation;

    /**
     * 预留期模式
     * 选项，具体看下方明细表
     */
    @ApiModelProperty(value = "预留期模式")
    private Integer reservePeriodModel;

    /**
     * 预留期（X）天
     * 当预留模式为天数必填
     */
    @ApiModelProperty(value = "预留期（X）天")
    private Integer retentionPeriod;

    /**
     * 预留日期
     * 当预留模式为日期必填，格式“YYYY-MM-DD”
     */
    @ApiModelProperty(value = "预留日期")
    @JsonFormat(pattern = "yyyy-MM-dd",timezone = "GMT+8")
    private LocalDate retentionDate;
//    @ApiModelProperty(value = "丢失时间",name = "Time")
//    @JsonProperty("Time")
//    @JsonFormat(pattern = "yyyy-MM-dd",timezone = "GMT+8")
//    private LocalDate time;

    /**
     * 奖赏来源
     * 选项，具体看下方明细表
     */
    @ApiModelProperty(value = "奖赏来源")
    private Integer rewardSource;

    /**
     * 合作商名称
     * 当奖赏来源为合作商时填写
     */
    @ApiModelProperty(value = "合作商名称")
    private String partnerName;

//    /**
//     * 商户编号
//     * 当奖赏来源为商户时填写，填写商户编号
//     */
//    @ApiModelProperty(value = "商户编号")
//    private String sourceTenant;

    @ApiModelProperty(value = "商户信息")
    private ShopInfoV2 shopInfo;

    /**
     * 停车计费类型
     * 当奖赏类型为停车券的时候可填
     */
    @ApiModelProperty(value = "停车计费类型")
    private Integer parkingFeeType;

    /**
     * 停车小时数
     * 当奖赏类型为停车券的时候可填，单张停车券可抵扣的停车小时数。
     */
    @ApiModelProperty(value = "停车小时数")
    private Integer parkingHours;

    /**
     * 停车金额
     * 当奖赏类型为停车券的时候可填，单张停车券可抵扣的停车金额。
     */
    @ApiModelProperty(value = "停车金额")
    private BigDecimal parkingAmount;

    /**
     * 奖赏数量
     */
    @ApiModelProperty(value = "奖赏数量")
    private Integer inventoryQuantity;

    /**
     * 奖赏数量变动
     * 当库存数量变动量，需要传入，比如增加库存（传：100），扣减库存（传：-100）
     */
    @ApiModelProperty(value = "奖赏数量变动")
    private Integer numberChange;

//    /**
//     * MallCoo券编码
//     * 当奖赏类型为MallCoo券或抽奖券的时候可填
//     */
//    @ApiModelProperty(value = "MallCoo券编码")
//    private String mallCooCoupon;
//
//    /**
//     * PICMID 投放ID
//     * 当奖赏类型为MallCoo券的时候可填
//     */
//    @ApiModelProperty(value = "PICMID 投放ID")
//    private String picmid;

    /**
     * 券信息
     */
    @ApiModelProperty(value = "券信息")
    private CouponInformationModel couponInfo;

    /**
     * 游戏信息
     */
    @ApiModelProperty(value = "游戏信息")
    private GameModel gameInfo;

    /**
     * 是否可以积分兑换
     * 当奖赏类型为MallCoo券的时候可填
     */
    @ApiModelProperty(value = "是否可以积分兑换")
    private Integer redemptionByPoint;


    /**
     * 优惠可用商城
     * 选项，具体看下方明细表
     */
    @ApiModelProperty(value = "优惠可用商城")
    private Integer discountAvailableStore;

    /**
     * 指定商城
     * 当优惠可用商城为“指定商城”时填写
     */
    @ApiModelProperty(value = "指定商城")
    private List<Integer> designatedMallList;

    /**
     * HOME MALL 限定等級
     * 需传入通过2.19查询会员等级接口获取的等级编码文本
     */
    @ApiModelProperty(value = "HOME MALL 限定等級")
    private List<String> homeMallQualifiedGradeList;


    /**
     * 跨mall限定等级
     * 当优惠可用商城不是“只限homemall”时填写，需传入通过2.19查询会员等级接口获取的等级编码文本
     */
    @ApiModelProperty(value = "跨mall限定等级")
    private List<String> spanMallQualifiedGradeList;



    /**
     * 图片列表
     */
    @ApiModelProperty(value = "图片列表")
    private List<GetRewardDetailImage> rewardImages;

    @ApiModelProperty(value = "奖赏标签")
    private String rewardTag;

    public GameModel getGameInfo() {
        return gameInfo;
    }

    public void setGameInfo(GameModel gameInfo) {
        this.gameInfo = gameInfo;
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

//    public String getSourceTenant() {
//        return sourceTenant;
//    }
//
//    public void setSourceTenant(String sourceTenant) {
//        this.sourceTenant = sourceTenant;
//    }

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

    public Integer getNumberChange() {
        return numberChange;
    }

    public void setNumberChange(Integer numberChange) {
        this.numberChange = numberChange;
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

    public CouponInformationModel getCouponInfo() {
        return couponInfo;
    }

    public void setCouponInfo(CouponInformationModel couponInfo) {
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

    public List<GetRewardDetailImage> getRewardImages() {
        return rewardImages;
    }

    public void setRewardImages(List<GetRewardDetailImage> rewardImages) {
        this.rewardImages = rewardImages;
    }

    public ShopInfoV2 getShopInfo() {
        return shopInfo;
    }

    public void setShopInfo(ShopInfoV2 shopInfo) {
        this.shopInfo = shopInfo;
    }
}

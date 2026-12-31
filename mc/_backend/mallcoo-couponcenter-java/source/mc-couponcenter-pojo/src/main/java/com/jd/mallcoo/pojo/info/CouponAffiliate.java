package com.jd.mallcoo.pojo.info;

import com.jd.mallcoo.pojo.entity.*;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.time.Duration;
import java.util.List;

/**
 * 券附属规则表
 */
@Document(collection = "CouponAffiliate")
public class CouponAffiliate {

    /**
     * 主键
     */
    @Id
    private String id;

    /**
     * 券ID（券中心CardVoucherInfo.ID）
     */
    @Field("CouponID")
    private long couponID;

    /**
     * 券ID（券模块的券ID）
     */
    @Field("PlatformCouponID")
    private long platformCouponID;

    /**
     * 券模块的卡券模板ID
     */
    @Field("PlatformRuleID")
    private long platformRuleID;

    /**
     * 券模块的卡券模板编号
     */
    @Field("PlatformRuleNo")
    private String platformRuleNo;

    /**
     * 券中心的卡券模板ID
     */
    @Field("CouponCenterRuleID")
    private long couponCenterRuleID;

    /**
     * 券中心的卡券模板编号
     */
    @Field("CouponCenterRuleNo")
    private String couponCenterRuleNo;

    /**
     * 券名称(标题)
     */
    @Field("Name")
    private String name;

    /**
     * 卡券类型
     * 注：原C#中为CardVoucherType枚举类型
     */
    @Field("Type")
    private int type;

    /**
     * 是否第三方券
     */
    @Field("IsThirdVCode")
    private boolean isThirdVCode;

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallID;

    /**
     * 副标题
     */
    @Field("Subtitle")
    private String subtitle;

    /**
     * 单张成本[元]
     */
    @Field("SingleCosts")
    private double singleCosts;

    /**
     * 卡券颜色
     */
    @Field("Color")
    private String color;

    /**
     * 减免金额【代金券专用】
     */
    @Field("ReduceMoney")
    private Double reduceMoney;

    /**
     * 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
     */
    @Field("Deductible")
    private Double deductible;

    /**
     * 折扣额度【折扣券专用】
     */
    @Field("DiscountAmount")
    private Double discountAmount;

    /**
     * 简介
     */
    @Field("Desc")
    private String desc;

    /**
     * 封面图片
     */
    @Field("CoverImage")
    private String coverImage;

    /**
     * 图文介绍
     */
    @Field("GraphicDescList")
    private List<GraphicDesc> graphicDescList;

    /**
     * 客服电话
     */
    @Field("ConsumerHotline")
    private String consumerHotline;

    /**
     * 商务服务集合
     */
    @Field("BusineServiceList")
    private List<Long> busineServiceList;

    /**
     * 有效期类别
     * 注：原C#中为IndateType枚举类型
     */
    @Field("IndateType")
    private int indateType;

    /**
     * 固定日期[开始]
     */
    @Field("FixedDateBegin")
    private LocalDateTime fixedDateBegin;

    /**
     * 固定日期[结束]
     */
    @Field("FixedDateEnd")
    private LocalDateTime fixedDateEnd;

    /**
     * 延后生效天数
     */
    @Field("DelayEffectiveDays")
    private int delayEffectiveDays;

    /**
     * 延后生效天数的时分秒
     */
    @Field("DelayEffectiveTime")
    private String delayEffectiveTime;

    /**
     * 有效天数
     */
    @Field("EffectiveDays")
    private int effectiveDays;

    /**
     * 有效天数的时分秒
     */
    @Field("EffectiveTime")
    private String effectiveTime;

    /**
     * 相对有效期周期类别
     * 注：原C#中为DateCycleType枚举类型
     */
    @Field("DateCycleType")
    private int dateCycleType;

    /**
     * 部分时段集合(存储：1 [代表周一]，2 [代表周二]...)
     */
    @Field("PartTimeList")
    private List<Integer> partTimeList;

    /**
     * 部分日期集合
     */
    @Field("PartDateList")
    private List<PartDate> partDateList;

    /**
     * 用户是否可以分享领券链接
     */
    @Field("IsShareLQLink")
    private boolean isShareLQLink;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     * 注：原C#中为VerificationType枚举类型
     */
    @Field("Verification")
    private int verification;

    /**
     * 是否开启口令验证[如果启用了微信券体系，没有此选项]
     */
    @Field("IsPwdForVerify")
    private boolean isPwdForVerify;

    /**
     * 操作提示 / 使用提示说明
     */
    @Field("OperationTips")
    private String operationTips;

    /**
     * 使用须知
     */
    @Field("UseDesc")
    private String useDesc;

    /**
     * 商场Logo
     */
    @Field("MallLogo")
    private String mallLogo;

    /**
     * 抵用金额(元)
     */
    @Field("InsteadMoney")
    private double insteadMoney;

    /**
     * 抵消时常(分钟)
     */
    @Field("InsteadTime")
    private long insteadTime;

    /**
     * 兑换说明
     */
    @Field("ExchangeInfo")
    private String exchangeInfo;

    /**
     * 优惠说明
     */
    @Field("YouHuiInfo")
    private String youHuiInfo;

    /**
     * 单张补贴
     */
    @Field("Subsidy")
    private double subsidy;

    /**
     * 券码展示类型
     * 注：原C#中为CouponShowType枚举类型
     */
    @Field("ShowType")
    private int showType;

    /**
     * 每日可用时段
     */
    @Field("DPTList")
    private List<DailyPartTime> dptList;

    /**
     * 是否全部业务都支持（true：全部业务都支持核销）
     */
    @Field("IsAllApplyBusiness")
    private boolean isAllApplyBusiness;

    /**
     * 支持核销的业务渠道集合
     * 注：原C#中为CouponChangeChannelV2枚举类型的List
     */
    @Field("ApplyChannelList")
    private List<Integer> applyChannelList;

    /**
     * 券使用方式说明
     */
    @Field("UsageExplain")
    private String usageExplain;

    /**
     * 券平台类别
     * 注：原C#中为PlatformType枚举类型
     */
    @Field("PlatformType")
    private int platformType;

    /**
     * 券使用按钮
     */
    @Field("UseButton")
    private UseButton useButton;

    /**
     * 集团券模板ID【仅集团券模板分配到商场去的此列有值】
     */
    @Field("GroupRuleID")
    private long groupRuleID;

    /**
     * 集团券模板编号【仅集团券模板分配到商场去的此列有值】
     */
    @Field("GroupRuleNo")
    private String groupRuleNo;

    /**
     * 商户券模板ID【仅商户赠与商场的券模板此列有值】
     */
    @Field("ShopRuleID")
    private long shopRuleID;

    /**
     * 商户券模板编号【仅商户赠与商场的券模板此列有值】
     */
    @Field("ShopRuleNo")
    private String shopRuleNo;

    /**
     * 备用字段1
     */
    @Field("Remark1")
    private RemarkNode remark1;

    /**
     * 备用字段2
     */
    @Field("Remark2")
    private RemarkNode remark2;

    /**
     * 备用字段3
     */
    @Field("Remark3")
    private RemarkNode remark3;

    /**
     * 备用字段4
     */
    @Field("Remark4")
    private RemarkNode remark4;

    /**
     * 备用字段5
     */
    @Field("Remark5")
    private RemarkNode remark5;

    /**
     * 备用字段6
     */
    @Field("Remark6")
    private RemarkNode remark6;

    /**
     * 备用字段7
     */
    @Field("Remark7")
    private RemarkNode remark7;

    /**
     * 备用字段8
     */
    @Field("Remark8")
    private RemarkNode remark8;

    /**
     * 备用字段9
     */
    @Field("Remark9")
    private RemarkNode remark9;

    /**
     * 备用字段10
     */
    @Field("Remark10")
    private RemarkNode remark10;

    /**
     * 可转赠次数
     */
    @Field("DonationCount")
    private int donationCount;

    /**
     * 是否开启使用范围（true：开启，false：不开启）
     */
    @Field("IsUseDist")
    private boolean isUseDist;

    /**
     * 使用范围距离（单位：千米）
     */
    @Field("DistKM")
    private double distKM;

    /**
     * 跳转按钮配置
     */
    @Field("JumpButton")
    private JumpButton jumpButton;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 最后修改人ID
     */
    @Field("UpdateID")
    private long updateID;

    /**
     * 最后修改人名称
     */
    @Field("UpdateName")
    private String updateName;

    /**
     * 最后修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 状态
     * 注：原C#中为State枚举类型
     */
    @Field("State")
    private int state;

    /**
     * 构造函数
     */
    public CouponAffiliate() {
        this.state = 3; // 假设State.Normal的值为0
        this.createTime = LocalDateTime.now();
        this.updateTime = LocalDateTime.now();
    }

    // Getter and Setter methods


    public String getId() {
        return this.id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public long getCouponID() {
        return this.couponID;
    }

    public void setCouponID(long couponID) {
        this.couponID = couponID;
    }

    public long getPlatformCouponID() {
        return this.platformCouponID;
    }

    public void setPlatformCouponID(long platformCouponID) {
        this.platformCouponID = platformCouponID;
    }

    public long getPlatformRuleID() {
        return this.platformRuleID;
    }

    public void setPlatformRuleID(long platformRuleID) {
        this.platformRuleID = platformRuleID;
    }

    public String getPlatformRuleNo() {
        return this.platformRuleNo;
    }

    public void setPlatformRuleNo(String platformRuleNo) {
        this.platformRuleNo = platformRuleNo;
    }

    public long getCouponCenterRuleID() {
        return this.couponCenterRuleID;
    }

    public void setCouponCenterRuleID(long couponCenterRuleID) {
        this.couponCenterRuleID = couponCenterRuleID;
    }

    public String getCouponCenterRuleNo() {
        return this.couponCenterRuleNo;
    }

    public void setCouponCenterRuleNo(String couponCenterRuleNo) {
        this.couponCenterRuleNo = couponCenterRuleNo;
    }

    public String getName() {
        return this.name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public int getType() {
        return this.type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public boolean getIsThirdVCode() {
        return this.isThirdVCode;
    }

    public void setIsThirdVCode(boolean thirdVCode) {
        this.isThirdVCode = thirdVCode;
    }

    public long getMallID() {
        return this.mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public String getSubtitle() {
        return this.subtitle;
    }

    public void setSubtitle(String subtitle) {
        this.subtitle = subtitle;
    }

    public double getSingleCosts() {
        return this.singleCosts;
    }

    public void setSingleCosts(double singleCosts) {
        this.singleCosts = singleCosts;
    }

    public String getColor() {
        return this.color;
    }

    public void setColor(String color) {
        this.color = color;
    }

    public Double getReduceMoney() {
        return this.reduceMoney;
    }

    public void setReduceMoney(Double reduceMoney) {
        this.reduceMoney = reduceMoney;
    }

    public Double getDeductible() {
        return this.deductible;
    }

    public void setDeductible(Double deductible) {
        this.deductible = deductible;
    }

    public Double getDiscountAmount() {
        return this.discountAmount;
    }

    public void setDiscountAmount(Double discountAmount) {
        this.discountAmount = discountAmount;
    }

    public String getDesc() {
        return this.desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getCoverImage() {
        return this.coverImage;
    }

    public void setCoverImage(String coverImage) {
        this.coverImage = coverImage;
    }

    public List<GraphicDesc> getGraphicDescList() {
        return this.graphicDescList;
    }

    public void setGraphicDescList(List<GraphicDesc> graphicDescList) {
        this.graphicDescList = graphicDescList;
    }

    public String getConsumerHotline() {
        return this.consumerHotline;
    }

    public void setConsumerHotline(String consumerHotline) {
        this.consumerHotline = consumerHotline;
    }

    public List<Long> getBusineServiceList() {
        return this.busineServiceList;
    }

    public void setBusineServiceList(List<Long> busineServiceList) {
        this.busineServiceList = busineServiceList;
    }

    public int getIndateType() {
        return this.indateType;
    }

    public void setIndateType(int indateType) {
        this.indateType = indateType;
    }

    public LocalDateTime getFixedDateBegin() {
        return this.fixedDateBegin;
    }

    public void setFixedDateBegin(LocalDateTime fixedDateBegin) {
        this.fixedDateBegin = fixedDateBegin;
    }

    public LocalDateTime getFixedDateEnd() {
        return this.fixedDateEnd;
    }

    public void setFixedDateEnd(LocalDateTime fixedDateEnd) {
        this.fixedDateEnd = fixedDateEnd;
    }

    public int getDelayEffectiveDays() {
        return this.delayEffectiveDays;
    }

    public void setDelayEffectiveDays(int delayEffectiveDays) {
        this.delayEffectiveDays = delayEffectiveDays;
    }

    public String getDelayEffectiveTime() {
        return this.delayEffectiveTime;
    }

    public void setDelayEffectiveTime(String delayEffectiveTime) {
        this.delayEffectiveTime = delayEffectiveTime;
    }

    public int getEffectiveDays() {
        return this.effectiveDays;
    }

    public void setEffectiveDays(int effectiveDays) {
        this.effectiveDays = effectiveDays;
    }

    public String getEffectiveTime() {
        return this.effectiveTime;
    }

    public void setEffectiveTime(String effectiveTime) {
        this.effectiveTime = effectiveTime;
    }

    public int getDateCycleType() {
        return this.dateCycleType;
    }

    public void setDateCycleType(int dateCycleType) {
        this.dateCycleType = dateCycleType;
    }

    public List<Integer> getPartTimeList() {
        return this.partTimeList;
    }

    public void setPartTimeList(List<Integer> partTimeList) {
        this.partTimeList = partTimeList;
    }

    public List<PartDate> getPartDateList() {
        return this.partDateList;
    }

    public void setPartDateList(List<PartDate> partDateList) {
        this.partDateList = partDateList;
    }

    public boolean getIsShareLQLink() {
        return this.isShareLQLink;
    }

    public void setIsShareLQLink(boolean shareLQLink) {
        this.isShareLQLink = shareLQLink;
    }

    public int getVerification() {
        return this.verification;
    }

    public void setVerification(int verification) {
        this.verification = verification;
    }

    public boolean getIsPwdForVerify() {
        return this.isPwdForVerify;
    }

    public void setIsPwdForVerify(boolean pwdForVerify) {
        this.isPwdForVerify = pwdForVerify;
    }

    public String getOperationTips() {
        return this.operationTips;
    }

    public void setOperationTips(String operationTips) {
        this.operationTips = operationTips;
    }

    public String getUseDesc() {
        return this.useDesc;
    }

    public void setUseDesc(String useDesc) {
        this.useDesc = useDesc;
    }

    public String getMallLogo() {
        return this.mallLogo;
    }

    public void setMallLogo(String mallLogo) {
        this.mallLogo = mallLogo;
    }

    public double getInsteadMoney() {
        return this.insteadMoney;
    }

    public void setInsteadMoney(double insteadMoney) {
        this.insteadMoney = insteadMoney;
    }

    public long getInsteadTime() {
        return this.insteadTime;
    }

    public void setInsteadTime(long insteadTime) {
        this.insteadTime = insteadTime;
    }

    public String getExchangeInfo() {
        return this.exchangeInfo;
    }

    public void setExchangeInfo(String exchangeInfo) {
        this.exchangeInfo = exchangeInfo;
    }

    public String getYouHuiInfo() {
        return this.youHuiInfo;
    }

    public void setYouHuiInfo(String youHuiInfo) {
        this.youHuiInfo = youHuiInfo;
    }

    public double getSubsidy() {
        return this.subsidy;
    }

    public void setSubsidy(double subsidy) {
        this.subsidy = subsidy;
    }

    public int getShowType() {
        return this.showType;
    }

    public void setShowType(int showType) {
        this.showType = showType;
    }

    public List<DailyPartTime> getDPTList() {
        return this.dptList;
    }

    public void setDPTList(List<DailyPartTime> dptList) {
        this.dptList = dptList;
    }

    public boolean getIsAllApplyBusiness() {
        return this.isAllApplyBusiness;
    }

    public void setIsAllApplyBusiness(boolean allApplyBusiness) {
        this.isAllApplyBusiness = allApplyBusiness;
    }

    public List<Integer> getApplyChannelList() {
        return this.applyChannelList;
    }

    public void setApplyChannelList(List<Integer> applyChannelList) {
        this.applyChannelList = applyChannelList;
    }

    public String getUsageExplain() {
        return this.usageExplain;
    }

    public void setUsageExplain(String usageExplain) {
        this.usageExplain = usageExplain;
    }

    public int getPlatformType() {
        return this.platformType;
    }

    public void setPlatformType(int platformType) {
        this.platformType = platformType;
    }

    public UseButton getUseButton() {
        return this.useButton;
    }

    public void setUseButton(UseButton useButton) {
        this.useButton = useButton;
    }

    public long getGroupRuleID() {
        return this.groupRuleID;
    }

    public void setGroupRuleID(long groupRuleID) {
        this.groupRuleID = groupRuleID;
    }

    public String getGroupRuleNo() {
        return this.groupRuleNo;
    }

    public void setGroupRuleNo(String groupRuleNo) {
        this.groupRuleNo = groupRuleNo;
    }

    public long getShopRuleID() {
        return this.shopRuleID;
    }

    public void setShopRuleID(long shopRuleID) {
        this.shopRuleID = shopRuleID;
    }

    public String getShopRuleNo() {
        return this.shopRuleNo;
    }

    public void setShopRuleNo(String shopRuleNo) {
        this.shopRuleNo = shopRuleNo;
    }

    public RemarkNode getRemark1() {
        return this.remark1;
    }

    public void setRemark1(RemarkNode remark1) {
        this.remark1 = remark1;
    }

    public RemarkNode getRemark2() {
        return this.remark2;
    }

    public void setRemark2(RemarkNode remark2) {
        this.remark2 = remark2;
    }

    public RemarkNode getRemark3() {
        return this.remark3;
    }

    public void setRemark3(RemarkNode remark3) {
        this.remark3 = remark3;
    }

    public RemarkNode getRemark4() {
        return this.remark4;
    }

    public void setRemark4(RemarkNode remark4) {
        this.remark4 = remark4;
    }

    public RemarkNode getRemark5() {
        return this.remark5;
    }

    public void setRemark5(RemarkNode remark5) {
        this.remark5 = remark5;
    }

    public RemarkNode getRemark6() {
        return this.remark6;
    }

    public void setRemark6(RemarkNode remark6) {
        this.remark6 = remark6;
    }

    public RemarkNode getRemark7() {
        return this.remark7;
    }

    public void setRemark7(RemarkNode remark7) {
        this.remark7 = remark7;
    }

    public RemarkNode getRemark8() {
        return this.remark8;
    }

    public void setRemark8(RemarkNode remark8) {
        this.remark8 = remark8;
    }

    public RemarkNode getRemark9() {
        return this.remark9;
    }

    public void setRemark9(RemarkNode remark9) {
        this.remark9 = remark9;
    }

    public RemarkNode getRemark10() {
        return this.remark10;
    }

    public void setRemark10(RemarkNode remark10) {
        this.remark10 = remark10;
    }

    public int getDonationCount() {
        return this.donationCount;
    }

    public void setDonationCount(int donationCount) {
        this.donationCount = donationCount;
    }

    public boolean getIsUseDist() {
        return this.isUseDist;
    }

    public void setIsUseDist(boolean useDist) {
        this.isUseDist = useDist;
    }

    public double getDistKM() {
        return this.distKM;
    }

    public void setDistKM(double distKM) {
        this.distKM = distKM;
    }

    public JumpButton getJumpButton() {
        return this.jumpButton;
    }

    public void setJumpButton(JumpButton jumpButton) {
        this.jumpButton = jumpButton;
    }

    public LocalDateTime getCreateTime() {
        return this.createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public long getUpdateID() {
        return this.updateID;
    }

    public void setUpdateID(long updateID) {
        this.updateID = updateID;
    }

    public String getUpdateName() {
        return this.updateName;
    }

    public void setUpdateName(String updateName) {
        this.updateName = updateName;
    }

    public LocalDateTime getUpdateTime() {
        return this.updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public int getState() {
        return this.state;
    }

    public void setState(int state) {
        this.state = state;
    }
}


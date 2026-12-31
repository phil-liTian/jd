package com.jd.mallcoo.service.contract.dto.v1.rule.model;

import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.DailyPartTimeDto;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.JoinMallDto;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.JoinShopDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.Duration;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 获取投放的券模板基本信息列表 出参
 */
@ApiModel("获取投放的券模板基本信息列表 出参")
public class GetRuleByPutIDsModel {

    @ApiModelProperty(value = "券模板ID", required = false)
    private long CouponRuleID;

    @ApiModelProperty(value = "券模板编号", required = false)
    private String RuleNo;

    @ApiModelProperty(value = "投放ID", required = false)
    private long PICMID;

    @ApiModelProperty(value = "券名称(标题)", required = false)
    private String Name;

    @ApiModelProperty(value = "副标题", required = false)
    private String Subtitle;

    @ApiModelProperty(value = "单张成本[元]", required = false)
    private double SingleCosts;

    @ApiModelProperty(value = "卡券类型（CardVoucherType 枚举类型）", required = false)
    private int Type;

    @ApiModelProperty(value = "卡券类型描述", required = false)
    private String TypeDesc;

    @ApiModelProperty(value = "券有效期描述", required = false)
    private String ValidityPeriod;

    @ApiModelProperty(value = "券Logo集合", required = false)
    private List<String> LogoList;

    @ApiModelProperty(value = "商场Logo", required = false)
    private String MallLogo;

    @ApiModelProperty(value = "核销方（1:不用核销 2：商场 3：商家）（VerificationType 枚举类型）", required = false)
    private int Verification;

    @ApiModelProperty(value = "参与商场集合（适用商场）", required = false)
    private List<JoinMallDto> JoinMallList;

    @ApiModelProperty(value = "参与商家集合（核销商户）", required = false)
    private List<JoinShopDto> JoinShopList;

    @ApiModelProperty(value = "券平台类别（PlatformType 枚举类型）", required = false)
    private int PlatformType;

    @ApiModelProperty(value = "减免金额【代金券专用】", required = false)
    private Double ReduceMoney;

    @ApiModelProperty(value = "抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】", required = false)
    private Double Deductible;

    @ApiModelProperty(value = "折扣额度【折扣券专用】", required = false)
    private Double DiscountAmount;

    @ApiModelProperty(value = "抵用金额(元)", required = false)
    private double InsteadMoney;

    @ApiModelProperty(value = "抵消时常(分钟)", required = false)
    private long InsteadTime;

    @ApiModelProperty(value = "是否第三方券", required = false)
    private boolean IsThirdVCode;

    @ApiModelProperty(value = "客服电话", required = false)
    private String ConsumerHotline;

    @ApiModelProperty(value = "简介", required = false)
    private String Desc;

    @ApiModelProperty(value = "有效期类别（IndateType 枚举类型）", required = false)
    private int IndateType;

    @ApiModelProperty(value = "固定日期[开始]", required = false)
    private LocalDateTime FixedDateBegin;

    @ApiModelProperty(value = "固定日期[结束]", required = false)
    private LocalDateTime FixedDateEnd;

    @ApiModelProperty(value = "延后生效天数", required = false)
    private int DelayEffectiveDays;

    @ApiModelProperty(value = "延后生效天数的时分秒", required = false)
    private String DelayEffectiveTime;

    @ApiModelProperty(value = "有效天数", required = false)
    private int EffectiveDays;

    @ApiModelProperty(value = "有效天数的时分秒", required = false)
    private String EffectiveTime;

    @ApiModelProperty(value = "相对有效期周期类别（DateCycleType 枚举类型）", required = false)
    private int DateCycleType;

    @ApiModelProperty(value = "部分时段集合(存储：1 [代表周一]，2 [代表周二]...)", required = false)
    private List<Integer> PartTimeList;

    @ApiModelProperty(value = "每日可用时段", required = false)
    private List<DailyPartTimeDto> DPTList;

    @ApiModelProperty(value = "使用须知", required = false)
    private String UseDesc;

    @ApiModelProperty(value = "兑换说明", required = false)
    private String ExchangeInfo;

    @ApiModelProperty(value = "优惠说明", required = false)
    private String YouHuiInfo;

    @ApiModelProperty(value = "单张补贴", required = false)
    private double Subsidy;

    @ApiModelProperty(value = "库存总数(大于等于0)", required = false)
    private int StoreCount;

    @ApiModelProperty(value = "剩余库存", required = false)
    private int StoreOverCount;

    @ApiModelProperty(value = "库存总数(大于等于0)", required = false)
    private int PutStoreCount;

    @ApiModelProperty(value = "剩余库存", required = false)
    private int PutStoreOverCount;

    @ApiModelProperty(value = "每人最多领取数量（输入数字正整数）", required = false)
    private int EPMaxGet;

    @ApiModelProperty(value = "是否开启每人无限领取", required = false)
    private boolean IsEPMaxGetInfinite;

    @ApiModelProperty(value = "每日最多领取数量（输入数字正整数）", required = false)
    private int EDMaxGet;

    @ApiModelProperty(value = "是否开启每日无限领取", required = false)
    private boolean IsEDMaxGetInfinite;

    @ApiModelProperty(value = "每人每日最多领取数量（输入数字正整数）", required = false)
    private int EPEDMaxGet;

    @ApiModelProperty(value = "是否开启每人每日无限领取（加“?”是为了兼容老的数据和操作）", required = false)
    private boolean IsEPEDMaxGetInfinite;

    @ApiModelProperty(value = "指定用户已领取数量【关闭对应无限领取且传入了用户后此列才有值，否则为0】", required = false)
    private int EPGet;

    @ApiModelProperty(value = "今日已领取数量【关闭对应无限领取后此列才有值，否则为0】", required = false)
    private int EDGet;

    @ApiModelProperty(value = "指定用户今日最多领取数量【关闭对应无限领取且传入了用户后此列有值，否则为0】", required = false)
    private int EPEDGet;

    public long getCouponRuleID() {
        return CouponRuleID;
    }

    public void setCouponRuleID(long couponRuleID) {
        CouponRuleID = couponRuleID;
    }

    public String getRuleNo() {
        return RuleNo;
    }

    public void setRuleNo(String ruleNo) {
        RuleNo = ruleNo;
    }

    public long getPICMID() {
        return PICMID;
    }

    public void setPICMID(long PICMID) {
        this.PICMID = PICMID;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public String getSubtitle() {
        return Subtitle;
    }

    public void setSubtitle(String subtitle) {
        Subtitle = subtitle;
    }

    public double getSingleCosts() {
        return SingleCosts;
    }

    public void setSingleCosts(double singleCosts) {
        SingleCosts = singleCosts;
    }

    public int getType() {
        return Type;
    }

    public void setType(int type) {
        Type = type;
    }

    public String getTypeDesc() {
        return TypeDesc;
    }

    public void setTypeDesc(String typeDesc) {
        TypeDesc = typeDesc;
    }

    public String getValidityPeriod() {
        return ValidityPeriod;
    }

    public void setValidityPeriod(String validityPeriod) {
        ValidityPeriod = validityPeriod;
    }

    public List<String> getLogoList() {
        return LogoList;
    }

    public void setLogoList(List<String> logoList) {
        LogoList = logoList;
    }

    public String getMallLogo() {
        return MallLogo;
    }

    public void setMallLogo(String mallLogo) {
        MallLogo = mallLogo;
    }

    public int getVerification() {
        return Verification;
    }

    public void setVerification(int verification) {
        Verification = verification;
    }

    public List<JoinMallDto> getJoinMallList() {
        return JoinMallList;
    }

    public void setJoinMallList(List<JoinMallDto> joinMallList) {
        JoinMallList = joinMallList;
    }

    public List<JoinShopDto> getJoinShopList() {
        return JoinShopList;
    }

    public void setJoinShopList(List<JoinShopDto> joinShopList) {
        JoinShopList = joinShopList;
    }

    public int getPlatformType() {
        return PlatformType;
    }

    public void setPlatformType(int platformType) {
        PlatformType = platformType;
    }

    public Double getReduceMoney() {
        return ReduceMoney;
    }

    public void setReduceMoney(Double reduceMoney) {
        ReduceMoney = reduceMoney;
    }

    public Double getDeductible() {
        return Deductible;
    }

    public void setDeductible(Double deductible) {
        Deductible = deductible;
    }

    public Double getDiscountAmount() {
        return DiscountAmount;
    }

    public void setDiscountAmount(Double discountAmount) {
        DiscountAmount = discountAmount;
    }

    public double getInsteadMoney() {
        return InsteadMoney;
    }

    public void setInsteadMoney(double insteadMoney) {
        InsteadMoney = insteadMoney;
    }

    public long getInsteadTime() {
        return InsteadTime;
    }

    public void setInsteadTime(long insteadTime) {
        InsteadTime = insteadTime;
    }

    public boolean getIsThirdVCode() {
        return IsThirdVCode;
    }

    public void setIsThirdVCode(boolean thirdVCode) {
        IsThirdVCode = thirdVCode;
    }

    public String getConsumerHotline() {
        return ConsumerHotline;
    }

    public void setConsumerHotline(String consumerHotline) {
        ConsumerHotline = consumerHotline;
    }

    public String getDesc() {
        return Desc;
    }

    public void setDesc(String desc) {
        Desc = desc;
    }

    public int getIndateType() {
        return IndateType;
    }

    public void setIndateType(int indateType) {
        IndateType = indateType;
    }

    public LocalDateTime getFixedDateBegin() {
        return FixedDateBegin;
    }

    public void setFixedDateBegin(LocalDateTime fixedDateBegin) {
        FixedDateBegin = fixedDateBegin;
    }

    public LocalDateTime getFixedDateEnd() {
        return FixedDateEnd;
    }

    public void setFixedDateEnd(LocalDateTime fixedDateEnd) {
        FixedDateEnd = fixedDateEnd;
    }

    public int getDelayEffectiveDays() {
        return DelayEffectiveDays;
    }

    public void setDelayEffectiveDays(int delayEffectiveDays) {
        DelayEffectiveDays = delayEffectiveDays;
    }


    public String getDelayEffectiveTime() {
        return DelayEffectiveTime;
    }

    public void setDelayEffectiveTime(String delayEffectiveTime) {
        DelayEffectiveTime = delayEffectiveTime;
    }

    public String getEffectiveTime() {
        return EffectiveTime;
    }

    public void setEffectiveTime(String effectiveTime) {
        EffectiveTime = effectiveTime;
    }

    public int getEffectiveDays() {
        return EffectiveDays;
    }

    public void setEffectiveDays(int effectiveDays) {
        EffectiveDays = effectiveDays;
    }



    public int getDateCycleType() {
        return DateCycleType;
    }

    public void setDateCycleType(int dateCycleType) {
        DateCycleType = dateCycleType;
    }

    public List<Integer> getPartTimeList() {
        return PartTimeList;
    }

    public void setPartTimeList(List<Integer> partTimeList) {
        PartTimeList = partTimeList;
    }

    public List<DailyPartTimeDto> getDPTList() {
        return DPTList;
    }

    public void setDPTList(List<DailyPartTimeDto> DPTList) {
        this.DPTList = DPTList;
    }

    public String getUseDesc() {
        return UseDesc;
    }

    public void setUseDesc(String useDesc) {
        UseDesc = useDesc;
    }

    public String getExchangeInfo() {
        return ExchangeInfo;
    }

    public void setExchangeInfo(String exchangeInfo) {
        ExchangeInfo = exchangeInfo;
    }

    public String getYouHuiInfo() {
        return YouHuiInfo;
    }

    public void setYouHuiInfo(String youHuiInfo) {
        YouHuiInfo = youHuiInfo;
    }

    public double getSubsidy() {
        return Subsidy;
    }

    public void setSubsidy(double subsidy) {
        Subsidy = subsidy;
    }

    public int getStoreCount() {
        return StoreCount;
    }

    public void setStoreCount(int storeCount) {
        StoreCount = storeCount;
    }

    public int getStoreOverCount() {
        return StoreOverCount;
    }

    public void setStoreOverCount(int storeOverCount) {
        StoreOverCount = storeOverCount;
    }

    public int getPutStoreCount() {
        return PutStoreCount;
    }

    public void setPutStoreCount(int putStoreCount) {
        PutStoreCount = putStoreCount;
    }

    public int getPutStoreOverCount() {
        return PutStoreOverCount;
    }

    public void setPutStoreOverCount(int putStoreOverCount) {
        PutStoreOverCount = putStoreOverCount;
    }

    public int getEPMaxGet() {
        return EPMaxGet;
    }

    public void setEPMaxGet(int EPMaxGet) {
        this.EPMaxGet = EPMaxGet;
    }

    public boolean getIsEPMaxGetInfinite() {
        return IsEPMaxGetInfinite;
    }

    public void setIsEPMaxGetInfinite(boolean EPMaxGetInfinite) {
        IsEPMaxGetInfinite = EPMaxGetInfinite;
    }

    public int getEDMaxGet() {
        return EDMaxGet;
    }

    public void setEDMaxGet(int EDMaxGet) {
        this.EDMaxGet = EDMaxGet;
    }

    public boolean getIsEDMaxGetInfinite() {
        return IsEDMaxGetInfinite;
    }

    public void setIsEDMaxGetInfinite(boolean EDMaxGetInfinite) {
        IsEDMaxGetInfinite = EDMaxGetInfinite;
    }

    public int getEPEDMaxGet() {
        return EPEDMaxGet;
    }

    public void setEPEDMaxGet(int EPEDMaxGet) {
        this.EPEDMaxGet = EPEDMaxGet;
    }

    public boolean getIsEPEDMaxGetInfinite() {
        return IsEPEDMaxGetInfinite;
    }

    public void setIsEPEDMaxGetInfinite(boolean EPEDMaxGetInfinite) {
        IsEPEDMaxGetInfinite = EPEDMaxGetInfinite;
    }

    public int getEPGet() {
        return EPGet;
    }

    public void setEPGet(int EPGet) {
        this.EPGet = EPGet;
    }

    public int getEDGet() {
        return EDGet;
    }

    public void setEDGet(int EDGet) {
        this.EDGet = EDGet;
    }

    public int getEPEDGet() {
        return EPEDGet;
    }

    public void setEPEDGet(int EPEDGet) {
        this.EPEDGet = EPEDGet;
    }
}

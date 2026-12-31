package com.jd.mallcoo.tuan.mp.core.client.response;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.mp.core.client.dto.DailyPartTime;
import com.jd.mallcoo.tuan.mp.core.client.dto.JoinMall;
import com.jd.mallcoo.tuan.mp.core.client.dto.JoinShop;
import io.swagger.v3.oas.annotations.media.Schema;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 获取投放的券模板基本信息列表 出参
 */
public class GetRuleByPutIDsModel {

    @Schema(description = "券模板ID")
    @JsonProperty("CouponRuleID")
    private long couponRuleId;

    @Schema(description = "券模板编号")
    @JsonProperty("RuleNo")
    private String ruleNo;

    @Schema(description = "投放ID")
    @JsonProperty("PICMID")
    private long picmId;

    @Schema(description = "券名称(标题)")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "副标题")
    @JsonProperty("Subtitle")
    private String subtitle;

    @Schema(description = "单张成本[元]")
    @JsonProperty("SingleCosts")
    private double singleCosts;

    @Schema(description = "卡券类型")
    @JsonProperty("Type")
    private Integer type;

    @Schema(description = "卡券类型描述")
    @JsonProperty("TypeDesc")
    private String typeDesc;

    @Schema(description = "券有效期描述")
    @JsonProperty("ValidityPeriod")
    private String validityPeriod;

    @Deprecated
    @Schema(description = "券Logo集合")
    @JsonProperty("LogoList")
    private List<String> logoList;

    @Schema(description = "商场Logo")
    @JsonProperty("MallLogo")
    private String mallLogo;

    @Schema(description = "核销方（1:不用核销 2：商场 3：商家）")
    @JsonProperty("Verification")
    private Integer verification;

    @Schema(description = "参与商场集合（适用商场）")
    @JsonProperty("JoinMallList")
    private List<JoinMall> joinMallList;

    @Schema(description = "参与商家集合（核销商户）")
    @JsonProperty("JoinShopList")
    private List<JoinShop> joinShopList;

    @Schema(description = "券平台类别")
    @JsonProperty("PlatformType")
    private Integer platformType;

    @Schema(description = "减免金额【代金券专用】")
    @JsonProperty("ReduceMoney")
    private Double reduceMoney;

    @Schema(description = "抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】")
    @JsonProperty("Deductible")
    private Double deductible;

    @Schema(description = "折扣额度【折扣券专用】")
    @JsonProperty("DiscountAmount")
    private Double discountAmount;

    @Schema(description = "抵用金额(元)")
    @JsonProperty("InsteadMoney")
    private double insteadMoney;

    @Schema(description = "抵消时常(分钟)")
    @JsonProperty("InsteadTime")
    private long insteadTime;

    @Schema(description = "是否第三方券")
    @JsonProperty("IsThirdVCode")
    private boolean isThirdVCode;

    @Schema(description = "客服电话")
    @JsonProperty("ConsumerHotline")
    private String consumerHotline;

    @Schema(description = "简介")
    @JsonProperty("Desc")
    private String desc;

    @Schema(description = "有效期类别")
    @JsonProperty("IndateType")
    private Integer indateType;

    @Schema(description = "固定日期[开始]")
    @JsonProperty("FixedDateBegin")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime fixedDateBegin;

    @Schema(description = "固定日期[结束]")
    @JsonProperty("FixedDateEnd")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime fixedDateEnd;

    @Schema(description = "延后生效天数")
    @JsonProperty("DelayEffectiveDays")
    private int delayEffectiveDays;

    @Schema(description = "延后生效天数的时分秒")
    @JsonProperty("DelayEffectiveTime")
    private String delayEffectiveTime;

    @Schema(description = "有效天数")
    @JsonProperty("EffectiveDays")
    private int effectiveDays;

    @Schema(description = "有效天数的时分秒")
    @JsonProperty("EffectiveTime")
    private String effectiveTime;

    @Schema(description = "相对有效期周期类别")
    @JsonProperty("DateCycleType")
    private Integer dateCycleType;

    @Schema(description = "部分时段集合(存储：1 [代表周一]，2 [代表周二]...)")
    @JsonProperty("PartTimeList")
    private List<Integer> partTimeList;

    @Schema(description = "每日可用时段")
    @JsonProperty("DPTList")
    private List<DailyPartTime> dptList;

    @Schema(description = "使用须知")
    @JsonProperty("UseDesc")
    private String useDesc;

    @Schema(description = "兑换说明")
    @JsonProperty("ExchangeInfo")
    private String exchangeInfo;

    @Schema(description = "优惠说明")
    @JsonProperty("YouHuiInfo")
    private String youHuiInfo;

    @Schema(description = "单张补贴")
    @JsonProperty("Subsidy")
    private double subsidy;

    @Schema(description = "库存总数(大于等于0)")
    @JsonProperty("StoreCount")
    private int storeCount;

    @Schema(description = "剩余库存")
    @JsonProperty("StoreOverCount")
    private int storeOverCount;

    @Schema(description = "库存总数(大于等于0)")
    @JsonProperty("PutStoreCount")
    private int putStoreCount;

    @Schema(description = "剩余库存")
    @JsonProperty("PutStoreOverCount")
    private int putStoreOverCount;

    @Schema(description = "每人最多领取数量（输入数字正整数）")
    @JsonProperty("EPMaxGet")
    private int epMaxGet;

    @Schema(description = "是否开启每人无限领取")
    @JsonProperty("IsEPMaxGetInfinite")
    private boolean isEpMaxGetInfinite;

    @Schema(description = "每日最多领取数量（输入数字正整数）")
    @JsonProperty("EDMaxGet")
    private int edMaxGet;

    @Schema(description = "是否开启每日无限领取")
    @JsonProperty("IsEDMaxGetInfinite")
    private boolean isEdMaxGetInfinite;

    @Schema(description = "每人每日最多领取数量（输入数字正整数）")
    @JsonProperty("EPEDMaxGet")
    private int epedMaxGet;

    @Schema(description = "是否开启每人每日无限领取")
    @JsonProperty("IsEPEDMaxGetInfinite")
    private boolean isEpedMaxGetInfinite;

    @Schema(description = "指定用户已领取数量【关闭对应无限领取且传入了用户后此列才有值，否则为0】")
    @JsonProperty("EPGet")
    private int epGet;

    @Schema(description = "今日已领取数量【关闭对应无限领取后此列才有值，否则为0】")
    @JsonProperty("EDGet")
    private int edGet;

    @Schema(description = "指定用户今日最多领取数量【关闭对应无限领取且传入了用户后此列有值，否则为0】")
    @JsonProperty("EPEDGet")
    private int epedGet;

    public long getCouponRuleId() {
        return couponRuleId;
    }

    public void setCouponRuleId(long couponRuleId) {
        this.couponRuleId = couponRuleId;
    }

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public long getPicmId() {
        return picmId;
    }

    public void setPicmId(long picmId) {
        this.picmId = picmId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getSubtitle() {
        return subtitle;
    }

    public void setSubtitle(String subtitle) {
        this.subtitle = subtitle;
    }

    public double getSingleCosts() {
        return singleCosts;
    }

    public void setSingleCosts(double singleCosts) {
        this.singleCosts = singleCosts;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getTypeDesc() {
        return typeDesc;
    }

    public void setTypeDesc(String typeDesc) {
        this.typeDesc = typeDesc;
    }

    public String getValidityPeriod() {
        return validityPeriod;
    }

    public void setValidityPeriod(String validityPeriod) {
        this.validityPeriod = validityPeriod;
    }

    public List<String> getLogoList() {
        return logoList;
    }

    public void setLogoList(List<String> logoList) {
        this.logoList = logoList;
    }

    public String getMallLogo() {
        return mallLogo;
    }

    public void setMallLogo(String mallLogo) {
        this.mallLogo = mallLogo;
    }

    public Integer getVerification() {
        return verification;
    }

    public void setVerification(Integer verification) {
        this.verification = verification;
    }

    public List<JoinMall> getJoinMallList() {
        return joinMallList;
    }

    public void setJoinMallList(List<JoinMall> joinMallList) {
        this.joinMallList = joinMallList;
    }

    public List<JoinShop> getJoinShopList() {
        return joinShopList;
    }

    public void setJoinShopList(List<JoinShop> joinShopList) {
        this.joinShopList = joinShopList;
    }

    public Integer getPlatformType() {
        return platformType;
    }

    public void setPlatformType(Integer platformType) {
        this.platformType = platformType;
    }

    public Double getReduceMoney() {
        return reduceMoney;
    }

    public void setReduceMoney(Double reduceMoney) {
        this.reduceMoney = reduceMoney;
    }

    public Double getDeductible() {
        return deductible;
    }

    public void setDeductible(Double deductible) {
        this.deductible = deductible;
    }

    public Double getDiscountAmount() {
        return discountAmount;
    }

    public void setDiscountAmount(Double discountAmount) {
        this.discountAmount = discountAmount;
    }

    public double getInsteadMoney() {
        return insteadMoney;
    }

    public void setInsteadMoney(double insteadMoney) {
        this.insteadMoney = insteadMoney;
    }

    public long getInsteadTime() {
        return insteadTime;
    }

    public void setInsteadTime(long insteadTime) {
        this.insteadTime = insteadTime;
    }

    public boolean getIsThirdVCode() {
        return isThirdVCode;
    }

    public void setIsThirdVCode(boolean thirdVCode) {
        isThirdVCode = thirdVCode;
    }

    public String getConsumerHotline() {
        return consumerHotline;
    }

    public void setConsumerHotline(String consumerHotline) {
        this.consumerHotline = consumerHotline;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public Integer getIndateType() {
        return indateType;
    }

    public void setIndateType(Integer indateType) {
        this.indateType = indateType;
    }

    public LocalDateTime getFixedDateBegin() {
        return fixedDateBegin;
    }

    public void setFixedDateBegin(LocalDateTime fixedDateBegin) {
        this.fixedDateBegin = fixedDateBegin;
    }

    public LocalDateTime getFixedDateEnd() {
        return fixedDateEnd;
    }

    public void setFixedDateEnd(LocalDateTime fixedDateEnd) {
        this.fixedDateEnd = fixedDateEnd;
    }

    public int getDelayEffectiveDays() {
        return delayEffectiveDays;
    }

    public void setDelayEffectiveDays(int delayEffectiveDays) {
        this.delayEffectiveDays = delayEffectiveDays;
    }

    public String getDelayEffectiveTime() {
        return delayEffectiveTime;
    }

    public void setDelayEffectiveTime(String delayEffectiveTime) {
        this.delayEffectiveTime = delayEffectiveTime;
    }

    public int getEffectiveDays() {
        return effectiveDays;
    }

    public void setEffectiveDays(int effectiveDays) {
        this.effectiveDays = effectiveDays;
    }

    public String getEffectiveTime() {
        return effectiveTime;
    }

    public void setEffectiveTime(String effectiveTime) {
        this.effectiveTime = effectiveTime;
    }

    public Integer getDateCycleType() {
        return dateCycleType;
    }

    public void setDateCycleType(Integer dateCycleType) {
        this.dateCycleType = dateCycleType;
    }

    public List<Integer> getPartTimeList() {
        return partTimeList;
    }

    public void setPartTimeList(List<Integer> partTimeList) {
        this.partTimeList = partTimeList;
    }

    public List<DailyPartTime> getDptList() {
        return dptList;
    }

    public void setDptList(List<DailyPartTime> dptList) {
        this.dptList = dptList;
    }

    public String getUseDesc() {
        return useDesc;
    }

    public void setUseDesc(String useDesc) {
        this.useDesc = useDesc;
    }

    public String getExchangeInfo() {
        return exchangeInfo;
    }

    public void setExchangeInfo(String exchangeInfo) {
        this.exchangeInfo = exchangeInfo;
    }

    public String getYouHuiInfo() {
        return youHuiInfo;
    }

    public void setYouHuiInfo(String youHuiInfo) {
        this.youHuiInfo = youHuiInfo;
    }

    public double getSubsidy() {
        return subsidy;
    }

    public void setSubsidy(double subsidy) {
        this.subsidy = subsidy;
    }

    public int getStoreCount() {
        return storeCount;
    }

    public void setStoreCount(int storeCount) {
        this.storeCount = storeCount;
    }

    public int getStoreOverCount() {
        return storeOverCount;
    }

    public void setStoreOverCount(int storeOverCount) {
        this.storeOverCount = storeOverCount;
    }

    public int getPutStoreCount() {
        return putStoreCount;
    }

    public void setPutStoreCount(int putStoreCount) {
        this.putStoreCount = putStoreCount;
    }

    public int getPutStoreOverCount() {
        return putStoreOverCount;
    }

    public void setPutStoreOverCount(int putStoreOverCount) {
        this.putStoreOverCount = putStoreOverCount;
    }

    public int getEpMaxGet() {
        return epMaxGet;
    }

    public void setEpMaxGet(int epMaxGet) {
        this.epMaxGet = epMaxGet;
    }

    public boolean getIsEpMaxGetInfinite() {
        return isEpMaxGetInfinite;
    }

    public void setEpMaxGetInfinite(boolean epMaxGetInfinite) {
        isEpMaxGetInfinite = epMaxGetInfinite;
    }

    public int getEdMaxGet() {
        return edMaxGet;
    }

    public void setEdMaxGet(int edMaxGet) {
        this.edMaxGet = edMaxGet;
    }

    public boolean getIsEdMaxGetInfinite() {
        return isEdMaxGetInfinite;
    }

    public void setEdMaxGetInfinite(boolean edMaxGetInfinite) {
        isEdMaxGetInfinite = edMaxGetInfinite;
    }

    public int getEpedMaxGet() {
        return epedMaxGet;
    }

    public void setEpedMaxGet(int epedMaxGet) {
        this.epedMaxGet = epedMaxGet;
    }

    public boolean getIsEpedMaxGetInfinite() {
        return isEpedMaxGetInfinite;
    }

    public void setEpedMaxGetInfinite(boolean epedMaxGetInfinite) {
        isEpedMaxGetInfinite = epedMaxGetInfinite;
    }

    public int getEpGet() {
        return epGet;
    }

    public void setEpGet(int epGet) {
        this.epGet = epGet;
    }

    public int getEdGet() {
        return edGet;
    }

    public void setEdGet(int edGet) {
        this.edGet = edGet;
    }

    public int getEpedGet() {
        return epedGet;
    }

    public void setEpedGet(int epedGet) {
        this.epedGet = epedGet;
    }
}
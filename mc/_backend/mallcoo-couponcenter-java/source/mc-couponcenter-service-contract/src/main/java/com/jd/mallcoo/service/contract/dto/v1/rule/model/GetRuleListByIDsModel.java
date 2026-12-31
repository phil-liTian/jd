package com.jd.mallcoo.service.contract.dto.v1.rule.model;

import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.DailyPartTimeDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 根据券模板ID集合获取其对应的券模板集合 接口回参
 */
@ApiModel("根据券模板ID集合获取其对应的券模板集合 接口回参")
public class GetRuleListByIDsModel {

    @ApiModelProperty(value = "券中心的卡券模板ID", required = false)
    private long RuleID;

    @ApiModelProperty(value = "券中心的卡券模板编号", required = false)
    private String RuleNo;

    @ApiModelProperty(value = "券模块的券模板ID", required = false)
    private long PlatformID;

    @ApiModelProperty(value = "卡券模板编号（各券模块自己的编号）", required = false)
    private String PlatformRuleNo;

    @ApiModelProperty(value = "券名称(标题)", required = false)
    private String Name;

    @ApiModelProperty(value = "卡券类型（CardVoucherType 枚举类型）", required = false)
    private int Type;

    @ApiModelProperty(value = "副标题", required = false)
    private String Subtitle;

    @ApiModelProperty(value = "单张成本[元]", required = false)
    private double SingleCosts;

    @ApiModelProperty(value = "减免金额【代金券专用】", required = false)
    private Double ReduceMoney;

    @ApiModelProperty(value = "抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】", required = false)
    private Double Deductible;

    @ApiModelProperty(value = "折扣额度【折扣券专用】", required = false)
    private Double DiscountAmount;

    @ApiModelProperty(value = "库存总数(大于等于0)", required = false)
    private int StoreCount;

    @ApiModelProperty(value = "剩余库存", required = false)
    private int StoreOverCount;

    @ApiModelProperty(value = "券模板有效期描述", required = false)
    private String ValidityDateDesc;

    @ApiModelProperty(value = "有效期类别（IndateType 枚举类型）", required = false)
    private int IndateType;

    @ApiModelProperty(value = "固定日期[开始]", required = false)
    private LocalDateTime FixedDateBegin;

    @ApiModelProperty(value = "固定日期[结束]", required = false)
    private LocalDateTime FixedDateEnd;

    @ApiModelProperty(value = "部分时段集合(存储：1 [代表周一]，2 [代表周二]...)", required = false)
    private List<Integer> PartTimeList;

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "抵用金额(元)", required = false)
    private double InsteadMoney;

    @ApiModelProperty(value = "抵消时常(分钟)", required = false)
    private long InsteadTime;

    @ApiModelProperty(value = "单张补贴", required = false)
    private double Subsidy;

    @ApiModelProperty(value = "是否支持优惠金额补差", required = false)
    private boolean IsCompensation;

    @ApiModelProperty(value = "每日可用时段", required = false)
    private List<DailyPartTimeDto> DPTList;

    @ApiModelProperty(value = "是否全部业务都支持（true：全部业务都支持核销）", required = false)
    private boolean IsAllApplyBusiness;

    @ApiModelProperty(value = "支持核销的业务渠道集合（CouponChangeChannelV2枚举）", required = false)
    private List<Integer> ApplyChannelList;

    @ApiModelProperty(value = "券平台类别（PlatformType 枚举类型）", required = false)
    private int PlatformType;

    @ApiModelProperty(value = "集团ID【集团券有值】", required = false)
    private long GroupID;

    @ApiModelProperty(value = "集团券模板ID【仅集团券模板分配到商场去的此列有值】", required = false)
    private long GroupRuleID;

    @ApiModelProperty(value = "集团券模板编号【仅集团券模板分配到商场去的此列有值】", required = false)
    private String GroupRuleNo;

    @ApiModelProperty(value = "商户ID【商家券有值】", required = false)
    private long ShopID;

    @ApiModelProperty(value = "商户券模板ID【仅商户赠与商场的券模板此列有值】", required = false)
    private long ShopRuleID;

    @ApiModelProperty(value = "商户券模板编号【仅商户赠与商场的券模板此列有值】", required = false)
    private String ShopRuleNo;

    public long getRuleID() {
        return RuleID;
    }

    public void setRuleID(long ruleID) {
        RuleID = ruleID;
    }

    public String getRuleNo() {
        return RuleNo;
    }

    public void setRuleNo(String ruleNo) {
        RuleNo = ruleNo;
    }

    public long getPlatformID() {
        return PlatformID;
    }

    public void setPlatformID(long platformID) {
        PlatformID = platformID;
    }

    public String getPlatformRuleNo() {
        return PlatformRuleNo;
    }

    public void setPlatformRuleNo(String platformRuleNo) {
        PlatformRuleNo = platformRuleNo;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public int getType() {
        return Type;
    }

    public void setType(int type) {
        Type = type;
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

    public String getValidityDateDesc() {
        return ValidityDateDesc;
    }

    public void setValidityDateDesc(String validityDateDesc) {
        ValidityDateDesc = validityDateDesc;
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

    public List<Integer> getPartTimeList() {
        return PartTimeList;
    }

    public void setPartTimeList(List<Integer> partTimeList) {
        PartTimeList = partTimeList;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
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

    public double getSubsidy() {
        return Subsidy;
    }

    public void setSubsidy(double subsidy) {
        Subsidy = subsidy;
    }

    public boolean getIsCompensation() {
        return IsCompensation;
    }

    public void setIsCompensation(boolean compensation) {
        IsCompensation = compensation;
    }

    public List<DailyPartTimeDto> getDPTList() {
        return DPTList;
    }

    public void setDPTList(List<DailyPartTimeDto> DPTList) {
        this.DPTList = DPTList;
    }

    public boolean getIsAllApplyBusiness() {
        return IsAllApplyBusiness;
    }

    public void setIsAllApplyBusiness(boolean allApplyBusiness) {
        IsAllApplyBusiness = allApplyBusiness;
    }

    public List<Integer> getApplyChannelList() {
        return ApplyChannelList;
    }

    public void setApplyChannelList(List<Integer> applyChannelList) {
        ApplyChannelList = applyChannelList;
    }

    public int getPlatformType() {
        return PlatformType;
    }

    public void setPlatformType(int platformType) {
        PlatformType = platformType;
    }

    public long getGroupID() {
        return GroupID;
    }

    public void setGroupID(long groupID) {
        GroupID = groupID;
    }

    public long getGroupRuleID() {
        return GroupRuleID;
    }

    public void setGroupRuleID(long groupRuleID) {
        GroupRuleID = groupRuleID;
    }

    public String getGroupRuleNo() {
        return GroupRuleNo;
    }

    public void setGroupRuleNo(String groupRuleNo) {
        GroupRuleNo = groupRuleNo;
    }

    public long getShopID() {
        return ShopID;
    }

    public void setShopID(long shopID) {
        ShopID = shopID;
    }

    public long getShopRuleID() {
        return ShopRuleID;
    }

    public void setShopRuleID(long shopRuleID) {
        ShopRuleID = shopRuleID;
    }

    public String getShopRuleNo() {
        return ShopRuleNo;
    }

    public void setShopRuleNo(String shopRuleNo) {
        ShopRuleNo = shopRuleNo;
    }
}

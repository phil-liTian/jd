package com.jd.mallcoo.settlement.contract.service.response;

import java.time.LocalDateTime;
import java.util.List;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 获取券活动列表接口回参
 */
@ApiModel("获取券活动列表接口回参")
public class CouponRuleModel {
    @ApiModelProperty(value = "主键ID", required = false)
    private long ID;

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "主数据项目ID", required = false)
    private String MainID;

    @ApiModelProperty(value = "商场名称", required = false)
    private String MallName;

    @ApiModelProperty(value = "投放ID（PutInCouponManage.ID）", required = false)
    private long PICMID;

    @ApiModelProperty(value = "投放渠道ID", required = false)
    private long PICID;

    @ApiModelProperty(value = "一级渠道ID(活动ID）", required = false)
    private String ThirdPartyID;

    @ApiModelProperty(value = "一级渠道名称（活动名称）", required = false)
    private String ThirdPartyName;

    @ApiModelProperty(value = "券投放创建时间", required = false)
    private LocalDateTime PICMCreateTime;

    @ApiModelProperty(value = "卡券规则模板ID", required = false)
    private long RuleID;

    @ApiModelProperty(value = "卡券规则模板编号", required = false)
    private String RuleNo;

    @ApiModelProperty(value = "卡券类型", required = false)
    private int Type; // Enum type converted to int

    @ApiModelProperty(value = "券名称", required = false)
    private String Name;

    @ApiModelProperty(value = "有效期类别", required = false)
    private int IndateType; // Enum type converted to int

    @ApiModelProperty(value = "固定日期[开始]", required = false)
    private LocalDateTime FixedDateBegin;

    @ApiModelProperty(value = "固定日期[结束]", required = false)
    private LocalDateTime FixedDateEnd;

    @ApiModelProperty(value = "延后生效天数", required = false)
    private int DelayEffectiveDays;

    @ApiModelProperty(value = "延后生效天数的时分秒", required = false)
    private String DelayEffectiveTime; // TimeSpan converted to String

    @ApiModelProperty(value = "有效天数", required = false)
    private int EffectiveDays;

    @ApiModelProperty(value = "有效天数的时分秒", required = false)
    private String EffectiveTime; // TimeSpan converted to String

    @ApiModelProperty(value = "相对有效期周期类别", required = false)
    private int DateCycleType; // Enum type converted to int

    @ApiModelProperty(value = "减免金额【代金券专用】", required = false)
    private Double ReduceMoney;

    @ApiModelProperty(value = "是否全部业务都支持（true：全部业务都支持核销）", required = false)
    private boolean IsAllApplyBusiness;

    @ApiModelProperty(value = "支持核销的业务渠道集合", required = false)
    private List<CouponChangeChannelV2> ApplyChannelList;

    @ApiModelProperty(value = "是否需结算", required = false)
    private Boolean InSettlement;

    @ApiModelProperty(value = "抖音券ID", required = false)
    private String DyCouponID;

    @ApiModelProperty(value = "参与商家集合（核销商户）", required = false)
    private List<JoinShopModel> JoinShopList;

    @ApiModelProperty(value = "券模板创建时间", required = false)
    private LocalDateTime RuleCreateTime;

    @ApiModelProperty(value = "券模板最后修改时间", required = false)
    private LocalDateTime RuleUpdateTime;

    @ApiModelProperty(value = "活动开始时间", required = false)
    private LocalDateTime ABeginTime;

    @ApiModelProperty(value = "活动结束时间", required = false)
    private LocalDateTime AEndTime;

    @ApiModelProperty(value = "活动价", required = false)
    private double APrice;

    @ApiModelProperty(value = "活动创建人", required = false)
    private String ACreateName;

    @ApiModelProperty(value = "活动创建时间", required = false)
    private LocalDateTime ACreateTime;

    @ApiModelProperty(value = "创建时间", required = false)
    private LocalDateTime CreateTime;

    public long getID() {
        return ID;
    }

    public void setID(long ID) {
        this.ID = ID;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public String getMainID() {
        return MainID;
    }

    public void setMainID(String MainID) {
        this.MainID = MainID;
    }

    public String getMallName() {
        return MallName;
    }

    public void setMallName(String MallName) {
        this.MallName = MallName;
    }

    public long getPICMID() {
        return PICMID;
    }

    public void setPICMID(long PICMID) {
        this.PICMID = PICMID;
    }

    public long getPICID() {
        return PICID;
    }

    public void setPICID(long PICID) {
        this.PICID = PICID;
    }

    public String getThirdPartyID() {
        return ThirdPartyID;
    }

    public void setThirdPartyID(String ThirdPartyID) {
        this.ThirdPartyID = ThirdPartyID;
    }

    public String getThirdPartyName() {
        return ThirdPartyName;
    }

    public void setThirdPartyName(String ThirdPartyName) {
        this.ThirdPartyName = ThirdPartyName;
    }

    public LocalDateTime getPICMCreateTime() {
        return PICMCreateTime;
    }

    public void setPICMCreateTime(LocalDateTime PICMCreateTime) {
        this.PICMCreateTime = PICMCreateTime;
    }

    public long getRuleID() {
        return RuleID;
    }

    public void setRuleID(long RuleID) {
        this.RuleID = RuleID;
    }

    public String getRuleNo() {
        return RuleNo;
    }

    public void setRuleNo(String RuleNo) {
        this.RuleNo = RuleNo;
    }

    public int getType() {
        return Type;
    }

    public void setType(int Type) {
        this.Type = Type;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public int getIndateType() {
        return IndateType;
    }

    public void setIndateType(int IndateType) {
        this.IndateType = IndateType;
    }

    public LocalDateTime getFixedDateBegin() {
        return FixedDateBegin;
    }

    public void setFixedDateBegin(LocalDateTime FixedDateBegin) {
        this.FixedDateBegin = FixedDateBegin;
    }

    public LocalDateTime getFixedDateEnd() {
        return FixedDateEnd;
    }

    public void setFixedDateEnd(LocalDateTime FixedDateEnd) {
        this.FixedDateEnd = FixedDateEnd;
    }

    public int getDelayEffectiveDays() {
        return DelayEffectiveDays;
    }

    public void setDelayEffectiveDays(int DelayEffectiveDays) {
        this.DelayEffectiveDays = DelayEffectiveDays;
    }

    public String getDelayEffectiveTime() {
        return DelayEffectiveTime;
    }

    public void setDelayEffectiveTime(String DelayEffectiveTime) {
        this.DelayEffectiveTime = DelayEffectiveTime;
    }

    public int getEffectiveDays() {
        return EffectiveDays;
    }

    public void setEffectiveDays(int EffectiveDays) {
        this.EffectiveDays = EffectiveDays;
    }

    public String getEffectiveTime() {
        return EffectiveTime;
    }

    public void setEffectiveTime(String EffectiveTime) {
        this.EffectiveTime = EffectiveTime;
    }

    public int getDateCycleType() {
        return DateCycleType;
    }

    public void setDateCycleType(int DateCycleType) {
        this.DateCycleType = DateCycleType;
    }

    public Double getReduceMoney() {
        return ReduceMoney;
    }

    public void setReduceMoney(Double ReduceMoney) {
        this.ReduceMoney = ReduceMoney;
    }

    public boolean getIsAllApplyBusiness() {
        return IsAllApplyBusiness;
    }

    public void setIsAllApplyBusiness(boolean IsAllApplyBusiness) {
        this.IsAllApplyBusiness = IsAllApplyBusiness;
    }

    public List<CouponChangeChannelV2> getApplyChannelList() {
        return ApplyChannelList;
    }

    public void setApplyChannelList(List<CouponChangeChannelV2> ApplyChannelList) {
        this.ApplyChannelList = ApplyChannelList;
    }

    public Boolean getInSettlement() {
        return InSettlement;
    }

    public void setInSettlement(Boolean InSettlement) {
        this.InSettlement = InSettlement;
    }

    public String getDyCouponID() {
        return DyCouponID;
    }

    public void setDyCouponID(String DyCouponID) {
        this.DyCouponID = DyCouponID;
    }

    public List<JoinShopModel> getJoinShopList() {
        return JoinShopList;
    }

    public void setJoinShopList(List<JoinShopModel> JoinShopList) {
        this.JoinShopList = JoinShopList;
    }

    public LocalDateTime getRuleCreateTime() {
        return RuleCreateTime;
    }

    public void setRuleCreateTime(LocalDateTime RuleCreateTime) {
        this.RuleCreateTime = RuleCreateTime;
    }

    public LocalDateTime getRuleUpdateTime() {
        return RuleUpdateTime;
    }

    public void setRuleUpdateTime(LocalDateTime RuleUpdateTime) {
        this.RuleUpdateTime = RuleUpdateTime;
    }

    public LocalDateTime getABeginTime() {
        return ABeginTime;
    }

    public void setABeginTime(LocalDateTime ABeginTime) {
        this.ABeginTime = ABeginTime;
    }

    public LocalDateTime getAEndTime() {
        return AEndTime;
    }

    public void setAEndTime(LocalDateTime AEndTime) {
        this.AEndTime = AEndTime;
    }

    public double getAPrice() {
        return APrice;
    }

    public void setAPrice(double APrice) {
        this.APrice = APrice;
    }

    public String getACreateName() {
        return ACreateName;
    }

    public void setACreateName(String ACreateName) {
        this.ACreateName = ACreateName;
    }

    public LocalDateTime getACreateTime() {
        return ACreateTime;
    }

    public void setACreateTime(LocalDateTime ACreateTime) {
        this.ACreateTime = ACreateTime;
    }

    public LocalDateTime getCreateTime() {
        return CreateTime;
    }

    public void setCreateTime(LocalDateTime CreateTime) {
        this.CreateTime = CreateTime;
    }
}

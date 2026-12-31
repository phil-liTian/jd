package com.jd.mallcoo.service.contract.dto.v1.querycoupon.model;

import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.JoinMallDto;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.JoinShopDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 我的券列表查询（支持多种组合条件，查询某个用户的券列表） 出参
 */
@ApiModel("我的券列表查询（支持多种组合条件，查询某个用户的券列表） 出参")
public class GetMyCouponListModel {

    @ApiModelProperty(value = "商场券模板编号", required = false)
    private String RuleNo;

    @ApiModelProperty(value = "集团券模板编号", required = false)
    private String GroupRuleNo;

    @ApiModelProperty(value = "商户券模板编号", required = false)
    private String ShopRuleNo;

    @ApiModelProperty(value = "券名称(标题)", required = false)
    private String Name;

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

    @ApiModelProperty(value = "抵用金额(元)", required = false)
    private double InsteadMoney;

    @ApiModelProperty(value = "抵消时常(分钟)", required = false)
    private long InsteadTime;

    @ApiModelProperty(value = "单张补贴", required = false)
    private double Subsidy;

    @ApiModelProperty(value = "展示类型（CouponShowType枚举）", required = false)
    private int ShowType;

    @ApiModelProperty(value = "卡券类型（CardVoucherType枚举）", required = false)
    private int Type;

    @ApiModelProperty(value = "参与商场集合（核销商场）", required = false)
    private List<JoinMallDto> JoinMallList;

    @ApiModelProperty(value = "参与商家集合（核销商户）", required = false)
    private List<JoinShopDto> JoinShopList;

    @ApiModelProperty(value = "券ID", required = false)
    private long CouponID;

    @ApiModelProperty(value = "启用时间", required = false)
    private LocalDateTime EnableTime;

    @ApiModelProperty(value = "过期时间", required = false)
    private LocalDateTime OverdueTime;

    @ApiModelProperty(value = "券有效期描述【老，为了兼容老版本的小程序】", required = false)
    private String ValidityPeriodDesc;

    @ApiModelProperty(value = "券有效期描述【新】", required = false)
    private String ValidityPeriodDescNew;

    @ApiModelProperty(value = "券码", required = false)
    private String VCode;

    @ApiModelProperty(value = "卡券展示码（相对地址，需要自己加上 “m-t.mallcoo.cn/a/home/service/”（示例） 拼接后使用）", required = false)
    private String CodeUrl;

    @ApiModelProperty(value = "使用状态（单券状态）（UseCouponState枚举）", required = false)
    private int UseState;

    @ApiModelProperty(value = "状态（State枚举）", required = false)
    private int State;

    @ApiModelProperty(value = "券投放ID", required = false)
    private long PICMID;

    @ApiModelProperty(value = "第三方ID【一级渠道ID】", required = false)
    private String ThirdPartyID;

    @ApiModelProperty(value = "第三方ID子项ID(比如优惠的奖励计划ID)【二级渠道ID】", required = false)
    private String ThirdPartyItemID;

    @ApiModelProperty(value = "事务ID【三级渠道ID】", required = false)
    private String BussinessID;

    @ApiModelProperty(value = "券Logo集合", required = false)
    private List<String> LogoList;

    @ApiModelProperty(value = "商场Logo", required = false)
    private String MallLogo;

    @ApiModelProperty(value = "核销方（1:不用核销 2：商场 3：商家）（VerificationType枚举）", required = false)
    private int Verification;

    @ApiModelProperty(value = "是否为部分时段可用（true：部分时段可用，false：所有时段可用）", required = false)
    private boolean IsPartTimeUse;

    @ApiModelProperty(value = "券平台类别（PlatformType枚举）", required = false)
    private int PlatformType;

    @ApiModelProperty(value = "是否支持优惠金额补差 true：支持，否则不支持", required = false)
    private boolean IsCompensation;

    @ApiModelProperty(value = "是否第三方券（true：第三方券，null或者false：非第三方券）", required = false)
    private Boolean IsThirdVCode;

    // Getters and Setters


    public String getRuleNo() {
        return this.RuleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.RuleNo = ruleNo;
    }

    public String getGroupRuleNo() {
        return this.GroupRuleNo;
    }

    public void setGroupRuleNo(String groupRuleNo) {
        this.GroupRuleNo = groupRuleNo;
    }

    public String getShopRuleNo() {
        return this.ShopRuleNo;
    }

    public void setShopRuleNo(String shopRuleNo) {
        this.ShopRuleNo = shopRuleNo;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public String getSubtitle() {
        return this.Subtitle;
    }

    public void setSubtitle(String subtitle) {
        this.Subtitle = subtitle;
    }

    public double getSingleCosts() {
        return this.SingleCosts;
    }

    public void setSingleCosts(double singleCosts) {
        this.SingleCosts = singleCosts;
    }

    public Double getReduceMoney() {
        return this.ReduceMoney;
    }

    public void setReduceMoney(Double reduceMoney) {
        this.ReduceMoney = reduceMoney;
    }

    public Double getDeductible() {
        return this.Deductible;
    }

    public void setDeductible(Double deductible) {
        this.Deductible = deductible;
    }

    public Double getDiscountAmount() {
        return this.DiscountAmount;
    }

    public void setDiscountAmount(Double discountAmount) {
        this.DiscountAmount = discountAmount;
    }

    public double getInsteadMoney() {
        return this.InsteadMoney;
    }

    public void setInsteadMoney(double insteadMoney) {
        this.InsteadMoney = insteadMoney;
    }

    public long getInsteadTime() {
        return this.InsteadTime;
    }

    public void setInsteadTime(long insteadTime) {
        this.InsteadTime = insteadTime;
    }

    public double getSubsidy() {
        return this.Subsidy;
    }

    public void setSubsidy(double subsidy) {
        this.Subsidy = subsidy;
    }

    public int getShowType() {
        return this.ShowType;
    }

    public void setShowType(int showType) {
        this.ShowType = showType;
    }

    public int getType() {
        return this.Type;
    }

    public void setType(int type) {
        this.Type = type;
    }

    public List<JoinMallDto> getJoinMallList() {
        return this.JoinMallList;
    }

    public void setJoinMallList(List<JoinMallDto> joinMallList) {
        this.JoinMallList = joinMallList;
    }

    public List<JoinShopDto> getJoinShopList() {
        return this.JoinShopList;
    }

    public void setJoinShopList(List<JoinShopDto> joinShopList) {
        this.JoinShopList = joinShopList;
    }

    public long getCouponID() {
        return this.CouponID;
    }

    public void setCouponID(long couponID) {
        this.CouponID = couponID;
    }

    public LocalDateTime getEnableTime() {
        return this.EnableTime;
    }

    public void setEnableTime(LocalDateTime enableTime) {
        this.EnableTime = enableTime;
    }

    public LocalDateTime getOverdueTime() {
        return this.OverdueTime;
    }

    public void setOverdueTime(LocalDateTime overdueTime) {
        this.OverdueTime = overdueTime;
    }

    public String getValidityPeriodDesc() {
        return this.ValidityPeriodDesc;
    }

    public void setValidityPeriodDesc(String validityPeriodDesc) {
        this.ValidityPeriodDesc = validityPeriodDesc;
    }

    public String getValidityPeriodDescNew() {
        return this.ValidityPeriodDescNew;
    }

    public void setValidityPeriodDescNew(String validityPeriodDescNew) {
        this.ValidityPeriodDescNew = validityPeriodDescNew;
    }

    public String getVCode() {
        return this.VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }

    public String getCodeUrl() {
        return this.CodeUrl;
    }

    public void setCodeUrl(String codeUrl) {
        this.CodeUrl = codeUrl;
    }

    public int getUseState() {
        return this.UseState;
    }

    public void setUseState(int useState) {
        this.UseState = useState;
    }

    public int getState() {
        return this.State;
    }

    public void setState(int state) {
        this.State = state;
    }

    public long getPICMID() {
        return this.PICMID;
    }

    public void setPICMID(long PICMID) {
        this.PICMID = PICMID;
    }

    public String getThirdPartyID() {
        return this.ThirdPartyID;
    }

    public void setThirdPartyID(String thirdPartyID) {
        this.ThirdPartyID = thirdPartyID;
    }

    public String getThirdPartyItemID() {
        return this.ThirdPartyItemID;
    }

    public void setThirdPartyItemID(String thirdPartyItemID) {
        this.ThirdPartyItemID = thirdPartyItemID;
    }

    public String getBussinessID() {
        return this.BussinessID;
    }

    public void setBussinessID(String bussinessID) {
        this.BussinessID = bussinessID;
    }

    public List<String> getLogoList() {
        return this.LogoList;
    }

    public void setLogoList(List<String> logoList) {
        this.LogoList = logoList;
    }

    public String getMallLogo() {
        return this.MallLogo;
    }

    public void setMallLogo(String mallLogo) {
        this.MallLogo = mallLogo;
    }

    public int getVerification() {
        return this.Verification;
    }

    public void setVerification(int verification) {
        this.Verification = verification;
    }

    public boolean getIsPartTimeUse() {
        return this.IsPartTimeUse;
    }

    public void setIsPartTimeUse(boolean partTimeUse) {
        this.IsPartTimeUse = partTimeUse;
    }

    public int getPlatformType() {
        return this.PlatformType;
    }

    public void setPlatformType(int platformType) {
        this.PlatformType = platformType;
    }

    public boolean getIsCompensation() {
        return this.IsCompensation;
    }

    public void setIsCompensation(boolean compensation) {
        this.IsCompensation = compensation;
    }

    public Boolean getIsThirdVCode() {
        return this.IsThirdVCode;
    }

    public void setIsThirdVCode(Boolean thirdVCode) {
        this.IsThirdVCode = thirdVCode;
    }
}

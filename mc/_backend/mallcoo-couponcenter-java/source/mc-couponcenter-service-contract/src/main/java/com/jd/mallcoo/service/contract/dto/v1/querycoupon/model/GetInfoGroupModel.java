package com.jd.mallcoo.service.contract.dto.v1.querycoupon.model;

import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.GetInfoGroupCoupon_Out;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.JoinMallDto;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.JoinShopDto;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.UseButtonDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 根据发券订单/券码集合，获取对应的券信息整合 回参
 */
@ApiModel("根据发券订单/券码集合，获取对应的券信息整合 回参")
public class GetInfoGroupModel {

    @ApiModelProperty(value = "卡券模板编号", required = false)
    private String RuleNo;

    @ApiModelProperty(value = "卡券名称", required = false)
    private String Name;

    @ApiModelProperty(value = "副标题", required = false)
    private String Subtitle;

    @ApiModelProperty(value = "卡券类型（CardVoucherType枚举）", required = false)
    private int Type;

    @ApiModelProperty(value = "券基本信息集合", required = false)
    private List<GetInfoGroupCoupon_Out> GetInfoGroupCouponList;

    @ApiModelProperty(value = "展示类型（CouponShowType枚举）", required = false)
    private int ShowType;

    @ApiModelProperty(value = "券Logo集合", required = false)
    private List<String> LogoList;

    @ApiModelProperty(value = "商场Logo", required = false)
    private String MallLogo;

    @ApiModelProperty(value = "核销方（1:不用核销 2：商场 3：商家）（VerificationType枚举）", required = false)
    private int Verification;

    @ApiModelProperty(value = "参与商场集合（核销商场）", required = false)
    private List<JoinMallDto> JoinMallList;

    @ApiModelProperty(value = "参与商家集合（核销商户）", required = false)
    private List<JoinShopDto> JoinShopList;

    @ApiModelProperty(value = "是否全部业务都支持（true：全部业务都支持核销）", required = false)
    private boolean IsAllApplyBusiness;

    @ApiModelProperty(value = "支持核销的业务渠道集合（CouponChangeChannelV2枚举）", required = false)
    private List<Integer> ApplyChannelList;

    @ApiModelProperty(value = "可使用的券数量", required = false)
    private int NormalCount;

    @ApiModelProperty(value = "总的券数量", required = false)
    private int SumCount;

    @ApiModelProperty(value = "是否开启口令核销", required = false)
    private boolean IsPwdForVerify;

    @ApiModelProperty(value = "是否为部分时段可用（true：部分时段可用，false：所有时段可用）", required = false)
    private boolean IsPartTimeUse;

    @ApiModelProperty(value = "券平台类别（PlatformType枚举）", required = false)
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

    @ApiModelProperty(value = "操作提示 / 使用提示说明", required = false)
    private String OperationTips;

    @ApiModelProperty(value = "券使用按钮", required = false)
    private UseButtonDto UseButton;

    @ApiModelProperty(value = "是否开启使用范围（true：开启，false：不开启）", required = false)
    private boolean IsUseDist;

    // Getters and Setters


    public String getRuleNo() {
        return this.RuleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.RuleNo = ruleNo;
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

    public int getType() {
        return this.Type;
    }

    public void setType(int type) {
        this.Type = type;
    }

    public List<GetInfoGroupCoupon_Out> getGetInfoGroupCouponList() {
        return this.GetInfoGroupCouponList;
    }

    public void setGetInfoGroupCouponList(List<GetInfoGroupCoupon_Out> getInfoGroupCouponList) {
        this.GetInfoGroupCouponList = getInfoGroupCouponList;
    }

    public int getShowType() {
        return this.ShowType;
    }

    public void setShowType(int showType) {
        this.ShowType = showType;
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

    public boolean getIsAllApplyBusiness() {
        return this.IsAllApplyBusiness;
    }

    public void setIsAllApplyBusiness(boolean allApplyBusiness) {
        this.IsAllApplyBusiness = allApplyBusiness;
    }

    public List<Integer> getApplyChannelList() {
        return this.ApplyChannelList;
    }

    public void setApplyChannelList(List<Integer> applyChannelList) {
        this.ApplyChannelList = applyChannelList;
    }

    public int getNormalCount() {
        return this.NormalCount;
    }

    public void setNormalCount(int normalCount) {
        this.NormalCount = normalCount;
    }

    public int getSumCount() {
        return this.SumCount;
    }

    public void setSumCount(int sumCount) {
        this.SumCount = sumCount;
    }

    public boolean getIsPwdForVerify() {
        return this.IsPwdForVerify;
    }

    public void setIsPwdForVerify(boolean pwdForVerify) {
        this.IsPwdForVerify = pwdForVerify;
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

    public String getOperationTips() {
        return this.OperationTips;
    }

    public void setOperationTips(String operationTips) {
        this.OperationTips = operationTips;
    }

    public UseButtonDto getUseButton() {
        return this.UseButton;
    }

    public void setUseButton(UseButtonDto useButton) {
        this.UseButton = useButton;
    }

    public boolean getIsUseDist() {
        return this.IsUseDist;
    }

    public void setIsUseDist(boolean useDist) {
        this.IsUseDist = useDist;
    }
}

package com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 实体
 */
@ApiModel("实体")
public class GetCouponRuleList_Out {

    @ApiModelProperty(value = "卡券模板ID", required = false)
    private long ID;

    @ApiModelProperty(value = "卡券模板编号", required = false)
    private String RuleNo;

    @ApiModelProperty(value = "券名称(标题)", required = false)
    private String Name;

    @ApiModelProperty(value = "副标题", required = false)
    private String Subtitle;

    @ApiModelProperty(value = "卡券类型", required = false, notes = "CardVoucherType")
    private int Type;

    @ApiModelProperty(value = "单张成本[元]", required = false)
    private double SingleCosts;

    @ApiModelProperty(value = "减免金额【代金券专用】", required = false)
    private Double ReduceMoney;

    @ApiModelProperty(value = "抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】", required = false)
    private Double Deductible;

    @ApiModelProperty(value = "折扣额度【折扣券专用】", required = false)
    private Double DiscountAmount;

    @ApiModelProperty(value = "封面图片", required = false)
    private String CoverImage;

    @ApiModelProperty(value = "库存总数(大于等于0)", required = false)
    private int StoreCount;

    @ApiModelProperty(value = "剩余库存", required = false)
    private int StoreOverGount;

    @ApiModelProperty(value = "投放库存总数(大于等于0)", required = false)
    private int PutInStoreCount;

    @ApiModelProperty(value = "投放剩余库存", required = false)
    private int PutInStoreOverGount;

    @ApiModelProperty(value = "核销方（1:不用核销 2：商场 3：商家）", required = false, notes = "VerificationType")
    private int Verification;

    @ApiModelProperty(value = "参与商场集合（核销商场）", required = false)
    private List<JoinMallDto> JoinMallList;

    @ApiModelProperty(value = "参与商家集合（核销商户）", required = false)
    private List<JoinShopDto> JoinShopList;

    @ApiModelProperty(value = "是否开启口令验证[如果启用了微信券体系，没有此选项]", required = false)
    private boolean IsPwdForVerify;

    @ApiModelProperty(value = "微信审核状态", required = false)
    private int WXCheckState;

    @ApiModelProperty(value = "投放ID", required = false)
    private long PutInID;

    @ApiModelProperty(value = "每人最多领取数量（输入数字正整数）", required = false)
    private int EPMaxGet;

    @ApiModelProperty(value = "每日最多领取数量（输入数字正整数）", required = false)
    private int EDMaxGet;

    @ApiModelProperty(value = "每日最多领取数量剩余（输入数字正整数）", required = false)
    private int EDMaxGetOverplus;

    @ApiModelProperty(value = "是否开启每日无限领取", required = false)
    private boolean IsEDMaxGetInfinite;

    @ApiModelProperty(value = "是否开启每人无限领取", required = false)
    private boolean IsEPMaxGetInfinite;

    @ApiModelProperty(value = "每人每日最多领取数量（输入数字正整数）", required = false)
    private int EPEDMaxGet;

    @ApiModelProperty(value = "是否开启每人每日无限领取", required = false)
    private Boolean IsEPEDMaxGetInfinite;

    @ApiModelProperty(value = "是否第三方券", required = false)
    private boolean IsThirdVCode;

    @ApiModelProperty(value = "抵用金额(元)", required = false)
    private double InsteadMoney;

    @ApiModelProperty(value = "抵消时常(分钟)", required = false)
    private long InsteadTime;

    @ApiModelProperty(value = "单张补贴", required = false)
    private double Subsidy;

    @ApiModelProperty(value = "是否支持优惠金额补差 true：支持，否则不支持", required = false)
    private boolean IsCompensation;

    @ApiModelProperty(value = "是否开启按补贴比例配置补差 true：开启，false：关闭", required = false)
    private boolean IsCompenScale;

    @ApiModelProperty(value = "券有效期描述", required = false)
    private String ValidityDateDesc;

    @ApiModelProperty(value = "券 Logo 集合", required = false)
    private List<String> LogoList;

    public long getID() {
        return ID;
    }

    public void setID(long ID) {
        this.ID = ID;
    }

    public String getRuleNo() {
        return RuleNo;
    }

    public void setRuleNo(String ruleNo) {
        RuleNo = ruleNo;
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

    public int getType() {
        return Type;
    }

    public void setType(int type) {
        Type = type;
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

    public String getCoverImage() {
        return CoverImage;
    }

    public void setCoverImage(String coverImage) {
        CoverImage = coverImage;
    }

    public int getStoreCount() {
        return StoreCount;
    }

    public void setStoreCount(int storeCount) {
        StoreCount = storeCount;
    }

    public int getStoreOverGount() {
        return StoreOverGount;
    }

    public void setStoreOverGount(int storeOverGount) {
        StoreOverGount = storeOverGount;
    }

    public int getPutInStoreCount() {
        return PutInStoreCount;
    }

    public void setPutInStoreCount(int putInStoreCount) {
        PutInStoreCount = putInStoreCount;
    }

    public int getPutInStoreOverGount() {
        return PutInStoreOverGount;
    }

    public void setPutInStoreOverGount(int putInStoreOverGount) {
        PutInStoreOverGount = putInStoreOverGount;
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

    public boolean getIsPwdForVerify() {
        return IsPwdForVerify;
    }

    public void setIsPwdForVerify(boolean isPwdForVerify) {
        IsPwdForVerify = isPwdForVerify;
    }

    public int getWXCheckState() {
        return WXCheckState;
    }

    public void setWXCheckState(int WXCheckState) {
        this.WXCheckState = WXCheckState;
    }

    public long getPutInID() {
        return PutInID;
    }

    public void setPutInID(long putInID) {
        PutInID = putInID;
    }

    public int getEPMaxGet() {
        return EPMaxGet;
    }

    public void setEPMaxGet(int EPMaxGet) {
        this.EPMaxGet = EPMaxGet;
    }

    public int getEDMaxGet() {
        return EDMaxGet;
    }

    public void setEDMaxGet(int EDMaxGet) {
        this.EDMaxGet = EDMaxGet;
    }

    public int getEDMaxGetOverplus() {
        return EDMaxGetOverplus;
    }

    public void setEDMaxGetOverplus(int EDMaxGetOverplus) {
        this.EDMaxGetOverplus = EDMaxGetOverplus;
    }

    public boolean getIsEDMaxGetInfinite() {
        return IsEDMaxGetInfinite;
    }

    public void setIsEDMaxGetInfinite(boolean isEDMaxGetInfinite) {
        IsEDMaxGetInfinite = isEDMaxGetInfinite;
    }

    public boolean getIsEPMaxGetInfinite() {
        return IsEPMaxGetInfinite;
    }

    public void setIsEPMaxGetInfinite(boolean isEPMaxGetInfinite) {
        IsEPMaxGetInfinite = isEPMaxGetInfinite;
    }

    public int getEPEDMaxGet() {
        return EPEDMaxGet;
    }

    public void setEPEDMaxGet(int EPEDMaxGet) {
        this.EPEDMaxGet = EPEDMaxGet;
    }

    public Boolean getIsEPEDMaxGetInfinite() {
        return IsEPEDMaxGetInfinite;
    }

    public void setIsEPEDMaxGetInfinite(Boolean isEPEDMaxGetInfinite) {
        IsEPEDMaxGetInfinite = isEPEDMaxGetInfinite;
    }

    public boolean getIsThirdVCode() {
        return IsThirdVCode;
    }

    public void setIsThirdVCode(boolean isThirdVCode) {
        IsThirdVCode = isThirdVCode;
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

    public void setIsCompensation(boolean isCompensation) {
        IsCompensation = isCompensation;
    }

    public boolean getIsCompenScale() {
        return IsCompenScale;
    }

    public void setIsCompenScale(boolean isCompenScale) {
        IsCompenScale = isCompenScale;
    }

    public String getValidityDateDesc() {
        return ValidityDateDesc;
    }

    public void setValidityDateDesc(String validityDateDesc) {
        ValidityDateDesc = validityDateDesc;
    }

    public List<String> getLogoList() {
        return LogoList;
    }

    public void setLogoList(List<String> logoList) {
        LogoList = logoList;
    }
}

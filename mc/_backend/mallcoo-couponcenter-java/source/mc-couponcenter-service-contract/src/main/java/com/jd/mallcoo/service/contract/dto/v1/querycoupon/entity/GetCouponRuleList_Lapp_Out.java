package com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 获取可以显示在前台的卡券模板集合【C端接口】 实体
 */
@ApiModel("获取可以显示在前台的卡券模板集合【C端接口】 实体")
public class GetCouponRuleList_Lapp_Out {

    @ApiModelProperty(value = "卡券模板ID", required = false)
    private long CVRID;

    @ApiModelProperty(value = "卡券模板编号", required = false)
    private String RuleNo;

    @ApiModelProperty(value = "券名称(标题)", required = false)
    private String Name;

    @ApiModelProperty(value = "副标题", required = false)
    private String Subtitle;

    @ApiModelProperty(value = "卡券类型", required = false, notes = "CardVoucherType")
    private int Type;

    @ApiModelProperty(value = "封面图片", required = false)
    private String CoverImage;

    @ApiModelProperty(value = "剩余库存", required = false)
    private int StoreOverGount;

    @ApiModelProperty(value = "领取状态", required = false, notes = "ReceiveState")
    private int ReceiveState;

    @ApiModelProperty(value = "券ID", required = false)
    private long CVIID;

    @ApiModelProperty(value = "过期状态 true：过期 false：未过期", required = false)
    private boolean IsExpire;

    @ApiModelProperty(value = "投放券模板ID", required = false)
    private long PICMID;

    @ApiModelProperty(value = "单张成本[元]", required = false)
    private double SingleCosts;

    @ApiModelProperty(value = "减免金额【代金券专用】", required = false)
    private Double ReduceMoney;

    @ApiModelProperty(value = "抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】", required = false)
    private Double Deductible;

    @ApiModelProperty(value = "折扣额度【折扣券专用】", required = false)
    private Double DiscountAmount;

    @ApiModelProperty(value = "单张补贴", required = false)
    private double Subsidy;

    @ApiModelProperty(value = "每人最大领取数量", required = false)
    private int EPMaxGetCount;

    @ApiModelProperty(value = "当前用户已领取数量", required = false)
    private int UserGetCount;

    @ApiModelProperty(value = "券有效期描述", required = false)
    private String ValidityDateDesc;

    @ApiModelProperty(value = "库存总数(大于等于0)", required = false)
    private int StoreCount;

    @ApiModelProperty(value = "是否发送到微信", required = false)
    private boolean IsSendWX;

    @ApiModelProperty(value = "是否需要校验使用者手机", required = false)
    private boolean IsVerifyPhone;

    @ApiModelProperty(value = "是否开启每人无限领取", required = false)
    private boolean IsEPMaxGetInfinite;

    @ApiModelProperty(value = "是否开启每日无限领取", required = false)
    private boolean IsEDMaxGetInfinite;

    @ApiModelProperty(value = "是否开启每人每日无限领取", required = false)
    private Boolean IsEPEDMaxGetInfinite;

    @ApiModelProperty(value = "当天已发放的数量", required = false)
    private int TodayIssuedQuantity;

    @ApiModelProperty(value = "每日最多领取数量（输入数字正整数）", required = false)
    private int EDMaxGet;

    public long getCVRID() {
        return CVRID;
    }

    public void setCVRID(long CVRID) {
        this.CVRID = CVRID;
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

    public String getCoverImage() {
        return CoverImage;
    }

    public void setCoverImage(String coverImage) {
        CoverImage = coverImage;
    }

    public int getStoreOverGount() {
        return StoreOverGount;
    }

    public void setStoreOverGount(int storeOverGount) {
        StoreOverGount = storeOverGount;
    }

    public int getReceiveState() {
        return ReceiveState;
    }

    public void setReceiveState(int receiveState) {
        ReceiveState = receiveState;
    }

    public long getCVIID() {
        return CVIID;
    }

    public void setCVIID(long CVIID) {
        this.CVIID = CVIID;
    }

    public boolean getIsExpire() {
        return IsExpire;
    }

    public void setIsExpire(boolean isExpire) {
        IsExpire = isExpire;
    }

    public long getPICMID() {
        return PICMID;
    }

    public void setPICMID(long PICMID) {
        this.PICMID = PICMID;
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

    public double getSubsidy() {
        return Subsidy;
    }

    public void setSubsidy(double subsidy) {
        Subsidy = subsidy;
    }

    public int getEPMaxGetCount() {
        return EPMaxGetCount;
    }

    public void setEPMaxGetCount(int EPMaxGetCount) {
        this.EPMaxGetCount = EPMaxGetCount;
    }

    public int getUserGetCount() {
        return UserGetCount;
    }

    public void setUserGetCount(int userGetCount) {
        UserGetCount = userGetCount;
    }

    public String getValidityDateDesc() {
        return ValidityDateDesc;
    }

    public void setValidityDateDesc(String validityDateDesc) {
        ValidityDateDesc = validityDateDesc;
    }

    public int getStoreCount() {
        return StoreCount;
    }

    public void setStoreCount(int storeCount) {
        StoreCount = storeCount;
    }

    public boolean getIsSendWX() {
        return IsSendWX;
    }

    public void setIsSendWX(boolean isSendWX) {
        IsSendWX = isSendWX;
    }

    public boolean getIsVerifyPhone() {
        return IsVerifyPhone;
    }

    public void setIsVerifyPhone(boolean isVerifyPhone) {
        IsVerifyPhone = isVerifyPhone;
    }

    public boolean getIsEPMaxGetInfinite() {
        return IsEPMaxGetInfinite;
    }

    public void setIsEPMaxGetInfinite(boolean isEPMaxGetInfinite) {
        IsEPMaxGetInfinite = isEPMaxGetInfinite;
    }

    public boolean getIsEDMaxGetInfinite() {
        return IsEDMaxGetInfinite;
    }

    public void setIsEDMaxGetInfinite(boolean isEDMaxGetInfinite) {
        IsEDMaxGetInfinite = isEDMaxGetInfinite;
    }

    public Boolean getIsEPEDMaxGetInfinite() {
        return IsEPEDMaxGetInfinite;
    }

    public void setIsEPEDMaxGetInfinite(Boolean isEPEDMaxGetInfinite) {
        IsEPEDMaxGetInfinite = isEPEDMaxGetInfinite;
    }

    public int getTodayIssuedQuantity() {
        return TodayIssuedQuantity;
    }

    public void setTodayIssuedQuantity(int todayIssuedQuantity) {
        TodayIssuedQuantity = todayIssuedQuantity;
    }

    public int getEDMaxGet() {
        return EDMaxGet;
    }

    public void setEDMaxGet(int EDMaxGet) {
        this.EDMaxGet = EDMaxGet;
    }
}

package com.jd.mallcoo.service.contract.dto.v1.openapi.model;

import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.DailyPartTimeDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;
import java.util.List;
import java.util.ArrayList;

/**
 * 通过券码获取券信息接口[返回结果]
 */
@ApiModel("通过券码获取券信息接口[返回结果]")
public class GetCouponByVCodeModel {

    @ApiModelProperty(value = "券ID", required = false)
    private long CouponID;

    @ApiModelProperty(value = "券标题(名称)", required = false)
    private String CouponName;

    @ApiModelProperty(value = "卡券模板编号", required = false)
    private String CouponRuleNo;

    @ApiModelProperty(value = "券副标题", required = false)
    private String CouponSubtitle;

    @ApiModelProperty(value = "卡券类型", required = false)
    private int CouponType;

    @ApiModelProperty(value = "券简介", required = false)
    private String CouponDesc;

    @ApiModelProperty(value = "启用时间", required = false)
    private LocalDateTime EnableTime;

    @ApiModelProperty(value = "过期时间", required = false)
    private LocalDateTime OverdueTime;

    @ApiModelProperty(value = "部分时段集合(存储：1 [代表周一]，2 [代表周二]...)", required = false)
    private List<Integer> PartTimeList;

    @ApiModelProperty(value = "每日可用时段", required = false)
    private List<DailyPartTimeDto> DPTList;

    @ApiModelProperty(value = "单张成本[元]", required = false)
    private double SingleCosts;

    @ApiModelProperty(value = "单张补贴", required = false)
    private double Subsidy;

    @ApiModelProperty(value = "减免金额【代金券专用】", required = false)
    private double ReduceMoney;

    @ApiModelProperty(value = "抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】", required = false)
    private double Deductible;

    @ApiModelProperty(value = "折扣额度【折扣券专用】", required = false)
    private double DiscountAmount;

    @ApiModelProperty(value = "抵用金额(元)【停车券专用】", required = false)
    private double InsteadMoney;

    @ApiModelProperty(value = "抵消时常(分钟)【停车券专用】", required = false)
    private long InsteadTime;

    @ApiModelProperty(value = "兑换说明【兑换券专用】", required = false)
    private String ExchangeInfo;

    @ApiModelProperty(value = "优惠说明【优惠券专用】", required = false)
    private String PromotionInfo;

    @ApiModelProperty(value = "使用状态 1：已使用 2：未使用", required = false)
    private int UseState;

    @ApiModelProperty(value = "使用时间", required = false)
    private LocalDateTime UseTiem;

    @ApiModelProperty(value = "使用时间", required = false)
    private LocalDateTime UseTime;

    @ApiModelProperty(value = "券所属的用户的手机号", required = false)
    private String Mobile;

    public GetCouponByVCodeModel() {
        PartTimeList = new ArrayList<>();
        DPTList = new ArrayList<>();
    }

    public long getCouponID() {
        return CouponID;
    }

    public void setCouponID(long couponID) {
        CouponID = couponID;
    }

    public String getCouponName() {
        return CouponName;
    }

    public void setCouponName(String couponName) {
        CouponName = couponName;
    }

    public String getCouponRuleNo() {
        return CouponRuleNo;
    }

    public void setCouponRuleNo(String couponRuleNo) {
        CouponRuleNo = couponRuleNo;
    }

    public String getCouponSubtitle() {
        return CouponSubtitle;
    }

    public void setCouponSubtitle(String couponSubtitle) {
        CouponSubtitle = couponSubtitle;
    }

    public int getCouponType() {
        return CouponType;
    }

    public void setCouponType(int couponType) {
        CouponType = couponType;
    }

    public String getCouponDesc() {
        return CouponDesc;
    }

    public void setCouponDesc(String couponDesc) {
        CouponDesc = couponDesc;
    }

    public LocalDateTime getEnableTime() {
        return EnableTime;
    }

    public void setEnableTime(LocalDateTime enableTime) {
        EnableTime = enableTime;
    }

    public LocalDateTime getOverdueTime() {
        return OverdueTime;
    }

    public void setOverdueTime(LocalDateTime overdueTime) {
        OverdueTime = overdueTime;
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

    public double getSingleCosts() {
        return SingleCosts;
    }

    public void setSingleCosts(double singleCosts) {
        SingleCosts = singleCosts;
    }

    public double getSubsidy() {
        return Subsidy;
    }

    public void setSubsidy(double subsidy) {
        Subsidy = subsidy;
    }

    public double getReduceMoney() {
        return ReduceMoney;
    }

    public void setReduceMoney(double reduceMoney) {
        ReduceMoney = reduceMoney;
    }

    public double getDeductible() {
        return Deductible;
    }

    public void setDeductible(double deductible) {
        Deductible = deductible;
    }

    public double getDiscountAmount() {
        return DiscountAmount;
    }

    public void setDiscountAmount(double discountAmount) {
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

    public String getExchangeInfo() {
        return ExchangeInfo;
    }

    public void setExchangeInfo(String exchangeInfo) {
        ExchangeInfo = exchangeInfo;
    }

    public String getPromotionInfo() {
        return PromotionInfo;
    }

    public void setPromotionInfo(String promotionInfo) {
        PromotionInfo = promotionInfo;
    }

    public int getUseState() {
        return UseState;
    }

    public void setUseState(int useState) {
        UseState = useState;
    }

    public LocalDateTime getUseTiem() {
        return UseTiem;
    }

    public void setUseTiem(LocalDateTime useTiem) {
        UseTiem = useTiem;
    }

    public LocalDateTime getUseTime() {
        return UseTime;
    }

    public void setUseTime(LocalDateTime useTime) {
        UseTime = useTime;
    }

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String mobile) {
        Mobile = mobile;
    }
}

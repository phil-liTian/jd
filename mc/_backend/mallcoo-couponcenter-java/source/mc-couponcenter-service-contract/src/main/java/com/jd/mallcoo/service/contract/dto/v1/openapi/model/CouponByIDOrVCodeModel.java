package com.jd.mallcoo.service.contract.dto.v1.openapi.model;

import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.DailyPartTimeDto;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.JoinShopDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 根据CouponID或VCode获取指定券的明细 出参
 */
@ApiModel("根据CouponID或VCode获取指定券的明细 出参")
public class CouponByIDOrVCodeModel {

    @ApiModelProperty(value = "券ID", required = false)
    private long CouponID;

    @ApiModelProperty(value = "券模板编码", required = false)
    private String CouponRuleNo;

    @ApiModelProperty(value = "券名称(标题)", required = false)
    private String Name;

    @ApiModelProperty(value = "副标题", required = false)
    private String Subtitle;

    @ApiModelProperty(value = "卡券类型（CardVoucherType枚举）", required = false)
    private int Type;

    @ApiModelProperty(value = "使用状态（单券状态）（UseCouponState枚举）", required = false)
    private int UseState;

    @ApiModelProperty(value = "券码", required = false)
    private String VCode;

    @ApiModelProperty(value = "简介", required = false)
    private String Desc;

    @ApiModelProperty(value = "减免金额【代金券专用】", required = false)
    private Double ReduceMoney;

    @ApiModelProperty(value = "抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】", required = false)
    private Double Deductible;

    @ApiModelProperty(value = "折扣额度【折扣券专用】", required = false)
    private Double DiscountAmount;

    @ApiModelProperty(value = "抵用金额(元)【停车券专用】", required = false)
    private double InsteadMoney;

    @ApiModelProperty(value = "抵消时常(分钟)【停车券专用】", required = false)
    private long InsteadTime;

    @ApiModelProperty(value = "兑换说明【兑换券专用】", required = false)
    private String ExchangeInfo;

    @ApiModelProperty(value = "优惠说明【优惠券专用】", required = false)
    private String YouHuiInfo;

    @ApiModelProperty(value = "启用时间（券明细）", required = false)
    private LocalDateTime EnableTime;

    @ApiModelProperty(value = "过期时间（券明细）", required = false)
    private LocalDateTime OverdueTime;

    @ApiModelProperty(value = "部分时段集合(存储：1 [代表周一]，2 [代表周二]...)", required = false)
    private List<Integer> PartTimeList;

    @ApiModelProperty(value = "每日可用时段", required = false)
    private List<DailyPartTimeDto> DPTList;

    @ApiModelProperty(value = "核销（使用）时间", required = false)
    private LocalDateTime OperatorTime;

    @ApiModelProperty(value = "核销方（1:不用核销 2：商场 3：商家）（VerificationType枚举）", required = false)
    private int Verification;

    @ApiModelProperty(value = "参与商家集合（核销商户）", required = false)
    private List<JoinShopDto> JoinShopList;

    @ApiModelProperty(value = "客服电话", required = false)
    private String ConsumerHotline;

    @ApiModelProperty(value = "是否开启口令验证[如果启用了微信券体系，没有此选项]仅做展示用，开放平台暂不支持口令核销", required = false)
    private boolean IsPwdForVerify;

    @ApiModelProperty(value = "展示类型（CouponShowType枚举）", required = false)
    private int ShowType;

    @ApiModelProperty(value = "操作提示", required = false)
    private String OperationTips;

    @ApiModelProperty(value = "使用须知", required = false)
    private String UseDesc;

    @ApiModelProperty(value = "单张补贴[元]【优惠券专用】", required = false)
    private double Subsidy;

    @ApiModelProperty(value = "单张成本[元]【优惠券专用】", required = false)
    private double SingleCosts;

    public long getCouponID() {
        return CouponID;
    }

    public void setCouponID(long couponID) {
        CouponID = couponID;
    }

    public String getCouponRuleNo() {
        return CouponRuleNo;
    }

    public void setCouponRuleNo(String couponRuleNo) {
        CouponRuleNo = couponRuleNo;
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

    public int getUseState() {
        return UseState;
    }

    public void setUseState(int useState) {
        UseState = useState;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }

    public String getDesc() {
        return Desc;
    }

    public void setDesc(String desc) {
        Desc = desc;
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

    public LocalDateTime getOperatorTime() {
        return OperatorTime;
    }

    public void setOperatorTime(LocalDateTime operatorTime) {
        OperatorTime = operatorTime;
    }

    public int getVerification() {
        return Verification;
    }

    public void setVerification(int verification) {
        Verification = verification;
    }

    public List<JoinShopDto> getJoinShopList() {
        return JoinShopList;
    }

    public void setJoinShopList(List<JoinShopDto> joinShopList) {
        JoinShopList = joinShopList;
    }

    public String getConsumerHotline() {
        return ConsumerHotline;
    }

    public void setConsumerHotline(String consumerHotline) {
        ConsumerHotline = consumerHotline;
    }

    public boolean getIsPwdForVerify() {
        return IsPwdForVerify;
    }

    public void setIsPwdForVerify(boolean pwdForVerify) {
        IsPwdForVerify = pwdForVerify;
    }

    public int getShowType() {
        return ShowType;
    }

    public void setShowType(int showType) {
        ShowType = showType;
    }

    public String getOperationTips() {
        return OperationTips;
    }

    public void setOperationTips(String operationTips) {
        OperationTips = operationTips;
    }

    public String getUseDesc() {
        return UseDesc;
    }

    public void setUseDesc(String useDesc) {
        UseDesc = useDesc;
    }

    public double getSubsidy() {
        return Subsidy;
    }

    public void setSubsidy(double subsidy) {
        Subsidy = subsidy;
    }

    public double getSingleCosts() {
        return SingleCosts;
    }

    public void setSingleCosts(double singleCosts) {
        SingleCosts = singleCosts;
    }
}

package com.jd.mallcoo.service.contract.dto.v1.rule.model;

import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.DailyPartTimeDto;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.JoinMallDto;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.RemarkNodeShow_Out;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.UseButtonDto;
import com.jd.mallcoo.service.contract.dto.v1.rule.entity.JoinShop_Commercial;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 获取券模板展示模板数据 回参
 */
@ApiModel("获取券模板展示模板数据 回参")
public class CouponRuleTemplateModel {

    @ApiModelProperty(value = "卡券模板编号", required = false)
    private String RuleNo;

    @ApiModelProperty(value = "券名称(标题)", required = false)
    private String Name;

    @ApiModelProperty(value = "副标题", required = false)
    private String Subtitle;

    @ApiModelProperty(value = "卡券类型（CardVoucherType 枚举类型）", required = false)
    private int Type;

    @ApiModelProperty(value = "卡券类型描述", required = false)
    private String TypeDesc;

    @ApiModelProperty(value = "券Logo集合", required = false)
    private List<String> LogoList;

    @ApiModelProperty(value = "商场Logo", required = false)
    private String MallLogo;

    @ApiModelProperty(value = "单张成本[元]", required = false)
    private double SingleCosts;

    @ApiModelProperty(value = "减免金额【代金券专用】", required = false)
    private Double ReduceMoney;

    @ApiModelProperty(value = "抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】", required = false)
    private Double Deductible;

    @ApiModelProperty(value = "折扣额度【折扣券专用】", required = false)
    private Double DiscountAmount;

    @ApiModelProperty(value = "客服电话", required = false)
    private String ConsumerHotline;

    @ApiModelProperty(value = "券有效期描述", required = false)
    private String ValidityPeriod;

    @ApiModelProperty(value = "使用时段描述", required = false)
    private String DailyPartTimeDesc;

    @ApiModelProperty(value = "核销方（1:不用核销 2：商场 3：商家）（VerificationType 枚举类型）", required = false)
    private int Verification;

    @ApiModelProperty(value = "参与商场集合（核销商场）", required = false)
    private List<JoinMallDto> JoinMallList;

    @ApiModelProperty(value = "参与商家集合（核销商户）", required = false)
    private List<JoinShop_Commercial> JoinShopList;

    @ApiModelProperty(value = "是否开启口令验证[如果启用了微信券体系，没有此选项]", required = false)
    private boolean IsPwdForVerify;

    @ApiModelProperty(value = "使用须知", required = false)
    private String UseDesc;

    @ApiModelProperty(value = "简介", required = false)
    private String Desc;

    @ApiModelProperty(value = "是否第三方券", required = false)
    private boolean IsThirdVCode;

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "抵用金额(元)", required = false)
    private double InsteadMoney;

    @ApiModelProperty(value = "抵消时常(分钟)", required = false)
    private long InsteadTime;

    @ApiModelProperty(value = "兑换说明", required = false)
    private String ExchangeInfo;

    @ApiModelProperty(value = "优惠说明", required = false)
    private String YouHuiInfo;

    @ApiModelProperty(value = "单张补贴", required = false)
    private double Subsidy;

    @ApiModelProperty(value = "是否支持优惠金额补差", required = false)
    private boolean IsCompensation;

    @ApiModelProperty(value = "展示类型（CouponShowType 枚举类型）", required = false)
    private int ShowType;

    @ApiModelProperty(value = "部分时段集合(存储：1 [代表周一]，2 [代表周二]...)", required = false)
    private List<Integer> PartTimeList;

    @ApiModelProperty(value = "每日可用时段", required = false)
    private List<DailyPartTimeDto> DPTList;

    @ApiModelProperty(value = "是否全部业务都支持（true：全部业务都支持核销）", required = false)
    private boolean IsAllApplyBusiness;

    @ApiModelProperty(value = "支持核销的业务渠道集合（CouponChangeChannelV2枚举）", required = false)
    private List<Integer> ApplyChannelList;

    @ApiModelProperty(value = "操作提示 / 使用提示说明", required = false)
    private String OperationTips;

    @ApiModelProperty(value = "券使用按钮", required = false)
    private UseButtonDto UseButton;

    @ApiModelProperty(value = "券平台类别（PlatformType 枚举类型）", required = false)
    private int PlatformType;

    @ApiModelProperty(value = "备用字段1", required = false)
    private RemarkNodeShow_Out Remark1;

    @ApiModelProperty(value = "备用字段2", required = false)
    private RemarkNodeShow_Out Remark2;

    @ApiModelProperty(value = "备用字段3", required = false)
    private RemarkNodeShow_Out Remark3;

    @ApiModelProperty(value = "备用字段4", required = false)
    private RemarkNodeShow_Out Remark4;

    @ApiModelProperty(value = "备用字段5", required = false)
    private RemarkNodeShow_Out Remark5;

    @ApiModelProperty(value = "备用字段6", required = false)
    private RemarkNodeShow_Out Remark6;

    @ApiModelProperty(value = "备用字段7", required = false)
    private RemarkNodeShow_Out Remark7;

    @ApiModelProperty(value = "备用字段8", required = false)
    private RemarkNodeShow_Out Remark8;

    @ApiModelProperty(value = "备用字段9", required = false)
    private RemarkNodeShow_Out Remark9;

    @ApiModelProperty(value = "备用字段10", required = false)
    private RemarkNodeShow_Out Remark10;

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

    public String getTypeDesc() {
        return TypeDesc;
    }

    public void setTypeDesc(String typeDesc) {
        TypeDesc = typeDesc;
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

    public String getConsumerHotline() {
        return ConsumerHotline;
    }

    public void setConsumerHotline(String consumerHotline) {
        ConsumerHotline = consumerHotline;
    }

    public String getValidityPeriod() {
        return ValidityPeriod;
    }

    public void setValidityPeriod(String validityPeriod) {
        ValidityPeriod = validityPeriod;
    }

    public String getDailyPartTimeDesc() {
        return DailyPartTimeDesc;
    }

    public void setDailyPartTimeDesc(String dailyPartTimeDesc) {
        DailyPartTimeDesc = dailyPartTimeDesc;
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

    public List<JoinShop_Commercial> getJoinShopList() {
        return JoinShopList;
    }

    public void setJoinShopList(List<JoinShop_Commercial> joinShopList) {
        JoinShopList = joinShopList;
    }

    public boolean getIsPwdForVerify() {
        return IsPwdForVerify;
    }

    public void setIsPwdForVerify(boolean pwdForVerify) {
        IsPwdForVerify = pwdForVerify;
    }

    public String getUseDesc() {
        return UseDesc;
    }

    public void setUseDesc(String useDesc) {
        UseDesc = useDesc;
    }

    public String getDesc() {
        return Desc;
    }

    public void setDesc(String desc) {
        Desc = desc;
    }

    public boolean getIsThirdVCode() {
        return IsThirdVCode;
    }

    public void setIsThirdVCode(boolean thirdVCode) {
        IsThirdVCode = thirdVCode;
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

    public boolean getIsCompensation() {
        return IsCompensation;
    }

    public void setIsCompensation(boolean compensation) {
        IsCompensation = compensation;
    }

    public int getShowType() {
        return ShowType;
    }

    public void setShowType(int showType) {
        ShowType = showType;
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

    public String getOperationTips() {
        return OperationTips;
    }

    public void setOperationTips(String operationTips) {
        OperationTips = operationTips;
    }

    public UseButtonDto getUseButton() {
        return UseButton;
    }

    public void setUseButton(UseButtonDto useButton) {
        UseButton = useButton;
    }

    public int getPlatformType() {
        return PlatformType;
    }

    public void setPlatformType(int platformType) {
        PlatformType = platformType;
    }

    public RemarkNodeShow_Out getRemark1() {
        return Remark1;
    }

    public void setRemark1(RemarkNodeShow_Out remark1) {
        Remark1 = remark1;
    }

    public RemarkNodeShow_Out getRemark2() {
        return Remark2;
    }

    public void setRemark2(RemarkNodeShow_Out remark2) {
        Remark2 = remark2;
    }

    public RemarkNodeShow_Out getRemark3() {
        return Remark3;
    }

    public void setRemark3(RemarkNodeShow_Out remark3) {
        Remark3 = remark3;
    }

    public RemarkNodeShow_Out getRemark4() {
        return Remark4;
    }

    public void setRemark4(RemarkNodeShow_Out remark4) {
        Remark4 = remark4;
    }

    public RemarkNodeShow_Out getRemark5() {
        return Remark5;
    }

    public void setRemark5(RemarkNodeShow_Out remark5) {
        Remark5 = remark5;
    }

    public RemarkNodeShow_Out getRemark6() {
        return Remark6;
    }

    public void setRemark6(RemarkNodeShow_Out remark6) {
        Remark6 = remark6;
    }

    public RemarkNodeShow_Out getRemark7() {
        return Remark7;
    }

    public void setRemark7(RemarkNodeShow_Out remark7) {
        Remark7 = remark7;
    }

    public RemarkNodeShow_Out getRemark8() {
        return Remark8;
    }

    public void setRemark8(RemarkNodeShow_Out remark8) {
        Remark8 = remark8;
    }

    public RemarkNodeShow_Out getRemark9() {
        return Remark9;
    }

    public void setRemark9(RemarkNodeShow_Out remark9) {
        Remark9 = remark9;
    }

    public RemarkNodeShow_Out getRemark10() {
        return Remark10;
    }

    public void setRemark10(RemarkNodeShow_Out remark10) {
        Remark10 = remark10;
    }
}

package com.jd.mallcoo.service.contract.dto.v1.rule.model;

import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.*;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.List;

/**
 * 根据券模板ID获取其对应的券模板详细信息 接口回参DTO
 */
@ApiModel("根据券模板ID获取其对应的券模板详细信息 接口回参DTO")
public class GetRuleDetailByIDModel {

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

    @ApiModelProperty(value = "卡券颜色", required = false)
    private String Color;

    @ApiModelProperty(value = "减免金额【代金券专用】", required = false)
    private Double ReduceMoney;

    @ApiModelProperty(value = "抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】", required = false)
    private Double Deductible;

    @ApiModelProperty(value = "折扣额度【折扣券专用】", required = false)
    private Double DiscountAmount;

    @ApiModelProperty(value = "简介", required = false)
    private String Desc;

    @ApiModelProperty(value = "封面图片", required = false)
    private String CoverImage;

    @ApiModelProperty(value = "客服电话", required = false)
    private String ConsumerHotline;

    @ApiModelProperty(value = "是否第三方券", required = false)
    private boolean IsThirdVCode;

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

    @ApiModelProperty(value = "延后生效天数", required = false)
    private int DelayEffectiveDays;

    @ApiModelProperty(value = "延后生效天数的时分秒", required = false)
    private LocalTime DelayEffectiveTime;

    @ApiModelProperty(value = "有效天数", required = false)
    private int EffectiveDays;

    @ApiModelProperty(value = "有效天数的时分秒", required = false)
    private LocalTime EffectiveTime;

    @ApiModelProperty(value = "相对有效期周期类别（DateCycleType 枚举类型）", required = false)
    private int DateCycleType;

    @ApiModelProperty(value = "部分时段集合(存储：1 [代表周一]，2 [代表周二]...)", required = false)
    private List<Integer> PartTimeList;

    @ApiModelProperty(value = "券使用时段描述", required = false)
    private String PartTimeDesc;

    @ApiModelProperty(value = "用户是否可以分享领券链接", required = false)
    private boolean IsShareLQLink;

    @ApiModelProperty(value = "核销方（1:不用核销 2：商场 3：商家）", required = false)
    private int Verification; // VerificationType 枚举类型

    @ApiModelProperty(value = "参与商场集合（核销商场）", required = false)
    private List<JoinMallDto> JoinMallList;

    @ApiModelProperty(value = "参与商家集合（核销商户）", required = false)
    private List<JoinShopDto> JoinShopList;

    @ApiModelProperty(value = "是否开启口令验证[如果启用了微信券体系，没有此选项]", required = false)
    private boolean IsPwdForVerify;

    @ApiModelProperty(value = "操作提示 / 使用提示说明", required = false)
    private String OperationTips;

    @ApiModelProperty(value = "使用须知", required = false)
    private String UseDesc;

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "商场Logo", required = false)
    private String MallLogo;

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

    @ApiModelProperty(value = "展示类型", required = false)
    private int ShowType; // CouponShowType 枚举类型

    @ApiModelProperty(value = "每日可用时段", required = false)
    private List<DailyPartTimeDto> DPTList;

    @ApiModelProperty(value = "是否全部业务都支持（true：全部业务都支持核销）", required = false)
    private boolean IsAllApplyBusiness;

    @ApiModelProperty(value = "支持核销的业务渠道集合（CouponChangeChannelV2枚举）", required = false)
    private List<Integer> ApplyChannelList;

    @ApiModelProperty(value = "券平台类别（PlatformType 枚举类型）", required = false)
    private int PlatformType;

    @ApiModelProperty(value = "券使用按钮", required = false)
    private UseButtonDto UseButton;

    @ApiModelProperty(value = "集团ID【集团券有值】", required = false)
    private long GroupID;

    @ApiModelProperty(value = "集团券模板ID【仅集团券模板分配到商场去的此列有值】", required = false)
    private long GroupRuleID;

    @ApiModelProperty(value = "集团券模板编号【仅集团券模板分配到商场去的此列有值】", required = false)
    private String GroupRuleNo;

    @ApiModelProperty(value = "券所属层级", required = false)
    private int LevelType; // LevelType 枚举类型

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

    public long getRuleID() {
        return this.RuleID;
    }

    public void setRuleID(long ruleID) {
        this.RuleID = ruleID;
    }

    public String getRuleNo() {
        return this.RuleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.RuleNo = ruleNo;
    }

    public long getPlatformID() {
        return this.PlatformID;
    }

    public void setPlatformID(long platformID) {
        this.PlatformID = platformID;
    }

    public String getPlatformRuleNo() {
        return this.PlatformRuleNo;
    }

    public void setPlatformRuleNo(String platformRuleNo) {
        this.PlatformRuleNo = platformRuleNo;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public int getType() {
        return this.Type;
    }

    public void setType(int type) {
        this.Type = type;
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

    public String getColor() {
        return this.Color;
    }

    public void setColor(String color) {
        this.Color = color;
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

    public String getDesc() {
        return this.Desc;
    }

    public void setDesc(String desc) {
        this.Desc = desc;
    }

    public String getCoverImage() {
        return this.CoverImage;
    }

    public void setCoverImage(String coverImage) {
        this.CoverImage = coverImage;
    }

    public String getConsumerHotline() {
        return this.ConsumerHotline;
    }

    public void setConsumerHotline(String consumerHotline) {
        this.ConsumerHotline = consumerHotline;
    }

    public boolean getIsThirdVCode() {
        return this.IsThirdVCode;
    }

    public void setIsThirdVCode(boolean thirdVCode) {
        this.IsThirdVCode = thirdVCode;
    }

    public int getStoreCount() {
        return this.StoreCount;
    }

    public void setStoreCount(int storeCount) {
        this.StoreCount = storeCount;
    }

    public int getStoreOverCount() {
        return this.StoreOverCount;
    }

    public void setStoreOverCount(int storeOverCount) {
        this.StoreOverCount = storeOverCount;
    }

    public String getValidityDateDesc() {
        return this.ValidityDateDesc;
    }

    public void setValidityDateDesc(String validityDateDesc) {
        this.ValidityDateDesc = validityDateDesc;
    }

    public int getIndateType() {
        return this.IndateType;
    }

    public void setIndateType(int indateType) {
        this.IndateType = indateType;
    }

    public LocalDateTime getFixedDateBegin() {
        return this.FixedDateBegin;
    }

    public void setFixedDateBegin(LocalDateTime fixedDateBegin) {
        this.FixedDateBegin = fixedDateBegin;
    }

    public LocalDateTime getFixedDateEnd() {
        return this.FixedDateEnd;
    }

    public void setFixedDateEnd(LocalDateTime fixedDateEnd) {
        this.FixedDateEnd = fixedDateEnd;
    }

    public int getDelayEffectiveDays() {
        return this.DelayEffectiveDays;
    }

    public void setDelayEffectiveDays(int delayEffectiveDays) {
        this.DelayEffectiveDays = delayEffectiveDays;
    }

    public LocalTime getDelayEffectiveTime() {
        return this.DelayEffectiveTime;
    }

    public void setDelayEffectiveTime(LocalTime delayEffectiveTime) {
        this.DelayEffectiveTime = delayEffectiveTime;
    }

    public int getEffectiveDays() {
        return this.EffectiveDays;
    }

    public void setEffectiveDays(int effectiveDays) {
        this.EffectiveDays = effectiveDays;
    }

    public LocalTime getEffectiveTime() {
        return this.EffectiveTime;
    }

    public void setEffectiveTime(LocalTime effectiveTime) {
        this.EffectiveTime = effectiveTime;
    }

    public int getDateCycleType() {
        return this.DateCycleType;
    }

    public void setDateCycleType(int dateCycleType) {
        this.DateCycleType = dateCycleType;
    }

    public List<Integer> getPartTimeList() {
        return this.PartTimeList;
    }

    public void setPartTimeList(List<Integer> partTimeList) {
        this.PartTimeList = partTimeList;
    }

    public String getPartTimeDesc() {
        return this.PartTimeDesc;
    }

    public void setPartTimeDesc(String partTimeDesc) {
        this.PartTimeDesc = partTimeDesc;
    }

    public boolean getIsShareLQLink() {
        return this.IsShareLQLink;
    }

    public void setIsShareLQLink(boolean shareLQLink) {
        this.IsShareLQLink = shareLQLink;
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

    public boolean getIsPwdForVerify() {
        return this.IsPwdForVerify;
    }

    public void setIsPwdForVerify(boolean pwdForVerify) {
        this.IsPwdForVerify = pwdForVerify;
    }

    public String getOperationTips() {
        return this.OperationTips;
    }

    public void setOperationTips(String operationTips) {
        this.OperationTips = operationTips;
    }

    public String getUseDesc() {
        return this.UseDesc;
    }

    public void setUseDesc(String useDesc) {
        this.UseDesc = useDesc;
    }

    public long getMallID() {
        return this.MallID;
    }

    public void setMallID(long mallID) {
        this.MallID = mallID;
    }

    public String getMallLogo() {
        return this.MallLogo;
    }

    public void setMallLogo(String mallLogo) {
        this.MallLogo = mallLogo;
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

    public String getExchangeInfo() {
        return this.ExchangeInfo;
    }

    public void setExchangeInfo(String exchangeInfo) {
        this.ExchangeInfo = exchangeInfo;
    }

    public String getYouHuiInfo() {
        return this.YouHuiInfo;
    }

    public void setYouHuiInfo(String youHuiInfo) {
        this.YouHuiInfo = youHuiInfo;
    }

    public double getSubsidy() {
        return this.Subsidy;
    }

    public void setSubsidy(double subsidy) {
        this.Subsidy = subsidy;
    }

    public boolean getIsCompensation() {
        return this.IsCompensation;
    }

    public void setIsCompensation(boolean compensation) {
        this.IsCompensation = compensation;
    }

    public int getShowType() {
        return this.ShowType;
    }

    public void setShowType(int showType) {
        this.ShowType = showType;
    }

    public List<DailyPartTimeDto> getDPTList() {
        return this.DPTList;
    }

    public void setDPTList(List<DailyPartTimeDto> DPTList) {
        this.DPTList = DPTList;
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

    public int getPlatformType() {
        return this.PlatformType;
    }

    public void setPlatformType(int platformType) {
        this.PlatformType = platformType;
    }

    public UseButtonDto getUseButton() {
        return this.UseButton;
    }

    public void setUseButton(UseButtonDto useButton) {
        this.UseButton = useButton;
    }

    public long getGroupID() {
        return this.GroupID;
    }

    public void setGroupID(long groupID) {
        this.GroupID = groupID;
    }

    public long getGroupRuleID() {
        return this.GroupRuleID;
    }

    public void setGroupRuleID(long groupRuleID) {
        this.GroupRuleID = groupRuleID;
    }

    public String getGroupRuleNo() {
        return this.GroupRuleNo;
    }

    public void setGroupRuleNo(String groupRuleNo) {
        this.GroupRuleNo = groupRuleNo;
    }

    public int getLevelType() {
        return this.LevelType;
    }

    public void setLevelType(int levelType) {
        this.LevelType = levelType;
    }

    public RemarkNodeShow_Out getRemark1() {
        return this.Remark1;
    }

    public void setRemark1(RemarkNodeShow_Out remark1) {
        this.Remark1 = remark1;
    }

    public RemarkNodeShow_Out getRemark2() {
        return this.Remark2;
    }

    public void setRemark2(RemarkNodeShow_Out remark2) {
        this.Remark2 = remark2;
    }

    public RemarkNodeShow_Out getRemark3() {
        return this.Remark3;
    }

    public void setRemark3(RemarkNodeShow_Out remark3) {
        this.Remark3 = remark3;
    }

    public RemarkNodeShow_Out getRemark4() {
        return this.Remark4;
    }

    public void setRemark4(RemarkNodeShow_Out remark4) {
        this.Remark4 = remark4;
    }

    public RemarkNodeShow_Out getRemark5() {
        return this.Remark5;
    }

    public void setRemark5(RemarkNodeShow_Out remark5) {
        this.Remark5 = remark5;
    }

    public RemarkNodeShow_Out getRemark6() {
        return this.Remark6;
    }

    public void setRemark6(RemarkNodeShow_Out remark6) {
        this.Remark6 = remark6;
    }

    public RemarkNodeShow_Out getRemark7() {
        return this.Remark7;
    }

    public void setRemark7(RemarkNodeShow_Out remark7) {
        this.Remark7 = remark7;
    }

    public RemarkNodeShow_Out getRemark8() {
        return this.Remark8;
    }

    public void setRemark8(RemarkNodeShow_Out remark8) {
        this.Remark8 = remark8;
    }

    public RemarkNodeShow_Out getRemark9() {
        return this.Remark9;
    }

    public void setRemark9(RemarkNodeShow_Out remark9) {
        this.Remark9 = remark9;
    }

    public RemarkNodeShow_Out getRemark10() {
        return this.Remark10;
    }

    public void setRemark10(RemarkNodeShow_Out remark10) {
        this.Remark10 = remark10;
    }
}


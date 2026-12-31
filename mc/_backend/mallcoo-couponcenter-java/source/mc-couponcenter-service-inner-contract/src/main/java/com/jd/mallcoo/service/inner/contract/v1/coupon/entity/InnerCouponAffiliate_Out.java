package com.jd.mallcoo.service.inner.contract.v1.coupon.entity;

import java.time.LocalDateTime;
import java.time.Duration;
import java.util.List;

import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.RemarkNode;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.DailyPartTimeDto;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.GraphicDesc;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.PartDate;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.UseButtonDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 发券返回 内部接口（券附属券模板信息表）
 */
@ApiModel("发券返回 内部接口（券附属券模板信息表）")
public class InnerCouponAffiliate_Out {

    @ApiModelProperty(value = "副标题", required = false)
    private String Subtitle;

    @ApiModelProperty(value = "单张成本[元]", required = false)
    private Double SingleCosts;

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

    @ApiModelProperty(value = "图文介绍", required = false)
    private List<GraphicDesc> GraphicDescList;

    @ApiModelProperty(value = "客服电话", required = false)
    private String ConsumerHotline;

    @ApiModelProperty(value = "有效期类别", required = false)
    private int IndateType;

    @ApiModelProperty(value = "固定日期[开始]", required = false)
    private LocalDateTime FixedDateBegin;

    @ApiModelProperty(value = "固定日期[结束]", required = false)
    private LocalDateTime FixedDateEnd;

    @ApiModelProperty(value = "延后生效天数", required = false)
    private Integer DelayEffectiveDays;

    @ApiModelProperty(value = "延后生效天数的时分秒", required = false)
    private Duration DelayEffectiveTime;

    @ApiModelProperty(value = "有效天数", required = false)
    private Integer EffectiveDays;

    @ApiModelProperty(value = "有效天数的时分秒", required = false)
    private Duration EffectiveTime;

    @ApiModelProperty(value = "相对有效期周期类别", required = false)
    private int DateCycleType;

    @ApiModelProperty(value = "部分时段集合(存储：1 [代表周一]，2 [代表周二]...)", required = false)
    private List<Integer> PartTimeList;

    @ApiModelProperty(value = "部分日期集合", required = false)
    private List<PartDate> PartDateList;

    @ApiModelProperty(value = "用户是否可以分享领券链接", required = false)
    private Boolean IsShareLQLink;

    @ApiModelProperty(value = "核销方（1:不用核销 2：商场 3：商家）", required = false)
    private int Verification;

    @ApiModelProperty(value = "是否开启口令验证[如果启用了微信券体系，没有此选项]", required = false)
    private Boolean IsPwdForVerify;

    @ApiModelProperty(value = "操作提示", required = false)
    private String OperationTips;

    @ApiModelProperty(value = "使用须知", required = false)
    private String UseDesc;

    @ApiModelProperty(value = "商场Logo", required = false)
    private String MallLogo;

    @ApiModelProperty(value = "抵用金额(元)", required = false)
    private Double InsteadMoney;

    @ApiModelProperty(value = "抵消时常(分钟)", required = false)
    private Long InsteadTime;

    @ApiModelProperty(value = "兑换说明", required = false)
    private String ExchangeInfo;

    @ApiModelProperty(value = "优惠说明", required = false)
    private String YouHuiInfo;

    @ApiModelProperty(value = "单张补贴", required = false)
    private Double Subsidy;

    @ApiModelProperty(value = "展示类型", required = false)
    private int ShowType;

    @ApiModelProperty(value = "每日可用时段", required = false)
    private List<DailyPartTimeDto> DPTList;

    @ApiModelProperty(value = "是否全部业务都支持（true：全部业务都支持核销）", required = false)
    private Boolean IsAllApplyBusiness;

    @ApiModelProperty(value = "支持核销的业务渠道集合", required = false)
    private List<Integer> ApplyChannelList;

    @ApiModelProperty(value = "券使用按钮", required = false)
    private UseButtonDto UseButton;

    @ApiModelProperty(value = "备用字段1", required = false)
    private RemarkNode Remark1;

    @ApiModelProperty(value = "备用字段2", required = false)
    private RemarkNode Remark2;

    @ApiModelProperty(value = "备用字段3", required = false)
    private RemarkNode Remark3;

    @ApiModelProperty(value = "备用字段4", required = false)
    private RemarkNode Remark4;

    @ApiModelProperty(value = "备用字段5", required = false)
    private RemarkNode Remark5;

    @ApiModelProperty(value = "备用字段6", required = false)
    private RemarkNode Remark6;

    @ApiModelProperty(value = "备用字段7", required = false)
    private RemarkNode Remark7;

    @ApiModelProperty(value = "备用字段8", required = false)
    private RemarkNode Remark8;

    @ApiModelProperty(value = "备用字段9", required = false)
    private RemarkNode Remark9;

    @ApiModelProperty(value = "备用字段10", required = false)
    private RemarkNode Remark10;

    // Getters and Setters

    public String getSubtitle() {
        return Subtitle;
    }

    public void setSubtitle(String subtitle) {
        Subtitle = subtitle;
    }

    public Double getSingleCosts() {
        return SingleCosts;
    }

    public void setSingleCosts(Double singleCosts) {
        SingleCosts = singleCosts;
    }

    public String getColor() {
        return Color;
    }

    public void setColor(String color) {
        Color = color;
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

    public String getDesc() {
        return Desc;
    }

    public void setDesc(String desc) {
        Desc = desc;
    }

    public String getCoverImage() {
        return CoverImage;
    }

    public void setCoverImage(String coverImage) {
        CoverImage = coverImage;
    }

    public List<GraphicDesc> getGraphicDescList() {
        return GraphicDescList;
    }

    public void setGraphicDescList(List<GraphicDesc> graphicDescList) {
        GraphicDescList = graphicDescList;
    }

    public String getConsumerHotline() {
        return ConsumerHotline;
    }

    public void setConsumerHotline(String consumerHotline) {
        ConsumerHotline = consumerHotline;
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

    public Integer getDelayEffectiveDays() {
        return DelayEffectiveDays;
    }

    public void setDelayEffectiveDays(Integer delayEffectiveDays) {
        DelayEffectiveDays = delayEffectiveDays;
    }

    public Duration getDelayEffectiveTime() {
        return DelayEffectiveTime;
    }

    public void setDelayEffectiveTime(Duration delayEffectiveTime) {
        DelayEffectiveTime = delayEffectiveTime;
    }

    public Integer getEffectiveDays() {
        return EffectiveDays;
    }

    public void setEffectiveDays(Integer effectiveDays) {
        EffectiveDays = effectiveDays;
    }

    public Duration getEffectiveTime() {
        return EffectiveTime;
    }

    public void setEffectiveTime(Duration effectiveTime) {
        EffectiveTime = effectiveTime;
    }

    public int getDateCycleType() {
        return DateCycleType;
    }

    public void setDateCycleType(int dateCycleType) {
        DateCycleType = dateCycleType;
    }

    public List<Integer> getPartTimeList() {
        return PartTimeList;
    }

    public void setPartTimeList(List<Integer> partTimeList) {
        PartTimeList = partTimeList;
    }

    public List<PartDate> getPartDateList() {
        return PartDateList;
    }

    public void setPartDateList(List<PartDate> partDateList) {
        PartDateList = partDateList;
    }

    public Boolean getIsShareLQLink() {
        return IsShareLQLink;
    }

    public void setIsShareLQLink(Boolean isShareLQLink) {
        IsShareLQLink = isShareLQLink;
    }

    public int getVerification() {
        return Verification;
    }

    public void setVerification(int verification) {
        Verification = verification;
    }

    public Boolean getIsPwdForVerify() {
        return IsPwdForVerify;
    }

    public void setIsPwdForVerify(Boolean isPwdForVerify) {
        IsPwdForVerify = isPwdForVerify;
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

    public String getMallLogo() {
        return MallLogo;
    }

    public void setMallLogo(String mallLogo) {
        MallLogo = mallLogo;
    }

    public Double getInsteadMoney() {
        return InsteadMoney;
    }

    public void setInsteadMoney(Double insteadMoney) {
        InsteadMoney = insteadMoney;
    }

    public Long getInsteadTime() {
        return InsteadTime;
    }

    public void setInsteadTime(Long insteadTime) {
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

    public Double getSubsidy() {
        return Subsidy;
    }

    public void setSubsidy(Double subsidy) {
        Subsidy = subsidy;
    }

    public int getShowType() {
        return ShowType;
    }

    public void setShowType(int showType) {
        ShowType = showType;
    }

    public List<DailyPartTimeDto> getDPTList() {
        return DPTList;
    }

    public void setDPTList(List<DailyPartTimeDto> DPTList) {
        this.DPTList = DPTList;
    }

    public Boolean getIsAllApplyBusiness() {
        return IsAllApplyBusiness;
    }

    public void setIsAllApplyBusiness(Boolean isAllApplyBusiness) {
        IsAllApplyBusiness = isAllApplyBusiness;
    }

    public List<Integer> getApplyChannelList() {
        return ApplyChannelList;
    }

    public void setApplyChannelList(List<Integer> applyChannelList) {
        ApplyChannelList = applyChannelList;
    }

    public UseButtonDto getUseButton() {
        return UseButton;
    }

    public void setUseButton(UseButtonDto useButton) {
        UseButton = useButton;
    }

    public RemarkNode getRemark1() {
        return Remark1;
    }

    public void setRemark1(RemarkNode remark1) {
        Remark1 = remark1;
    }

    public RemarkNode getRemark2() {
        return Remark2;
    }

    public void setRemark2(RemarkNode remark2) {
        Remark2 = remark2;
    }

    public RemarkNode getRemark3() {
        return Remark3;
    }

    public void setRemark3(RemarkNode remark3) {
        Remark3 = remark3;
    }

    public RemarkNode getRemark4() {
        return Remark4;
    }

    public void setRemark4(RemarkNode remark4) {
        this.Remark4 = remark4;
    }

    public RemarkNode getRemark5() {
        return this.Remark5;
    }

    public void setRemark5(RemarkNode remark5) {
        this.Remark5 = remark5;
    }

    public RemarkNode getRemark6() {
        return this.Remark6;
    }

    public void setRemark6(RemarkNode remark6) {
        this.Remark6 = remark6;
    }

    public RemarkNode getRemark7() {
        return this.Remark7;
    }

    public void setRemark7(RemarkNode remark7) {
        this.Remark7 = remark7;
    }

    public RemarkNode getRemark8() {
        return this.Remark8;
    }

    public void setRemark8(RemarkNode remark8) {
        this.Remark8 = remark8;
    }

    public RemarkNode getRemark9() {
        return this.Remark9;
    }

    public void setRemark9(RemarkNode remark9) {
        this.Remark9 = remark9;
    }

    public RemarkNode getRemark10() {
        return this.Remark10;
    }

    public void setRemark10(RemarkNode remark10) {
        this.Remark10 = remark10;
    }
}


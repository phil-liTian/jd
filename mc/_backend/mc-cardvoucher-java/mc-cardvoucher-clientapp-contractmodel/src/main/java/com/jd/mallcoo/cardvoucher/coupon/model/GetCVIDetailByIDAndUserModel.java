package com.jd.mallcoo.cardvoucher.coupon.model;

import io.swagger.v3.oas.annotations.media.Schema;
import io.swagger.v3.oas.annotations.tags.Tag;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 获取当前用户的指定一张卡券详细信息 出参
 */
@Tag(name = "获取当前用户的指定一张卡券详细信息 出参")
public class GetCVIDetailByIDAndUserModel {

    @Schema(description = "券名称(标题)", required = false)
    private String Name;

    @Schema(description = "副标题", required = false)
    private String Subtitle;

    @Schema(description = "单张成本[元]", required = false)
    private double SingleCosts;

    @Schema(description = "卡券颜色", required = false)
    private String Color;

    @Schema(description = "减免金额【代金券专用】", required = false)
    private Double ReduceMoney;

    @Schema(description = "抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】", required = false)
    private Double Deductible;

    @Schema(description = "折扣额度【折扣券专用】", required = false)
    private Double DiscountAmount;

    @Schema(description = "简介", required = false)
    private String Desc;

    @Deprecated
    @Schema(description = "【已废弃】封面图片", required = false)
    private String CoverImage;

    @Deprecated
    @Schema(description = "【已废弃】图文介绍", required = false)
    private List<GraphicDesc> GraphicDescList;

    @Schema(description = "客服电话", required = false)
    private String ConsumerHotline;

    @Schema(description = "商务服务集合", required = false)
    private List<Long> BusineServiceList;

    @Schema(description = "部分时段集合(存储：1 [代表周一]，2 [代表周二]...)", required = false)
    private List<Integer> PartTimeList;

    @Deprecated
    @Schema(description = "【已废弃】用户是否可以分享领券链接", required = false)
    private boolean IsShareLQLink;

    @Schema(description = "用户领券后是否可以转赠其他好友", required = false)
    private boolean IsDonationUser;

    @Deprecated
    @Schema(description = "【已废弃】参与商场集合（核销商场）", required = false)
    private List<JoinMallDto> JoinMallList;

    @Deprecated
    @Schema(description = "【已废弃】参与商家集合（核销商户）", required = false)
    private List<JoinShopDto> JoinShopList;

    @Deprecated
    @Schema(description = "【已废弃】是否开启口令验证[如果启用了微信券体系，没有此选项]", required = false)
    private boolean IsPwdForVerify;

    @Schema(description = "操作提示 / 使用提示说明", required = false)
    private String OperationTips;

    @Schema(description = "使用须知", required = false)
    private String UseDesc;

    @Schema(description = "抵用金额(元)", required = false)
    private double InsteadMoney;

    @Schema(description = "抵消时常(分钟)", required = false)
    private long InsteadTime;

    @Schema(description = "兑换说明", required = false)
    private String ExchangeInfo;

    @Schema(description = "优惠说明", required = false)
    private String YouHuiInfo;

    @Schema(description = "单张补贴", required = false)
    private double Subsidy;

    @Deprecated
    @Schema(description = "【已废弃】是否支持优惠金额补差 true：支持，否则不支持", required = false)
    private boolean IsCompensation;

    @Schema(description = "展示类型", required = false)
    private int ShowType; // CouponShowType

    @Schema(description = "是否需要校验使用者手机", required = false)
    private boolean IsVerifyPhone;

    @Schema(description = "场次信息【场次券专用】", required = false)
    private String EntranceVoucherInfo;

    @Schema(description = "券使用按钮", required = false)
    private UseButtonDto UseButton;

    @Schema(description = "备用字段1", required = false)
    private RemarkNodeShow_Out Remark1;

    @Schema(description = "备用字段2", required = false)
    private RemarkNodeShow_Out Remark2;

    @Schema(description = "备用字段3", required = false)
    private RemarkNodeShow_Out Remark3;

    @Schema(description = "备用字段4", required = false)
    private RemarkNodeShow_Out Remark4;

    @Schema(description = "备用字段5", required = false)
    private RemarkNodeShow_Out Remark5;

    @Schema(description = "备用字段6", required = false)
    private RemarkNodeShow_Out Remark6;

    @Schema(description = "备用字段7", required = false)
    private RemarkNodeShow_Out Remark7;

    @Schema(description = "备用字段8", required = false)
    private RemarkNodeShow_Out Remark8;

    @Schema(description = "备用字段9", required = false)
    private RemarkNodeShow_Out Remark9;

    @Schema(description = "备用字段10", required = false)
    private RemarkNodeShow_Out Remark10;

    @Schema(description = "卡券ID", required = false)
    private long ID;

    @Schema(description = "卡券模板ID", required = false)
    private long CardVoucherRuleID;

    @Schema(description = "商场ID", required = false)
    private long MallID;

    @Schema(description = "卡券类型（CardVoucherType枚举）", required = false)
    private int Type;

    @Schema(description = "卡券类型名称", required = false)
    private String TypeName;

    @Schema(description = "是否第三方券", required = false)
    private boolean IsThirdVCode;

    @Deprecated
    @Schema(description = "【已废弃】核销方（1:不用核销 2：商场 3：商家）（VerificationType枚举）", required = false)
    private int Verification;

    @Deprecated
    @Schema(description = "【已废弃】核销商户ID", required = false)
    private long OperatorShopID;

    @Deprecated
    @Schema(description = "【已废弃】核销商户名称", required = false)
    private String OperatorShopName;

    @Deprecated
    @Schema(description = "【已废弃】核销商场名称", required = false)
    private String OperatorMallName;

    @Schema(description = "核销人名称", required = false)
    private String OperatorName;

    @Schema(description = "核销时间", required = false)
    private LocalDateTime OperatorTime;

    @Schema(description = "启用时间", required = false)
    private LocalDateTime EnableTime;

    @Schema(description = "过期时间", required = false)
    private LocalDateTime OverdueTime;

    @Schema(description = "验证码", required = false)
    private String VCode;

    @Schema(description = "券码生成 条码 或 二维码 展示的地址", required = false)
    private String VCodeUrl;

    @Schema(description = "创建时间", required = false)
    private LocalDateTime CreateTime;

    @Schema(description = "使用状态（单券状态）（UseCouponState枚举）", required = false)
    private int UseState;

    @Schema(description = "状态（State枚举）", required = false)
    private int State;

    @Schema(description = "领取时间", required = false)
    private LocalDateTime ReceiveTime;

    @Schema(description = "投放券模板ID【不得传输到客户端存储】", required = false)
    private long PICMID;

    @Schema(description = "每日可用时段", required = false)
    private List<DailyPartTimeDto> DPTList;

    @Schema(description = "券简介", required = false)
    private String CouponDesc;

    @Schema(description = "有效期开始时间描述【老，兼容小程序老版写法】", required = false)
    private String ValidityPeriodStartDesc;

    @Schema(description = "有效期截止时间描述【老，兼容小程序老版写法】", required = false)
    private String ValidityPeriodEndDesc;

    @Schema(description = "有效期开始时间描述【新】", required = false)
    private String ValidityPeriodStartDescNew;

    @Schema(description = "有效期截止时间描述【新】", required = false)
    private String ValidityPeriodEndDescNew;

    @Schema(description = "有效期完整描述（未使用）", required = false)
    private String ValidityPeriodDesc;

    @Schema(description = "过期时间描述", required = false)
    private String OverdueTimeDesc;

    @Schema(description = "核销时间描述", required = false)
    private String OperatorTimeDesc;

    @Schema(description = "可用时段描述", required = false)
    private String PartTimeDesc;

    @Deprecated
    @Schema(description = "【已废弃】是否全部业务都支持（true：全部业务都支持核销）", required = false)
    private boolean IsAllApplyBusiness;

    @Deprecated
    @Schema(description = "【已废弃】支持核销的业务渠道集合（CouponChangeChannelV2枚举）", required = false)
    private List<Integer> ApplyChannelList;

    @Deprecated
    @Schema(description = "【已废弃】券Logo集合", required = false)
    private List<String> LogoList;

    @Deprecated
    @Schema(description = "【已废弃】商场Logo", required = false)
    private String MallLogo;

    @Schema(description = "是否为部分时段可用（true：部分时段可用，false：所有时段可用）", required = false)
    private boolean IsPartTimeUse;

    @Schema(description = "券平台类别（PlatformType枚举）", required = false)
    private int PlatformType;

    @Schema(description = "是否支持转赠（true：支持，false：不支持）", required = false)
    private boolean IsDonation;

    @Schema(description = "是否开启使用范围（true：开启，false：不开启）", required = false)
    private boolean IsUseDist;

    @Schema(description = "跳转按钮", required = false)
    private JumpButtonDto JumpButton;

    @Schema(description = "核销方节点类型（OrgNodeType：1集团 2项目组 3项目 4项目子节点）", required = false)
    private int UseNodeType;

    @Schema(description = "核销方节点ID", required = false)
    private long UseNodeID;

    @Schema(description = "核销方节点名", required = false)
    private String UseNodeName;

    // Getters and Setters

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

    public List<GraphicDesc> getGraphicDescList() {
        return this.GraphicDescList;
    }

    public void setGraphicDescList(List<GraphicDesc> graphicDescList) {
        this.GraphicDescList = graphicDescList;
    }

    public String getConsumerHotline() {
        return this.ConsumerHotline;
    }

    public void setConsumerHotline(String consumerHotline) {
        this.ConsumerHotline = consumerHotline;
    }

    public List<Long> getBusineServiceList() {
        return this.BusineServiceList;
    }

    public void setBusineServiceList(List<Long> busineServiceList) {
        this.BusineServiceList = busineServiceList;
    }

    public List<Integer> getPartTimeList() {
        return this.PartTimeList;
    }

    public void setPartTimeList(List<Integer> partTimeList) {
        this.PartTimeList = partTimeList;
    }

    public boolean getIsShareLQLink() {
        return this.IsShareLQLink;
    }

    public void setIsShareLQLink(boolean shareLQLink) {
        this.IsShareLQLink = shareLQLink;
    }

    public boolean getIsDonationUser() {
        return this.IsDonationUser;
    }

    public void setIsDonationUser(boolean donationUser) {
        this.IsDonationUser = donationUser;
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

    public boolean getIsVerifyPhone() {
        return this.IsVerifyPhone;
    }

    public void setIsVerifyPhone(boolean verifyPhone) {
        this.IsVerifyPhone = verifyPhone;
    }

    public String getEntranceVoucherInfo() {
        return this.EntranceVoucherInfo;
    }

    public void setEntranceVoucherInfo(String entranceVoucherInfo) {
        this.EntranceVoucherInfo = entranceVoucherInfo;
    }

    public UseButtonDto getUseButton() {
        return this.UseButton;
    }

    public void setUseButton(UseButtonDto useButton) {
        this.UseButton = useButton;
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

    public long getID() {
        return this.ID;
    }

    public void setID(long ID) {
        this.ID = ID;
    }

    public long getCardVoucherRuleID() {
        return this.CardVoucherRuleID;
    }

    public void setCardVoucherRuleID(long cardVoucherRuleID) {
        this.CardVoucherRuleID = cardVoucherRuleID;
    }

    public long getMallID() {
        return this.MallID;
    }

    public void setMallID(long mallID) {
        this.MallID = mallID;
    }

    public int getType() {
        return this.Type;
    }

    public void setType(int type) {
        this.Type = type;
    }

    public String getTypeName() {
        return this.TypeName;
    }

    public void setTypeName(String typeName) {
        this.TypeName = typeName;
    }

    public boolean getIsThirdVCode() {
        return this.IsThirdVCode;
    }

    public void setIsThirdVCode(boolean thirdVCode) {
        this.IsThirdVCode = thirdVCode;
    }

    public int getVerification() {
        return this.Verification;
    }

    public void setVerification(int verification) {
        this.Verification = verification;
    }

    public long getOperatorShopID() {
        return this.OperatorShopID;
    }

    public void setOperatorShopID(long operatorShopID) {
        this.OperatorShopID = operatorShopID;
    }

    public String getOperatorShopName() {
        return this.OperatorShopName;
    }

    public void setOperatorShopName(String operatorShopName) {
        this.OperatorShopName = operatorShopName;
    }

    public String getOperatorMallName() {
        return this.OperatorMallName;
    }

    public void setOperatorMallName(String operatorMallName) {
        this.OperatorMallName = operatorMallName;
    }

    public String getOperatorName() {
        return this.OperatorName;
    }

    public void setOperatorName(String operatorName) {
        this.OperatorName = operatorName;
    }

    public LocalDateTime getOperatorTime() {
        return this.OperatorTime;
    }

    public void setOperatorTime(LocalDateTime operatorTime) {
        this.OperatorTime = operatorTime;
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

    public String getVCode() {
        return this.VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }

    public String getVCodeUrl() {
        return this.VCodeUrl;
    }

    public void setVCodeUrl(String VCodeUrl) {
        this.VCodeUrl = VCodeUrl;
    }

    public LocalDateTime getCreateTime() {
        return this.CreateTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.CreateTime = createTime;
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

    public LocalDateTime getReceiveTime() {
        return this.ReceiveTime;
    }

    public void setReceiveTime(LocalDateTime receiveTime) {
        this.ReceiveTime = receiveTime;
    }

    public long getPICMID() {
        return this.PICMID;
    }

    public void setPICMID(long PICMID) {
        this.PICMID = PICMID;
    }

    public List<DailyPartTimeDto> getDPTList() {
        return this.DPTList;
    }

    public void setDPTList(List<DailyPartTimeDto> DPTList) {
        this.DPTList = DPTList;
    }

    public String getCouponDesc() {
        return this.CouponDesc;
    }

    public void setCouponDesc(String couponDesc) {
        this.CouponDesc = couponDesc;
    }

    public String getValidityPeriodStartDesc() {
        return this.ValidityPeriodStartDesc;
    }

    public void setValidityPeriodStartDesc(String validityPeriodStartDesc) {
        this.ValidityPeriodStartDesc = validityPeriodStartDesc;
    }

    public String getValidityPeriodEndDesc() {
        return this.ValidityPeriodEndDesc;
    }

    public void setValidityPeriodEndDesc(String validityPeriodEndDesc) {
        this.ValidityPeriodEndDesc = validityPeriodEndDesc;
    }

    public String getValidityPeriodStartDescNew() {
        return this.ValidityPeriodStartDescNew;
    }

    public void setValidityPeriodStartDescNew(String validityPeriodStartDescNew) {
        this.ValidityPeriodStartDescNew = validityPeriodStartDescNew;
    }

    public String getValidityPeriodEndDescNew() {
        return this.ValidityPeriodEndDescNew;
    }

    public void setValidityPeriodEndDescNew(String validityPeriodEndDescNew) {
        this.ValidityPeriodEndDescNew = validityPeriodEndDescNew;
    }

    public String getValidityPeriodDesc() {
        return this.ValidityPeriodDesc;
    }

    public void setValidityPeriodDesc(String validityPeriodDesc) {
        this.ValidityPeriodDesc = validityPeriodDesc;
    }

    public String getOverdueTimeDesc() {
        return this.OverdueTimeDesc;
    }

    public void setOverdueTimeDesc(String overdueTimeDesc) {
        this.OverdueTimeDesc = overdueTimeDesc;
    }

    public String getOperatorTimeDesc() {
        return this.OperatorTimeDesc;
    }

    public void setOperatorTimeDesc(String operatorTimeDesc) {
        this.OperatorTimeDesc = operatorTimeDesc;
    }

    public String getPartTimeDesc() {
        return this.PartTimeDesc;
    }

    public void setPartTimeDesc(String partTimeDesc) {
        this.PartTimeDesc = partTimeDesc;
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

    public boolean getIsDonation() {
        return this.IsDonation;
    }

    public void setIsDonation(boolean donation) {
        this.IsDonation = donation;
    }

    public boolean getIsUseDist() {
        return this.IsUseDist;
    }

    public void setIsUseDist(boolean useDist) {
        this.IsUseDist = useDist;
    }

    public JumpButtonDto getJumpButton() {
        return this.JumpButton;
    }

    public void setJumpButton(JumpButtonDto jumpButton) {
        this.JumpButton = jumpButton;
    }

    public int getUseNodeType() {
        return this.UseNodeType;
    }

    public void setUseNodeType(int useNodeType) {
        this.UseNodeType = useNodeType;
    }

    public long getUseNodeID() {
        return this.UseNodeID;
    }

    public void setUseNodeID(long useNodeID) {
        this.UseNodeID = useNodeID;
    }

    public String getUseNodeName() {
        return this.UseNodeName;
    }

    public void setUseNodeName(String useNodeName) {
        this.UseNodeName = useNodeName;
    }
}

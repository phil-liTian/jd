package com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 实体
 */
@ApiModel("实体")
public class GetUserAppointCouponList_Lapp_Out {

    @ApiModelProperty(value = "券名称(标题)", required = false)
    private String Name;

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

    @ApiModelProperty(value = "图文介绍", required = false)
    private List<GraphicDesc> GraphicDescList;

    @ApiModelProperty(value = "客服电话", required = false)
    private String ConsumerHotline;

    @ApiModelProperty(value = "商务服务集合", required = false)
    private List<Long> BusineServiceList;

    @ApiModelProperty(value = "部分时段集合(存储：1 [代表周一]，2 [代表周二]...)", required = false)
    private List<Integer> PartTimeList;

    @ApiModelProperty(value = "用户是否可以分享领券链接", required = false)
    private boolean IsShareLQLink;

    @ApiModelProperty(value = "用户领券后是否可以转赠其他好友", required = false)
    private boolean IsDonationUser;

    @ApiModelProperty(value = "参与商场集合（核销商场）", required = false)
    private List<JoinMallDto> JoinMallList;

    @ApiModelProperty(value = "参与商家集合（核销商户）", required = false)
    private List<JoinShopDto> JoinShopList;

    @ApiModelProperty(value = "是否开启口令验证[如果启用了微信券体系，没有此选项]", required = false)
    private boolean IsPwdForVerify;

    @ApiModelProperty(value = "操作提示", required = false)
    private String OperationTips;

    @ApiModelProperty(value = "使用须知", required = false)
    private String UseDesc;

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

    @ApiModelProperty(value = "展示类型", required = false, notes = "CouponShowType")
    private int ShowType;

    @ApiModelProperty(value = "微信card_id", required = false)
    private String WXCardID;

    @ApiModelProperty(value = "是否发送到微信", required = false)
    private boolean IsSendWX;

    @ApiModelProperty(value = "是否需要校验使用者手机", required = false)
    private boolean IsVerifyPhone;

    @ApiModelProperty(value = "卡券ID", required = false)
    private long ID;

    @ApiModelProperty(value = "卡券模板ID", required = false)
    private long CardVoucherRuleID;

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "卡券类型", required = false, notes = "CardVoucherType")
    private int Type;

    @ApiModelProperty(value = "是否第三方券", required = false)
    private boolean IsThirdVCode;

    @ApiModelProperty(value = "核销方（1:不用核销 2：商场 3：商家）", required = false, notes = "VerificationType")
    private int Verification;

    @ApiModelProperty(value = "核销商户名称", required = false)
    private String OperatorShopName;

    @ApiModelProperty(value = "核销商场名称", required = false)
    private String OperatorMallName;

    @ApiModelProperty(value = "核销人名称", required = false)
    private String OperatorName;

    @ApiModelProperty(value = "核销时间", required = false)
    private LocalDateTime OperatorTime;

    @ApiModelProperty(value = "启用时间", required = false)
    private LocalDateTime EnableTime;

    @ApiModelProperty(value = "过期时间", required = false)
    private LocalDateTime OverdueTime;

    @ApiModelProperty(value = "验证码", required = false)
    private String VCode;

    @ApiModelProperty(value = "创建时间", required = false)
    private LocalDateTime CreateTime;

    @ApiModelProperty(value = "使用状态（单券状态）", required = false, notes = "UseCouponState")
    private int UseState;

    @ApiModelProperty(value = "状态", required = false, notes = "State")
    private int State;

    @ApiModelProperty(value = "领取时间", required = false)
    private LocalDateTime ReceiveTime;

    @ApiModelProperty(value = "投放券模板ID【不得传输到客户端存储】", required = false)
    private long PICMID;

    @ApiModelProperty(value = "微信领取状态", required = false, notes = "ReceiveState")
    private int WXReceiveState;

    @ApiModelProperty(value = "每日可用时段", required = false)
    private List<DailyPartTimeDto> DPTList;

    public GetUserAppointCouponList_Lapp_Out() {
        GraphicDescList = new java.util.ArrayList<>();
        PartTimeList = new java.util.ArrayList<>();
        JoinShopList = new java.util.ArrayList<>();
        DPTList = new java.util.ArrayList<>();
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

    public double getSingleCosts() {
        return SingleCosts;
    }

    public void setSingleCosts(double singleCosts) {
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

    public List<Long> getBusineServiceList() {
        return BusineServiceList;
    }

    public void setBusineServiceList(List<Long> busineServiceList) {
        BusineServiceList = busineServiceList;
    }

    public List<Integer> getPartTimeList() {
        return PartTimeList;
    }

    public void setPartTimeList(List<Integer> partTimeList) {
        PartTimeList = partTimeList;
    }

    public boolean getIsShareLQLink() {
        return IsShareLQLink;
    }

    public void setIsShareLQLink(boolean isShareLQLink) {
        IsShareLQLink = isShareLQLink;
    }

    public boolean getIsDonationUser() {
        return IsDonationUser;
    }

    public void setIsDonationUser(boolean isDonationUser) {
        IsDonationUser = isDonationUser;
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

    public int getShowType() {
        return ShowType;
    }

    public void setShowType(int showType) {
        ShowType = showType;
    }

    public String getWXCardID() {
        return WXCardID;
    }

    public void setWXCardID(String WXCardID) {
        this.WXCardID = WXCardID;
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

    public long getID() {
        return ID;
    }

    public void setID(long ID) {
        this.ID = ID;
    }

    public long getCardVoucherRuleID() {
        return CardVoucherRuleID;
    }

    public void setCardVoucherRuleID(long cardVoucherRuleID) {
        CardVoucherRuleID = cardVoucherRuleID;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public int getType() {
        return Type;
    }

    public void setType(int type) {
        Type = type;
    }

    public boolean getIsThirdVCode() {
        return IsThirdVCode;
    }

    public void setIsThirdVCode(boolean isThirdVCode) {
        IsThirdVCode = isThirdVCode;
    }

    public int getVerification() {
        return Verification;
    }

    public void setVerification(int verification) {
        Verification = verification;
    }

    public String getOperatorShopName() {
        return OperatorShopName;
    }

    public void setOperatorShopName(String operatorShopName) {
        OperatorShopName = operatorShopName;
    }

    public String getOperatorMallName() {
        return OperatorMallName;
    }

    public void setOperatorMallName(String operatorMallName) {
        OperatorMallName = operatorMallName;
    }

    public String getOperatorName() {
        return OperatorName;
    }

    public void setOperatorName(String operatorName) {
        OperatorName = operatorName;
    }

    public LocalDateTime getOperatorTime() {
        return OperatorTime;
    }

    public void setOperatorTime(LocalDateTime operatorTime) {
        OperatorTime = operatorTime;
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

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }

    public LocalDateTime getCreateTime() {
        return CreateTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        CreateTime = createTime;
    }

    public int getUseState() {
        return UseState;
    }

    public void setUseState(int useState) {
        UseState = useState;
    }

    public int getState() {
        return State;
    }

    public void setState(int state) {
        State = state;
    }

    public LocalDateTime getReceiveTime() {
        return ReceiveTime;
    }

    public void setReceiveTime(LocalDateTime receiveTime) {
        ReceiveTime = receiveTime;
    }

    public long getPICMID() {
        return PICMID;
    }

    public void setPICMID(long PICMID) {
        this.PICMID = PICMID;
    }

    public int getWXReceiveState() {
        return WXReceiveState;
    }

    public void setWXReceiveState(int WXReceiveState) {
        this.WXReceiveState = WXReceiveState;
    }

    public List<DailyPartTimeDto> getDPTList() {
        return DPTList;
    }

    public void setDPTList(List<DailyPartTimeDto> DPTList) {
        this.DPTList = DPTList;
    }
}

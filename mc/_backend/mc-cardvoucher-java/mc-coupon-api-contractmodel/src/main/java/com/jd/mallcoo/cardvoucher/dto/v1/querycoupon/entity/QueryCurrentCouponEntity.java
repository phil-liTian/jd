package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Date;
import java.util.List;

/**
 * 单券查询数据
 */
public class QueryCurrentCouponEntity implements Serializable {

    private static final long serialVersionUID = 1L;

    // ========== 券模板表数据 ==========

    /**
     * 券名称(标题)
     */
    private String Name;

    /**
     * 副标题
     */
    private String Subtitle;

    /**
     * 单张成本[元]
     */
    private Double SingleCosts;

    /**
     * 卡券颜色
     */
    private String Color;

    /**
     * 减免金额【代金券专用】
     */
    private Double ReduceMoney;

    /**
     * 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
     */
    private Double Deductible;

    /**
     * 折扣额度【折扣券专用】
     */
    private Double DiscountAmount;

    /**
     * 简介
     */
    private String Desc;

    /**
     * 封面图片
     */
    private String CoverImage;

    /**
     * 图文介绍
     */
    private List<GraphicDesc> GraphicDescList;

    /**
     * 客服电话
     */
    private String ConsumerHotline;

    /**
     * 商务服务集合
     */
    private List<Long> BusineServiceList;

    /**
     * 部分时段集合(存储：1 [代表周一]，2 [代表周二]...)
     */
    private List<Integer> PartTimeList;

    /**
     * 用户是否可以分享领券链接
     */
    private boolean IsShareLQLink;

    /**
     * 用户领券后是否可以转赠其他好友
     */
    private boolean IsDonationUser;

    /**
     * 参与商家集合（核销商户）
     */
    private List<JoinShop> JoinShopList;

    /**
     * 是否开启口令验证[如果启用了微信券体系，没有此选项]
     */
    private boolean IsPwdForVerify;

    /**
     * 操作提示
     */
    private String OperationTips;

    /**
     * 使用须知
     */
    private String UseDesc;

    /**
     * 微信审核状态
     */
    private Integer WXCheckState;

    // ========== 停车券专用字段 ==========

    /**
     * 抵用金额(元)
     */
    private Double InsteadMoney;

    /**
     * 抵消时长(分钟)
     */
    private Long InsteadTime;

    /**
     * 兑换说明
     */
    private String ExchangeInfo;

    /**
     * 优惠说明
     */
    private String YouHuiInfo;

    /**
     * 单张补贴
     */
    private Double Subsidy;

    /**
     * 展示类型
     */
    private Integer ShowType;

    /**
     * 微信card_id
     */
    private String WXCardID;

    /**
     * 是否发送到微信
     */
    private boolean IsSendWX;

    /**
     * 是否需要校验使用者手机
     */
    private boolean IsVerifyPhone;

    // ========== 券表数据 ==========

    /**
     * 卡券ID
     */
    private long ID;

    /**
     * 卡券模板ID
     */
    private long CardVoucherRuleID;

    /**
     * 商场ID
     */
    private long MallID;

    /**
     * 卡券类型
     */
    private Integer Type;

    /**
     * 是否第三方券
     */
    private boolean IsThirdVCode;

    /**
     * 平台类型（领取平台）
     */
    private Integer OPType;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     */
    private Integer Verification;

    /**
     * 核销商户名称
     */
    private String OperatorShopName;

    /**
     * 核销商场名称
     */
    private String OperatorMallName;

    /**
     * 核销人名称
     */
    private String OperatorName;

    /**
     * 核销时间
     */
    private LocalDateTime OperatorTime;

    /**
     * 启用时间
     */
    private LocalDateTime EnableTime;

    /**
     * 过期时间
     */
    private LocalDateTime OverdueTime;

    /**
     * 验证码
     */
    private String VCode;

    /**
     * 创建时间
     */
    private LocalDateTime CreateTime;

    /**
     * 使用状态（单券状态）
     */
    private Integer UseState;

    /**
     * 状态
     */
    private Integer State;

    /**
     * 领取时间
     */
    private LocalDateTime ReceiveTime;

    /**
     * 投放券模板ID【不得传输到客户端存储】
     */
    private long PICMID;

    /**
     * 微信领取状态
     */
    private Integer WXReceiveState;

    /**
     * 每日可用时段
     */
    private List<DailyPartTime> DPTList;

    /**
     * 默认构造函数
     */
    public QueryCurrentCouponEntity() {
        GraphicDescList = new ArrayList<>();
        PartTimeList = new ArrayList<>();
        JoinShopList = new ArrayList<>();
        DPTList = new ArrayList<>();
    }

    // Getters and Setters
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

    public boolean isIsShareLQLink() {
        return IsShareLQLink;
    }

    public void setIsShareLQLink(boolean isShareLQLink) {
        IsShareLQLink = isShareLQLink;
    }

    public boolean isIsDonationUser() {
        return IsDonationUser;
    }

    public void setIsDonationUser(boolean isDonationUser) {
        IsDonationUser = isDonationUser;
    }

    public List<JoinShop> getJoinShopList() {
        return JoinShopList;
    }

    public void setJoinShopList(List<JoinShop> joinShopList) {
        JoinShopList = joinShopList;
    }

    public boolean isIsPwdForVerify() {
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

    public Integer getWXCheckState() {
        return WXCheckState;
    }

    public void setWXCheckState(Integer wXCheckState) {
        WXCheckState = wXCheckState;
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

    public Integer getShowType() {
        return ShowType;
    }

    public void setShowType(Integer showType) {
        ShowType = showType;
    }

    public String getWXCardID() {
        return WXCardID;
    }

    public void setWXCardID(String wXCardID) {
        WXCardID = wXCardID;
    }

    public boolean isIsSendWX() {
        return IsSendWX;
    }

    public void setIsSendWX(boolean isSendWX) {
        IsSendWX = isSendWX;
    }

    public boolean isIsVerifyPhone() {
        return IsVerifyPhone;
    }

    public void setIsVerifyPhone(boolean isVerifyPhone) {
        IsVerifyPhone = isVerifyPhone;
    }

    public long getID() {
        return ID;
    }

    public void setID(long iD) {
        ID = iD;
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

    public Integer getType() {
        return Type;
    }

    public void setType(Integer type) {
        Type = type;
    }

    public boolean isIsThirdVCode() {
        return IsThirdVCode;
    }

    public void setIsThirdVCode(boolean isThirdVCode) {
        IsThirdVCode = isThirdVCode;
    }

    public Integer getOPType() {
        return OPType;
    }

    public void setOPType(Integer oPType) {
        OPType = oPType;
    }

    public Integer getVerification() {
        return Verification;
    }

    public void setVerification(Integer verification) {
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

    public void setVCode(String vCode) {
        VCode = vCode;
    }

    public LocalDateTime getCreateTime() {
        return CreateTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        CreateTime = createTime;
    }

    public Integer getUseState() {
        return UseState;
    }

    public void setUseState(Integer useState) {
        UseState = useState;
    }

    public Integer getState() {
        return State;
    }

    public void setState(Integer state) {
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

    public void setPICMID(long pICMID) {
        PICMID = pICMID;
    }

    public Integer getWXReceiveState() {
        return WXReceiveState;
    }

    public void setWXReceiveState(Integer wXReceiveState) {
        WXReceiveState = wXReceiveState;
    }

    public List<DailyPartTime> getDPTList() {
        return DPTList;
    }

    public void setDPTList(List<DailyPartTime> dPTList) {
        DPTList = dPTList;
    }
}
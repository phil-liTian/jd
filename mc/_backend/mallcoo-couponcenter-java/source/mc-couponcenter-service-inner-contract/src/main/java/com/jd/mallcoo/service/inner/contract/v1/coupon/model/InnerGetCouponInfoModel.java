package com.jd.mallcoo.service.inner.contract.v1.coupon.model;

import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.DailyPartTimeDto;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.JoinMallDto;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.JoinShopDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 获取单张卡券信息返回Model
 */
@ApiModel("获取单张卡券信息返回Model")
public class InnerGetCouponInfoModel {

    @ApiModelProperty(value = "券ID", required = false)
    private long CouponID;

    @ApiModelProperty(value = "券模板ID", required = false)
    private long CouponRuleID;

    @ApiModelProperty(value = "券模板编码", required = false)
    private String CouponRuleNo;

    @ApiModelProperty(value = "投放ID", required = false)
    private long PICMID;

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "券模板名称", required = false)
    private String Name;

    @ApiModelProperty(value = "副标题", required = false)
    private String Subtitle;

    @ApiModelProperty(value = "卡券类型", required = false)
    private int Type;

    @ApiModelProperty(value = "验证码", required = false)
    private String VCode;

    @ApiModelProperty(value = "手机号码", required = false)
    private String Mobile;

    // 核销相关
    @ApiModelProperty(value = "核销商户ID", required = false)
    private long OperatorShopID;

    @ApiModelProperty(value = "核销商户名称", required = false)
    private String OperatorShopName;

    @ApiModelProperty(value = "核销商场ID", required = false)
    private long OperatorMallID;

    @ApiModelProperty(value = "核销商场名称", required = false)
    private String OperatorMallName;

    @ApiModelProperty(value = "核销人ID【如果核销渠道为开放平台，则这里存储的将是开发者ID】", required = false)
    private long OperatorID;

    @ApiModelProperty(value = "核销人名称【如果核销渠道为开放平台，则这里存储的将是开发者名称】", required = false)
    private String OperatorName;

    @ApiModelProperty(value = "核销时间", required = false)
    private LocalDateTime OperatorTime;

    @ApiModelProperty(value = "使用状态（单券状态）", required = false)
    private int UseState;

    @ApiModelProperty(value = "用户ID", required = false)
    private long UserID;

    @ApiModelProperty(value = "昵称", required = false)
    private String NickName;

    @ApiModelProperty(value = "状态", required = false)
    private int State;

    @ApiModelProperty(value = "简介", required = false)
    private String Desc;

    @ApiModelProperty(value = "核销方（1:不用核销 2：商场 3：商家）", required = false)
    private int Verification;

    @ApiModelProperty(value = "核销来源（1:猫管家 2：后台 3：口令核销 4 系统）", required = false)
    private int VerificationSource;

    @ApiModelProperty(value = "券有效期", required = false)
    private String CouponDesc;

    @ApiModelProperty(value = "使用时段", required = false)
    private String UsePartTime;

    @ApiModelProperty(value = "使用须知", required = false)
    private String UseDesc;

    @ApiModelProperty(value = "商场Logo", required = false)
    private String MallLogo;

    @ApiModelProperty(value = "减免金额【代金券专用】", required = false)
    private Double ReduceMoney;

    @ApiModelProperty(value = "抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】", required = false)
    private Double Deductible;

    @ApiModelProperty(value = "折扣额度【折扣券专用】", required = false)
    private Double DiscountAmount;

    // 停车券专用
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

    @ApiModelProperty(value = "参与商场集合（核销商场）", required = false)
    private List<JoinMallDto> JoinMallList;

    @ApiModelProperty(value = "参与商家集合（核销商户）", required = false)
    private List<JoinShopDto> JoinShopList;

    @ApiModelProperty(value = "客服电话", required = false)
    private String ConsumerHotline;

    @ApiModelProperty(value = "是否开启口令验证[如果启用了微信券体系，没有此选项] 仅做展示用，开放平台暂不支持口令核销", required = false)
    private boolean IsPwdForVerify;

    @ApiModelProperty(value = "展示类型", required = false)
    private int ShowType;

    @ApiModelProperty(value = "操作提示", required = false)
    private String OperationTips;

    @ApiModelProperty(value = "场次信息【场次券专用】", required = false)
    private String EntranceVoucherInfo;

    // 优惠券专用
    @ApiModelProperty(value = "单张补贴[元]【优惠券专用】", required = false)
    private double Subsidy;

    @ApiModelProperty(value = "是否支持优惠金额补差 true：支持，否则不支持", required = false)
    private boolean IsCompensation;

    @ApiModelProperty(value = "是否开启按补贴比例配置补差 true：开启，false：关闭", required = false)
    private boolean IsCompenScale;

    @ApiModelProperty(value = "单张成本[元]【优惠券专用】", required = false)
    private double SingleCosts;

    // 券适用业务
    @ApiModelProperty(value = "是否全部业务都支持（true：全部业务都支持核销）", required = false)
    private boolean IsAllApplyBusiness;

    @ApiModelProperty(value = "支持核销的业务渠道集合", required = false)
    private List<Integer> ApplyChannelList;

    // 转赠配置
    @ApiModelProperty(value = "是否支持转赠（true：支持，false：不支持）", required = false)
    private boolean IsDonation;

    // 券使用范围设置
    @ApiModelProperty(value = "是否开启使用范围（true：开启，false：不开启）", required = false)
    private boolean IsUseDist;

    // Getters and Setters

    public long getCouponID() {
        return this.CouponID;
    }

    public void setCouponID(long couponID) {
        this.CouponID = couponID;
    }

    public long getCouponRuleID() {
        return this.CouponRuleID;
    }

    public void setCouponRuleID(long couponRuleID) {
        this.CouponRuleID = couponRuleID;
    }

    public String getCouponRuleNo() {
        return this.CouponRuleNo;
    }

    public void setCouponRuleNo(String couponRuleNo) {
        this.CouponRuleNo = couponRuleNo;
    }

    public long getPICMID() {
        return this.PICMID;
    }

    public void setPICMID(long PICMID) {
        this.PICMID = PICMID;
    }

    public long getMallID() {
        return this.MallID;
    }

    public void setMallID(long mallID) {
        this.MallID = mallID;
    }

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

    public int getType() {
        return this.Type;
    }

    public void setType(int type) {
        this.Type = type;
    }

    public String getVCode() {
        return this.VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }

    public String getMobile() {
        return this.Mobile;
    }

    public void setMobile(String mobile) {
        this.Mobile = mobile;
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

    public long getOperatorMallID() {
        return this.OperatorMallID;
    }

    public void setOperatorMallID(long operatorMallID) {
        this.OperatorMallID = operatorMallID;
    }

    public String getOperatorMallName() {
        return this.OperatorMallName;
    }

    public void setOperatorMallName(String operatorMallName) {
        this.OperatorMallName = operatorMallName;
    }

    public long getOperatorID() {
        return this.OperatorID;
    }

    public void setOperatorID(long operatorID) {
        this.OperatorID = operatorID;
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

    public int getUseState() {
        return this.UseState;
    }

    public void setUseState(int useState) {
        this.UseState = useState;
    }

    public long getUserID() {
        return this.UserID;
    }

    public void setUserID(long userID) {
        this.UserID = userID;
    }

    public String getNickName() {
        return this.NickName;
    }

    public void setNickName(String nickName) {
        this.NickName = nickName;
    }

    public int getState() {
        return this.State;
    }

    public void setState(int state) {
        this.State = state;
    }

    public String getDesc() {
        return this.Desc;
    }

    public void setDesc(String desc) {
        this.Desc = desc;
    }

    public int getVerification() {
        return this.Verification;
    }

    public void setVerification(int verification) {
        this.Verification = verification;
    }

    public int getVerificationSource() {
        return this.VerificationSource;
    }

    public void setVerificationSource(int verificationSource) {
        this.VerificationSource = verificationSource;
    }

    public String getCouponDesc() {
        return this.CouponDesc;
    }

    public void setCouponDesc(String couponDesc) {
        this.CouponDesc = couponDesc;
    }

    public String getUsePartTime() {
        return this.UsePartTime;
    }

    public void setUsePartTime(String usePartTime) {
        this.UsePartTime = usePartTime;
    }

    public String getUseDesc() {
        return this.UseDesc;
    }

    public void setUseDesc(String useDesc) {
        this.UseDesc = useDesc;
    }

    public String getMallLogo() {
        return this.MallLogo;
    }

    public void setMallLogo(String mallLogo) {
        this.MallLogo = mallLogo;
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

    public List<Integer> getPartTimeList() {
        return this.PartTimeList;
    }

    public void setPartTimeList(List<Integer> partTimeList) {
        this.PartTimeList = partTimeList;
    }

    public List<DailyPartTimeDto> getDPTList() {
        return this.DPTList;
    }

    public void setDPTList(List<DailyPartTimeDto> DPTList) {
        this.DPTList = DPTList;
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

    public String getConsumerHotline() {
        return this.ConsumerHotline;
    }

    public void setConsumerHotline(String consumerHotline) {
        this.ConsumerHotline = consumerHotline;
    }

    public boolean getIsPwdForVerify() {
        return this.IsPwdForVerify;
    }

    public void setIsPwdForVerify(boolean pwdForVerify) {
        this.IsPwdForVerify = pwdForVerify;
    }

    public int getShowType() {
        return this.ShowType;
    }

    public void setShowType(int showType) {
        this.ShowType = showType;
    }

    public String getOperationTips() {
        return this.OperationTips;
    }

    public void setOperationTips(String operationTips) {
        this.OperationTips = operationTips;
    }

    public String getEntranceVoucherInfo() {
        return this.EntranceVoucherInfo;
    }

    public void setEntranceVoucherInfo(String entranceVoucherInfo) {
        this.EntranceVoucherInfo = entranceVoucherInfo;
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

    public boolean getIsCompenScale() {
        return this.IsCompenScale;
    }

    public void setIsCompenScale(boolean compenScale) {
        this.IsCompenScale = compenScale;
    }

    public double getSingleCosts() {
        return this.SingleCosts;
    }

    public void setSingleCosts(double singleCosts) {
        this.SingleCosts = singleCosts;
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
}

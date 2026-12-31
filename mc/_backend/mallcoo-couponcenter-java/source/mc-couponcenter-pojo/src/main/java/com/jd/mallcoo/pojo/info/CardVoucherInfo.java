package com.jd.mallcoo.pojo.info;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 券表
 */
@Document(collection = "CardVoucherInfo")
public class CardVoucherInfo {

    // 常量

    /**
     * 卡券ID
     */
    public static final String CVIID = "CVIID";

    /**
     * 卡券ID（主键ID）
     */
    @Id
    private long id;

    /**
     * 券模块的券ID
     */
    @Field("PlatformID")
    private long platformID;

    /**
     * 卡券模板ID（券模块的模板ID）
     */
    @JsonProperty("CVRID")
    @Field("CVRID")
    private long cardVoucherRuleID;

    /**
     * 卡券模板ID（券中心的模板ID）
     */
    @Field("CouponCenterRuleID")
    private long couponCenterRuleID;

    /**
     * 卡券类型
     * Enum CardVoucherType in C#
     */
    @Field("Type")
    private int type;

    /**
     * 撤销核销次数
     */
    @Field("CancelCount")
    private long cancelCount;

    /**
     * 卡券名称
     */
    @Field("Name")
    private String name;

    /**
     * 是否第三方券
     */
    @Field("IsThirdVCode")
    private Boolean isThirdVCode;

    /**
     * 平台类型（领取平台）
     * CouponChangePlatformV2 in C#
     */
    @Field("OPType")
    private int oPType;

    /**
     * 渠道ID【渠道分类】
     */
    @JsonProperty("PICID")
    @Field("PICID")
    private long putInChannelID;

    /**
     * 渠道编号
     */
    @Field("ChannelNo")
    private String channelNo;

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallID;

    /**
     * 商场名
     */
    @Field("MallName")
    private String mallName;

    // 用户相关信息

    /**
     * 原始UID
     */
    @Field("OriginalUID")
    private long originalUID;

    /**
     * 用户ID
     */
    @Field("UserID")
    private long userID;

    /**
     * 用户关联ID【微信OpenID、支付宝OpenID、……】
     */
    @Field("UserRefID")
    private String userRefID;

    /**
     * 用户名
     *
     * @deprecated 使用NickName
     */
    @Deprecated
    @Field("UserName")
    private String userName;

    /**
     * 昵称
     */
    @Field("NickName")
    private String nickName;

    /**
     * 会员号
     */
    @Field("CardNo")
    private String cardNo;

    /**
     * 手机号码
     */
    @Field("Mobile")
    private String mobile;

    // 核销相关信息

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     * Enum VerificationType in C#
     */
    @Field("Verification")
    private int verification;

    /**
     * 核销来源（1：猫管家 2：后台 3：口令核销 4：系统 6：开放平台）
     * Enum CouponChangeChannelV2 in C#
     */
    @Field("VerificationSource")
    private int verificationSource;

    /**
     * 核销商户ID
     */
    @Field("OperatorShopID")
    private long operatorShopID;

    /**
     * 核销商户名称
     */
    @Field("OperatorShopName")
    private String operatorShopName;

    /**
     * 核销商场ID
     */
    @Field("OperatorMallID")
    private long operatorMallID;

    /**
     * 核销商场名称
     */
    @Field("OperatorMallName")
    private String operatorMallName;

    /**
     * 核销人ID【如果核销渠道为开放平台，则这里存储的将是开发者ID】
     */
    @Field("OperatorID")
    private long operatorID;

    /**
     * 核销人名称【如果核销渠道为开放平台，则这里存储的将是开发者名称】
     */
    @Field("OperatorName")
    private String operatorName;

    /**
     * 核销时间
     */
    @Field("OperatorTime")
    private LocalDateTime operatorTime;

    /**
     * 删除时间
     */
    @Field("DelTime")
    private LocalDateTime delTime;

    /**
     * 启用时间
     */
    @Field("EnableTime")
    private LocalDateTime enableTime;

    /**
     * 过期时间
     */
    @Field("OverdueTime")
    private LocalDateTime overdueTime;

    // 券码

    /**
     * 验证码（当前正在使用的验证码）
     */
    @Field("VCode")
    private String vCode;

    /**
     * 验证码（券平台自己的码）
     */
    @Field("PlatformVCode")
    private String platformVCode;

    /**
     * 验证码（券中心生成的全局唯一码）
     */
    @Field("CenterVCode")
    private String centerVCode;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 最后修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 领取状态
     * Enum ReceiveState in C#
     */
    @Field("ReceiveState")
    private int receiveState;

    /**
     * 使用状态（单券状态）
     * Enum UseCouponState in C#
     */
    @Field("UseState")
    private int useState;

    /**
     * 状态
     * Enum State in C#
     */
    @Field("State")
    private int state;

    /**
     * 领取时间
     */
    @Field("ReceiveTime")
    private LocalDateTime receiveTime;

    /**
     * 投放ID
     */
    @JsonProperty("PICMID")
    @Field("PICMID")
    private long putInCouponManageID;

    /**
     * 追踪ID【四级渠道ID】
     */
    @Field("TraceID")
    private String traceID;

    /**
     * 批次编号
     */
    @Field("BatchNO")
    private String batchNo;

    /**
     * 事务ID【三级渠道ID】
     */
    @Field("BussinessID")
    private String bussinessID;

    /**
     * 第三方ID【一级渠道ID】
     */
    @Field("ThirdPartyID")
    private String thirdPartyID;

    /**
     * 第三方名称【一级渠道名称】
     */
    @Field("ThirdPartyName")
    private String thirdPartyName;

    /**
     * 第三方ID子项ID(比如优惠的奖励计划ID)【二级渠道ID】
     */
    @JsonProperty("TPIID")
    @Field("TPIID")
    private String thirdPartyItemID;

    // 第三方核销信息

    /**
     * POS机ID【第三方核销的时候传入的】
     */
    @Field("POSID")
    private String posId;

    /**
     * 流水号【第三方核销的时候传入的】
     */
    @Field("TradeSerialNo")
    private String tradeSerialNo;

    /**
     * 订单编号【第三方核销的时候传入的】
     */
    @Field("OrderNo")
    private String orderNo;

    /**
     * 订单金额【第三方核销的时候传入的】
     */
    @Field("OrderAmount")
    private Double orderAmount;

    /**
     * 第三方核销人名称【第三方核销的时候传入的】
     */
    @Field("ThirdOperator")
    private String thirdOperator;

    /**
     * 场次信息【场次券专用】
     */
    @Field("EntranceVoucherInfo")
    private String entranceVoucherInfo;

    // 发券方信息（只有主动发券有，用户手动领取的没有此信息）

    /**
     * 发券商户ID（没有为0）
     */
    @Field("SendShopID")
    private long sendShopID;

    /**
     * 发券方（没有为none）
     * Enum OperationMethod in C#
     */
    @Field("SendType")
    private int sendType;

    /**
     * 券平台类别
     * Enum PlatformType in C#
     */
    @Field("PlatformType")
    private int platformType;

    /**
     * 核销商户版本ID
     */
    @Field("VerifiRuleVersionID")
    private long verifiRuleVersionID;

    /**
     * 集团ID【集团券有值】
     */
    @Field("GroupID")
    private long groupID;

    /**
     * 集团券模板ID【集团券有值】
     */
    @Field("GroupRuleID")
    private long groupRuleID;

    /**
     * 可核销的商场ID集合
     */
    @Field("JoinMallIDList")
    private List<Long> joinMallIDList;

    /**
     * 券所属层级
     * Enum LevelType in C#
     */
    @Field("LevelType")
    private int levelType;

    /**
     * 券层级创建类别【冗余券模板】
     * Enum CreateLevelType in C#
     */
    @Field("CreateLevelType")
    private int createLevelType;

    /**
     * 券投放主体类型
     * Enum PutInLevelType in C#
     */
    @Field("PutInLevelType")
    private int putInLevelType;

    // 补差相关配置

    /**
     * 是否支持优惠金额补差
     * true：支持，否则不支持
     */
    @Field("IsCompensation")
    private boolean isCompensation;

    /**
     * 是否开启按补贴比例配置补差
     * true：开启，false：关闭
     */
    @Field("IsCompenScale")
    private boolean isCompenScale;

    // 转赠配置

    /**
     * 是否支持转赠（true：支持，false：不支持）
     */
    @Field("IsDonation")
    private boolean isDonation;

    /**
     * 商户ID（商户券有值）
     */
    @Field("ShopID")
    private long shopID;

    /**
     * 商户券模板ID【仅商户赠与商场的券模板此列有值】
     */
    @Field("ShopRuleID")
    private long shopRuleID;

    // 券消息提醒配置

    /**
     * 是否开启券过期提醒（true：开启，false：不开启）
     */
    @Field("IsExpireMsg")
    private boolean isExpireMsg;

    /**
     * 默认构造函数
     */
    public CardVoucherInfo() {
        this.createTime = LocalDateTime.now();
        this.updateTime = LocalDateTime.now();
        this.sendShopID = 0;
        this.sendType = 0;  // Assuming OperationMethod.None is 0
    }

    // Getters and setters

    public long getId() {
        return this.id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getPlatformID() {
        return this.platformID;
    }

    public void setPlatformID(long platformID) {
        this.platformID = platformID;
    }

    public long getCardVoucherRuleID() {
        return this.cardVoucherRuleID;
    }

    public void setCardVoucherRuleID(long cardVoucherRuleID) {
        this.cardVoucherRuleID = cardVoucherRuleID;
    }

    public long getCouponCenterRuleID() {
        return this.couponCenterRuleID;
    }

    public void setCouponCenterRuleID(long couponCenterRuleID) {
        this.couponCenterRuleID = couponCenterRuleID;
    }

    public int getType() {
        return this.type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public long getCancelCount() {
        return this.cancelCount;
    }

    public void setCancelCount(long cancelCount) {
        this.cancelCount = cancelCount;
    }

    public String getName() {
        return this.name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Boolean getIsThirdVCode() {
        return this.isThirdVCode;
    }

    public void setIsThirdVCode(Boolean thirdVCode) {
        this.isThirdVCode = thirdVCode;
    }

    public int getOPType() {
        return this.oPType;
    }

    public void setOPType(int oPType) {
        this.oPType = oPType;
    }

    public long getPutInChannelID() {
        return this.putInChannelID;
    }

    public void setPutInChannelID(long putInChannelID) {
        this.putInChannelID = putInChannelID;
    }

    public String getChannelNo() {
        return this.channelNo;
    }

    public void setChannelNo(String channelNo) {
        this.channelNo = channelNo;
    }

    public long getMallID() {
        return this.mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public String getMallName() {
        return this.mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public long getOriginalUID() {
        return this.originalUID;
    }

    public void setOriginalUID(long originalUID) {
        this.originalUID = originalUID;
    }

    public long getUserID() {
        return this.userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public String getUserRefID() {
        return this.userRefID;
    }

    public void setUserRefID(String userRefID) {
        this.userRefID = userRefID;
    }

    public String getUserName() {
        return this.userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getNickName() {
        return this.nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getCardNo() {
        return this.cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return this.mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public int getVerification() {
        return this.verification;
    }

    public void setVerification(int verification) {
        this.verification = verification;
    }

    public int getVerificationSource() {
        return this.verificationSource;
    }

    public void setVerificationSource(int verificationSource) {
        this.verificationSource = verificationSource;
    }

    public long getOperatorShopID() {
        return this.operatorShopID;
    }

    public void setOperatorShopID(long operatorShopID) {
        this.operatorShopID = operatorShopID;
    }

    public String getOperatorShopName() {
        return this.operatorShopName;
    }

    public void setOperatorShopName(String operatorShopName) {
        this.operatorShopName = operatorShopName;
    }

    public long getOperatorMallID() {
        return this.operatorMallID;
    }

    public void setOperatorMallID(long operatorMallID) {
        this.operatorMallID = operatorMallID;
    }

    public String getOperatorMallName() {
        return this.operatorMallName;
    }

    public void setOperatorMallName(String operatorMallName) {
        this.operatorMallName = operatorMallName;
    }

    public long getOperatorID() {
        return this.operatorID;
    }

    public void setOperatorID(long operatorID) {
        this.operatorID = operatorID;
    }

    public String getOperatorName() {
        return this.operatorName;
    }

    public void setOperatorName(String operatorName) {
        this.operatorName = operatorName;
    }

    public LocalDateTime getOperatorTime() {
        return this.operatorTime;
    }

    public void setOperatorTime(LocalDateTime operatorTime) {
        this.operatorTime = operatorTime;
    }

    public LocalDateTime getDelTime() {
        return this.delTime;
    }

    public void setDelTime(LocalDateTime delTime) {
        this.delTime = delTime;
    }

    public LocalDateTime getEnableTime() {
        return this.enableTime;
    }

    public void setEnableTime(LocalDateTime enableTime) {
        this.enableTime = enableTime;
    }

    public LocalDateTime getOverdueTime() {
        return this.overdueTime;
    }

    public void setOverdueTime(LocalDateTime overdueTime) {
        this.overdueTime = overdueTime;
    }

    public String getVCode() {
        return this.vCode;
    }

    public void setVCode(String vCode) {
        this.vCode = vCode;
    }

    public String getPlatformVCode() {
        return this.platformVCode;
    }

    public void setPlatformVCode(String platformVCode) {
        this.platformVCode = platformVCode;
    }

    public String getCenterVCode() {
        return this.centerVCode;
    }

    public void setCenterVCode(String centerVCode) {
        this.centerVCode = centerVCode;
    }

    public LocalDateTime getCreateTime() {
        return this.createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getUpdateTime() {
        return this.updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public int getReceiveState() {
        return this.receiveState;
    }

    public void setReceiveState(int receiveState) {
        this.receiveState = receiveState;
    }

    public int getUseState() {
        return this.useState;
    }

    public void setUseState(int useState) {
        this.useState = useState;
    }

    public int getState() {
        return this.state;
    }

    public void setState(int state) {
        this.state = state;
    }

    public LocalDateTime getReceiveTime() {
        return this.receiveTime;
    }

    public void setReceiveTime(LocalDateTime receiveTime) {
        this.receiveTime = receiveTime;
    }

    public long getPutInCouponManageID() {
        return this.putInCouponManageID;
    }

    public void setPutInCouponManageID(long putInCouponManageID) {
        this.putInCouponManageID = putInCouponManageID;
    }

    public String getTraceID() {
        return this.traceID;
    }

    public void setTraceID(String traceID) {
        this.traceID = traceID;
    }

    public String getBatchNo() {
        return this.batchNo;
    }

    public void setBatchNo(String batchNo) {
        this.batchNo = batchNo;
    }

    public String getBussinessID() {
        return this.bussinessID;
    }

    public void setBussinessID(String bussinessID) {
        this.bussinessID = bussinessID;
    }

    public String getThirdPartyID() {
        return this.thirdPartyID;
    }

    public void setThirdPartyID(String thirdPartyID) {
        this.thirdPartyID = thirdPartyID;
    }

    public String getThirdPartyName() {
        return this.thirdPartyName;
    }

    public void setThirdPartyName(String thirdPartyName) {
        this.thirdPartyName = thirdPartyName;
    }

    public String getThirdPartyItemID() {
        return this.thirdPartyItemID;
    }

    public void setThirdPartyItemID(String thirdPartyItemID) {
        this.thirdPartyItemID = thirdPartyItemID;
    }

    public String getPOSID() {
        return this.posId;
    }

    public void setPOSID(String posId) {
        this.posId = posId;
    }

    public String getTradeSerialNo() {
        return this.tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public String getOrderNo() {
        return this.orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public Double getOrderAmount() {
        return this.orderAmount;
    }

    public void setOrderAmount(Double orderAmount) {
        this.orderAmount = orderAmount;
    }

    public String getThirdOperator() {
        return this.thirdOperator;
    }

    public void setThirdOperator(String thirdOperator) {
        this.thirdOperator = thirdOperator;
    }

    public String getEntranceVoucherInfo() {
        return this.entranceVoucherInfo;
    }

    public void setEntranceVoucherInfo(String entranceVoucherInfo) {
        this.entranceVoucherInfo = entranceVoucherInfo;
    }

    public long getSendShopID() {
        return this.sendShopID;
    }

    public void setSendShopID(long sendShopID) {
        this.sendShopID = sendShopID;
    }

    public int getSendType() {
        return this.sendType;
    }

    public void setSendType(int sendType) {
        this.sendType = sendType;
    }

    public int getPlatformType() {
        return this.platformType;
    }

    public void setPlatformType(int platformType) {
        this.platformType = platformType;
    }

    public long getVerifiRuleVersionID() {
        return this.verifiRuleVersionID;
    }

    public void setVerifiRuleVersionID(long verifiRuleVersionID) {
        this.verifiRuleVersionID = verifiRuleVersionID;
    }

    public long getGroupID() {
        return this.groupID;
    }

    public void setGroupID(long groupID) {
        this.groupID = groupID;
    }

    public long getGroupRuleID() {
        return this.groupRuleID;
    }

    public void setGroupRuleID(long groupRuleID) {
        this.groupRuleID = groupRuleID;
    }

    public List<Long> getJoinMallIDList() {
        return this.joinMallIDList;
    }

    public void setJoinMallIDList(List<Long> joinMallIDList) {
        this.joinMallIDList = joinMallIDList;
    }

    public int getLevelType() {
        return this.levelType;
    }

    public void setLevelType(int levelType) {
        this.levelType = levelType;
    }

    public int getCreateLevelType() {
        return this.createLevelType;
    }

    public void setCreateLevelType(int createLevelType) {
        this.createLevelType = createLevelType;
    }

    public int getPutInLevelType() {
        return this.putInLevelType;
    }

    public void setPutInLevelType(int putInLevelType) {
        this.putInLevelType = putInLevelType;
    }

    public boolean getIsCompensation() {
        return this.isCompensation;
    }

    public void setIsCompensation(boolean compensation) {
        this.isCompensation = compensation;
    }

    public boolean getIsCompenScale() {
        return this.isCompenScale;
    }

    public void setIsCompenScale(boolean compenScale) {
        this.isCompenScale = compenScale;
    }

    public boolean getIsDonation() {
        return this.isDonation;
    }

    public void setIsDonation(boolean donation) {
        this.isDonation = donation;
    }

    public long getShopID() {
        return this.shopID;
    }

    public void setShopID(long shopID) {
        this.shopID = shopID;
    }

    public long getShopRuleID() {
        return this.shopRuleID;
    }

    public void setShopRuleID(long shopRuleID) {
        this.shopRuleID = shopRuleID;
    }

    public boolean getIsExpireMsg() {
        return this.isExpireMsg;
    }

    public void setIsExpireMsg(boolean expireMsg) {
        this.isExpireMsg = expireMsg;
    }
}

package com.jd.mallcoo.custom.contract.base.mq;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.time.ZoneId;
import java.time.ZonedDateTime;
import java.time.format.DateTimeFormatter;
import java.time.format.DateTimeParseException;
import java.util.List;

/**
 * 消费积分事件
 */
@ApiModel(value = "消费积分事件")
public class MQConsumeBonusRequest {

    /**
     * 商场ID
     */
    @ApiModelProperty(value = "商场ID")
    @JsonProperty("MallID")
    private long mallId;

    /**
     * 商场名称
     */
    @ApiModelProperty(value = "商场名称")
    @JsonProperty("MallName")
    private String mallName;

    /**
     * 商家ID
     */
    @ApiModelProperty(value = "商家ID")
    @JsonProperty("ShopID")
    private Long shopId;

    /**
     * 商家名称
     */
    @ApiModelProperty(value = "商家名称")
    @JsonProperty("ShopName")
    private String shopName;

    /**
     * 商户编号（ShopID、ShopCode）
     */
    @ApiModelProperty(value = "商户编号（ShopID、ShopCode）")
    @JsonProperty("ShopCode")
    private String shopCode;

    /**
     * 用户ID
     */
    @ApiModelProperty(value = "用户ID")
    @JsonProperty("UserID")
    private long userId;

    /**
     * 用户姓名
     */
    @ApiModelProperty(value = "用户姓名")
    @JsonProperty("UserName")
    private String userName;

    /**
     * 会员卡No
     */
    @ApiModelProperty(value = "会员卡No")
    @JsonProperty("CardNo")
    private String cardNo;

    /**
     * 用户手机
     */
    @ApiModelProperty(value = "用户手机")
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号")
    @JsonProperty("_Mobile")
    private String _Mobile;

    /**
     * 业态ID
     */
    @ApiModelProperty(value = "业态ID")
    @JsonProperty("CommercialTypeID")
    private Integer commercialTypeId;

    /**
     * 业态名称
     */
    @ApiModelProperty(value = "业态名称")
    @JsonProperty("CommercialTypeName")
    private String commercialTypeName;

    /**
     * 消费金额
     */
    @ApiModelProperty(value = "消费金额")
    @JsonProperty("Amount")
    private double amount;

    /**
     * 内部交易编号
     */
    @ApiModelProperty(value = "内部交易编号")
    @JsonProperty("TradeID")
    private String tradeId;

    /**
     * 交易单号
     */
    @ApiModelProperty(value = "交易单号")
    @JsonProperty("TradeNo")
    private String tradeNo;

    /**
     * 交易流水号（监听盒子生成的唯一的交易流水号）
     */
    @ApiModelProperty(value = "交易流水号（监听盒子生成的唯一的交易流水号）")
    @JsonProperty("TradeSerialNo")
    private String tradeSerialNo;

    /**
     * 设备ID
     */
    @ApiModelProperty(value = "设备ID")
    @JsonProperty("DeviceID")
    private String deviceId;

    /**
     * 交易时间
     */
    @ApiModelProperty(value = "交易时间")
    @JsonProperty("TradeTime")
    private String tradeTime;

    public LocalDateTime TimeTradeTime() {
        return DateTimeUtil.getLocalDateTimeFromStr(this.tradeTime.replace("T", " ").replace("+08:00", ""), "");
    }

    /**
     * 消费积分来源
     */
    @ApiModelProperty(value = "消费积分来源")
    @JsonProperty("ConsBonusOrigin")
    private int consBonusOrigin; // 枚举类型：ConsBonusOrigin

    /**
     * 支付方式
     */
    @ApiModelProperty(value = "支付方式")
    @JsonProperty("PayType")
    @Deprecated
    private int payType; // 枚举类型：PayType

    /**
     * 应用渠道ID
     */
    @ApiModelProperty(value = "应用渠道ID")
    @JsonProperty("AppChannelID")
    private String appChannelId;

    /**
     * 应用渠道名称
     */
    @ApiModelProperty(value = "应用渠道名称")
    @JsonProperty("AppChannelName")
    private String appChannelName;

    /**
     * 业务来源ID{开放平台：1}
     */
    @ApiModelProperty(value = "业务来源ID{开放平台：1}")
    @JsonProperty("BusinessSourceID")
    private int businessSourceId;

    /**
     * 业务来源自定义数据
     */
    @ApiModelProperty(value = "业务来源自定义数据")
    @JsonProperty("BusinessSourceData")
    private String businessSourceData;

    /**
     * 积分类型
     */
    @ApiModelProperty(value = "积分类型")
    @JsonProperty("BonusAction")
    private int bonusAction; // 枚举类型：BonusAction

    /**
     * 积分
     */
    @ApiModelProperty(value = "积分")
    @JsonProperty("Bonus")
    private double bonus;

    /**
     * 基础消费积分(目前只有单商场CRM有值)
     */
    @ApiModelProperty(value = "基础消费积分(目前只有单商场CRM有值)")
    @JsonProperty("BasicConsumeBonus")
    private double basicConsumeBonus;

    /**
     * 当前可用积分
     */
    @ApiModelProperty(value = "当前可用积分")
    @JsonProperty("CurrentBonus")
    private double currentBonus;

    /**
     * 描述
     */
    @ApiModelProperty(value = "描述")
    @JsonProperty("Desc")
    private String desc;

    /**
     * 预留拓展字段
     */
    @ApiModelProperty(value = "预留拓展字段")
    @JsonProperty("Other")
    private String other;

    /**
     * 记录创建人ID
     */
    @ApiModelProperty(value = "记录创建人ID")
    @JsonProperty("CreatorID")
    private long creatorId;

    /**
     * 创建人
     */
    @ApiModelProperty(value = "创建人")
    @JsonProperty("Creator")
    private String creator;

    /**
     * 修改人ID
     */
    @ApiModelProperty(value = "修改人ID")
    @JsonProperty("UpdatorID")
    private long updatorId;

    /**
     * 修改人
     */
    @ApiModelProperty(value = "修改人")
    @JsonProperty("Updator")
    private String updator;

    /**
     * 记录创建时间
     */
    @ApiModelProperty(value = "记录创建时间")
    @JsonProperty("CreateTime")
    private String createTime;

    public LocalDateTime TimeCreateTime(){
        // 定义两种格式
        DateTimeFormatter formatterWithT = DateTimeFormatter.ofPattern("yyyy-MM-dd'T'HH:mm:ss");
        DateTimeFormatter formatterWithoutT = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
        try {
            // 尝试第一种格式
            return LocalDateTime.parse(this.createTime, formatterWithT);
        } catch (DateTimeParseException e) {
            try {
                // 如果失败，尝试第二种格式
                return LocalDateTime.parse(this.createTime, formatterWithoutT);
            }catch (DateTimeParseException ex){
                ZonedDateTime zonedDateTime = ZonedDateTime.parse(this.createTime, DateTimeFormatter.ISO_OFFSET_DATE_TIME);

                // 转换为 LocalDateTime（去掉时区信息）
                return  zonedDateTime.withZoneSameInstant(ZoneId.systemDefault()).toLocalDateTime();
            }

        }
    }

    /**
     * 会员卡当前卡等级ID(积分前会员等级)
     */
    @ApiModelProperty(value = "会员卡当前卡等级ID(积分前会员等级)")
    @JsonProperty("CardTypeID")
    private long cardTypeId;

    /**
     * 消费小票集合
     */
    @ApiModelProperty(value = "消费小票集合")
    @JsonProperty("ConsumePhotoList")
    private List<String> consumePhotoList;

    /**
     * 支付集合
     */
    @ApiModelProperty(value = "支付集合")
    @JsonProperty("ConsumePayList")
    private List<ConsumePay> consumePayList;

    /**
     * 命中消费活动规则
     */
    @ApiModelProperty(value = "命中消费活动规则")
    @JsonProperty("MBonusActivityRuleInfoList")
    private List<MBonusActivityRuleInfoMQModel> mBonusActivityRuleInfoList;

    public static class ConsumePay {

        /**
         * 支付方式
         */
        @ApiModelProperty(value = "支付方式")
        @JsonProperty("PayType")
        private Integer payType;
        /**
         * 支付金额
         */
        @ApiModelProperty(value = "支付金额")
        @JsonProperty("Amount")
        private Double amount;
        /**
         * 支付单号
         */
        @ApiModelProperty(value = "支付单号")
        @JsonProperty("PayNo")
        private String payNo;

        public Integer getPayType() {
            return payType;
        }

        public void setPayType(Integer payType) {
            this.payType = payType;
        }

        public Double getAmount() {
            return amount;
        }

        public void setAmount(Double amount) {
            this.amount = amount;
        }

        public String getPayNo() {
            return payNo;
        }

        public void setPayNo(String payNo) {
            this.payNo = payNo;
        }
    }

    public static class MBonusActivityRuleInfoMQModel {
        /**
         * 倍率
         */
        @ApiModelProperty(value = "倍率")
        @JsonProperty("Multiple")
        private double multiple;

        /**
         * 获得积分(倍率计算之后的数值)
         */
        @ApiModelProperty(value = "获得积分(倍率计算之后的数值)")
        @JsonProperty("Bonus")
        private double bonus;

        /**
         * 消费活动积分规则ID
         */
        @ApiModelProperty(value = "消费活动积分规则ID")
        @JsonProperty("MBonusActivityRuleID")
        private long mBonusActivityRuleId;

        /**
         * 规则名称
         */
        @ApiModelProperty(value = "规则名称")
        @JsonProperty("RuleName")
        private String ruleName;

        /**
         * 是否叠加
         */
        @ApiModelProperty(value = "是否叠加")
        @JsonProperty("EnjoyAlone")
        private boolean enjoyAlone;

        /**
         * 活动积分清零时间
         */
        @ApiModelProperty(value = "活动积分清零时间")
        @JsonProperty("ActivityClaerTimeType")
        private int activityClaerTimeType;

        /**
         * 清零时间
         */
        @ApiModelProperty(value = "清零时间")
        @JsonProperty("BonusClearTime")
        private String bonusClearTime;

        /**
         * 每人额外赠送积分最大值
         */
        @ApiModelProperty(value = "每人额外赠送积分最大值")
        @JsonProperty("AdditionalGiveBonusMax")
        private Double additionalGiveBonusMax;

        /**
         * 基础积分
         */
        @ApiModelProperty(value = "基础积分")
        @JsonProperty("BasicsBonus")
        private double basicsBonus;

        /**
         * 额外积分
         */
        @ApiModelProperty(value = "额外积分")
        @JsonProperty("AdditionalBonus")
        private double additionalBonus;

        /**
         * 积分类型 ：1代表基础积分，2代表活动积分
         */
        @ApiModelProperty(value = "积分类型 ：1代表基础积分，2代表活动积分")
        @JsonProperty("BonusType")
        private int bonusType;

        public double getMultiple() {
            return multiple;
        }

        public void setMultiple(double multiple) {
            this.multiple = multiple;
        }

        public double getBonus() {
            return bonus;
        }

        public void setBonus(double bonus) {
            this.bonus = bonus;
        }

        public long getmBonusActivityRuleId() {
            return mBonusActivityRuleId;
        }

        public void setmBonusActivityRuleId(long mBonusActivityRuleId) {
            this.mBonusActivityRuleId = mBonusActivityRuleId;
        }

        public String getRuleName() {
            return ruleName;
        }

        public void setRuleName(String ruleName) {
            this.ruleName = ruleName;
        }

        public boolean isEnjoyAlone() {
            return enjoyAlone;
        }

        public void setEnjoyAlone(boolean enjoyAlone) {
            this.enjoyAlone = enjoyAlone;
        }

        public int getActivityClaerTimeType() {
            return activityClaerTimeType;
        }

        public void setActivityClaerTimeType(int activityClaerTimeType) {
            this.activityClaerTimeType = activityClaerTimeType;
        }

        public Double getAdditionalGiveBonusMax() {
            return additionalGiveBonusMax;
        }

        public void setAdditionalGiveBonusMax(Double additionalGiveBonusMax) {
            this.additionalGiveBonusMax = additionalGiveBonusMax;
        }

        public double getBasicsBonus() {
            return basicsBonus;
        }

        public void setBasicsBonus(double basicsBonus) {
            this.basicsBonus = basicsBonus;
        }

        public double getAdditionalBonus() {
            return additionalBonus;
        }

        public void setAdditionalBonus(double additionalBonus) {
            this.additionalBonus = additionalBonus;
        }

        public int getBonusType() {
            return bonusType;
        }

        public void setBonusType(int bonusType) {
            this.bonusType = bonusType;
        }
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        if (_Mobile != null && !_Mobile.isEmpty() && _Mobile.startsWith("Phone")) {
            return "";
        }
        return _Mobile;
    }

    public void setMobile(String mobile) {
        this._Mobile = mobile;
    }

    public String get_Mobile() {
        return _Mobile;
    }

    public void set_Mobile(String _Mobile) {
        this._Mobile = _Mobile;
    }

    public Integer getCommercialTypeId() {
        return commercialTypeId;
    }

    public void setCommercialTypeId(Integer commercialTypeId) {
        this.commercialTypeId = commercialTypeId;
    }

    public String getCommercialTypeName() {
        return commercialTypeName;
    }

    public void setCommercialTypeName(String commercialTypeName) {
        this.commercialTypeName = commercialTypeName;
    }

    public double getAmount() {
        return amount;
    }

    public void setAmount(double amount) {
        this.amount = amount;
    }

    public String getTradeId() {
        return tradeId;
    }

    public void setTradeId(String tradeId) {
        this.tradeId = tradeId;
    }

    public String getTradeNo() {
        return tradeNo;
    }

    public void setTradeNo(String tradeNo) {
        this.tradeNo = tradeNo;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public String getDeviceId() {
        return deviceId;
    }

    public void setDeviceId(String deviceId) {
        this.deviceId = deviceId;
    }

    public int getConsBonusOrigin() {
        return consBonusOrigin;
    }

    public void setConsBonusOrigin(int consBonusOrigin) {
        this.consBonusOrigin = consBonusOrigin;
    }

    public int getPayType() {
        return payType;
    }

    public void setPayType(int payType) {
        this.payType = payType;
    }

    public String getAppChannelId() {
        return appChannelId;
    }

    public void setAppChannelId(String appChannelId) {
        this.appChannelId = appChannelId;
    }

    public String getAppChannelName() {
        return appChannelName;
    }

    public void setAppChannelName(String appChannelName) {
        this.appChannelName = appChannelName;
    }

    public int getBusinessSourceId() {
        return businessSourceId;
    }

    public void setBusinessSourceId(int businessSourceId) {
        this.businessSourceId = businessSourceId;
    }

    public String getBusinessSourceData() {
        return businessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        this.businessSourceData = businessSourceData;
    }

    public int getBonusAction() {
        return bonusAction;
    }

    public void setBonusAction(int bonusAction) {
        this.bonusAction = bonusAction;
    }

    public double getBonus() {
        return bonus;
    }

    public void setBonus(double bonus) {
        this.bonus = bonus;
    }

    public double getBasicConsumeBonus() {
        return basicConsumeBonus;
    }

    public void setBasicConsumeBonus(double basicConsumeBonus) {
        this.basicConsumeBonus = basicConsumeBonus;
    }

    public double getCurrentBonus() {
        return currentBonus;
    }

    public void setCurrentBonus(double currentBonus) {
        this.currentBonus = currentBonus;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getOther() {
        return other;
    }

    public void setOther(String other) {
        this.other = other;
    }

    public long getCreatorId() {
        return creatorId;
    }

    public void setCreatorId(long creatorId) {
        this.creatorId = creatorId;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public long getUpdatorId() {
        return updatorId;
    }

    public void setUpdatorId(long updatorId) {
        this.updatorId = updatorId;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public List<String> getConsumePhotoList() {
        return consumePhotoList;
    }

    public void setConsumePhotoList(List<String> consumePhotoList) {
        this.consumePhotoList = consumePhotoList;
    }

    public List<ConsumePay> getConsumePayList() {
        return consumePayList;
    }

    public void setConsumePayList(List<ConsumePay> consumePayList) {
        this.consumePayList = consumePayList;
    }

    public List<MBonusActivityRuleInfoMQModel> getmBonusActivityRuleInfoList() {
        return mBonusActivityRuleInfoList;
    }

    public void setmBonusActivityRuleInfoList(List<MBonusActivityRuleInfoMQModel> mBonusActivityRuleInfoList) {
        this.mBonusActivityRuleInfoList = mBonusActivityRuleInfoList;
    }

    public String getCreateTime() {
        return createTime;
    }

    public void setCreateTime(String createTime) {
        this.createTime = createTime;
    }
}

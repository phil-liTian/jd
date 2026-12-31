package com.jd.mallcoo.cardvoucher.entity.info;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.enums.Basic.CreateLevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.LevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.PutInLevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.*;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.entity.typehandler.LongListTypeHandler;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 卡券信息实体
 */
@Data
@TableName(value = "CardVoucherInfo", autoResultMap = true)
@Deprecated
public class CardVoucherInfo {

    /**
     * 卡券ID常量
     */
    public static final String CVIID = "CVIID";

    /**
     * 卡券ID
     */
    @TableId(type = IdType.AUTO)
    private long id;

    /**
     * 券模块的券ID
     */
    @TableField("PlatformID")
    private long platformID;

    /**
     * 卡券模板ID（券模块的模板ID）
     */
    @JsonProperty("CVRID")
    @TableField("CVRID")
    private long cardVoucherRuleID;

    /**
     * 卡券模板ID（券中心的模板ID）
     */
    @TableField("CouponCenterRuleID")
    private long couponCenterRuleID;

    /**
     * 卡券类型
     */
    @TableField("Type")
    private int type;

    /**
     * 卡券类型
     */
    @TableField(exist = false)
    @JsonProperty("TypeDesc")
    private String typeDesc;

    /**
     * 撤销核销次数
     */
    @TableField("CancelCount")
    private long cancelCount;

    /**
     * 卡券名称
     */
    @TableField("Name")
    private String name;

    /**
     * 是否第三方券
     */
    @TableField("IsThirdVCode")
    private Boolean isThirdVCode;

    /**
     * 平台类型（领取平台）
     */
    @TableField("OPType")
    private int opType;

    /**
     * 渠道ID【渠道分类】
     */
    @JsonProperty("PICID")
    @TableField("PICID")
    private long putInChannelID;

    /**
     * 渠道编号
     */
    @TableField("ChannelNo")
    private String channelNo;

    /**
     * 商场ID
     */
    @TableField("MallID")
    private long mallID;

    /**
     * 商场名
     */
    @TableField("MallName")
    private String mallName;

    // region 用户相关信息

    /**
     * 原始UID
     */
    @TableField("OriginalUID")
    private long originalUID;

    /**
     * 用户ID
     */
    @TableField("UserID")
    private long userID;

    /**
     * 用户名
     */
    @TableField("UserName")
    private String userName;

    /**
     * 昵称
     */
    @TableField("NickName")
    private String nickName;

    /**
     * 会员号
     */
    @TableField("CardNo")
    private String cardNo;

    /**
     * 手机号码
     */
    @TableField("Mobile")
    private String mobile;

    // endregion

    // region 核销相关信息

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     */
    @TableField("Verification")
    private int verification;


    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     */
    @TableField(exist = false)
    @JsonProperty("VerificationDesc")
    private String verificationDesc;

    /**
     * 核销来源（1：猫管家 2：后台 3：口令核销 4：系统 6：开放平台）
     */
    @TableField("VerificationSource")
    private int verificationSource;

    /**
     * 核销商户ID
     */
    @TableField("OperatorShopID")
    private long operatorShopID;

    /**
     * 核销商户名称
     */
    @TableField("OperatorShopName")
    private String operatorShopName;

    /**
     * 核销商户补差比例（例：75%在此处值为 75.0）
     */
    @TableField("ShopCompenScale")
    private double shopCompenScale;

    /**
     * 核销商场ID
     */
    @TableField("OperatorMallID")
    private long operatorMallID;

    /**
     * 核销商场名称
     */
    @TableField("OperatorMallName")
    private String operatorMallName;

    /**
     * 核销人ID【如果核销渠道为开放平台，则这里存储的将是开发者ID】
     */
    @TableField("OperatorID")
    private long operatorID;

    /**
     * 核销人名称【如果核销渠道为开放平台，则这里存储的将是开发者名称】
     */
    @TableField("OperatorName")
    private String operatorName;

    /**
     * 核销时间
     */
    @TableField("OperatorTime")
    private LocalDateTime operatorTime;

    // endregion

    /**
     * 删除时间
     */
    @TableField("DelTime")
    private LocalDateTime delTime;

    /**
     * 启用时间
     */
    @TableField("EnableTime")
    private LocalDateTime enableTime;

    /**
     * 过期时间
     */
    @TableField("OverdueTime")
    private LocalDateTime overdueTime;

    /**
     * 验证码
     */
    @TableField("VCode")
    private String vCode;

    /**
     * 验证码（券平台自己的码）
     */
    @TableField("PlatformVCode")
    private String platformVCode;

    /**
     * 验证码（券中心生成的全局唯一码）
     */
    @TableField("CenterVCode")
    private String centerVCode;

    /**
     * 创建时间
     */
    @TableField("CreateTime")
    private LocalDateTime createTime;

    /**
     * 最后修改时间
     */
    @TableField("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 领取状态
     */
    @TableField("ReceiveState")
    private int receiveState;

    /**
     * 微信领取状态（已废弃）
     */
    @TableField("WXReceiveState")
    private int wxReceiveState;

    /**
     * 使用状态（单券状态）
     */
    @TableField("UseState")
    private int useState;

    /**
     * 使用状态（单券状态）
     */
    @TableField(exist = false)
    @JsonProperty("UseStateDesc")
    private String useStateDesc;

    /**
     * 微信中是否存在（已废弃）
     */
    @TableField("IsExistWX")
    private boolean isExistWX;

    /**
     * 状态
     */
    @TableField("State")
    private int state;


    /**
     * 状态
     */
    @TableField(exist = false)
    @JsonProperty("StateDesc")
    private String stateDesc;

    /**
     * 领取时间
     */
    @TableField("ReceiveTime")
    private LocalDateTime receiveTime;

    /**
     * 微信card_id（已废弃）
     */
    @TableField("WXCardID")
    private String wxCardID;

    /**
     * 投放ID
     */
    @JsonProperty("PICMID")
    @TableField("PICMID")
    private long putInCouponManageID;

    /**
     * 追踪ID【四级渠道ID】
     */
    @TableField("TraceID")
    private String traceID;

    /**
     * 批次编号
     */
    @TableField("BatchNO")
    private String batchNO;

    /**
     * 事务ID【三级渠道ID】
     */
    @TableField("BussinessID")
    private String bussinessID;

    /**
     * 第三方ID【一级渠道ID】
     */
    @TableField("ThirdPartyID")
    private String thirdPartyID;

    /**
     * 第三方名称【一级渠道名称】
     */
    @TableField("ThirdPartyName")
    private String thirdPartyName;

    /**
     * 第三方ID子项ID(比如优惠的奖励计划ID)【二级渠道ID】
     */
    @JsonProperty("TPIID")
    @TableField("TPIID")
    private String thirdPartyItemID;

    /**
     * POS机ID【第三方核销的时候传入的】
     */
    @TableField("POSID")
    private String posID;

    /**
     * 流水号【第三方核销的时候传入的】
     */
    @TableField("TradeSerialNo")
    private String tradeSerialNo;

    /**
     * 订单编号【第三方核销的时候传入的】
     */
    @TableField("OrderNo")
    private String orderNo;

    /**
     * 订单金额【第三方核销的时候传入的】
     */
    @TableField("OrderAmount")
    private Double orderAmount;

    /**
     * 第三方核销人名称【第三方核销的时候传入的】
     */
    @TableField("ThirdOperator")
    private String thirdOperator;

    /**
     * 场次信息【场次券专用】
     */
    @TableField("EntranceVoucherInfo")
    private String entranceVoucherInfo;

    // region 发券方信息（只有主动发券有，用户手动领取的没有此信息）

    /**
     * 发券商户ID（没有为0）
     */
    @TableField("SendShopID")
    private long sendShopID;

    /**
     * 发券方（没有为none）
     */
    @TableField("SendType")
    private int sendType;

    // endregion

    /**
     * 券平台类别（1：猫酷券）
     */
    @TableField("PlatformType")
    private int platformType;

    /**
     * 核销方版本ID
     */
    @TableField("VerifiRuleVersionID")
    private long verifiRuleVersionID;

    /**
     * 集团ID【集团券有值】
     */
    @TableField("GroupID")
    private long groupID;

    /**
     * 集团券模板ID【集团券有值】
     */
    @TableField("GroupRuleID")
    private long groupRuleID;

    /**
     * 可核销的商场ID集合
     */
    @TableField(value = "JoinMallIDList", typeHandler = LongListTypeHandler.class)
    private List<Long> joinMallIDList;

    /**
     * 券所属层级
     */
    @TableField("LevelType")
    private int levelType;

    /**
     * 券所属层级
     */
    @JsonProperty("LevelTypeDesc")
    @TableField(exist = false)
    private String levelTypeDesc;

    /**
     * 券说明信息
     */
    @JsonProperty("CouponDesc")
    @TableField(exist = false)
    private String couponDesc;

    /**
     * 券层级创建类别【冗余券模板】
     */
    @TableField("CreateLevelType")
    private int createLevelType;

    /**
     * 券投放主体类型
     */
    @TableField("PutInLevelType")
    private int putInLevelType;

    /**
     * 券投放主体类型
     */
    @TableField(exist = false)
    @JsonProperty("PutInLevelTypeDesc")
    private String putInLevelTypeDesc;

    // region 补差相关配置

    /**
     * 是否支持优惠金额补差
     * true：支持，否则不支持
     */
    @TableField("IsCompensation")
    private boolean isCompensation;

    /**
     * 是否开启按补贴比例配置补差
     * true：开启，false：关闭
     */
    @TableField("IsCompenScale")
    private boolean isCompenScale;

    // endregion

    // region 转赠配置

    /**
     * 是否支持转赠（true：支持，false：不支持）
     */
    @TableField("IsDonation")
    private boolean isDonation;

    // endregion

    /**
     * 商户ID（商户券有值）
     */
    @TableField("ShopID")
    private long shopID;

    /**
     * 商户券模板ID【仅商户赠与商场的券模板此列有值】
     */
    @TableField("ShopRuleID")
    private long shopRuleID;

    // region 券消息提醒配置

    /**
     * 是否开启券过期提醒（true：开启，false：不开启）
     */
    @TableField("IsExpireMsg")
    private boolean isExpireMsg;

    // endregion


    public Boolean getIsThirdVCode() {
        return this.isThirdVCode;
    }

    public void setIsThirdVCode(Boolean thirdVCode) {
        this.isThirdVCode = thirdVCode;
    }

    public boolean getIsExistWX() {
        return this.isExistWX;
    }

    public void setIsExistWX(boolean existWX) {
        this.isExistWX = existWX;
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

    public boolean getIsExpireMsg() {
        return this.isExpireMsg;
    }

    public void setIsExpireMsg(boolean expireMsg) {
        this.isExpireMsg = expireMsg;
    }

    public String getPutInLevelTypeDesc() {

        PutInLevelType level_type = CommonEnum.getEnum(this.putInLevelType, PutInLevelType.class);
        if (level_type == null) {
            return "";
        }
        return level_type.getDesc();
    }

    public String getLevelTypeDesc() {

        LevelType level_type = CommonEnum.getEnum(this.levelType, LevelType.class);
        if (level_type == null) {
            return "";
        }
        return level_type.getDesc();
    }

    public String getUseStateDesc() {

        UseCouponState _useState = CommonEnum.getEnum(this.useState, UseCouponState.class);
        if (_useState == null) {
            return "";
        }
        return _useState.getDesc();
    }

    public String getVerificationDesc() {

        VerificationType _type = CommonEnum.getEnum(this.verification, VerificationType.class);
        if (_type == null) {
            return "";
        }
        return _type.getDesc();
    }

    public String getStateDesc() {

        State _type = CommonEnum.getEnum(this.state, State.class);
        if (_type == null) {
            return "";
        }
        return _type.getDesc();
    }

    public String getTypeDesc() {

        CardVoucherType voucherType = CommonEnum.getEnum(this.type, CardVoucherType.class);
        if (voucherType == null) {
            return "";
        }
        return voucherType.getDesc();
    }

    /**
     * 默认构造函数
     */
    public CardVoucherInfo() {
        createTime = LocalDateTime.now();
        updateTime = LocalDateTime.now();
        operatorTime = LocalDateTime.of(1, 1, 1, 0, 0, 0);

        sendShopID = 0L;
        sendType = 0;

        levelType = LevelType.Mall.getCode();
        createLevelType = CreateLevelType.OneSelf.getCode();
        putInLevelType = PutInLevelType.Mall.getCode();
    }
}

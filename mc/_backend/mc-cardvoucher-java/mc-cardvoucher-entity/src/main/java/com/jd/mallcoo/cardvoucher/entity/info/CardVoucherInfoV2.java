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
 * 卡券信息实体 V2
 */
@Data
@TableName(value = "CardVoucherInfo", autoResultMap = true)
public class CardVoucherInfoV2 {

    /**
     * 卡券ID常量
     */
    public static final String CVIID = "CVIID";

    /**
     * 卡券ID
     * <p>
     * INPUT 模式：由调用方通过 Sequence 表预分配，以便在 INSERT 前就能拿到 ID 用于生成券码（VCode）。
     */
    @TableId(type = IdType.INPUT)
    private long id;

    /**
     * 券模块的券ID
     */
    @TableField("PlatformID")
    private long platformID;

    /**
     * 卡券模板ID（券模块的模板ID）
     */
    @TableField("CVRID")
    private long cardVoucherRuleID;

    /**
     * 卡券模板ID（券中心的模板ID）
     */
    @TableField("CouponCenterRuleID")
    private long couponCenterRuleID;

    /**
     * 券编号
     */
    @TableField("RuleNo")
    private String ruleNo;

    /**
     * 卡券类型
     */
    @TableField("Type")
    private int type;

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
     * 渠道ID【渠道分类】
     */
    @TableField("PICID")
    private long putInChannelID;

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
     * 核销来源（1：猫管家 2：后台 3：口令核销 4：系统 6：开放平台）
     */
    @TableField("VerificationSource")
    private int verificationSource;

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

    // region 核销渠道ID

    /**
     * 一级核销渠道ID
     */
    @TableField("UseChannelID1")
    private String useChannelID1;

    /**
     * 二级核销渠道ID
     */
    @TableField("UseChannelID2")
    private String useChannelID2;

    /**
     * 三级核销渠道ID
     */
    @TableField("UseChannelID3")
    private String useChannelID3;

    /**
     * 四级核销渠道ID
     */
    @TableField("UseChannelID4")
    private String useChannelID4;

    // endregion

    // endregion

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
     * 使用状态（单券状态）
     */
    @TableField("UseState")
    private int useState;

    /**
     * 状态
     */
    @TableField("State")
    private int state;

    /**
     * 领取时间
     */
    @TableField("ReceiveTime")
    private LocalDateTime receiveTime;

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
    @TableField("TPIID")
    private String thirdPartyItemID;

    /**
     * 场次信息【场次券专用】
     */
    @TableField("EntranceVoucherInfo")
    private String entranceVoucherInfo;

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

    // region 节点信息（冗余自CardVoucherRuleV2）

    /**
     * 创建方节点类型（OrgNodeType：1集团 2项目组 3项目 4项目子节点）
     */
    @TableField("CreateNodeType")
    private int createNodeType;

    /**
     * 创建方节点ID
     */
    @TableField("CreateNodeID")
    private long createNodeId;

    /**
     * 核销方节点类型（OrgNodeType：1集团 2项目组 3项目 4项目子节点）
     */
    @TableField("UseNodeType")
    private int useNodeType;

    /**
     * 核销方节点ID
     */
    @TableField("UseNodeID")
    private long useNodeId;

    /**
     * 核销方节点名
     */
    @TableField("UseNodeName")
    private String useNodeName;

    /**
     * 发放业务（CouponChangeChannelV2枚举值）
     */
    @TableField("SendChannel")
    private Integer sendChannel;

    /**
     * 发放方节点类型（OrgNodeType：1集团 2项目组 3项目 4项目子节点）
     */
    @TableField("SendNodeType")
    private int sendNodeType;

    /**
     * 发放方节点ID
     */
    @TableField("SendNodeID")
    private long sendNodeId;

    /**
     * 发放方节点名
     */
    @TableField("SendNodeName")
    private String sendNodeName;

    // endregion

    // region 转赠配置

    /**
     * 是否支持转赠（true：支持，false：不支持）
     */
    @TableField("IsDonation")
    private boolean isDonation;

    // endregion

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

    /**
     * 默认构造函数
     */
    public CardVoucherInfoV2() {
        createTime = LocalDateTime.now();
        updateTime = LocalDateTime.now();
        operatorTime = LocalDateTime.of(1, 1, 1, 0, 0, 0);
    }
}

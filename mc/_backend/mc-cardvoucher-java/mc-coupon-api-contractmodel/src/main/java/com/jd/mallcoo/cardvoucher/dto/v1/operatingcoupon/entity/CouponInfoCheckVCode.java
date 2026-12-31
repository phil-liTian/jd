package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity;

import com.fasterxml.jackson.annotation.JsonIgnore;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.enums.State;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 检查Vcode，返回对象实体
 */
@Data
@Schema(description = "检查Vcode，返回对象实体")
public class CouponInfoCheckVCode implements Serializable {

    private static final long serialVersionUID = 1L;

    public CouponInfoCheckVCode() {
    }

    /**
     * 卡券ID
     */
    @JsonProperty("ID")
    @Schema(description = "卡券ID")
    private long id;

    /**
     * 卡券类型
     *
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private int type;

    /**
     * 验证码
     */
    @JsonProperty("VCode")
    @Schema(description = "验证码")
    private String vCode;

    /**
     * 用户昵称
     */
    @JsonProperty("NickName")
    @Schema(description = "用户昵称")
    private String nickName;

    /**
     * 核销人
     */
    @JsonProperty("OperatorName")
    @Schema(description = "核销人")
    private String operatorName;

    /**
     * 核销时间
     */
    @JsonProperty("OperatorTime")
    @Schema(description = "核销时间")
    private LocalDateTime operatorTime;


    @JsonProperty("CurrentState")
    @Schema(description = "当前是否可用")
    private boolean currentState;

    /**
     * 当前是否可用
     */
    public boolean getCurrentState() {
        // 简化实现，实际需要根据业务逻辑判断
            if (state == State.Normal.getCode() && useState == UseCouponState.Normal.getCode()) { // State.Normal = 1, UseCouponState.Normal = 1
                if (enableTime != null && overdueTime != null) {
                    LocalDateTime now = LocalDateTime.now();
                    if (now.isBefore(enableTime) || now.isAfter(overdueTime)) {
                        return false;
                    }
                }
            }
        return useState == UseCouponState.Normal.getCode(); // UseCouponState.Normal = 1
    }

    /**
     * 使用状态（单券状态）
     *
     * <p>枚举类型: UseCouponState</p>
     */
    @JsonProperty("UseState")
    @Schema(description = "使用状态（单券状态）")
    private int useState;

    /**
     * 领取状态
     *
     * <p>枚举类型: ReceiveState</p>
     */
    @JsonProperty("ReceiveState")
    @Schema(description = "领取状态")
    private int receiveState;

    /**
     * 启用时间
     */
    @JsonProperty("EnableTime")
    @Schema(description = "启用时间")
    private LocalDateTime enableTime;

    /**
     * 过期时间
     */
    @JsonProperty("OverdueTime")
    @Schema(description = "过期时间")
    private LocalDateTime overdueTime;

    /**
     * 状态
     *
     * <p>枚举类型: State</p>
     */
    @JsonProperty("State")
    @Schema(description = "状态")
    private int state;

    /**
     * 单张补贴【元】
     */
    @JsonProperty("Subsidy")
    @Schema(description = "单张补贴【元】")
    private double subsidy;

    /**
     * 是否支持优惠金额补差
     * true：支持，否则不支持
     */
    @Deprecated
    @JsonProperty("IsCompensation")
    @Schema(description = "是否支持优惠金额补差")
    private boolean isCompensation;

    /**
     * 是否开启按补贴比例配置补差
     * true：开启，false：关闭
     */
    @Deprecated
    @JsonProperty("IsCompenScale")
    @Schema(description = "是否开启按补贴比例配置补差")
    private boolean isCompenScale;

    /**
     * 减免金额【代金券专用】
     */
    @JsonProperty("ReduceMoney")
    @Schema(description = "减免金额【代金券专用】")
    private Double reduceMoney;

    /**
     * 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
     */
    @JsonProperty("Deductible")
    @Schema(description = "抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】")
    private Double deductible;

    /**
     * 折扣额度【折扣券专用】
     */
    @JsonProperty("DiscountAmount")
    @Schema(description = "折扣额度【折扣券专用】")
    private Double discountAmount;

    /**
     * 抵用金额(元)【停车券】
     */
    @JsonProperty("InsteadMoney")
    @Schema(description = "抵用金额(元)【停车券】")
    private double insteadMoney;

    /**
     * 抵消时常(分钟)【停车券】
     */
    @JsonProperty("InsteadTime")
    @Schema(description = "抵消时常(分钟)【停车券】")
    private long insteadTime;

    /**
     * 用户手机号
     */
    @JsonProperty("Mobile")
    @Schema(description = "用户手机号")
    private String mobile;

    /**
     * 用户UID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户UID")
    private long userID;

    /**
     * 券发放方节点类型
     */
    @JsonProperty("SendNodeType")
    @Schema(description = "券发放方节点类型")
    private int sendNodeType;

    /**
     * 券发放方节点ID
     */
    @JsonProperty("SendNodeID")
    @Schema(description = "券发放方节点ID")
    private long sendNodeId;

    /**
     * 券发放方节点名称
     */
    @JsonProperty("SendNodeName")
    @Schema(description = "券发放方节点名称")
    private String sendNodeName;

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
}

package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.openapi.BaseParam;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.UseCoupon_Input;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangePlatformV2;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.io.Serializable;
import java.util.ArrayList;
import java.util.List;

/**
 * [券核销接口]参数
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "券核销接口参数")
public class UseCouponParam extends BaseParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【已废弃，改用 NodeID；NodeID 为空时回退使用此值】
     */
    @Deprecated
    @Schema(description = "【已废弃】商场ID，改用 NodeID；NodeID 为空时回退使用此值")
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 商场名称【已废弃，改用 NodeID】
     */
    @Deprecated
    @Schema(description = "【已废弃】商场名称，改用 NodeID")
    @JsonProperty("MallName")
    private String mallName;

    /**
     * 核销商户ID【已废弃，改用 NodeID；NodeID 与 MallID 均为空时回退使用此值】
     */
    @Deprecated
    @Schema(description = "【已废弃】核销商户ID，改用 NodeID；NodeID 与 MallID 均为空时回退使用此值")
    @JsonProperty("UseShopID")
    private Long useShopID;

    /**
     * 核销商户名称【已废弃，改用 NodeID】
     */
    @Deprecated
    @Schema(description = "【已废弃】核销商户名称，改用 NodeID")
    @JsonProperty("UseShopName")
    private String useShopName;

    /**
     * 核销方组织架构节点ID【必传】
     * <p>取值优先级：NodeID &gt; UseShopID &gt; MallID</p>
     */
    @Schema(description = "核销方组织架构节点ID【必传，为空时回退 UseShopID，再为空回退 MallID】")
    @JsonProperty("NodeID")
    private Long nodeID;

    /**
     * 一级核销渠道ID【选填】
     */
    @Schema(description = "一级核销渠道ID【选填】")
    @JsonProperty("UseChannelID1")
    private String useChannelID1;

    /**
     * 二级核销渠道ID【选填】
     */
    @Schema(description = "二级核销渠道ID【选填】")
    @JsonProperty("UseChannelID2")
    private String useChannelID2;

    /**
     * 三级核销渠道ID【选填】
     */
    @Schema(description = "三级核销渠道ID【选填】")
    @JsonProperty("UseChannelID3")
    private String useChannelID3;

    /**
     * 四级核销渠道ID【选填】
     */
    @Schema(description = "四级核销渠道ID【选填】")
    @JsonProperty("UseChannelID4")
    private String useChannelID4;

    /**
     * 是否必须全部成功（如果此字段等于true，有一张券核销失败则全部券都将核销失败）【必填】
     */
    @Schema(description = "是否必须全部成功（如果此字段等于true，有一张券核销失败则全部券都将核销失败）【必填】")
    @JsonProperty("IsAllSuccess")
    private Boolean isAllSuccess;

    /**
     * 核销来源【必传】
     *
     * <p>枚举类型: CouponChangeChannelV2</p>
     */
    @Schema(description = "核销来源【必传】")
    @JsonProperty("ChangeChannel")
    private int changeChannel;

    /**
     * 变更平台【必传】
     *
     * <p>枚举类型: CouponChangePlatformV2</p>
     */
    @Schema(description = "变更平台【必传】")
    @JsonProperty("ChangePlatform")
    private int changePlatform;

    /**
     * 核销详情集合【必传】
     */
    @Schema(description = "核销详情集合【必传】")
    @JsonProperty("UseInfoList")
    private List<UseCoupon_Input> useInfoList;

    /**
     * 核销人ID【必传】
     */
    @Schema(description = "核销人ID【必传】")
    @JsonProperty("OperatorID")
    private Long operatorID;

    /**
     * 核销人名称【必传】
     */
    @Schema(description = "核销人名称【必传】")
    @JsonProperty("OperatorName")
    private String operatorName;

    /**
     * POS机编号【已废弃】
     */
    @Deprecated
    @Schema(description = "【已废弃】POS机编号")
    @JsonProperty("POSID")
    private String posID;

    /**
     * 流水号【已废弃】
     */
    @Deprecated
    @Schema(description = "【已废弃】流水号")
    @JsonProperty("TradeSerialNo")
    private String tradeSerialNo;

    /**
     * 订单编号【已废弃】
     */
    @Deprecated
    @Schema(description = "【已废弃】订单编号")
    @JsonProperty("OrderNo")
    private String orderNo;

    /**
     * 第三方核销人【已废弃】
     */
    @Deprecated
    @Schema(description = "【已废弃】第三方核销人")
    @JsonProperty("ThirdOperator")
    private String thirdOperator;

    /**
     * 订单金额（门槛金额，如果传入此字段，则在核销有门槛金额的券时会做校验，不符合的无法核销）【已废弃】
     */
    @Deprecated
    @Schema(description = "【已废弃】订单金额（门槛金额，如果传入此字段，则在核销有门槛金额的券时会做校验，不符合的无法核销）")
    @JsonProperty("OrderAmount")
    private Double orderAmount;

    public UseCouponParam() {
        this.useInfoList = new ArrayList<>();
    }
}
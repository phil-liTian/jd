package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 根据事务ID集合获取对应的卡券集合 实体
 */
@Data
@Schema(description = "根据事务ID集合获取对应的卡券集合 实体")
public class GetCouponListByBusinessIDsOut implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 券ID
     * @deprecated 废弃，改成使用CouponID
     */
    @Deprecated
    @JsonProperty("CVIID")
    @Schema(description = "券ID (废弃，改成使用CouponID)")
    private Long cviid;

    /**
     * 券模板ID
     */
    @JsonProperty("CouponRuleID")
    @Schema(description = "券模板ID")
    private Long couponRuleID;

    /**
     * 券ID
     */
    @JsonProperty("CouponID")
    @Schema(description = "券ID")
    private Long couponID;

    /**
     * 券名称
     */
    @JsonProperty("Name")
    @Schema(description = "券名称")
    private String name;

    /**
     * 券码
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;

    /**
     * 券类型
     *
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "券类型")
    private Integer type;

    /**
     * 使用状态（单券状态）
     *
     * <p>枚举类型: UseCouponState</p>
     */
    @JsonProperty("UseState")
    @Schema(description = "使用状态（单券状态）")
    private Integer useState;

    /**
     * 卡券状态
     *
     * <p>枚举类型: State</p>
     */
    @JsonProperty("State")
    @Schema(description = "卡券状态")
    private Integer state;

    /**
     * 券码展示类型（二维码、条形码、……）
     *
     * <p>枚举类型: CouponShowType</p>
     */
    @JsonProperty("ShowType")
    @Schema(description = "券码展示类型（二维码、条形码、……）")
    private Integer showType;

    /**
     * 卡券展示码（相对地址，需要自己加上 "m-t.mallcoo.cn/a/home/service/"（示例） 拼接后使用）
     */
    @JsonProperty("CodeUrl")
    @Schema(description = "卡券展示码（相对地址，需要自己加上 \"m-t.mallcoo.cn/a/home/service/\"（示例） 拼接后使用）")
    private String codeUrl;

    /**
     * 券有效期描述
     */
    @JsonProperty("ValidityPeriodDesc")
    @Schema(description = "券有效期描述")
    private String validityPeriodDesc;
}

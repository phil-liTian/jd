package com.jd.mallcoo.cardvoucher.contract.dto.lapp;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 更新券状态接口参数[团购冻结与解冻专用]
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class UpdateCouponStateParam extends BaseParam {

    /**
     * 用户ID
     */
    @JsonProperty("UID")
    @Schema(description = "用户ID")
    private Long uid;

    /**
     * 事务ID
     */
    @JsonProperty("BussinessID")
    @Schema(description = "事务ID")
    private String bussinessID;

    /**
     * 状态【只能更新为正常或冻结】
     *
     * <p>枚举类型: State</p>
     */
    @JsonProperty("State")
    @Schema(description = "状态【只能更新为正常或冻结】")
    private Integer state;

    /**
     * 变更渠道
     *
     * <p>枚举类型: CouponChangeChannel</p>
     */
    @JsonProperty("ChangeChannel")
    @Schema(description = "变更渠道")
    private Integer changeChannel;

    /**
     * 变更人ID
     */
    @JsonProperty("ChangePeopleID")
    @Schema(description = "变更人ID")
    private Long changePeopleID;

    /**
     * 变更人
     */
    @JsonProperty("ChangePeople")
    @Schema(description = "变更人")
    private String changePeople;

    /**
     * 变更平台
     *
     * <p>枚举类型: CouponChangePlatform</p>
     */
    @JsonProperty("ChangePlatform")
    @Schema(description = "变更平台")
    private Integer changePlatform;
}

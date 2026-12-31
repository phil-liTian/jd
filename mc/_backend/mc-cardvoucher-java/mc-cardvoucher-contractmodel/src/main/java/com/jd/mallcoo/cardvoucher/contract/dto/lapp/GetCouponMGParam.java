package com.jd.mallcoo.cardvoucher.contract.dto.lapp;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 猫管家发券
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class GetCouponMGParam extends BaseParam {

    /**
     * 发券ID
     */
    @JsonProperty("SCIID")
    @Schema(description = "发券ID")
    private String sciid;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 用户姓名
     */
    @JsonProperty("UserName")
    @Schema(description = "用户姓名")
    private String userName;

    /**
     * 昵称
     */
    @JsonProperty("NickName")
    @Schema(description = "昵称")
    private String nickName;

    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    @Schema(description = "会员卡号")
    private String cardNo;

    /**
     * 手机号码
     */
    @JsonProperty("Mobile")
    @Schema(description = "手机号码")
    private String mobile;

    /**
     * 领取平台类型
     *
     * <p>枚举类型: OPType</p>
     */
    @JsonProperty("GetOPType")
    @Schema(description = "领取平台类型")
    private Integer getOPType;

    /**
     * 发券渠道 1：猫管家 2：小票二维码
     */
    @JsonProperty("Type")
    @Schema(description = "发券渠道 1：猫管家 2：小票二维码")
    private Integer type;
}

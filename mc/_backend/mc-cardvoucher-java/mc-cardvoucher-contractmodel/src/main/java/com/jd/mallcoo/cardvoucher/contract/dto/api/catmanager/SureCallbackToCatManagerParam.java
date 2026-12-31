package com.jd.mallcoo.cardvoucher.contract.dto.api.catmanager;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.io.Serializable;

/**
 * 点击确认回调猫管家2.0接口入参
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "点击确认回调猫管家2.0接口入参")
public class SureCallbackToCatManagerParam extends BaseParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 冻结表ID
     */
    @JsonProperty("ID")
    @Schema(description = "冻结表ID")
    private Long id;

    /**
     * 商场ID【必传】
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID【必传】")
    private Long mallID;

    /**
     * 是否查询手机号
     */
    @JsonProperty("IsMobile")
    @Schema(description = "是否查询手机号")
    private Boolean isMobile = true;

    /**
     * 手机号或者会员卡号
     */
    @JsonProperty("CardOrPhone")
    @Schema(description = "手机号或者会员卡号")
    private String cardOrPhone;
}

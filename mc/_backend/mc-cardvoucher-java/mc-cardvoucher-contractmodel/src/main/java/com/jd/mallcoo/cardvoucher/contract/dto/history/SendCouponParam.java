package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.openapi.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 发券接口参数
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class SendCouponParam extends BaseParam {

    /**
     * 商场ID【必传】
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID【必传】")
    private Long mallID;

    /**
     * 商户ID【必传】
     */
    @JsonProperty("ShopID")
    @Schema(description = "商户ID【必传】")
    private Long shopID;

    /**
     * 投放ID【必传】
     */
    @JsonProperty("PICMID")
    @Schema(description = "投放ID【必传】")
    private Long picmid;

    /**
     * 创建人ID[猫管家当前登录者ID]【必传】
     */
    @JsonProperty("CreateID")
    @Schema(description = "创建人ID[猫管家当前登录者ID]【必传】")
    private Long createID;

    /**
     * 创建人名称[猫管家当前登录者姓名]【必传】
     */
    @JsonProperty("CreateName")
    @Schema(description = "创建人名称[猫管家当前登录者姓名]【必传】")
    private String createName;
}

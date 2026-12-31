package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 校验VCode入参
 */
@Data
@Schema(description = "校验VCode入参")
public class CheckVCodeParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * VCode
     */
    @Schema(description = "VCode")
    @JsonProperty("VCode")
    private String vCode;

    /**
     * 商场ID【已废弃】改用 NodeIDList
     */
    @Deprecated
    @Schema(description = "【已废弃】商场ID，改用 NodeIDList")
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 商户ID【已废弃】改用 NodeIDList
     */
    @Deprecated
    @Schema(description = "【已废弃】商户ID，改用 NodeIDList")
    @JsonProperty("ShopID")
    private Long shopID;

    /**
     * 核销方组织架构节点ID集合。
     * <p>有值直接用；无值取 [ShopID]；再无值取 [MallID]。与券可核销方(CardVoucherRuleOrg)匹配时任一命中即可。
     */
    @Schema(description = "核销方组织架构节点ID集合")
    @JsonProperty("NodeIDList")
    private List<Long> nodeIDList;

    /**
     * 核销来源
     */
    @Schema(description = "核销来源")
    @JsonProperty("ChangeChannel")
    private Integer changeChannel;
}

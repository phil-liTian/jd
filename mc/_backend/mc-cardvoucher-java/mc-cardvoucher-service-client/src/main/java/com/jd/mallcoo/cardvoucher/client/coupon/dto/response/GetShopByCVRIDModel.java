package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 根据券模板ID获取其对应商户以及业态基本信息 出参
 */
@Data
@Schema(description = "根据券模板ID获取其对应商户以及业态基本信息 出参")
public class GetShopByCVRIDModel implements Serializable {

    private static final long serialVersionUID = 1L;

    @JsonProperty("MallID")
    @Schema(description = "商场ID（已废弃，改用UseNodeList字段）")
    @Deprecated
    private Long mallID;

    @JsonProperty("MallName")
    @Schema(description = "商场名（已废弃，改用UseNodeList字段）")
    @Deprecated
    private String mallName;

    @JsonProperty("TypeID")
    @Schema(description = "业态ID（已废弃，改用UseNodeList字段）")
    @Deprecated
    private Long typeID;

    @JsonProperty("TypeName")
    @Schema(description = "业态名（已废弃，改用UseNodeList字段）")
    @Deprecated
    private String typeName;

    @JsonProperty("ShopList")
    @Schema(description = "对应商户列表（已废弃，改用UseNodeList字段）")
    @Deprecated
    private List<GetShopByCVRID_Out> shopList;

    @JsonProperty("UseNodeList")
    @Schema(description = "可核销方组织架构节点集合")
    private List<NodeDto> useNodeList;
}

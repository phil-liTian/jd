package com.jd.mallcoo.cardvoucher.contract.dto.importdto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 投放点导入
 */
@Data
@Schema(description = "投放点导入")
public class DeliveryModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 导入投放的商户ID
     */
    @JsonProperty("ShopID")
    @Schema(description = "导入投放的商户ID")
    private String shopID;

    /**
     * 投放名称
     */
    @JsonProperty("DeliveryName")
    @Schema(description = "投放名称")
    private String deliveryName;

    /**
     * 投放数量
     */
    @JsonProperty("DeliveryCount")
    @Schema(description = "投放数量")
    private String deliveryCount;
}

package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 轻应用删除券【C端接口】
 */
@Data
@Schema(description = "轻应用删除券【C端接口】")
public class DeleteCoupon_LappParam {

    /**
     * 券ID
     */
    @Schema(description = "券ID")
    @JsonProperty("cviID")
    private Long cviID;

    /**
     * 用户ID
     */
    @Schema(description = "用户ID")
    @JsonProperty("uid")
    private Long uid;
}

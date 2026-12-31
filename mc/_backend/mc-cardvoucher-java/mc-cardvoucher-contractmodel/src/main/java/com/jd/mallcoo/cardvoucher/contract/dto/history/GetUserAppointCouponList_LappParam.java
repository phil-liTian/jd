package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取某商场下用户指定的券【C端接口】
 */
@Data
public class GetUserAppointCouponList_LappParam {

    /**
     * 券ID集合
     */
    @JsonProperty("idList")
    @Schema(description = "券ID集合")
    private String idList;

    /**
     * 商场ID
     */
    @JsonProperty("mallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 用户ID
     */
    @JsonProperty("uid")
    @Schema(description = "用户ID")
    private Long uid;
}

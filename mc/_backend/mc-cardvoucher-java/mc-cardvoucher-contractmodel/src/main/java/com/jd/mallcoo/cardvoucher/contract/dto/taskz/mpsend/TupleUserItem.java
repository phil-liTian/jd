package com.jd.mallcoo.cardvoucher.contract.dto.taskz.mpsend;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * Tuple用户项
 */
@Data
@Schema(description = "Tuple用户项")
public class TupleUserItem {

    /**
     * 投放信息
     */
    @JsonProperty("SendCouponUserInfo")
    @Schema(description = "投放信息")
    private SendCouponUserInfo sendCouponUserInfo;

    /**
     * 券名称
     */
    @JsonProperty("CVRName")
    @Schema(description = "券名称")
    private String cvrName;

    /**
     * 券编号
     */
    @JsonProperty("CVRNo")
    @Schema(description = "券编号")
    private String cvrNo;

    /**
     * 券ID
     */
    @JsonProperty("CVRID")
    @Schema(description = "券ID")
    private Long cvrid;

    /**
     * 唯一
     */
    @JsonProperty("GUID")
    @Schema(description = "唯一")
    private String guid;
}

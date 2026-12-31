package com.jd.mallcoo.cardvoucher.contract.dto.mp.cancellation;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 撤销核销参数
 */
@Data
public class CancelRecordParam {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 券码
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;

    /**
     * 撤销原因状态（1：其他;2：由于服务人员失误，多核销了一张；3：核销错了，应该核销其他的券；）
     *
     * <p>枚举类型: CancelType</p>
     */
    @JsonProperty("CancelTypeList")
    @Schema(description = "撤销原因状态（1：其他;2：由于服务人员失误，多核销了一张；3：核销错了，应该核销其他的券；）")
    private List<Integer> cancelTypeList;

    /**
     * 撤销核销原因描述
     */
    @JsonProperty("CancelDesc")
    @Schema(description = "撤销核销原因描述")
    private String cancelDesc;
}

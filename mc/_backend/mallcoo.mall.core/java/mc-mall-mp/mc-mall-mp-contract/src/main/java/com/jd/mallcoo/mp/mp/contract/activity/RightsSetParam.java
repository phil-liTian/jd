package com.jd.mallcoo.mp.mp.contract.activity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 权益设置参数
 */
@Data
@Schema(description = "权益设置参数")
public class RightsSetParam {

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("ID")
    @Schema(description = "ID")
    private Long id;

    @JsonProperty("TypeName")
    @Schema(description = "类型名称")
    private String typeName;

    @JsonProperty("RightName")
    @Schema(description = "权益名称")
    private String rightName;

    @JsonProperty("RightTypeName")
    @Schema(description = "权益类型名称")
    private String rightTypeName;

    @JsonProperty("OrderRecord")
    @Schema(description = "订单记录")
    private String orderRecord;

    @JsonProperty("Href")
    @Schema(description = "链接")
    private String href;

    /**
     * <p>枚举类型: Status</p>
     */
    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;
}

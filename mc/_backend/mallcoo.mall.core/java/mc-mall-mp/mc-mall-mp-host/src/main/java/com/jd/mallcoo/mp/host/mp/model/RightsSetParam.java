package com.jd.mallcoo.mp.host.mp.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 规则集参数
 */
@Data
@Schema(description = "规则集参数")
public class RightsSetParam {

    /**
     * 编号
     */
    @JsonProperty("ID")
    @Schema(description = "编号")
    private Long id;

    /**
     * 类型名称
     */
    @JsonProperty("TypeName")
    @Schema(description = "类型名称")
    private String typeName;

    /**
     * 权限名称
     */
    @JsonProperty("RightName")
    @Schema(description = "权限名称")
    private String rightName;

    /**
     * 权限类型名称
     */
    @JsonProperty("RightTypeName")
    @Schema(description = "权限类型名称")
    private String rightTypeName;

    /**
     * 排序记录
     */
    @JsonProperty("OrderRecord")
    @Schema(description = "排序记录")
    private String orderRecord;

    /**
     * 链接
     */
    @JsonProperty("Href")
    @Schema(description = "链接")
    private String href;

    /**
     * 状态 1|启用 0|禁用 -1|删除
     *
     * <p>枚举类型: Status</p>
     * <p>枚举值: 1-启用, 0-禁用, -1-删除</p>
     */
    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;
}

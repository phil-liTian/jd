package com.jd.mallcoo.mp.host.mp.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 店铺模型
 */
@Data
@Schema(description = "店铺模型")
public class ShopModel {

    /**
     * 编号
     */
    @JsonProperty("ID")
    @Schema(description = "编号")
    private Long id;

    /**
     * 名称
     */
    @JsonProperty("Name")
    @Schema(description = "名称")
    private String name;

    /**
     * 业态名称
     */
    @JsonProperty("CommercialTypeName")
    @Schema(description = "业态名称")
    private String commercialTypeName;

    /**
     * 楼层铺位号 FloorName/DoorNo
     */
    @JsonProperty("ShopFloorList")
    @Schema(description = "楼层铺位号")
    private List<Object> shopFloorList;

    /**
     * Logo
     */
    @JsonProperty("Logo")
    @Schema(description = "Logo")
    private String logo;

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

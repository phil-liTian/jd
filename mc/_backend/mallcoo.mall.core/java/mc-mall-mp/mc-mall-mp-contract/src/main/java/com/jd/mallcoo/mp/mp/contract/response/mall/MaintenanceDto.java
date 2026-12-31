package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 维保信息DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "维保信息")
public class MaintenanceDto {

    @JsonProperty("ID")
    @Schema(description = "维保ID")
    private Long id;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("MallName")
    @Schema(description = "商场名称")
    private String mallName;

    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;

    @JsonProperty("MallStatus")
    @Schema(description = "商场状态")
    private Integer mallStatus;

    @JsonProperty("Address")
    @Schema(description = "地址")
    private String address;

    @JsonProperty("City")
    @Schema(description = "城市")
    private String city;

    @JsonProperty("Creater")
    @Schema(description = "创建人")
    private String creater;

    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    private LocalDateTime createTime;
}

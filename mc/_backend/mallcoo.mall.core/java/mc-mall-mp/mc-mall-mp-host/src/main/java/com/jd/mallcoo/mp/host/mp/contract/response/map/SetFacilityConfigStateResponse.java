package com.jd.mallcoo.mp.host.mp.contract.response.map;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 设置设施配置状态响应
 * 对应 .NET MapController.SetFacilityConfigState 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "设置设施配置状态响应")
public class SetFacilityConfigStateResponse {

    @JsonProperty("ViewName")
    @Schema(description = "视图名称")
    private String viewName;

    @JsonProperty("FacilityID")
    @Schema(description = "设施ID")
    private Long facilityId;

    @JsonProperty("State")
    @Schema(description = "设施状态")
    private Integer state;

    @JsonProperty("Message")
    @Schema(description = "结果消息，空字符串表示成功，非空表示错误信息")
    private String message;

    @JsonProperty("Success")
    @Schema(description = "是否成功")
    private Boolean success;

    @JsonProperty("Code")
    @Schema(description = "状态码，1表示成功")
    private Integer code;

    @JsonProperty("Msg")
    @Schema(description = "消息")
    private String msg;
}

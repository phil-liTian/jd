package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 所有标签响应DTO
 * 对应 .NET MallController.GetLabAll 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "所有标签响应")
public class LabAllResponse {

    @JsonProperty("Data")
    @Schema(description = "标签列表")
    private List<MallLabelDto> data;
}

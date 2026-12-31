package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 状态日志响应DTO
 * 对应 .NET MallController.FindStatusLog 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "状态日志响应")
public class StatusLogResponse {

    @JsonProperty("LogList")
    @Schema(description = "日志列表")
    private List<StatusLogDto> logList;
}

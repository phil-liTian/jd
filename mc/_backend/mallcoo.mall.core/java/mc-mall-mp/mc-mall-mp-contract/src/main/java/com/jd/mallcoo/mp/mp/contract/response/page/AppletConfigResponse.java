package com.jd.mallcoo.mp.mp.contract.response.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.picks.AppletTempForm;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 小程序配置响应DTO
 * 对应 getAppletConfig 返回
 * 信封为 {data:[AppletTempForm]}（无 m/e），前端 rowedit.js 读取 res.data.forEach
 * 对应C#: Json(new {data = list})
 */
@Data
@Schema(description = "小程序配置响应")
public class AppletConfigResponse {

    @Schema(description = "配置数据列表")
    @JsonProperty("data")
    private List<AppletTempForm> data;
}

package com.jd.mallcoo.mp.mp.contract.dto.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 应用视图模型DTO
 * 对应.NET中的AppletViewModel
 */
@Data
@Schema(description = "应用视图模型")
@AllArgsConstructor
@NoArgsConstructor
public class AppletViewModel {

    @JsonProperty("ID")
    @Schema(description = "key【PlatForm|AppID】")
    private String id;

    @JsonProperty("Name")
    @Schema(description = "展示名称")
    private String name;

    @JsonProperty("AppID")
    @Schema(description = "AppID")
    private String appID;

    @JsonProperty("Version")
    @Schema(description = "版本")
    private String version;
}

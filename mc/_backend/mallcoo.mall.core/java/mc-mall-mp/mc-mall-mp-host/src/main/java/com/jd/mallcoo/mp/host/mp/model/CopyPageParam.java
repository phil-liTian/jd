package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.util.List;

/**
 * 拷贝数据入参
 */
@Data
@Schema(description = "拷贝页面参数")
public class CopyPageParam {

    /**
     * 页面ID
     */
    @JsonProperty("PageID")
    @Schema(description = "页面ID")
    private Long pageID;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 页面名称
     */
    @JsonProperty("SettingName")
    @Schema(description = "页面名称")
    private String settingName;

    /**
     * 复制的应用到数据
     */
    @JsonProperty("ApplyGUIDList")
    @Schema(description = "复制的应用到数据")
    private List<String> applyGUIDList;
}

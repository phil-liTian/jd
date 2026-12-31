package com.jd.mallcoo.mp.host.mp.contract.request.custompage;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 自定义页面项保存请求
 */
@Data
@Schema(description = "自定义页面项保存请求")
public class DoSaveRequest {

    @Schema(description = "ID")
    private Long id;

    @Schema(description = "商场ID")
    private Long mallID;

    @Schema(description = "名称")
    private String name;

    @Schema(description = "状态")
    private Integer status;

    @Schema(description = "用途类型")
    private Integer usedForType;

    @Schema(description = "HTML内容")
    private String html;

    @Schema(description = "JS内容")
    private String js;

    @Schema(description = "CSS内容")
    private String css;

    @Schema(description = "创建时间")
    private String createTime;

    @Schema(description = "更新时间")
    private String updateTime;
}

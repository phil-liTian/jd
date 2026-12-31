package com.jd.mallcoo.mp.host.mp.contract.request.project;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 插入或更新集团项目请求
 */
@Data
@Schema(description = "插入或更新集团项目请求")
public class InsertUpdateGroupProjectRequest {

    @Schema(description = "ID")
    private Long id;

    @Schema(description = "名称")
    private String name;

    @Schema(description = "集团ID")
    private Long groupId;

    @Schema(description = "业务池ID")
    private Long poolId;

    @Schema(description = "状态")
    private Integer status;

    @Schema(description = "配置JSON")
    private String configJson;
}

package com.jd.mallcoo.mp.host.mp.contract.request.custompage;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 自定义页面项修改状态请求
 */
@Data
@Schema(description = "自定义页面项修改状态请求")
public class ChangeStatusRequest {

    @Schema(description = "ID")
    private Long id;

    @Schema(description = "状态")
    private Integer status;
}

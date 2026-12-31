package com.jd.mallcoo.mp.host.mp.contract.request.picks;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 修改配色请求
 */
@Data
@Schema(description = "修改配色请求")
public class PageThemeDoEditRequest {

    @Schema(description = "配色数据", required = true)
    private String postData;

    @Schema(description = "是否发布", required = true)
    private Integer isPublish;

    @Schema(description = "备注", required = true)
    private String remark;
}

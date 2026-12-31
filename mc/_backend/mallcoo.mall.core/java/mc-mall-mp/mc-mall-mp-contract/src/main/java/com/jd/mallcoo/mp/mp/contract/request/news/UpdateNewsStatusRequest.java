package com.jd.mallcoo.mp.mp.contract.request.news;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 修改公告状态请求DTO
 * 对应 .NET NewsController.UpdateNewsStatus 请求参数
 *
 * @author mallcoo
 */
@Data
@Schema(description = "修改公告状态请求")
public class UpdateNewsStatusRequest {

    @Schema(description = "公告ID")
    private Long id;

    @Schema(description = "状态")
    private Integer status;
}

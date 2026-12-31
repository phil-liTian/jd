package com.jd.mallcoo.mp.host.mp.contract.request.mallsite;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 更新状态请求DTO
 * 对应 .NET MallSiteController.UpdateStatus 请求参数
 *
 * @author mallcoo
 */
@Data
@Schema(description = "更新状态请求")
public class UpdateStatusRequest {

    @Schema(description = "唯一号ID")
    private Long id;
}

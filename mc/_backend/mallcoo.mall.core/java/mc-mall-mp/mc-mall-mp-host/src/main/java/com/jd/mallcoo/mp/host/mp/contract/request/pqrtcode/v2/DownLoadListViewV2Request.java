package com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 下载列表视图V2请求
 * 分页POST接口，JSON请求体，小驼峰命名
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Schema(description = "下载列表视图V2请求")
public class DownLoadListViewV2Request {

    @Schema(description = "小票ID")
    private Long ticketId;

    @Schema(description = "页码")
    private Integer pageIndex = 1;

    @Schema(description = "每页记录数")
    private Integer pageSize = 10;
}

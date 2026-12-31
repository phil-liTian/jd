package com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取接口数据V2请求
 * 分页POST接口，JSON请求体，小驼峰命名
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Schema(description = "获取接口数据V2请求")
public class GetInterfaceDataV2Request {

    @Schema(description = "商场ID")
    private Long mallId;

    @Schema(description = "关联ID")
    private Integer id;

    @Schema(description = "类型（1-抽奖 4-活动 5-优惠）")
    private Integer type;

    @Schema(description = "关键字搜索")
    private String keyword;

    @Schema(description = "页码")
    private Integer pageIndex = 1;

    @Schema(description = "每页记录数")
    private Integer pageSize = 10;
}

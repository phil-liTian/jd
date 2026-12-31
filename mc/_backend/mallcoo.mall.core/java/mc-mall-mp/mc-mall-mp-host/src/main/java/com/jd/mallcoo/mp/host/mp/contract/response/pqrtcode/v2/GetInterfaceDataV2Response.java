package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2;

import com.jd.mallcoo.mp.mp.contract.dto.InterfaceDataModelV2;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 获取接口数据V2响应（分页）
 * 小驼峰命名，无 PascalCase @JsonProperty
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Schema(description = "获取接口数据V2响应")
public class GetInterfaceDataV2Response {

    @Schema(description = "当前页码")
    private Integer pageIndex;

    @Schema(description = "每页记录数")
    private Integer pageSize;

    @Schema(description = "总记录数")
    private Long totalCount;

    @Schema(description = "数据列表")
    private List<InterfaceDataModelV2> list;
}

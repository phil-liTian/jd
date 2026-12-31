package com.jd.mallcoo.mp.mp.contract.response.template;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 模板列表页面响应DTO
 * 对应 TemplateController.List 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "模板列表页面响应")
public class TemplateListPageResponse {

    @Schema(description = "模板列表")
    private List<TemplateDto> list;

    @Schema(description = "总记录数")
    private Long totalCount;

    @Schema(description = "分页HTML")
    private String pager;

    @Schema(description = "当前页码")
    private Integer pageIndex;

    @Schema(description = "每页大小")
    private Integer pageSize;
}

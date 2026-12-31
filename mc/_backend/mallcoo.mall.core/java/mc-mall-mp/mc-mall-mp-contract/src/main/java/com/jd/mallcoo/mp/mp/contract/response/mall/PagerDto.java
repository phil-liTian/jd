package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 分页DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "分页信息")
public class PagerDto {

    @JsonProperty("PageIndex")
    @Schema(description = "当前页")
    private int pageIndex;

    @JsonProperty("PageSize")
    @Schema(description = "每页大小")
    private int pageSize;

    @JsonProperty("TotalCount")
    @Schema(description = "总记录数")
    private int totalCount;

    @JsonProperty("PageCount")
    @Schema(description = "总页数")
    private int pageCount;

    @JsonProperty("PagerHtml")
    @Schema(description = "分页HTML")
    private String pagerHtml;
}

package com.jd.mallcoo.tuan.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.contract.dto.CategoryDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
@Schema(description = "分类列表查询")
public class CategoryListResponse {
    @Schema(description = "分类列表")
    @JsonProperty("List")
    private List<CategoryDto> list;
}

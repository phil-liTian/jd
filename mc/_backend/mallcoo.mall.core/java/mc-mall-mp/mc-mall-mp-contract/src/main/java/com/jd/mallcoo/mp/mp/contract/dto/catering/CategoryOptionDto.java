package com.jd.mallcoo.mp.mp.contract.dto.catering;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 分类选项DTO
 * 对应 .NET: CategoryOptionDto
 *
 * @author mallcoo
 */
@Data
@Schema(description = "分类选项")
public class CategoryOptionDto {

    @Schema(description = "分类代码")
    private Integer code;

    @Schema(description = "分类名称")
    private String name;

    public CategoryOptionDto() {
    }

    public CategoryOptionDto(Integer code, String name) {
        this.code = code;
        this.name = name;
    }
}
